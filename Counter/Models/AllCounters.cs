using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Counter.Models
{
    internal class AllCounters
    {
        public ObservableCollection<Counter> Counters { get; set; } = new();

        public AllCounters() =>
            LoadCounters();

        public void LoadCounters()
        {
            Counters.Clear();
            string appDataPath = FileSystem.AppDataDirectory;

            IEnumerable<Counter> counters = Directory
                .EnumerateFiles(appDataPath, "*.counter.txt")
                .Select(fname => new Counter()
                {
                    Filename = fname,
                    Name = File.ReadAllLines(fname)[0],
                    Value = int.Parse(File.ReadAllLines(fname)[1]),
                    Date = File.GetCreationTime(fname)
                })
                .OrderBy(c => c.Date);

            foreach (Counter counter in counters)
            {
                Counters.Add(counter);
            }
        }
    }
}