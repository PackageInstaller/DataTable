namespace ShaderVariantCollector
{
	public static class FileUtils
	{
		public enum TreeWalkerCmd
		{
			Continue,
			Skip,
			Exit
		}

		public interface ITreeWalker
		{
			bool IsRecursive();

			TreeWalkerCmd DoFile(string name);

			TreeWalkerCmd DoDirectory(string name);

			string FileSearchPattern();

			string DirectorySearchPattern();
		}

		public class BaseTreeWalker : ITreeWalker
		{
			public virtual bool IsRecursive()
			{
				if (WrappersManagerImpl.IsPatched(137))
				{
					return WrappersManagerImpl.GetPatch(137).__Gen_Wrap_17(this);
				}
				return true;
			}

			public virtual TreeWalkerCmd DoFile(string name)
			{
				if (WrappersManagerImpl.IsPatched(138))
				{
					return WrappersManagerImpl.GetPatch(138).__Gen_Wrap_63(this, name);
				}
				return TreeWalkerCmd.Continue;
			}

			public virtual TreeWalkerCmd DoDirectory(string name)
			{
				if (WrappersManagerImpl.IsPatched(139))
				{
					return WrappersManagerImpl.GetPatch(139).__Gen_Wrap_63(this, name);
				}
				return TreeWalkerCmd.Continue;
			}

			public virtual string FileSearchPattern()
			{
				if (WrappersManagerImpl.IsPatched(140))
				{
					return WrappersManagerImpl.GetPatch(140).__Gen_Wrap_29(this);
				}
				return "*";
			}

			public virtual string DirectorySearchPattern()
			{
				if (WrappersManagerImpl.IsPatched(141))
				{
					return WrappersManagerImpl.GetPatch(141).__Gen_Wrap_29(this);
				}
				return "*";
			}
		}

		private class FileScanner : BaseTreeWalker
		{
			private List<string> m_allFiles;

			private Func<string, bool> m_fileFilter;

			private Func<string, bool> m_directoryFilter;

			private bool m_recursive;

			public FileScanner(List<string> fs, Func<string, bool> filter, bool recursive, Func<string, bool> directoryFilter)
			{
				m_allFiles = fs;
				m_fileFilter = filter;
				m_recursive = recursive;
				m_directoryFilter = directoryFilter;
			}

			public override bool IsRecursive()
			{
				if (WrappersManagerImpl.IsPatched(142))
				{
					return WrappersManagerImpl.GetPatch(142).__Gen_Wrap_17(this);
				}
				return m_recursive;
			}

			public override TreeWalkerCmd DoDirectory(string name)
			{
				if (WrappersManagerImpl.IsPatched(143))
				{
					return WrappersManagerImpl.GetPatch(143).__Gen_Wrap_63(this, name);
				}
				if (m_directoryFilter != null && !m_directoryFilter(name))
				{
					return TreeWalkerCmd.Skip;
				}
				return base.DoDirectory(name);
			}

			public override TreeWalkerCmd DoFile(string name)
			{
				if (WrappersManagerImpl.IsPatched(144))
				{
					return WrappersManagerImpl.GetPatch(144).__Gen_Wrap_63(this, name);
				}
				if (m_fileFilter == null || m_fileFilter(name))
				{
					m_allFiles.Add(name);
				}
				return TreeWalkerCmd.Continue;
			}

			public bool <>iFixBaseProxy_IsRecursive()
			{
				return base.IsRecursive();
			}

			public TreeWalkerCmd <>iFixBaseProxy_DoDirectory(string P0)
			{
				return base.DoDirectory(P0);
			}

			public TreeWalkerCmd <>iFixBaseProxy_DoFile(string P0)
			{
				return base.DoFile(P0);
			}
		}

		public static void WalkTree(string dirName, ITreeWalker walker)
		{
			if (WrappersManagerImpl.IsPatched(134))
			{
				WrappersManagerImpl.GetPatch(134).__Gen_Wrap_11(dirName, walker);
				return;
			}
			int num = 0;
			dirName = StringUtils.StandardisePath(dirName);
			Stack<string> stack = new Stack<string>();
			stack.Push(dirName);
			while (stack.Count > 0)
			{
				string text = stack.Pop();
				DirectoryInfo directoryInfo = new DirectoryInfo(text);
				if (!directoryInfo.Exists || ((directoryInfo.Attributes & FileAttributes.Hidden) != 0 && num > 0))
				{
					continue;
				}
				num++;
				FileInfo[] files = directoryInfo.GetFiles(walker.FileSearchPattern());
				foreach (FileInfo fileInfo in files)
				{
					string text2 = text;
					text2 = ((text2[text2.Length - 1] != '/') ? (text2 + "/" + fileInfo.Name) : (text2 + fileInfo.Name));
					TreeWalkerCmd treeWalkerCmd = walker.DoFile(text2);
					if (treeWalkerCmd != TreeWalkerCmd.Skip && treeWalkerCmd == TreeWalkerCmd.Exit)
					{
						return;
					}
				}
				if (!walker.IsRecursive())
				{
					continue;
				}
				DirectoryInfo[] directories = directoryInfo.GetDirectories(walker.DirectorySearchPattern());
				foreach (DirectoryInfo directoryInfo2 in directories)
				{
					string text3 = text;
					text3 = ((text3[text3.Length - 1] != '/') ? (text3 + "/" + directoryInfo2.Name) : (text3 + directoryInfo2.Name));
					if ((File.GetAttributes(text3) & FileAttributes.Hidden) == 0)
					{
						switch (walker.DoDirectory(text3))
						{
						case TreeWalkerCmd.Skip:
							continue;
						case TreeWalkerCmd.Exit:
							return;
						}
						stack.Push(text3);
					}
				}
			}
		}

		public static List<string> GetFileList(string path, Func<string, bool> filter, bool recursive = true)
		{
			if (WrappersManagerImpl.IsPatched(135))
			{
				return WrappersManagerImpl.GetPatch(135).__Gen_Wrap_62(path, filter, recursive);
			}
			List<string> list = new List<string>();
			if (!string.IsNullOrEmpty(path))
			{
				FileScanner walker = new FileScanner(list, filter, recursive, null);
				WalkTree(path, walker);
			}
			return list;
		}

		public static bool CreateDirectory(string path)
		{
			if (WrappersManagerImpl.IsPatched(136))
			{
				return WrappersManagerImpl.GetPatch(136).__Gen_Wrap_17(path);
			}
			try
			{
				string extension = Path.GetExtension(path);
				string fileName = Path.GetFileName(path);
				if (!string.IsNullOrEmpty(fileName) && !string.IsNullOrEmpty(extension))
				{
					path = path.Substring(0, path.Length - fileName.Length);
				}
				int i = 0;
				StringBuilder stringBuilder = new StringBuilder();
				string[] array;
				for (array = path.Split('/', '\\'); string.IsNullOrEmpty(array[i]); i++)
				{
				}
				if (array.Length > i && path[0] == '/')
				{
					array[i] = "/" + array[i];
				}
				for (; i < array.Length; i++)
				{
					if (string.IsNullOrEmpty(array[i]))
					{
						continue;
					}
					if (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] != '/')
					{
						stringBuilder.Append('/');
					}
					stringBuilder.Append(array[i]);
					string text = stringBuilder.ToString();
					if (!string.IsNullOrEmpty(text) && !Directory.Exists(text))
					{
						DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
						if (directoryInfo == null)
						{
							return false;
						}
					}
				}
				return true;
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
			return false;
		}
	}
}
