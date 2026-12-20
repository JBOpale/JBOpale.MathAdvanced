// SPDX-License-Identifier: MIT
// Copyright (C) 2026 Jérôme FRANCOIS / JB-Opale — voir LICENSE / see LICENSE
using JBOpale.MathAdvanced;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;

namespace UnitTest
{
    [TestClass]
    public class CorrectionsCalculTests
    {
        private const double Inf = double.PositiveInfinity;

        [TestMethod]
        public void ParcoursDeGraphe_IgnoreLesAretesInfinies()
        {
            // Seule arête : 1 → 2. Le sommet 3 n'est pas atteignable.
            Matrix graphe = new Matrix(new double[,] { { 0, 1, Inf }, { Inf, 0, Inf }, { Inf, Inf, 0 } });
            Matrix attendu = new Matrix(new double[,] { { 0, 1, 0 }, { 0, 0, 0 }, { 0, 0, 0 } });

            Assert.IsTrue(Matrix.DepthFirstSearch(graphe, 1) == attendu);
            Assert.IsTrue(Matrix.BreadthFirstSearch(graphe, 1) == attendu);
        }

        [TestMethod]
        public void DepthFirstSearch_SuitLesAretesFinies()
        {
            Matrix graphe = new Matrix(new double[,] { { 0, 2, Inf }, { Inf, 0, 5 }, { Inf, Inf, 0 } });
            Matrix attendu = new Matrix(new double[,] { { 0, 1, 0 }, { 0, 0, 1 }, { 0, 0, 0 } });

            Assert.IsTrue(Matrix.DepthFirstSearch(graphe, 1) == attendu);
        }

        [TestMethod]
        public void AlmostEqual_InfinisEtNaN()
        {
            Assert.IsTrue(Numerics.AlmostEqual(Inf, Inf));
            Assert.IsTrue(Numerics.AlmostEqual(-Inf, -Inf));
            Assert.IsFalse(Numerics.AlmostEqual(Inf, -Inf));
            Assert.IsFalse(Numerics.AlmostEqual(Inf, 5));
            Assert.IsFalse(Numerics.AlmostEqual(5, -Inf));
            Assert.IsFalse(Numerics.AlmostEqual(double.NaN, double.NaN));
        }

        [TestMethod]
        public void Point_PointsEgauxOntLeMemeHash()
        {
            Point a = new Point(1, 1, 0.9999);
            Point b = new Point(1, 1, 1);
            Assert.IsTrue(a.Equals(b));
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());

            Point zeroNegatif = new Point(-0.0001, 0, 0);
            Point zero = new Point(0, 0, 0);
            Assert.IsTrue(zeroNegatif.Equals(zero));
            Assert.AreEqual(zeroNegatif.GetHashCode(), zero.GetHashCode());

            Assert.AreEqual(1, new HashSet<Point> { a, b }.Count);
        }

        [TestMethod]
        public void Complex_ToStringAvecFormat_GardeLeSigneImaginaire()
        {
            CultureInfo culture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            try
            {
                Assert.AreEqual("1.5 - 2.5i", new Complex(1.5, -2.5).ToString("0.0"));
                Assert.AreEqual("1.5 + 2.5i", new Complex(1.5, 2.5).ToString("0.0"));
                Assert.AreEqual("-2i", new Complex(0, -2).ToString("0"));
                Assert.AreEqual("3", new Complex(3, -0.2).ToString("0"));
                Assert.AreEqual("1.5 + 0.0i", new Complex(1.5, -0.001).ToString("0.0"));
                StringAssert.StartsWith(new Matrix(new Complex(1.5, -2.5)).ToString("0.0"), "1.5 - 2.5i;");
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = culture;
            }
        }

        [TestMethod]
        public void Complex_Test_ReconnaitLaFormeAlgebrique()
        {
            foreach (string s in new[] { "1+2i", "-1.5-2.25i", ".5+.5i", "1.+2.i" })
                Assert.IsTrue(Complex.Test(s).Success, s);
            foreach (string s in new[] { "", "1", "2i", "1+2", "1,5+2i", "1..5+2i", "a+bi" })
                Assert.IsFalse(Complex.Test(s).Success, s);

            Assert.AreEqual("2.25", Complex.Test("-1.5-2.25i").Groups["ImPart"].Value);
        }

        [TestMethod]
        [Timeout(10000)]
        public void Complex_Test_ResteRapideSurUnLongTexte()
        {
            // 15 s avant correction ; la limite interne d'une seconde lèverait une exception.
            Assert.IsFalse(Complex.Test(new string('1', 60000)).Success);
        }
    }
}
