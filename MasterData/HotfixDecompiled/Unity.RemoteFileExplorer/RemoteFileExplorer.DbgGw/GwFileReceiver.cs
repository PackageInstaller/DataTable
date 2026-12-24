namespace RemoteFileExplorer.DbgGw
{
	public sealed class GwFileReceiver
	{
		public delegate void SendFn(ushort type, Dictionary<string, object> body, uint stream);

		private sealed class Cur
		{
			public long Idx;

			public bool Skip;

			public string Full;

			public string Tmp;

			public FileStream F;

			public long Size;

			public string Sha;

			public SHA256 H;

			public long Written;

			public uint Next;
		}

		public const int ProgressStep = 1048576;

		private static readonly string[] CodeDirs = new string[3] { "ae4c7e11acc1d072a82a20d9a181bd7f", "hotupdatedll", "ifix" };

		private readonly string m_Base;

		private readonly HashSet<string> m_Perms;

		private readonly SendFn m_Send;

		private long m_Xfer = -1L;

		private string m_Root;

		private Cur m_Cur;

		private int m_FilesOk;

		private int m_FilesFail;

		private long m_Bytes;

		private long m_NextProgress = 1048576L;

		public Action<string, int, int> OnXferDone;

		public GwFileReceiver(string baseDir, IEnumerable<string> perms, SendFn send)
		{
			m_Base = Path.GetFullPath(baseDir).TrimEnd('/', '\\');
			m_Perms = new HashSet<string>(perms ?? new string[0]);
			m_Send = send;
		}

		public string SafePath(string rel)
		{
			if (string.IsNullOrEmpty(rel) || rel.IndexOf('\0') >= 0)
			{
				return null;
			}
			string fullPath;
			try
			{
				fullPath = Path.GetFullPath(Path.Combine(m_Base, rel.Replace('\\', '/')));
			}
			catch (Exception)
			{
				return null;
			}
			string text = m_Base;
			char directorySeparatorChar = Path.DirectorySeparatorChar;
			string text2 = text + directorySeparatorChar;
			string text3 = fullPath.Replace('/', Path.DirectorySeparatorChar);
			string text4 = text2.Replace('/', Path.DirectorySeparatorChar);
			if (!text3.StartsWith(text4, StringComparison.Ordinal) || text3.Length == text4.Length)
			{
				return null;
			}
			return fullPath;
		}

		private void Ack(long idx, bool ok, string err)
		{
			if (ok)
			{
				m_FilesOk++;
			}
			else
			{
				m_FilesFail++;
			}
			m_Send(37, new Dictionary<string, object>
			{
				{ "xfer", m_Xfer },
				{ "idx", idx },
				{ "ok", ok },
				{
					"err",
					err ?? ""
				},
				{ "bytes", m_Bytes }
			}, (uint)m_Xfer);
		}

		public void DropCur()
		{
			Cur cur = m_Cur;
			m_Cur = null;
			if (cur != null && cur.F != null)
			{
				try
				{
					cur.F.Dispose();
				}
				catch (Exception)
				{
				}
				try
				{
					File.Delete(cur.Tmp);
				}
				catch (Exception)
				{
				}
				if (cur.H != null)
				{
					cur.H.Dispose();
				}
			}
		}

		public void OnFrame(GwFrame f)
		{
			try
			{
				Handle(f);
			}
			catch (IOException ex)
			{
				GwLog.Error("[DbgGw] file io: " + ex.Message);
				if (m_Cur != null)
				{
					long idx = m_Cur.Idx;
					bool skip = m_Cur.Skip;
					DropCur();
					m_Cur = new Cur
					{
						Idx = idx,
						Skip = true
					};
					if (!skip)
					{
						Ack(idx, ok: false, "io: " + ex.Message);
					}
				}
			}
			catch (UnauthorizedAccessException ex2)
			{
				GwLog.Error("[DbgGw] file access: " + ex2.Message);
				if (m_Cur != null)
				{
					long idx2 = m_Cur.Idx;
					bool skip2 = m_Cur.Skip;
					DropCur();
					m_Cur = new Cur
					{
						Idx = idx2,
						Skip = true
					};
					if (!skip2)
					{
						Ack(idx2, ok: false, "access: " + ex2.Message);
					}
				}
			}
		}

		private void Handle(GwFrame f)
		{
			switch (f.Type)
			{
			case 32:
			{
				Dictionary<string, object> d = f.Json();
				DropCur();
				m_Xfer = GwJson.Long(d, "xfer", 0L);
				m_Root = GwJson.Str(d, "root", "");
				m_FilesOk = (m_FilesFail = 0);
				m_Bytes = 0L;
				m_NextProgress = 1048576L;
				if (m_Root.Length > 0 && SafePath(m_Root) == null)
				{
					m_Send(38, new Dictionary<string, object>
					{
						{ "xfer", m_Xfer },
						{ "ok", false },
						{ "err", "bad_root" }
					}, (uint)m_Xfer);
					m_Xfer = -1L;
				}
				GwLog.Info("[DbgGw] xfer begin " + m_Xfer + " root=" + m_Root);
				break;
			}
			case 33:
			{
				Dictionary<string, object> d3 = f.Json();
				if (m_Xfer < 0 || GwJson.Long(d3, "xfer", -2L) != m_Xfer)
				{
					break;
				}
				if (m_Cur != null)
				{
					long idx2 = m_Cur.Idx;
					bool skip2 = m_Cur.Skip;
					DropCur();
					if (!skip2)
					{
						Ack(idx2, ok: false, "incomplete");
					}
				}
				long idx3 = GwJson.Long(d3, "idx", 0L);
				string text2 = GwJson.Str(d3, "path", "");
				string text3 = ((m_Root.Length > 0) ? (m_Root + "/" + text2) : text2);
				string text4 = SafePath(text3);
				if (text4 == null)
				{
					m_Cur = new Cur
					{
						Idx = idx3,
						Skip = true
					};
					Ack(idx3, ok: false, "bad_path");
					break;
				}
				string[] array = text3.Replace('\\', '/').Split('/');
				foreach (string text5 in array)
				{
					if (Array.IndexOf(CodeDirs, text5.ToLowerInvariant()) >= 0 && !m_Perms.Contains("push_code"))
					{
						m_Cur = new Cur
						{
							Idx = idx3,
							Skip = true
						};
						Ack(idx3, ok: false, "forbidden: push_code");
						return;
					}
				}
				Directory.CreateDirectory(Path.GetDirectoryName(text4));
				string text6 = text4 + ".part";
				m_Cur = new Cur
				{
					Idx = idx3,
					Full = text4,
					Tmp = text6,
					F = new FileStream(text6, FileMode.Create, FileAccess.Write, FileShare.None, 65536),
					Size = GwJson.Long(d3, "size", 0L),
					Sha = (GwJson.Str(d3, "sha256", "") ?? "").ToLowerInvariant(),
					H = SHA256.Create()
				};
				break;
			}
			case 34:
			{
				if (!GwProto.TryUnpackChunk(f.Body, out var fileIdx, out var chunkIdx, out var _, out var offset, out var dataLen))
				{
					throw new GwException(20, "bad chunk");
				}
				Cur cur2 = m_Cur;
				if (cur2 == null || cur2.Idx != fileIdx || cur2.Skip)
				{
					break;
				}
				if (chunkIdx != cur2.Next || offset != (ulong)cur2.Written || cur2.Written + dataLen > cur2.Size)
				{
					DropCur();
					m_Cur = new Cur
					{
						Idx = fileIdx,
						Skip = true
					};
					Ack(fileIdx, ok: false, "out_of_order");
					break;
				}
				cur2.F.Write(f.Body, 24, dataLen);
				cur2.H.TransformBlock(f.Body, 24, dataLen, null, 0);
				cur2.Written += dataLen;
				cur2.Next++;
				m_Bytes += dataLen;
				if (m_Bytes >= m_NextProgress)
				{
					m_NextProgress = m_Bytes + 1048576;
					m_Send(39, new Dictionary<string, object>
					{
						{ "xfer", m_Xfer },
						{ "bytes", m_Bytes }
					}, (uint)m_Xfer);
				}
				break;
			}
			case 35:
			{
				Dictionary<string, object> d2 = f.Json();
				Cur cur = m_Cur;
				if (cur == null || cur.Idx != GwJson.Long(d2, "idx", -1L))
				{
					break;
				}
				m_Cur = null;
				if (!cur.Skip)
				{
					cur.F.Dispose();
					cur.H.TransformFinalBlock(new byte[0], 0, 0);
					string text = Hex(cur.H.Hash);
					cur.H.Dispose();
					if (cur.Written == cur.Size && text == cur.Sha)
					{
						ReplaceFile(cur.Tmp, cur.Full);
						Ack(cur.Idx, ok: true, "");
					}
					else
					{
						File.Delete(cur.Tmp);
						Ack(cur.Idx, ok: false, "size/sha mismatch");
					}
				}
				break;
			}
			case 36:
				if (m_Cur != null)
				{
					long idx = m_Cur.Idx;
					bool skip = m_Cur.Skip;
					DropCur();
					if (!skip)
					{
						Ack(idx, ok: false, "incomplete");
					}
				}
				if (m_Xfer >= 0)
				{
					m_Send(38, new Dictionary<string, object>
					{
						{ "xfer", m_Xfer },
						{
							"ok",
							m_FilesFail == 0
						},
						{ "files_ok", m_FilesOk },
						{ "files_fail", m_FilesFail },
						{ "bytes", m_Bytes }
					}, (uint)m_Xfer);
					GwLog.Info("[DbgGw] xfer done " + m_Xfer + " ok=" + m_FilesOk + " fail=" + m_FilesFail + " bytes=" + m_Bytes);
					OnXferDone?.Invoke(m_Root, m_FilesOk, m_FilesFail);
					m_Xfer = -1L;
				}
				break;
			case 40:
				DropCur();
				m_Xfer = -1L;
				GwLog.Warn("[DbgGw] xfer aborted by controller");
				break;
			case 37:
			case 38:
			case 39:
				break;
			}
		}

		private static void ReplaceFile(string tmp, string full)
		{
			if (File.Exists(full))
			{
				try
				{
					File.Replace(tmp, full, null);
					return;
				}
				catch (PlatformNotSupportedException)
				{
				}
				catch (NotSupportedException)
				{
				}
				catch (IOException)
				{
				}
				File.Delete(full);
			}
			File.Move(tmp, full);
		}

		private static string Hex(byte[] b)
		{
			StringBuilder stringBuilder = new StringBuilder(b.Length * 2);
			foreach (byte b2 in b)
			{
				stringBuilder.Append(b2.ToString("x2"));
			}
			return stringBuilder.ToString();
		}
	}
}
