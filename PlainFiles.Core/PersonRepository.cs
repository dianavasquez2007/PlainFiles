using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlainFiles.Core;

public class PersonRepository
{
    private readonly string _path;
    private readonly NugetCsvHelper _csvHelper = new();

    public PersonRepository(string path)
    {
        _path = path;
    }

    public List<Person> GetAll()
    {

        if (!File.Exists(_path))
        {
            return new List<Person>();
        }


        return _csvHelper.Read(_path).ToList();
    }

    public void SaveAll(IEnumerable<Person> people)
    {

        _csvHelper.Write(_path, people);
    }
}
