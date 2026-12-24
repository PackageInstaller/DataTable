namespace VGame.YIUI.Phone
{
	public static class PhoneScanPhotoCache
	{
		public const string LocalPrefix = "local:";

		private const string SubDir = "PhoneScanPhoto";

		public const string InvalidPhotoTextureName = "链接拍照_图片失效";

		public static bool IsLocal(string path)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return path.StartsWith("local:", (StringComparison)(4));
				case 1:
					return (byte)(0) != 0;
				}
				num = ((!string.IsNullOrEmpty(path)) ? 2 : 1);
			}
		}

		public static string ExtractTag(string path)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!PhoneScanPhotoCache.IsLocal((string)(path)))
					{
						return path;
					}
					break;
				case 1:
					return path.Substring("local:".Length);
				}
				num = 1;
			}
		}

		public static string MakeLocalRef(string tag)
		{
			return "local:" + tag;
		}

		public static string GetCacheDir()
		{
			return System.IO.Path.Combine(Application.persistentDataPath, "PhoneScanPhoto");
		}

		public static string GetCachePath(string tag)
		{
			return System.IO.Path.Combine(PhoneScanPhotoCache.GetCacheDir(), PhoneScanPhotoCache.SafeFileName((string)(tag)) + ".png");
		}

		public static bool Exists(string tag)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return File.Exists(PhoneScanPhotoCache.GetCachePath((string)(tag)));
				case 1:
					return (byte)(0) != 0;
				}
				num = (string.IsNullOrEmpty(tag) ? 1 : 0);
			}
		}

		public static Texture2D LoadInvalidPhoto(string loaderName)
		{
			int num = 8;
			Tables tables = default;
			string text = default;
			object obj2 = default;
			cfg.common.Texture texture = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
				{
					Tables tables2 = CfgManager.tables;
					if (tables2 == null)
					{
						tables = tables2;
						num = 0;
					}
					else
					{
						tables = tables2;
						num = 2;
					}
					break;
				}
				case 5:
					UnityEngine.Debug.LogError(("[识物拍照] 兜底占位图未在大图表(TbTexture)中配置 name=链接拍照_图片失效"));
					return null;
				default:
					if (!string.IsNullOrEmpty(loaderName))
					{
						num = 3;
						break;
					}
					return null;
				case 1:
					text = (string)obj2;
					num = ((!string.IsNullOrWhiteSpace(text)) ? 7 : 5);
					break;
				case 2:
				{
					cfg.common.Texture texture2 = ((TbTexture)(((Tables)(tables)).TbTexture)).GetByName((string)("链接拍照_图片失效"));
					if (texture2 == null)
					{
						texture = texture2;
						num = 4;
					}
					else
					{
						texture = texture2;
						num = 6;
					}
					break;
				}
				case 6:
					obj = ((cfg.common.Texture)(texture)).Path;
					goto IL_0100;
				case 0:
					obj = null;
					goto IL_0100;
				case 4:
					obj = null;
					goto IL_0100;
				case 7:
					{
						return ((ALoader)(((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)(loaderName), (((byte)(1))) != 0, (((byte)(0))) != 0))).Load<Texture2D>((string)(text));
					}
					IL_0100:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		public static void Save(string tag, byte[] pngBytes)
		{
			string path = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(tag) && pngBytes != null)
					{
						num = 1;
						break;
					}
					goto IL_001a;
				case 1:
					if (pngBytes.Length == 0)
					{
						goto IL_001a;
					}
					try
					{
						num = 0;
												goto __obf_state_415_default;
						__obf_state_415_default:
							path = PhoneScanPhotoCache.GetCacheDir();
							if (!Directory.Exists(path))
							{
								goto __obf_state_415_1;
							}
							goto IL_009d;
						__obf_state_415_1:
							Directory.CreateDirectory(path);
							goto IL_009d;
						__obf_state_415_2:
							{
								string text = PhoneScanPhotoCache.GetCachePath((string)(tag));
								File.WriteAllBytes(text, pngBytes);
								UnityEngine.Debug.Log(($"[识物拍照] 已保存 tag={tag} path={text} size={pngBytes.Length}"));
								return;
							}
						IL_009d:
							goto __obf_state_415_2;


					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception arg = ex;
						UnityEngine.Debug.LogError(($"[识物拍照] 保存异常 tag={tag} err={arg}"));
						return;
					}
				case 2:
					{
						UnityEngine.Debug.LogError(("[识物拍照] 保存失败：tag 或数据为空 tag=" + tag));
						return;
					}
					IL_001a:
					num = 2;
					break;
				}
			}
		}

		public static Texture2D Load(string tag, bool linear = true)
		{
			int num = 0;
			string text = default;
			Texture2D texture2D = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					text = PhoneScanPhotoCache.GetCachePath((string)(tag));
					if (!File.Exists(text))
					{
						num = 2;
						break;
					}
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								return texture2D;
							default:
							{
								byte[] array = File.ReadAllBytes(text);
								texture2D = new Texture2D(2, 2, (TextureFormat)ExprUtility.Add((2018297415), (-2018297411)), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, linear);
								num = ((!((Texture2D)(texture2D)).LoadImage((array))) ? 2 : 1);
								continue;
							}
							case 2:
								UnityEngine.Object.Destroy((UnityEngine.Object)(texture2D));
								break;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception arg = ex;
							UnityEngine.Debug.LogError(($"[识物拍照] 加载异常 tag={tag} err={arg}"));
							break;
						}
						}
					}
					return null;
				default:
					if (string.IsNullOrEmpty(tag))
					{
						return null;
					}
					num = 1;
					break;
				case 2:
					UnityEngine.Debug.LogWarning(("[识物拍照] 本地缓存不存在 tag=" + tag + " path=" + text));
					return null;
				}
			}
		}

		private static string SafeFileName(string tag)
		{
			int num = 2;
			int num3 = default;
			char[] invalidFileNameChars = default;
			char[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num3 += 1;
					goto IL_011f;
				case 6:
					num3 = 0;
					goto IL_011f;
				default:
					invalidFileNameChars = System.IO.Path.GetInvalidFileNameChars();
					array = tag.ToCharArray();
					num2 = 0;
					goto IL_00fb;
				case 0:
					array[num2] = (char)ExprUtility.Multiply((961009273), (-355420265));
					goto IL_0085;
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00fb;
				case 5:
					if (num3 < invalidFileNameChars.Length)
					{
						num = 7;
						break;
					}
					goto IL_0085;
				case 8:
					num = ((num2 < array.Length) ? 6 : 4);
					break;
				case 7:
					num = ((array[num2] != invalidFileNameChars[num3]) ? 1 : 0);
					break;
				case 4:
					{
						return new string(array);
					}
					IL_00fb:
					num = 8;
					break;
					IL_011f:
					num = 5;
					break;
					IL_0085:
					num = 3;
					break;
				}
			}
		}
	}
}
