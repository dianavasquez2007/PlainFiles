using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlainFiles.Core;

public class UserRepository
{
    private readonly SimpleTextFile _file;

    public UserRepository(string path)
    {
        _file = new SimpleTextFile(path);
    }

    public List<User> GetAll()
    {
        var lines = _file.ReadAllLines();
        var users = new List<User>();

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split(',');
            if (parts.Length < 3) continue;

            users.Add(new User
            {
                UserName = parts[0].Trim(),
                Password = parts[1],
                IsBlocked = bool.TryParse(parts[2], out var b) && b
            });
        }

        return users;
    }

    public void SaveAll(IEnumerable<User> users)
    {
        var lines = users
            .Select(u => $"{u.UserName},{u.Password},{u.IsBlocked.ToString().ToLower()}")
            .ToArray();

        _file.WriteAllLines(lines);
    }
}
