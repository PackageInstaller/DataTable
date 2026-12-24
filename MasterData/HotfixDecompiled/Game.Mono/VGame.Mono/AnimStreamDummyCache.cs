namespace VGame.Mono
{
	public class AnimStreamDummyCache
	{
		private static AnimStreamDummyCache _instance;

		private Dictionary<string, AnimationClipInfo> _animationCache = new Dictionary<string, AnimationClipInfo>();

		private bool _isSubscribedToEvents;

		private byte[] animInfoMapBytes;

		public static AnimStreamDummyCache Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new AnimStreamDummyCache();
				}
				return _instance;
			}
		}

		private AnimStreamDummyCache()
		{
			((AnimStreamDummyCache)(this)).SubscribeToUnityEvents();
		}

		private void SubscribeToUnityEvents()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					Application.quitting += (Action)(new Action(OnApplicationQuitting));
					_isSubscribedToEvents = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
				if (!_isSubscribedToEvents)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnApplicationQuitting()
		{
			((AnimStreamDummyCache)(this)).ClearCache();
			((AnimStreamDummyCache)(this)).UnsubscribeFromUnityEvents();
		}

		private void UnsubscribeFromUnityEvents()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_isSubscribedToEvents)
					{
						break;
					}
					return;
				case 1:
					Application.quitting -= (Action)(new Action(OnApplicationQuitting));
					_isSubscribedToEvents = (byte)(0) != 0;
					return;
				}
				num = 1;
			}
		}

		public AnimationClipInfo GetAnimationClip(string animationKey)
		{
						goto __obf_state_72_default;
			__obf_state_72_2:
				{
					AnimationClipInfo animationClipInfo2 = _animationCache[animationKey];
					if (Threader.applicationIsPlaying)
					{
						return animationClipInfo2;
					}
					if (animationClipInfo2 != null)
					{
						return animationClipInfo2;
					}
					goto __obf_state_72_0;
				}
			__obf_state_72_0:
				_animationCache.Remove(animationKey);
				goto IL_0048;
			__obf_state_72_default:
				if (_animationCache.ContainsKey(animationKey))
				{
					goto __obf_state_72_2;
				}
				goto IL_0048;
			__obf_state_72_3:
				{
					AnimationClipInfo animationClipInfo = ((AnimStreamDummyCache)(this)).LoadAnimationClip((string)(animationKey));
					_animationCache[animationKey] = animationClipInfo;
					return animationClipInfo;
				}
			IL_0048:
				goto __obf_state_72_3;


		}

		private AnimationClipInfo LoadAnimationClip(string animationKey)
		{
			switch (0)
			{
			default:
			{
				AnimationClipInfo animationClipInfo = new AnimationClipInfo();
				AnimationClip animationClip = new AnimationClip();
				try
				{
					int num = 0;
					byte[] array = default;
					while (true)
					{
						switch (num)
						{
						default:
							array = null;
							array = ((AnimStreamDummyCache)(this)).GetDummyBytes((string)(animationKey));
							num = ((array != null) ? 2 : 1);
							break;
						case 1:
							Log.Error((string)("Failed to load animation data from " + animationKey));
							return null;
						case 2:
						{
							using (MemoryStream input = new MemoryStream(array))
							{
								switch (0)
								{
								default:
								{
									using (BinaryReader binaryReader = new BinaryReader(input))
									{
										switch (0)
										{
										default:
										{
											int count = binaryReader.ReadInt32();
											byte[] bytes = binaryReader.ReadBytes(count);
											string text = Encoding.UTF8.GetString(bytes);
											float length = binaryReader.ReadSingle();
											((UnityEngine.Object)(animationClip)).name = (string)(text);
											animationClipInfo.clip = animationClip;
											animationClipInfo.length = length;
											break;
										}
										}
									}
									break;
								}
								}
							}
							return 0 switch
							{
								_ => animationClipInfo, 
							};
						}
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					default:
					{
						Exception ex2 = ex;
						UnityEngine.Debug.LogError(("Failed to load animation data from " + animationKey + ": " + ex2.Message));
						return null;
					}
					}
				}
			}
			}
		}

		public void ClearCache()
		{
			_animationCache.Clear();
			animInfoMapBytes = null;
		}

		[Obsolete]
		public byte[] GetAnimationBytes(string animationKey)
		{
			return null;
		}

		public byte[] GetDummyBytes(string animationKey)
		{
			string text = GameCfgPath.Key((string)(GameCfgPath.AnimData((string)(animationKey + "_dummy.bytes"))));
			return ((AnimStreamDummyCache)(this)).GetAnimationBytes((string)(animationKey), (string)(text));
		}

		public byte[] GetBoneBytes(string animationKey)
		{
			string text = GameCfgPath.Key((string)(GameCfgPath.AnimData((string)(animationKey + ".bytes"))));
			return ((AnimStreamDummyCache)(this)).GetAnimationBytes((string)(animationKey), (string)(text));
		}

		public byte[] GetCurveBytes(string animationKey)
		{
			string text = GameCfgPath.Key((string)(GameCfgPath.AnimData((string)(animationKey + "_curve.bytes"))));
			return ((AnimStreamDummyCache)(this)).GetAnimationBytes((string)(animationKey), (string)(text));
		}

		public byte[] GetAnimationBytes(string animationKey, string dataKey)
		{
			try
			{
				int num = 2;
				byte[] array = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						AssetCache.Borrow((string)(dataKey)).obj = array;
						goto IL_006d;
					case 4:
						array = AssetCache.GetCachedAsset<byte[]>((string)(dataKey));
						if (array == null)
						{
							num = 5;
							break;
						}
						goto IL_006d;
					case 5:
						array = PatchPathLayout.ReadBytes((string)(GameCfgPath.Key((string)(dataKey))));
						if (array != null)
						{
							num = 0;
							break;
						}
						goto IL_006d;
					case 1:
						array = AssetCache.GetCachedAssetAutoLoad<byte[]>((string)(dataKey));
						goto IL_006d;
					default:
						array = null;
						num = ((!GameOptions.EnableAALoadDll) ? 4 : 1);
						break;
					case 3:
						{
							return array;
						}
						IL_006d:
						num = 3;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					UnityEngine.Debug.LogError(("Failed to load animation data from " + dataKey + ": " + ex2.Message));
					return null;
				}
				}
			}
		}

		public byte[] GetAnimInfoMapBytes()
		{
			int num = 1;
			byte[] array = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return animInfoMapBytes;
				default:
					num = ((animInfoMapBytes == null) ? 2 : 0);
					break;
				case 2:
				{
					string text = GameCfgPath.Key((string)(GameCfgPath.AnimMeta((string)("AnimInfoDataMap.bytes"))));
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 3:
								array = AssetCache.GetCachedAssetAutoLoad<byte[]>((string)(text));
								goto IL_011e;
							case 4:
								array = PatchPathLayout.ReadBytes((string)(GameCfgPath.Key((string)(text))));
								if (array != null)
								{
									num = 2;
									break;
								}
								goto IL_011e;
							case 5:
								array = AssetCache.GetCachedAsset<byte[]>((string)(text));
								if (array == null)
								{
									num = 4;
									break;
								}
								goto IL_011e;
							case 2:
								AssetCache.Borrow((string)(text)).obj = array;
								goto IL_011e;
							default:
								array = null;
								num = (GameOptions.EnableAALoadDll ? 3 : 5);
								break;
							case 0:
								{
									animInfoMapBytes = array;
									return array;
								}
								IL_011e:
								num = 0;
								break;
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							UnityEngine.Debug.LogError(("Failed to load animation data from " + text + ": " + ex2.Message));
							return null;
						}
						}
					}
				}
				}
			}
		}
	}
}
