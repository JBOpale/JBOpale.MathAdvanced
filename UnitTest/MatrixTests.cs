// SPDX-License-Identifier: MIT
// Copyright (C) 2026 Jérôme FRANCOIS / JB-Opale — voir LICENSE / see LICENSE
using JBOpale.MathAdvanced;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTest
{
    [TestClass]
    public class MatrixTests
    {
        private const double Inf = double.PositiveInfinity;

        private static Matrix M(double[,] v) { return new Matrix(v); }

        private static void AssertProche(Matrix attendu, Matrix obtenu, double tolerance = 1e-9)
        {
            Assert.AreEqual(attendu.RowCount, obtenu.RowCount);
            Assert.AreEqual(attendu.ColumnCount, obtenu.ColumnCount);
            for (int i = 1; i <= attendu.RowCount; i++)
                for (int j = 1; j <= attendu.ColumnCount; j++)
                    Assert.AreEqual(0.0, Complex.Abs(attendu[i, j] - obtenu[i, j]), tolerance, "[" + i + "," + j + "]");
        }

        [TestMethod]
        public void AdditionEtSoustraction_NeModifientPasLesOperandes()
        {
            Matrix a = M(new double[,] { { 1, 2 }, { 3, 4 } });
            Matrix b = M(new double[,] { { 10, 20 }, { 30, 40 } });

            Assert.IsTrue(a + b == M(new double[,] { { 11, 22 }, { 33, 44 } }));
            Assert.IsTrue(b - a == M(new double[,] { { 9, 18 }, { 27, 36 } }));
            Assert.IsTrue(-a == M(new double[,] { { -1, -2 }, { -3, -4 } }));

            Assert.IsTrue(a == M(new double[,] { { 1, 2 }, { 3, 4 } }));
            Assert.IsTrue(b == M(new double[,] { { 10, 20 }, { 30, 40 } }));
        }

        [TestMethod]
        public void AdditionEtSoustraction_DimensionsDifferentes()
        {
            Assert.ThrowsException<ArgumentException>(() => new Matrix(2) + new Matrix(3));
            Assert.ThrowsException<ArgumentException>(() => new Matrix(2) - new Matrix(3));
        }

        [TestMethod]
        public void OperateursComposes_ReaffectentSansToucherLAutreReference()
        {
            Matrix a = M(new double[,] { { 1, 2 } });
            Matrix memeReference = a;
            a += M(new double[,] { { 1, 1 } });

            Assert.IsTrue(a == M(new double[,] { { 2, 3 } }));
            Assert.IsTrue(memeReference == M(new double[,] { { 1, 2 } }));
        }

        [TestMethod]
        public void AlgorithmesUtilisantLesOperateurs_ResultatsCorrects()
        {
            Matrix a = M(new double[,] { { 4, 1 }, { 1, 3 } });
            Matrix b = new Matrix(new double[] { 1, 2 });
            Matrix solution = new Matrix(new double[] { 1.0 / 11, 7.0 / 11 });

            AssertProche(solution, Matrix.Solve(a, b));
            AssertProche(solution, a.SolveConjugateGradient(b), 1e-6);
            Assert.IsTrue(b == new Matrix(new double[] { 1, 2 }), "le second membre ne doit pas changer");

            Matrix inverse = M(new double[,] { { 3.0 / 11, -1.0 / 11 }, { -1.0 / 11, 4.0 / 11 } });
            AssertProche(inverse, a.Inverse());
            AssertProche(inverse, a.InverseLeverrier());

            Matrix c = M(new double[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 10 } });
            Matrix[] hq = c.HessenbergHouseholder();
            AssertProche(c, hq[1] * hq[0] * hq[1].Transpose());
            Assert.IsTrue(c == M(new double[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 10 } }));

            Assert.IsTrue(Matrix.CreateTridiagonal(new Complex(1), new Complex(2), new Complex(3), 3)
                == M(new double[,] { { 2, 3, 0 }, { 1, 2, 3 }, { 0, 1, 2 } }));
        }

        [TestMethod]
        public void Egalite_AvecNull()
        {
            Matrix a = new Matrix(2);
            Matrix nul = null;

            Assert.IsFalse(a == nul);
            Assert.IsFalse(nul == a);
            Assert.IsTrue(a != nul);
            Assert.IsTrue(nul == null);
            Assert.IsFalse(a.Equals(nul));
        }

        [TestMethod]
        public void Equals_CompareLesValeurs()
        {
            Matrix a = M(new double[,] { { 1, 2 } });
            Assert.IsTrue(a.Equals(M(new double[,] { { 1, 2 } })));
            Assert.AreEqual(a.GetHashCode(), M(new double[,] { { 1, 2 } }).GetHashCode());
            Assert.IsFalse(a.Equals(M(new double[,] { { 1, 3 } })));
            Assert.IsFalse(a.Equals(new Matrix(2)));
            Assert.IsFalse(a.Equals(a.ToString()));

            Assert.IsFalse(new Matrix(Inf).Equals(new Matrix(-Inf)));
            Assert.IsTrue(new Matrix(double.NaN).Equals(new Matrix(double.NaN)));
            Assert.IsFalse(new Matrix(new Complex(1, 2)).Equals(new Matrix(new Complex(1, 3))));
        }

        [TestMethod]
        public void KroneckerEtDamier()
        {
            Assert.IsTrue(Matrix.KroneckerDelta(3, 3) == 1.0);
            Assert.IsTrue(Matrix.KroneckerDelta(1, 2) == 0.0);
            Assert.IsTrue(Matrix.KroneckerDelta(5, 1) == 0.0);

            Assert.IsTrue(Matrix.CreateChessboard(2, 3, true) == M(new double[,] { { 1, 0, 1 }, { 0, 1, 0 } }));
            Assert.IsTrue(Matrix.CreateChessboard(2, 3, false) == M(new double[,] { { 0, 1, 0 }, { 1, 0, 1 } }));
            Assert.IsTrue(Matrix.CreateChessboard(2, true) == M(new double[,] { { 1, 0 }, { 0, 1 } }));
            Assert.IsTrue(Matrix.CreateChessboard(2, false) == M(new double[,] { { 0, 1 }, { 1, 0 } }));
        }

        [TestMethod]
        public void Permanent()
        {
            Assert.IsTrue(M(new double[,] { { 1, 2 }, { 3, 4 } }).Permanent() == 10.0);
            Assert.IsTrue(M(new double[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } }).Permanent() == 450.0);
            // Développement par la ligne la plus légère, qui contient un zéro.
            Assert.IsTrue(M(new double[,] { { 1, 0, 1 }, { 4, 5, 6 }, { 7, 8, 9 } }).Permanent() == 160.0);
            // Développement par la colonne la plus légère, qui contient un zéro.
            Assert.IsTrue(M(new double[,] { { 1, 4, 7 }, { 0, 5, 8 }, { 1, 6, 9 } }).Permanent() == 160.0);
            Assert.IsTrue(new Matrix(7.0).Permanent() == 7.0);
            Assert.IsTrue(Matrix.Identity(3).Permanent() == 1.0);
            Assert.IsTrue(Matrix.Ones(3).Permanent() == 6.0);
        }

        [TestMethod]
        public void Floyd_NeModifiePasLEntreeEtRetraceToutLeChemin()
        {
            double[,] poids =
            {
                { 0, 1, 10, 10 },
                { Inf, 0, 1, 10 },
                { Inf, Inf, 0, 1 },
                { Inf, Inf, Inf, 0 }
            };
            Matrix graphe = M(poids);
            Matrix[] dp = Matrix.Floyd(graphe);

            Assert.IsTrue(graphe == M(poids), "la matrice d'entrée ne doit pas changer");
            Assert.IsTrue(dp[0] == M(new double[,] { { 0, 1, 2, 3 }, { Inf, 0, 1, 2 }, { Inf, Inf, 0, 1 }, { Inf, Inf, Inf, 0 } }));
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, Matrix.GetFloydPath(dp[1], 1, 4));
            CollectionAssert.AreEqual(new[] { 1, 2 }, Matrix.GetFloydPath(dp[1], 1, 2));
        }

        [TestMethod]
        public void GetFloydPath_SommetsDansLeDesordre()
        {
            // Chemin optimal 1 → 3 → 2 → 4 : l'intermédiaire mémorisé n'est pas toujours le premier sommet.
            Matrix graphe = M(new double[,]
            {
                { 0, Inf, 1, Inf },
                { Inf, 0, Inf, 1 },
                { Inf, 1, 0, Inf },
                { Inf, Inf, Inf, 0 }
            });
            CollectionAssert.AreEqual(new[] { 1, 3, 2, 4 }, Matrix.GetFloydPath(Matrix.Floyd(graphe)[1], 1, 4));
        }

        [TestMethod]
        public void GetFloydPath_RefuseUneMatriceCyclique()
        {
            Assert.ThrowsException<ArgumentException>(() => Matrix.GetFloydPath(Matrix.Ones(2), 1, 2));
        }

        [TestMethod]
        public void VecteursColonnesEtLignes()
        {
            Matrix a = M(new double[,] { { 1, 2, 3 }, { 4, 5, 6 } });

            Matrix[] colonnes = a.ToColumnVectors();
            Assert.AreEqual(3, colonnes.Length);
            Assert.IsTrue(colonnes[0] == new Matrix(new double[] { 1, 4 }));
            Assert.IsTrue(colonnes[2] == new Matrix(new double[] { 3, 6 }));

            Matrix[] lignes = a.ToRowVectors();
            Assert.AreEqual(2, lignes.Length);
            Assert.IsTrue(lignes[0] == new Matrix(new double[] { 1, 2, 3 }));
            Assert.IsTrue(lignes[1] == new Matrix(new double[] { 4, 5, 6 }));
        }

        [TestMethod]
        public void IsPermutation()
        {
            Assert.IsTrue(Matrix.Identity(3).IsPermutation());
            Assert.IsTrue(M(new double[,] { { 0, 1 }, { 1, 0 } }).IsPermutation());
            // Cycle de longueur 3 : une permutation n'est pas toujours involutoire.
            Matrix cycle = M(new double[,] { { 0, 1, 0 }, { 0, 0, 1 }, { 1, 0, 0 } });
            Assert.IsTrue(cycle.IsPermutation());
            Assert.IsTrue(cycle.Permanent() == 1.0);

            Assert.IsFalse(M(new double[,] { { 1, 0 }, { 1, 0 } }).IsPermutation());
            Assert.IsFalse(M(new double[,] { { 1, 1 }, { 0, 1 } }).IsPermutation());
            Assert.IsFalse(M(new double[,] { { -1, 0 }, { 0, 1 } }).IsPermutation());
            Assert.IsFalse(M(new double[,] { { 1, 0, 0 }, { 0, 1, 0 } }).IsPermutation());
            Assert.IsFalse(new Matrix().IsPermutation());
        }

        [TestMethod]
        public void InsertColumn_ToutesLesPositions()
        {
            VerifieInsertion(new double[] { 8, 9 }, 1, new double[,] { { 8, 1, 2 }, { 9, 3, 4 } });
            VerifieInsertion(new double[] { 8, 9 }, 2, new double[,] { { 1, 8, 2 }, { 3, 9, 4 } });
            VerifieInsertion(new double[] { 8, 9 }, 3, new double[,] { { 1, 2, 8 }, { 3, 4, 9 } });
            VerifieInsertion(new double[] { 8, 9 }, 5, new double[,] { { 1, 2, 0, 0, 8 }, { 3, 4, 0, 0, 9 } });
        }

        [TestMethod]
        public void InsertColumn_VecteurPlusCourtOuPlusLong()
        {
            VerifieInsertion(new double[] { 8 }, 2, new double[,] { { 1, 8, 2 }, { 3, 0, 4 } });
            VerifieInsertion(new double[] { 7, 8, 9 }, 2, new double[,] { { 1, 7, 2 }, { 3, 8, 4 }, { 0, 9, 0 } });
            VerifieInsertion(new double[] { 7, 8, 9 }, 4, new double[,] { { 1, 2, 0, 7 }, { 3, 4, 0, 8 }, { 0, 0, 0, 9 } });

            Matrix vide = new Matrix();
            vide.InsertColumn(new Matrix(new double[] { 1, 2 }), 1);
            Assert.IsTrue(vide == new Matrix(new double[] { 1, 2 }));
        }

        private static void VerifieInsertion(double[] colonne, int j, double[,] attendu)
        {
            Matrix a = M(new double[,] { { 1, 2 }, { 3, 4 } });
            a.InsertColumn(new Matrix(colonne), j);
            Assert.IsTrue(a == M(attendu), a.ToString());
            // Deux retournements révèlent un élément en trop, caché au bout d'une ligne.
            a.HorizontalFlip();
            Assert.IsTrue(a[1, a.ColumnCount] == 1.0 || a[1, a.ColumnCount] == colonne[0], a.ToString());
            a.HorizontalFlip();
            a[1, a.ColumnCount + 1] = new Complex(5);
            Assert.IsTrue(a[1, a.ColumnCount] == 5.0);
        }

        [TestMethod]
        public void InsertColumn_RefuseLesArgumentsInvalides()
        {
            Matrix a = new Matrix(2);
            Assert.ThrowsException<InvalidOperationException>(() => a.InsertColumn(new Matrix(2), 1));
            Assert.ThrowsException<ArgumentException>(() => a.InsertColumn(new Matrix(2, 1), 0));
        }

        [TestMethod]
        public void HorizontalStack_PuisRetournement()
        {
            Matrix c = Matrix.HorizontalStack(M(new double[,] { { 1, 2 }, { 3, 4 } }), M(new double[,] { { 5 }, { 6 } }));
            Assert.IsTrue(c == M(new double[,] { { 1, 2, 5 }, { 3, 4, 6 } }));
            c.HorizontalFlip();
            Assert.IsTrue(c == M(new double[,] { { 5, 2, 1 }, { 6, 4, 3 } }));
        }

        [TestMethod]
        public void InsertRow_ToutesLesPositionsEtTailles()
        {
            VerifieInsertionLigne(new double[] { 8, 9 }, 1, new double[,] { { 8, 9 }, { 1, 2 }, { 3, 4 } });
            VerifieInsertionLigne(new double[] { 8, 9 }, 2, new double[,] { { 1, 2 }, { 8, 9 }, { 3, 4 } });
            VerifieInsertionLigne(new double[] { 8, 9 }, 3, new double[,] { { 1, 2 }, { 3, 4 }, { 8, 9 } });
            VerifieInsertionLigne(new double[] { 8, 9 }, 4, new double[,] { { 1, 2 }, { 3, 4 }, { 0, 0 }, { 8, 9 } });
            VerifieInsertionLigne(new double[] { 8 }, 2, new double[,] { { 1, 2 }, { 8, 0 }, { 3, 4 } });
            VerifieInsertionLigne(new double[] { 7, 8, 9 }, 2, new double[,] { { 1, 2, 0 }, { 7, 8, 9 }, { 3, 4, 0 } });
            VerifieInsertionLigne(new double[] { 7, 8, 9 }, 3, new double[,] { { 1, 2, 0 }, { 3, 4, 0 }, { 7, 8, 9 } });

            Matrix a = new Matrix(2);
            Assert.ThrowsException<InvalidOperationException>(() => a.InsertRow(new Matrix(2), 1));
            Assert.ThrowsException<ArgumentException>(() => a.InsertRow(new Matrix(2, 1), 0));
        }

        private static void VerifieInsertionLigne(double[] ligne, int i, double[,] attendu)
        {
            Matrix a = M(new double[,] { { 1, 2 }, { 3, 4 } });
            a.InsertRow(new Matrix(ligne), i);
            Assert.IsTrue(a == M(attendu), a.ToString());
            // Le retournement révèle une ligne en trop, cachée à la fin.
            a.VerticalFlip();
            int n = attendu.GetLength(0);
            for (int l = 1; l <= n; l++)
                for (int j = 1; j <= attendu.GetLength(1); j++)
                    Assert.IsTrue(a[l, j] == attendu[n - l, j - 1], a.ToString());
        }

        [TestMethod]
        public void VerticalStack()
        {
            Matrix a = M(new double[,] { { 1, 2 }, { 3, 4 } });
            Matrix b = M(new double[,] { { 5, 6 } });

            Matrix c = Matrix.VerticalStack(a, b);
            Assert.IsTrue(c == M(new double[,] { { 1, 2 }, { 3, 4 }, { 5, 6 } }));
            c[1, 1] = new Complex(9);
            Assert.IsTrue(a == M(new double[,] { { 1, 2 }, { 3, 4 } }), "la matrice du dessus ne doit pas changer");

            Assert.IsTrue(Matrix.VerticalStack(new[] { b, a, b }) == M(new double[,] { { 5, 6 }, { 1, 2 }, { 3, 4 }, { 5, 6 } }));
            Assert.IsTrue(Matrix.VerticalStack(b, M(new double[,] { { 7, 8, 9 } })) == M(new double[,] { { 5, 6, 0 }, { 7, 8, 9 } }));
        }

        [TestMethod]
        public void HessenbergHouseholder_AvecUneSousColonneNulle()
        {
            Matrix diagonale = Matrix.Diag(new Matrix(new double[] { 3, 2, 1 }));
            Matrix[] hq = diagonale.HessenbergHouseholder();
            Assert.IsTrue(hq[0] == diagonale);
            Assert.IsTrue(hq[1] == Matrix.Identity(3));
            AssertProche(diagonale, diagonale.QRIterationHessenberg(10));

            // Première sous-colonne nulle, deuxième à réduire.
            Matrix a = M(new double[,] { { 1, 2, 3, 4 }, { 0, 5, 6, 7 }, { 0, 8, 9, 1 }, { 0, 2, 3, 4 } });
            hq = a.HessenbergHouseholder();
            AssertProche(a, hq[1] * hq[0] * hq[1].Transpose());
            AssertProche(Matrix.Identity(4), hq[1] * hq[1].Transpose());
            Assert.AreEqual(0.0, Complex.Abs(hq[0][4, 2]), 1e-12);
        }

        [TestMethod]
        public void QRGivens_DecomposeSansModifierLaMatrice()
        {
            VerifieQRGivens(new double[,] { { 4, 1, 2 }, { 3, 5, 6 }, { 0, 7, 8 } }, 2);     // Hessenberg : n - 1 rotations
            VerifieQRGivens(new double[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 10 } }, 3);    // pleine
            VerifieQRGivens(new double[,] { { 1, 2 }, { 3, 4 }, { 5, 6 }, { 7, 9 } }, 5);    // plus haute que large
            VerifieQRGivens(new double[,] { { 1, 2, 3 }, { 4, 5, 6 } }, 1);                  // plus large que haute
            VerifieQRGivens(new double[,] { { 2, 1 }, { 0, 3 } }, 1);                        // déjà triangulaire
            VerifieQRGivens(new double[,] { { 0, 1 }, { 0, 3 } }, 1);                        // colonne nulle
            VerifieQRGivens(new double[,] { { 5 } }, 0);
        }

        private static void VerifieQRGivens(double[,] valeurs, int rotations)
        {
            Matrix a = M(valeurs);
            Matrix[] qr = a.QRGivens();

            Assert.IsTrue(a == M(valeurs), "la matrice ne doit pas changer");
            AssertProche(a, qr[0] * qr[1]);
            AssertProche(Matrix.Identity(a.RowCount), qr[0] * qr[0].Transpose());
            Assert.IsTrue(qr[1].IsUpperTrapezoid());
            Assert.AreEqual(rotations, qr[2].RowCount);
            Assert.AreEqual(rotations, qr[3].RowCount);
            for (int k = 1; k <= rotations; k++)
                Assert.AreEqual(1.0, (qr[2][k] * qr[2][k] + qr[3][k] * qr[3][k]).Re, 1e-12);
        }

        [TestMethod]
        public void QRGivens_RefuseUneMatriceComplexe()
        {
            Assert.ThrowsException<InvalidOperationException>(() => new Matrix(new Complex(1, 2)).QRGivens());
        }

        [TestMethod]
        public void QRIterationHessenberg_DonneLesValeursPropres()
        {
            // Valeurs propres : 2 + √2, 2 et 2 - √2.
            Matrix a = M(new double[,] { { 2, 1, 0 }, { 1, 2, 1 }, { 0, 1, 2 } });
            Matrix t = a.QRIterationHessenberg(100);

            Assert.AreEqual(2 + System.Math.Sqrt(2), t[1, 1].Re, 1e-9);
            Assert.AreEqual(2.0, t[2, 2].Re, 1e-9);
            Assert.AreEqual(2 - System.Math.Sqrt(2), t[3, 3].Re, 1e-9);
        }

        [TestMethod]
        public void SegmentSegment_MemeResultatQuelleQueSoitLOrientation()
        {
            Point o = new Point(0, 0, 0), x = new Point(2, 0, 0);
            // Contact à une extrémité, segment B au-dessus puis au-dessous, dans les deux sens.
            foreach (double y in new[] { 2.0, -2.0 })
            {
                Point bout = new Point(0, y, 0);
                VerifieIntersection(o, x, o, bout, o);
                VerifieIntersection(o, x, bout, o, o);
                VerifieIntersection(x, o, o, bout, o);
                VerifieIntersection(x, o, bout, o, o);
            }
            // Contact à l'autre extrémité de A, puis croisement franc.
            VerifieIntersection(o, x, new Point(2, 1, 0), x, x);
            VerifieIntersection(o, x, new Point(2, -1, 0), x, x);
            VerifieIntersection(o, x, new Point(1, 1, 0), new Point(1, -1, 0), new Point(1, 0, 0));
            VerifieIntersection(o, x, new Point(1, -1, 0), new Point(1, 1, 0), new Point(1, 0, 0));
        }

        private static void VerifieIntersection(Point a, Point b, Point c, Point d, Point attendu)
        {
            Assert.AreEqual(1, Extensions.SegmentSegmentIntersection(a, b, c, d, out Point obtenu));
            Assert.IsTrue(obtenu == attendu);
        }

        [TestMethod]
        public void SegmentSegment_SansIntersection()
        {
            Point o = new Point(0, 0, 0), x = new Point(2, 0, 0);
            foreach (double s in new[] { 1.0, -1.0 })
            {
                // Au-delà de x, avant o, sans atteindre A, et parallèle.
                Assert.AreEqual(0, Extensions.SegmentSegmentIntersection(o, x, new Point(3, -s, 0), new Point(3, s, 0), out Point p));
                Assert.IsNull(p);
                Assert.AreEqual(0, Extensions.SegmentSegmentIntersection(o, x, new Point(-1, -s, 0), new Point(-1, s, 0), out p));
                Assert.AreEqual(0, Extensions.SegmentSegmentIntersection(o, x, new Point(1, s, 0), new Point(1, 2 * s, 0), out p));
                Assert.AreEqual(0, Extensions.SegmentSegmentIntersection(o, x, new Point(1, 2 * s, 0), new Point(1, s, 0), out p));
                Assert.AreEqual(0, Extensions.SegmentSegmentIntersection(o, x, new Point(0, s, 0), new Point(2, s, 0), out p));
            }
        }

        [TestMethod]
        public void Complex_DepuisUneChaine()
        {
            VerifieLecture("1+2i", 1, 2);
            VerifieLecture("-1.5 - 2.25i", -1.5, -2.25);
            VerifieLecture("3", 3, 0);
            VerifieLecture("-4i", 0, -4);
            VerifieLecture("55i", 0, 55);
            VerifieLecture("i", 0, 1);
            VerifieLecture("-i", 0, -1);
            VerifieLecture("2-i", 2, -1);
            VerifieLecture(" .5 + 1e-3i ", 0.5, 0.001);

            foreach (string s in new[] { "", " ", "abc", "1+2", "1,5+2i", "1+2i3", "1 2i", "+", "1++2i" })
                Assert.ThrowsException<FormatException>(() => new Complex(s), s);
            Assert.ThrowsException<ArgumentNullException>(() => new Complex((string)null));
        }

        private static void VerifieLecture(string s, double re, double im)
        {
            Complex z = new Complex(s);
            Assert.AreEqual(re, z.Re, s);
            Assert.AreEqual(im, z.Im, s);
        }
    }
}
