namespace VGame.Model
{
	public class VideoManager
	{
		private static VideoManager _instance;

		private readonly Dictionary<int, ulong> videoSecretKey = new Dictionary<int, ulong>();

		private ulong defaultSecretKey;

		public static VideoManager Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new VideoManager();
				}
				return _instance;
			}
		}

		public bool IsVideoEncrypted(int videoID)
		{
			int num = ((videoID == 0) ? 1 : 2);
			CVideoIDInfo cVideoIDInfo = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					cVideoIDInfo = ((TbVideoID2Url)(((Tables)(CfgManager.tables)).TbVideoID2Url)).GetOrDefault((videoID));
					num = ((cVideoIDInfo == null) ? 3 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (uint)((CVideoIDInfo)(cVideoIDInfo)).Keytype > (uint)(0);
				}
			}
		}

		public bool IsVideoEncrypted(string videoUrl)
		{
			return ((VideoManager)(this)).IsVideoEncrypted((((VideoManager)(this)).GetVideoID((string)(videoUrl))));
		}

		public int GetVideoID(string videoUrl)
		{
			int num = 3;
			object obj = default;
			object obj3 = default;
			CVideoIDInfo cVideoIDInfo = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					return 0;
				case 0:
					obj2 = null;
					goto IL_00ad;
				case 5:
					obj2 = ((string)obj).Replace((char)ExprUtility.Multiply((1139550335), (1714057636)), (char)47);
					goto IL_00ad;
				case 4:
				{
					string text2 = (string)obj3;
					CVideoIDInfo cVideoIDInfo2 = ((TbVideoUrl2ID)(((Tables)(CfgManager.tables)).TbVideoUrl2ID)).GetOrDefault((string)(text2));
					if (cVideoIDInfo2 == null)
					{
						cVideoIDInfo = cVideoIDInfo2;
						num = 2;
					}
					else
					{
						cVideoIDInfo = cVideoIDInfo2;
						num = 1;
					}
					break;
				}
				default:
				{
					string text = Path.ChangeExtension(videoUrl, null);
					if (text == null)
					{
						obj = text;
						num = 0;
					}
					else
					{
						obj = text;
						num = 5;
					}
					break;
				}
				case 1:
					{
						return ((CVideoIDInfo)(cVideoIDInfo)).ID;
					}
					IL_00ad:
					obj3 = obj2;
					num = 4;
					break;
				}
			}
		}

		public string GetVideoUrl(int videoID)
		{
			int num = 0;
			CVideoIDInfo cVideoIDInfo = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 2:
					return ((CVideoIDInfo)(cVideoIDInfo)).Url;
				}
				CVideoIDInfo cVideoIDInfo2 = ((TbVideoID2Url)(((Tables)(CfgManager.tables)).TbVideoID2Url)).GetOrDefault((videoID));
				if (cVideoIDInfo2 == null)
				{
					cVideoIDInfo = cVideoIDInfo2;
					num = 1;
				}
				else
				{
					cVideoIDInfo = cVideoIDInfo2;
					num = 2;
				}
			}
		}

		public ulong GetVideoSecretKey(string videoUrl)
		{
			return ((VideoManager)(this)).GetVideoSecretKey((((VideoManager)(this)).GetVideoID((string)(videoUrl))));
		}

		public ulong GetVideoSecretKey(int videoID)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					return defaultSecretKey;
				default:
					num = ((!((VideoManager)(this)).IsVideoEncrypted((videoID))) ? 1 : 2);
					break;
				case 1:
					return (ulong)ExprUtility.Multiply((-1691519837), (0));
				case 2:
				{
					ulong valueOrDefault = videoSecretKey.GetValueOrDefault(videoID);
					if (valueOrDefault == 0L)
					{
						num = 3;
						break;
					}
					return valueOrDefault;
				}
				}
			}
		}

		public void RecordVideoSecretKey(int videoID, string secretKey)
		{
			int num = 0;
			ulong result = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					videoSecretKey[videoID] = result;
					return;
				}
				if (ulong.TryParse(secretKey, out result))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void RecordDefaultVideoSecretKey(string secretKey)
		{
			int num = 0;
			ulong result = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (ulong.TryParse(secretKey, out result))
					{
						break;
					}
					return;
				case 1:
					defaultSecretKey = result;
					return;
				}
				num = 1;
			}
		}

		public void RecordVideoSecretKey(VideoSecretKeyInfoMsg keyInfo, string source = null)
		{
			object obj;
			if (keyInfo == null)
			{
				obj = null;
				goto IL_006a;
			}
			int num = 1;
			goto IL_0009;
			IL_0009:
			RepeatedField<VideoSecretKeyInfoItem> repeatedField = default;
			object obj5 = default;
			VideoSecretKeyInfoItem current = default;
			object obj2 = default;
			object obj3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					repeatedField = (RepeatedField<VideoSecretKeyInfoItem>)obj5;
					if (repeatedField == null)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					if (((RepeatedField<VideoSecretKeyInfoItem>)(repeatedField)).Count == 0)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					using (IEnumerator<VideoSecretKeyInfoItem> enumerator = repeatedField.GetEnumerator())
					{
						while (true)
						{
							IL_00cf:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_009a;
									}
									num = 3;
									continue;
								case 0:
									if (((VideoSecretKeyInfoItem)(current)).VideoId != 0)
									{
										num = 2;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 0;
										continue;
									}
									break;
								case 2:
									((VideoManager)(this)).RecordVideoSecretKey((((VideoSecretKeyInfoItem)(current)).VideoId), (string)(((VideoSecretKeyInfoItem)(current)).SecretKey));
									num2 += 1;
									break;
								}
								goto IL_00cf;
								continue;
								end_IL_009a:
								break;
							}
							break;
						}
					}
					num = 0;
					while (true)
					{
						object obj4;
						string text;
						switch (num)
						{
						case 1:
							obj4 = obj2;
							text = "Unknown";
							goto IL_018b;
						default:
							obj4 = "[Video][SecretKey] 记录视频密钥 来源:{0} 下发:{1} 有效:{2} 当前缓存:{3}";
							text = source;
							if (text == null)
							{
								obj3 = text;
								obj2 = obj4;
								num = 1;
								break;
							}
							goto IL_018b;
						case 2:
							{
								Log.Info((string)(ZString.Format((string)(obj2), (string)(obj3), (((RepeatedField<VideoSecretKeyInfoItem>)(repeatedField)).Count), (num2), (videoSecretKey.Count))));
								return;
							}
							IL_018b:
							obj3 = text;
							obj2 = obj4;
							num = 2;
							break;
						}
					}
				}
				}
				break;
			}
			obj = ((VideoSecretKeyInfoMsg)(keyInfo)).VideoList;
			goto IL_006a;
			IL_006a:
			obj5 = obj;
			num = 2;
			goto IL_0009;
		}
	}
}
