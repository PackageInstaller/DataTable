namespace Exceptionless.Storage
{
	public class FolderObjectStorage : IObjectStorage, IDisposable
	{
		private readonly object _lockObject = new object();

		private readonly IDependencyResolver _resolver;

		public string Folder { get; set; }

		public FolderObjectStorage(IDependencyResolver resolver, string folder)
		{
			_resolver = resolver;
			folder = PathHelper.ExpandPath(folder);
			if (!Path.IsPathRooted(folder))
			{
				folder = Path.GetFullPath(folder);
			}
			string text = folder;
			char directorySeparatorChar = Path.DirectorySeparatorChar;
			if (!text.EndsWith(directorySeparatorChar.ToString()))
			{
				string text2 = folder;
				directorySeparatorChar = Path.AltDirectorySeparatorChar;
				if (!text2.EndsWith(directorySeparatorChar.ToString()))
				{
					string text3 = folder;
					directorySeparatorChar = Path.DirectorySeparatorChar;
					folder = text3 + directorySeparatorChar;
				}
			}
			Folder = folder;
			if (!Directory.Exists(folder))
			{
				Directory.CreateDirectory(folder);
			}
		}

		public T GetObject<T>(string path) where T : class
		{
			if (string.IsNullOrEmpty(path))
			{
				throw new ArgumentNullException("path");
			}
			try
			{
				using FileStream input = File.OpenRead(Path.Combine(Folder, path));
				return _resolver.GetStorageSerializer().Deserialize<T>(input);
			}
			catch (Exception ex)
			{
				_resolver.GetLog().Error(ex.Message, null, ex);
				return null;
			}
		}

		public ObjectInfo GetObjectInfo(string path)
		{
			FileInfo fileInfo = new FileInfo(path);
			if (!fileInfo.Exists)
			{
				return null;
			}
			return new ObjectInfo
			{
				Path = path.Replace(Folder, string.Empty),
				Created = fileInfo.CreationTime,
				Modified = fileInfo.LastWriteTime
			};
		}

		public bool Exists(string path)
		{
			return File.Exists(Path.Combine(Folder, path));
		}

		public bool SaveObject<T>(string path, T value) where T : class
		{
			if (string.IsNullOrEmpty(path))
			{
				throw new ArgumentNullException("path");
			}
			try
			{
				string directoryName = Path.GetDirectoryName(Path.Combine(Folder, path));
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				using FileStream output = File.Open(Path.Combine(Folder, path), FileMode.Create);
				_resolver.GetStorageSerializer().Serialize(value, output);
			}
			catch (Exception ex)
			{
				_resolver.GetLog().Error(ex.Message, null, ex);
				return false;
			}
			return true;
		}

		public bool RenameObject(string oldpath, string newpath)
		{
			if (string.IsNullOrEmpty(oldpath))
			{
				throw new ArgumentNullException("oldpath");
			}
			if (string.IsNullOrEmpty(newpath))
			{
				throw new ArgumentNullException("newpath");
			}
			try
			{
				lock (_lockObject)
				{
					File.Move(Path.Combine(Folder, oldpath), Path.Combine(Folder, newpath));
				}
			}
			catch (Exception ex)
			{
				_resolver.GetLog().Error(ex.Message, null, ex);
				return false;
			}
			return true;
		}

		public bool DeleteObject(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				throw new ArgumentNullException("path");
			}
			try
			{
				File.Delete(Path.Combine(Folder, path));
			}
			catch (Exception ex)
			{
				_resolver.GetLog().Error(ex.Message, null, ex);
				return false;
			}
			return true;
		}

		public IEnumerable<ObjectInfo> GetObjectList(string searchPattern = null, int? limit = null, DateTime? maxCreatedDate = null)
		{
			if (string.IsNullOrEmpty(searchPattern))
			{
				searchPattern = "*";
			}
			if (!maxCreatedDate.HasValue)
			{
				maxCreatedDate = DateTime.MaxValue;
			}
			List<ObjectInfo> list = new List<ObjectInfo>();
			try
			{
				foreach (string item in Directory.EnumerateFiles(Folder, searchPattern, SearchOption.AllDirectories))
				{
					FileInfo fileInfo = new FileInfo(item);
					if (!fileInfo.Exists)
					{
						continue;
					}
					DateTime creationTime = fileInfo.CreationTime;
					DateTime? dateTime = maxCreatedDate;
					if (!(creationTime > dateTime))
					{
						list.Add(new ObjectInfo
						{
							Path = item.Replace(Folder, string.Empty),
							Created = fileInfo.CreationTime,
							Modified = fileInfo.LastWriteTime
						});
						if (list.Count == limit)
						{
							break;
						}
					}
				}
			}
			catch (DirectoryNotFoundException)
			{
			}
			catch (Exception ex2)
			{
				_resolver.GetLog().Error(ex2.Message, null, ex2);
			}
			return list;
		}

		public void Dispose()
		{
		}
	}
}
