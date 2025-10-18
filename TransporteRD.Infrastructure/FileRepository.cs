
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TransporteRD.Infrastructure
{
    public class FileRepository<T> : IRepository<T>
    {
        private readonly string _filePath;
        private List<T> _entities;
        private readonly JsonSerializerOptions _serializerOptions;

        public FileRepository(string filePath)
        {
            _filePath = filePath;
            _serializerOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
            };

            if (File.Exists(_filePath) && new FileInfo(_filePath).Length > 0)
            {
                var json = File.ReadAllText(_filePath);
                _entities = JsonSerializer.Deserialize<List<T>>(json, _serializerOptions) ?? new List<T>();
            }
            else
            {
                _entities = new List<T>();
            }
        }

        public void Add(T entity)
        {
            _entities.Add(entity);
            SaveChanges();
        }

        public void Delete(T entity)
        {
            _entities.Remove(entity);
            SaveChanges();
        }

        public IEnumerable<T> GetAll()
        {
            return _entities;
        }

        public T GetById(int id)
        {
            // This is a simple implementation, not suitable for all cases
            return _entities[id];
        }

        public void Update(T entity)
        {
            // This is a simple implementation, not suitable for all cases
            var index = _entities.IndexOf(entity);
            if (index != -1)
            {
                _entities[index] = entity;
                SaveChanges();
            }
        }

        private void SaveChanges()
        {
            var json = JsonSerializer.Serialize(_entities, _serializerOptions);
            File.WriteAllText(_filePath, json);
        }
    }
}
