using NUnit.Framework;
using PeopleProject;
using System.Collections.Generic;

namespace TestPeopleProject
{
    [TestFixture]
    public class PeopleStatisticsTests
    {
        private List<Person> poolA;
        private List<Person> poolB;

        [SetUp]
        public void Setup()
        {
            poolA = new List<Person>
            {
                new Person(1, "Anna", 22, true, 88),
                new Person(2, "Gábor", 30, false, 76),
                new Person(3, "Csilla", 19, true, 95)
            };

            poolB = new List<Person>
            {
                new Person(4, "Dani", 25, true, 41),
                new Person(5, "Erika", 27, false, 38),
                new Person(6, "Feri", 28, true, 55)
            };
        }

        [Test]
        public void GetAverageAge_PoolA()
        {
            var ps = new PeopleStatistics(poolA);
            Assert.That(ps.GetAverageAge(), Is.EqualTo((22 + 30 + 19) / 3.0));
        }

        [Test]
        public void GetAverageAge_PoolB()
        {
            var ps = new PeopleStatistics(poolB);
            Assert.That(ps.GetAverageAge(), Is.EqualTo((25 + 27 + 28) / 3.0));
        }

        [Test]
        public void GetNumberOfStudents_PoolA()
        {
            var ps = new PeopleStatistics(poolA);
            Assert.That(ps.GetNumberOfStudents(), Is.EqualTo(2));
        }

        [Test]
        public void GetNumberOfStudents_PoolB()
        {
            var ps = new PeopleStatistics(poolB);
            Assert.That(ps.GetNumberOfStudents(), Is.EqualTo(2));
        }

        [Test]
        public void GetPersonWithHighestScore_PoolA()
        {
            var ps = new PeopleStatistics(poolA);
            Assert.That(ps.GetPersonWithHighestScore().Name, Is.EqualTo("Csilla"));
        }

        [Test]
        public void GetPersonWithHighestScore_PoolB()
        {
            var ps = new PeopleStatistics(poolB);
            Assert.That(ps.GetPersonWithHighestScore().Name, Is.EqualTo("Feri"));
        }

        [Test]
        public void GetAverageScoreOfStudents_PoolA()
        {
            var ps = new PeopleStatistics(poolA);
            Assert.That(ps.GetAverageScoreOfStudents(), Is.EqualTo((88 + 95) / 2.0));
        }

        [Test]
        public void GetAverageScoreOfStudents_PoolB()
        {
            var ps = new PeopleStatistics(poolB);
            Assert.That(ps.GetAverageScoreOfStudents(), Is.EqualTo((41 + 55) / 2.0));
        }

        [Test]
        public void GetOldestStudent_PoolA()
        {
            var ps = new PeopleStatistics(poolA);
            Assert.That(ps.GetOldestStudent().Name, Is.EqualTo("Anna"));
        }

        [Test]
        public void GetOldestStudent_PoolB()
        {
            var ps = new PeopleStatistics(poolB);
            Assert.That(ps.GetOldestStudent().Name, Is.EqualTo("Feri"));
        }

        [Test]
        public void IsAnyoneFailing_PoolA()
        {
            var ps = new PeopleStatistics(poolA);
            Assert.That(ps.IsAnyoneFailing(), Is.False);
        }

        [Test]
        public void IsAnyoneFailing_PoolB()
        {
            var ps = new PeopleStatistics(poolB);
            Assert.That(ps.IsAnyoneFailing(), Is.True);
        }

        [Test]
        public void Setter_ReplaceWithPoolB()
        {
            var ps = new PeopleStatistics(poolA);
            ps.People = poolB;
            Assert.That(ps.GetNumberOfStudents(), Is.EqualTo(2));
        }

        [Test]
        public void Setter_ReplaceWithPoolA()
        {
            var ps = new PeopleStatistics(poolB);
            ps.People = poolA;
            Assert.That(ps.GetPersonWithHighestScore().Name, Is.EqualTo("Csilla"));
        }
    }
}
