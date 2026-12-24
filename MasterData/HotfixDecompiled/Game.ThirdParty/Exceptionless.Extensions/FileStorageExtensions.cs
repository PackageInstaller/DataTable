namespace Exceptionless.Extensions
{
	public static class FileStorageExtensions
	{
		private static readonly object _lockObject = new object();

		public static void Enqueue(this IObjectStorage storage, string queueName, Event ev)
		{
			storage.SaveObject(Path.Combine(queueName, "q", Guid.NewGuid().ToString("N") + ".0.json"), ev);
		}

		public static void CleanupQueueFiles(this IObjectStorage storage, string queueName, TimeSpan? maxAge = null, int? maxAttempts = null)
		{
			maxAge = maxAge ?? TimeSpan.FromDays(7.0);
			maxAttempts = maxAttempts ?? 3;
			foreach (ObjectInfo item in storage.GetObjectList(Path.Combine(queueName, "q", "*"), 500).ToList())
			{
				if (DateTime.Now.Subtract(item.Created) > maxAge.Value)
				{
					storage.DeleteObject(item.Path);
				}
				if (item.GetAttempts() >= maxAttempts.Value)
				{
					storage.DeleteObject(item.Path);
				}
			}
		}

		public static ICollection<ObjectInfo> GetQueueFiles(this IObjectStorage storage, string queueName, int? limit = null, DateTime? maxCreatedDate = null)
		{
			return (from f in storage.GetObjectList(Path.Combine(queueName, "q", "*.json"), limit, maxCreatedDate)
				orderby f.Created descending
				select f).ToList();
		}

		public static bool IncrementAttempts(this IObjectStorage storage, ObjectInfo info)
		{
			string[] array = info.Path.Split('.');
			if (array.Length < 3)
			{
				throw new ArgumentException($"Path \"{info.Path}\" must contain the number of attempts.");
			}
			if (!int.TryParse(array[1], out var result))
			{
				throw new ArgumentException($"Path \"{info.Path}\" must contain the number of attempts.");
			}
			result++;
			string text = string.Join(".", array[0], result, array[2]);
			if (array.Length == 4)
			{
				text = text + "." + array[3];
			}
			string path = info.Path;
			info.Path = text;
			return storage.RenameObject(path, text);
		}

		public static int GetAttempts(this ObjectInfo info)
		{
			string[] array = info.Path.Split('.');
			if (array.Length != 3)
			{
				return 0;
			}
			if (int.TryParse(array[1], out var result))
			{
				return result;
			}
			return 0;
		}

		public static bool LockFile(this IObjectStorage storage, ObjectInfo info)
		{
			if (info.Path.EndsWith(".x"))
			{
				return false;
			}
			string text = info.Path + ".x";
			if (!storage.RenameObject(info.Path, text))
			{
				return false;
			}
			info.Path = text;
			return true;
		}

		public static bool ReleaseFile(this IObjectStorage storage, ObjectInfo info)
		{
			if (!info.Path.EndsWith(".x"))
			{
				return false;
			}
			string text = info.Path.Substring(0, info.Path.Length - 2);
			if (!storage.RenameObject(info.Path, text))
			{
				return false;
			}
			info.Path = text;
			return true;
		}

		public static void ReleaseStaleLocks(this IObjectStorage storage, string queueName, TimeSpan? maxLockAge = null)
		{
			if (!maxLockAge.HasValue)
			{
				maxLockAge = TimeSpan.FromHours(1.0);
			}
			foreach (ObjectInfo item in from f in storage.GetObjectList(Path.Combine(queueName, "q", "*.x"), 500).ToList()
				where f.Modified < DateTime.Now.Subtract(maxLockAge.Value)
				select f)
			{
				storage.ReleaseFile(item);
			}
		}

		public static IList<Tuple<ObjectInfo, Event>> GetEventBatch(this IObjectStorage storage, string queueName, IJsonSerializer serializer, int batchSize = 50, DateTime? maxCreatedDate = null)
		{
			List<Tuple<ObjectInfo, Event>> list = new List<Tuple<ObjectInfo, Event>>();
			lock (_lockObject)
			{
				foreach (ObjectInfo queueFile in storage.GetQueueFiles(queueName, batchSize * 5, maxCreatedDate))
				{
					if (!storage.LockFile(queueFile))
					{
						continue;
					}
					try
					{
						storage.IncrementAttempts(queueFile);
					}
					catch
					{
					}
					try
					{
						Event item = storage.GetObject<Event>(queueFile.Path);
						list.Add(Tuple.Create(queueFile, item));
						if (list.Count == batchSize)
						{
							break;
						}
					}
					catch
					{
					}
				}
				return list;
			}
		}

		public static void DeleteFiles(this IObjectStorage storage, IEnumerable<ObjectInfo> files)
		{
			foreach (ObjectInfo file in files)
			{
				storage.DeleteObject(file.Path);
			}
		}

		public static void DeleteBatch(this IObjectStorage storage, IList<Tuple<ObjectInfo, Event>> batch)
		{
			foreach (Tuple<ObjectInfo, Event> item in batch)
			{
				storage.DeleteObject(item.Item1.Path);
			}
		}

		public static void ReleaseBatch(this IObjectStorage storage, IList<Tuple<ObjectInfo, Event>> batch)
		{
			foreach (Tuple<ObjectInfo, Event> item in batch)
			{
				storage.ReleaseFile(item.Item1);
			}
		}
	}
}
