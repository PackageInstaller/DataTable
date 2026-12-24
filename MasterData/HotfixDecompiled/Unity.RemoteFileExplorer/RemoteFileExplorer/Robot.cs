namespace RemoteFileExplorer
{
	public class Robot
	{
		private static string[] emptyStringArray = new string[0];

		private static string emptyString = "";

		public static string[] PathKeys = new string[5] { "Application.dataPath", "Application.persistentDataPath", "Application.streamingAssetsPath", "Application.consoleLogPath", "Application.temporaryCachePath" };

		private static string[] _pathValues;

		private static bool _inited = false;

		private ICommandSender m_Socket;

		public static string[] PathValues
		{
			get
			{
				if (_pathValues == null)
				{
					InitPaths();
				}
				return _pathValues;
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void InitRemoteFileExplorer()
		{
			InitPaths();
		}

		public static void InitPaths()
		{
			if (!_inited)
			{
				_inited = true;
				_pathValues = new string[5]
				{
					Application.dataPath,
					Application.persistentDataPath,
					Application.streamingAssetsPath,
					Application.consoleLogPath,
					Application.temporaryCachePath
				};
			}
		}

		public Robot(ICommandSender socket)
		{
			m_Socket = socket;
		}

		public void Execute(Command command)
		{
			if (command is QueryPathInfo.Req || command is QueryPathKeyInfo.Req)
			{
				string text;
				if (command is QueryPathKeyInfo.Req)
				{
					QueryPathKeyInfo.Req req = command as QueryPathKeyInfo.Req;
					text = PathValues[Array.IndexOf(PathKeys, req.PathKey)];
				}
				else
				{
					text = (command as QueryPathInfo.Req).Path;
				}
				bool flag = Directory.Exists(text);
				if (flag)
				{
					text += FileUtil.Separator;
				}
				else if (File.Exists(text))
				{
					flag = true;
					text = FileUtil.GetDirectoryName(text);
				}
				QueryPathInfo.Rsp rsp = ((!(command is QueryPathKeyInfo.Req)) ? new QueryPathInfo.Rsp() : new QueryPathKeyInfo.Rsp
				{
					Path = text
				});
				rsp.Exists = flag;
				try
				{
					rsp.Directories = (flag ? Directory.GetDirectories(text) : emptyStringArray);
					rsp.Files = (flag ? Directory.GetFiles(text) : emptyStringArray);
					rsp.Error = emptyString;
				}
				catch (Exception ex)
				{
					rsp.Directories = emptyStringArray;
					rsp.Files = emptyStringArray;
					rsp.Error = ex.Message;
				}
				rsp.Ack = command.Seq;
				m_Socket.Send(rsp);
			}
			else if (command is TransferFile.Req)
			{
				ProcessTransferFileReq(command as TransferFile.Req);
			}
			else if (command is CreateDirectory.Req)
			{
				ProcessCreateDirectoryReq(command as CreateDirectory.Req);
			}
			else if (command is Delete.Req)
			{
				ProcessDeleteReq(command as Delete.Req);
			}
			else if (command is Rename.Req)
			{
				ProcessRenameReq(command as Rename.Req);
			}
			else if (command is QueryDeviceInfo.Req)
			{
				ProcessQueryDeviceInfoReq(command as QueryDeviceInfo.Req);
			}
			else if (command is Pull.Req)
			{
				Coroutines.Start(ProcessDownloadReq(command as Pull.Req));
			}
			else if (command is NewFolder.Req)
			{
				ProcessNewFolderReq(command as NewFolder.Req);
			}
		}

		private void ProcessTransferFileReq(TransferFile.Req req)
		{
			TransferFile.Rsp rsp = new TransferFile.Rsp
			{
				Ack = req.Seq
			};
			try
			{
				File.WriteAllBytes(req.Path, req.Content);
			}
			catch (Exception ex)
			{
				rsp.Error = ex.Message;
			}
			m_Socket.Send(rsp);
		}

		private void ProcessCreateDirectoryReq(CreateDirectory.Req req)
		{
			CreateDirectory.Rsp rsp = new CreateDirectory.Rsp
			{
				Ack = req.Seq
			};
			try
			{
				string[] directories = req.Directories;
				foreach (string path in directories)
				{
					if (!Directory.Exists(path))
					{
						Directory.CreateDirectory(path);
					}
				}
			}
			catch (Exception ex)
			{
				rsp.Error = ex.Message;
			}
			m_Socket.Send(rsp);
		}

		private void ProcessDeleteReq(Delete.Req req)
		{
			string path = req.Path;
			Delete.Rsp rsp = new Delete.Rsp
			{
				Ack = req.Seq
			};
			try
			{
				if (File.Exists(path))
				{
					File.Delete(path);
				}
				else
				{
					Directory.Delete(path, recursive: true);
				}
			}
			catch (Exception ex)
			{
				rsp.Error = ex.Message;
			}
			m_Socket.Send(rsp);
		}

		private void ProcessRenameReq(Rename.Req req)
		{
			string path = req.Path;
			string newPath = req.NewPath;
			Rename.Rsp rsp = new Rename.Rsp
			{
				Ack = req.Seq
			};
			try
			{
				if (File.Exists(path))
				{
					File.Move(path, newPath);
				}
				else
				{
					Directory.Move(path, newPath);
				}
			}
			catch (Exception ex)
			{
				rsp.Error = ex.Message;
			}
			m_Socket.Send(rsp);
		}

		private void ProcessNewFolderReq(NewFolder.Req req)
		{
			string path = req.Path;
			NewFolder.Rsp rsp = new NewFolder.Rsp
			{
				Ack = req.Seq
			};
			try
			{
				Directory.CreateDirectory(path);
			}
			catch (Exception ex)
			{
				rsp.Error = ex.Message;
			}
			m_Socket.Send(rsp);
		}

		private void ProcessQueryDeviceInfoReq(QueryDeviceInfo.Req req)
		{
			QueryDeviceInfo.Rsp command = new QueryDeviceInfo.Rsp
			{
				Ack = req.Seq,
				Name = SystemInfo.deviceName,
				Model = SystemInfo.deviceModel,
				System = SystemInfo.operatingSystem,
				Paths = string.Join(";", PathValues)
			};
			m_Socket.Send(command);
		}

		private IEnumerator ProcessDownloadReq(Pull.Req downloadReq)
		{
			string path = downloadReq.Path;
			Pull.Rsp rsp = new Pull.Rsp
			{
				Ack = downloadReq.Seq
			};
			string[] array = null;
			string[] files;
			try
			{
				if (File.Exists(path))
				{
					files = new string[1] { path };
				}
				else
				{
					array = FileUtil.GetAllDirectories(path);
					files = FileUtil.GetAllFiles(path);
				}
			}
			catch (Exception ex)
			{
				rsp.Error = ex.Message;
				m_Socket.Send(rsp);
				yield break;
			}
			if (array != null)
			{
				CreateDirectory.Req command = new CreateDirectory.Req
				{
					Ack = downloadReq.Seq,
					Directories = array,
					IsFinished = false
				};
				CommandHandle handle = m_Socket.Send(command);
				yield return handle;
				if (handle.Error != null || !string.IsNullOrEmpty(handle.Command.Error))
				{
					yield break;
				}
			}
			string[] array2 = files;
			foreach (string path2 in array2)
			{
				byte[] content;
				try
				{
					content = File.ReadAllBytes(path2);
				}
				catch (Exception ex2)
				{
					rsp.Error = ex2.Message;
					m_Socket.Send(rsp);
					yield break;
				}
				TransferFile.Req command2 = new TransferFile.Req
				{
					Ack = downloadReq.Seq,
					Path = path2,
					Content = content,
					IsFinished = false
				};
				CommandHandle handle = m_Socket.Send(command2);
				yield return handle;
				if (handle.Error != null || !string.IsNullOrEmpty(handle.Command.Error))
				{
					yield break;
				}
			}
			m_Socket.Send(rsp);
		}
	}
}
