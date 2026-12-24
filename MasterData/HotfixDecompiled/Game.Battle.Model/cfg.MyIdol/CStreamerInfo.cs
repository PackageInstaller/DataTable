namespace cfg.MyIdol
{
	[Serializable]
	[Name("主播信息", 0)]
	public sealed class CStreamerInfo : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private cfg.ip_character.IPCharacterEnum __ID;

		[fsSerializeAs("MedalTextID")]
		[LubanName("MedalTextID")]
		private int __MedalTextID;

		[fsSerializeAs("MedalIcon")]
		[LubanName("MedalIcon")]
		private string __MedalIcon;

		[fsSerializeAs("MedalIconSmall")]
		[LubanName("MedalIconSmall")]
		private string __MedalIconSmall;

		[fsSerializeAs("BattleMedalIcon")]
		[LubanName("BattleMedalIcon")]
		private string __BattleMedalIcon;

		[fsSerializeAs("StreamerIcon")]
		[LubanName("StreamerIcon")]
		private string __StreamerIcon;

		[fsSerializeAs("StreamerTexture")]
		[LubanName("StreamerTexture")]
		private string __StreamerTexture;

		[fsSerializeAs("TextureScale")]
		[LubanName("TextureScale")]
		private float __TextureScale;

		[fsSerializeAs("TextureXOffset")]
		[LubanName("TextureXOffset")]
		private int __TextureXOffset;

		[fsSerializeAs("TextureYOffset")]
		[LubanName("TextureYOffset")]
		private int __TextureYOffset;

		[fsSerializeAs("VideoList")]
		[LubanName("VideoList")]
		private List<StreamVideoInfo> __VideoList;

		public const int __ID__ = -47668716;

		public cfg.ip_character.IPCharacterEnum ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public int MedalTextID
		{
			get
			{
				return __MedalTextID;
			}
			set
			{
				__MedalTextID = value;
			}
		}

		public Text MedalTextID_Ref { get; private set; }

		public string MedalIcon
		{
			get
			{
				return __MedalIcon;
			}
			set
			{
				__MedalIcon = value;
			}
		}

		public string MedalIconSmall
		{
			get
			{
				return __MedalIconSmall;
			}
			set
			{
				__MedalIconSmall = value;
			}
		}

		public string BattleMedalIcon
		{
			get
			{
				return __BattleMedalIcon;
			}
			set
			{
				__BattleMedalIcon = value;
			}
		}

		public string StreamerIcon
		{
			get
			{
				return __StreamerIcon;
			}
			set
			{
				__StreamerIcon = value;
			}
		}

		public string StreamerTexture
		{
			get
			{
				return __StreamerTexture;
			}
			set
			{
				__StreamerTexture = value;
			}
		}

		public float TextureScale
		{
			get
			{
				return __TextureScale;
			}
			set
			{
				__TextureScale = value;
			}
		}

		public int TextureXOffset
		{
			get
			{
				return __TextureXOffset;
			}
			set
			{
				__TextureXOffset = value;
			}
		}

		public int TextureYOffset
		{
			get
			{
				return __TextureYOffset;
			}
			set
			{
				__TextureYOffset = value;
			}
		}

		public List<StreamVideoInfo> VideoList
		{
			get
			{
				return __VideoList;
			}
			set
			{
				__VideoList = value;
			}
		}

		public CStreamerInfo(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					StreamVideoInfo item = StreamVideoInfo.DeserializeStreamVideoInfo((ByteBuf)(_buf));
					((CStreamerInfo)(this)).VideoList.Add(item);
					num2 += 1;
					break;
				}
				default:
					base..ctor();
					((CStreamerInfo)(this)).ID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					((CStreamerInfo)(this)).MedalTextID = (((ByteBuf)(_buf)).ReadInt());
					((CStreamerInfo)(this)).MedalIcon = (string)(((ByteBuf)(_buf)).ReadString());
					((CStreamerInfo)(this)).MedalIconSmall = (string)(((ByteBuf)(_buf)).ReadString());
					((CStreamerInfo)(this)).BattleMedalIcon = (string)(((ByteBuf)(_buf)).ReadString());
					((CStreamerInfo)(this)).StreamerIcon = (string)(((ByteBuf)(_buf)).ReadString());
					((CStreamerInfo)(this)).StreamerTexture = (string)(((ByteBuf)(_buf)).ReadString());
					((CStreamerInfo)(this)).TextureScale = (((ByteBuf)(_buf)).ReadFloat());
					((CStreamerInfo)(this)).TextureXOffset = (((ByteBuf)(_buf)).ReadInt());
					((CStreamerInfo)(this)).TextureYOffset = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CStreamerInfo)(this)).VideoList = (List<StreamVideoInfo>)(new List<StreamVideoInfo>(num3));
					num2 = 0;
					break;
				case 1:
					if (num2 >= num3)
					{
						return;
					}
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num3 >= num2)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
				{
					StreamVideoInfo item = StreamVideoInfo.DeserializeStreamVideoInfo((ByteBuf)(_buf));
					((CStreamerInfo)(this)).VideoList.Add(item);
					num3 += 1;
					break;
				}
				default:
					((CStreamerInfo)(this)).ID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					((CStreamerInfo)(this)).MedalTextID = (((ByteBuf)(_buf)).ReadInt());
					((CStreamerInfo)(this)).MedalIcon = (string)(((ByteBuf)(_buf)).ReadString());
					((CStreamerInfo)(this)).MedalIconSmall = (string)(((ByteBuf)(_buf)).ReadString());
					((CStreamerInfo)(this)).BattleMedalIcon = (string)(((ByteBuf)(_buf)).ReadString());
					((CStreamerInfo)(this)).StreamerIcon = (string)(((ByteBuf)(_buf)).ReadString());
					((CStreamerInfo)(this)).StreamerTexture = (string)(((ByteBuf)(_buf)).ReadString());
					((CStreamerInfo)(this)).TextureScale = (((ByteBuf)(_buf)).ReadFloat());
					((CStreamerInfo)(this)).TextureXOffset = (((ByteBuf)(_buf)).ReadInt());
					((CStreamerInfo)(this)).TextureYOffset = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CStreamerInfo)(this)).VideoList = (List<StreamVideoInfo>)(new List<StreamVideoInfo>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				num = 0;
			}
		}

		public static CStreamerInfo DeserializeCStreamerInfo(ByteBuf _buf)
		{
			return new CStreamerInfo(_buf);
		}

		public override int GetTypeId()
		{
			return -47668716;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				((CStreamerInfo)(this)).MedalTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((CStreamerInfo)(this)).MedalTextID)));
				List<StreamVideoInfo>.Enumerator enumerator = ((CStreamerInfo)(this)).VideoList.GetEnumerator();
				try
				{
					StreamVideoInfo streamVideoInfo = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								break;
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 3:
								((StreamVideoInfo)(streamVideoInfo)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								StreamVideoInfo current = enumerator.Current;
								if (current == null)
								{
									streamVideoInfo = current;
									num = 2;
								}
								else
								{
									streamVideoInfo = current;
									num = 3;
								}
								continue;
							}
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<StreamVideoInfo>.Enumerator enumerator = ((CStreamerInfo)(this)).VideoList.GetEnumerator();
				try
				{
					StreamVideoInfo streamVideoInfo = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								((StreamVideoInfo)(streamVideoInfo)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 1:
								break;
							default:
							{
								StreamVideoInfo current = enumerator.Current;
								if (current == null)
								{
									streamVideoInfo = current;
									num = 1;
								}
								else
								{
									streamVideoInfo = current;
									num = 3;
								}
								continue;
							}
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public override string ToString()
		{
			string[] array = new string[23];
			array[0] = "{ ID:";
			array[1] = ((CStreamerInfo)(this)).ID.ToString();
			array[2] = ",MedalTextID:";
			array[3] = ((CStreamerInfo)(this)).MedalTextID.ToString();
			array[4] = ",MedalIcon:";
			array[5] = ((CStreamerInfo)(this)).MedalIcon;
			array[6] = ",MedalIconSmall:";
			array[7] = ((CStreamerInfo)(this)).MedalIconSmall;
			array[8] = ",BattleMedalIcon:";
			array[9] = ((CStreamerInfo)(this)).BattleMedalIcon;
			array[10] = ",StreamerIcon:";
			array[11] = ((CStreamerInfo)(this)).StreamerIcon;
			array[12] = ",StreamerTexture:";
			array[13] = ((CStreamerInfo)(this)).StreamerTexture;
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",TextureScale:";
			array[0x7FE0CA88 ^ 2145438343] = ((CStreamerInfo)(this)).TextureScale.ToString();
			array[16] = ",TextureXOffset:";
			array[17] = ((CStreamerInfo)(this)).TextureXOffset.ToString();
			array[18] = ",TextureYOffset:";
			array[19] = ((CStreamerInfo)(this)).TextureYOffset.ToString();
			array[20] = ",VideoList:";
			array[21] = StringUtil.CollectionToString((IEnumerable<StreamVideoInfo>)(((CStreamerInfo)(this)).VideoList));
			array[22] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
