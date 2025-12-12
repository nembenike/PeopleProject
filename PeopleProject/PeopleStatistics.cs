using System;
using System.Collections.Generic;
using System.Linq;

namespace PeopleProject
{
    public class PeopleStatistics
    {
        private List<Person> _people;

        public List<Person> People
        {
            get => _people;
            set => _people = value ?? throw new ArgumentNullException(nameof(People));
        }

        public PeopleStatistics(List<Person> people)
        {
            _people = people ?? throw new ArgumentNullException(nameof(people));
        }

        public double GetAverageAge()
        {
            return _people.Count == 0 ? 0 : _people.Average(p => p.Age);
        }

        public int GetNumberOfStudents()
        {
            return _people.Count(p => p.IsStudent);
        }

        public Person GetPersonWithHighestScore()
        {
            return _people.Count == 0
                ? new Person(0, "", 0, false, 0)
                : _people.OrderByDescending(p => p.Score).First();
        }

        public double GetAverageScoreOfStudents()
        {
            var students = _people.Where(p => p.IsStudent).ToList();
            return students.Count == 0 ? 0 : students.Average(s => s.Score);
        }

        public Person GetOldestStudent()
        {
            var students = _people.Where(p => p.IsStudent).ToList();
            return students.Count == 0
                ? new Person(0, "", 0, false, 0)
                : students.OrderByDescending(p => p.Age).First();
        }

        public bool IsAnyoneFailing()
        {
            return _people.Any(p => p.Score < 40);
        }
    }
}
