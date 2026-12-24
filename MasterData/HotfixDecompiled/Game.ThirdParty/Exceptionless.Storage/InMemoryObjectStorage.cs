namespace Exceptionless.Storage
{
	public class InMemoryObjectStorage : IObjectStorage, IDisposable
	{
		private readonly Dictionary<string, Tuple<ObjectInfo, object>> _storage = new Dictionary<string, Tuple<ObjectInfo, object>>(StringComparer.OrdinalIgnoreCase);

		private readonly object _lock = new object();

		public long MaxObjects { get; set; }

		public int Count => _storage.Count;

		public InMemoryObjectStorage()
			: this(1000)
		{
		}

		public InMemoryObjectStorage(int maxObjects)
		{
			MaxObjects = maxObjects;
		}

		public T GetObject<T>(string path) where T : class
		{
			if (string.IsNullOrWhiteSpace(path))
			{
				throw new ArgumentNullException("path");
			}
			lock (_lock)
			{
				if (!_storage.TryGetValue(path, out var value))
				{
					throw new FileNotFoundException();
				}
				return value.Item2 as T;
			}
		}

		public ObjectInfo GetObjectInfo(string path)
		{
			if (!_storage.TryGetValue(path, out var value))
			{
				return null;
			}
			return value.Item1;
		}

		public bool Exists(string path)
		{
			return _storage.ContainsKey(path);
		}

		public bool SaveObject<T>(string path, T value) where T : class
		{
			if (string.IsNullOrWhiteSpace(path))
			{
				throw new ArgumentNullException("path");
			}
			lock (_lock)
			{
				_storage[path] = Tuple.Create(new ObjectInfo
				{
					Created = DateTime.Now,
					Modified = DateTime.Now,
					Path = path
				}, (object)value);
				if (_storage.Count > MaxObjects)
				{
					_storage.Remove(_storage.OrderByDescending((KeyValuePair<string, Tuple<ObjectInfo, object>> kvp) => kvp.Value.Item1.Created).First().Key);
				}
			}
			return true;
		}

		public bool RenameObject(string oldpath, string newpath)
		{
			if (string.IsNullOrWhiteSpace(oldpath))
			{
				throw new ArgumentNullException("oldpath");
			}
			if (string.IsNullOrWhiteSpace(newpath))
			{
				throw new ArgumentNullException("newpath");
			}
			lock (_lock)
			{
				if (!_storage.ContainsKey(oldpath))
				{
					return false;
				}
				_storage[newpath] = _storage[oldpath];
				_storage[newpath].Item1.Path = newpath;
				_storage[newpath].Item1.Modified = DateTime.Now;
				_storage.Remove(oldpath);
			}
			return true;
		}

		public bool DeleteObject(string path)
		{
			if (string.IsNullOrWhiteSpace(path))
			{
				throw new ArgumentNullException("path");
			}
			lock (_lock)
			{
				if (!_storage.ContainsKey(path))
				{
					return false;
				}
				_storage.Remove(path);
			}
			return true;
		}

		public IEnumerable<ObjectInfo> GetObjectList(string searchPattern = null, int? limit = null, DateTime? maxCreatedDate = null)
		{
			if (searchPattern == null)
			{
				searchPattern = "*";
			}
			if (!maxCreatedDate.HasValue)
			{
				maxCreatedDate = DateTime.MaxValue;
			}
			Regex regex = new Regex("^" + Regex.Escape(searchPattern).Replace("\\*", ".*?") + "$");
			lock (_lock)
			{
				return (from k in _storage.Keys
					where regex.IsMatch(k)
					select _storage[k].Item1).Where((ObjectInfo f) =>
				{
					DateTime created = f.Created;
					DateTime? dateTime = maxCreatedDate;
					return created <= dateTime;
				}).Take(limit ?? int.MaxValue).ToList();
			}
		}

		public void Dispose()
		{
			if (_storage != null)
			{
				_storage.Clear();
			}
		}
	}
}
