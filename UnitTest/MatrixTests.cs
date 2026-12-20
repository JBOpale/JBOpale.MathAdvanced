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
