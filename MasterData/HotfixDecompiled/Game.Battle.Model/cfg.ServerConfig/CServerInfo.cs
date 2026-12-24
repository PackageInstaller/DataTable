namespace cfg.ServerConfig
{
	[Serializable]
	[Name("", 0)]
	public sealed class CServerInfo : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private EServerEnvType __Type;

		[fsSerializeAs("Url")]
		[LubanName("Url")]
		private string __Url;

		[fsSerializeAs("ZoneList")]
		[LubanName("ZoneList")]
		private List<ZoneInfo> __ZoneList;

		[fsSerializeAs("ZoneAreaID")]
		[LubanName("ZoneAreaID")]
		private int __ZoneAreaID;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("Description")]
		[LubanName("Description")]
		private string __Description;

		public const int __ID__ = -852058293;

		public int ID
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

		public EServerEnvType Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public string Url
		{
			get
			{
				return __Url;
			}
			set
			{
				__Url = value;
			}
		}

		public List<ZoneInfo> ZoneList
		{
			get
			{
				return __ZoneList;
			}
			set
			{
				__ZoneList = value;
			}
		}

		public int ZoneAreaID
		{
			get
			{
				return __ZoneAreaID;
			}
			set
			{
				__ZoneAreaID = value;
			}
		}

		public string Name
		{
			get
			{
				return __Name;
			}
			set
			{
				__Name = value;
			}
		}

		public string Description
		{
			get
			{
				return __Description;
			}
			set
			{
				__Description = value;
			}
		}

		public CServerInfo(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					ZoneInfo item = ZoneInfo.DeserializeZoneInfo((ByteBuf)(_buf));
					((CServerInfo)(this)).ZoneList.Add(item);
					num2 += 1;
					goto IL_0036;
				}
				default:
					base..ctor();
					((CServerInfo)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((CServerInfo)(this)).Type = (EServerEnvType)(((ByteBuf)(_buf)).ReadInt());
					((CServerInfo)(this)).Url = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CServerInfo)(this)).ZoneList = (List<ZoneInfo>)(new List<ZoneInfo>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0036;
				case 3:
					num = ((num2 >= num3) ? 2 : 1);
					break;
				case 2:
					{
						((CServerInfo)(this)).ZoneAreaID = (((ByteBuf)(_buf)).ReadInt());
						((CServerInfo)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
						((CServerInfo)(this)).Description = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_0036:
					num = 3;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num3 >= num2) ? 2 : 1);
					break;
				case 1:
				{
					ZoneInfo item = ZoneInfo.DeserializeZoneInfo((ByteBuf)(_buf));
					((CServerInfo)(this)).ZoneList.Add(item);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0034;
				}
				default:
					((CServerInfo)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((CServerInfo)(this)).Type = (EServerEnvType)(((ByteBuf)(_buf)).ReadInt());
					((CServerInfo)(this)).Url = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CServerInfo)(this)).ZoneList = (List<ZoneInfo>)(new List<ZoneInfo>(num2));
					num3 = 0;
					goto IL_0034;
				case 2:
					{
						((CServerInfo)(this)).ZoneAreaID = (((ByteBuf)(_buf)).ReadInt());
						((CServerInfo)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
						((CServerInfo)(this)).Description = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_0034:
					num = 3;
					break;
				}
			}
		}

		public static CServerInfo DeserializeCServerInfo(ByteBuf _buf)
		{
			return new CServerInfo(_buf);
		}

		public override int GetTypeId()
		{
			return -852058293;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<ZoneInfo>.Enumerator enumerator = ((CServerInfo)(this)).ZoneList.GetEnumerator();
				try
				{
					ZoneInfo zoneInfo = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							case 2:
								((ZoneInfo)(zoneInfo)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								ZoneInfo current = enumerator.Current;
								if (current == null)
								{
									zoneInfo = current;
									num = 3;
								}
								else
								{
									zoneInfo = current;
									num = 2;
								}
								continue;
							}
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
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
				List<ZoneInfo>.Enumerator enumerator = ((CServerInfo)(this)).ZoneList.GetEnumerator();
				try
				{
					ZoneInfo zoneInfo = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							case 0:
								((ZoneInfo)(zoneInfo)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								ZoneInfo current = enumerator.Current;
								if (current == null)
								{
									zoneInfo = current;
									num = 3;
								}
								else
								{
									zoneInfo = current;
									num = 0;
								}
								continue;
							}
							case 3:
								break;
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
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[0] = "{ ID:";
			array[1] = ((CServerInfo)(this)).ID.ToString();
			array[2] = ",Type:";
			array[3] = ((CServerInfo)(this)).Type.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Url:";
			array[5] = ((CServerInfo)(this)).Url;
			array[6] = ",ZoneList:";
			array[7] = StringUtil.CollectionToString((IEnumerable<ZoneInfo>)(((CServerInfo)(this)).ZoneList));
			array[8] = ",ZoneAreaID:";
			array[9] = ((CServerInfo)(this)).ZoneAreaID.ToString();
			array[10] = ",Name:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CServerInfo)(this)).Name;
			array[12] = ",Description:";
			array[13] = ((CServerInfo)(this)).Description;
			array[14] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CServerInfo)(this)).Name.ToString();
		}
	}
}
