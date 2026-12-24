namespace cfg.ServerConfig
{
	[Serializable]
	[Name("", 0)]
	public sealed class CPubServerInfo : BeanBase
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

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("Description")]
		[LubanName("Description")]
		private string __Description;

		public const int __ID__ = 543490676;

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

		public CPubServerInfo(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					ZoneInfo item = ZoneInfo.DeserializeZoneInfo((ByteBuf)(_buf));
					((CPubServerInfo)(this)).ZoneList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00da;
				}
				default:
					base..ctor();
					((CPubServerInfo)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((CPubServerInfo)(this)).Type = (EServerEnvType)(((ByteBuf)(_buf)).ReadInt());
					((CPubServerInfo)(this)).Url = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPubServerInfo)(this)).ZoneList = (List<ZoneInfo>)(new List<ZoneInfo>(num3));
					num2 = 0;
					goto IL_00da;
				case 2:
					num = ((num2 < num3) ? 0 : 3);
					break;
				case 3:
					{
						((CPubServerInfo)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
						((CPubServerInfo)(this)).Description = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_00da:
					num = 2;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 < num3) ? 0 : 3);
					break;
				default:
					((CPubServerInfo)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((CPubServerInfo)(this)).Type = (EServerEnvType)(((ByteBuf)(_buf)).ReadInt());
					((CPubServerInfo)(this)).Url = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPubServerInfo)(this)).ZoneList = (List<ZoneInfo>)(new List<ZoneInfo>(num3));
					num2 = 0;
					goto IL_00f5;
				case 0:
				{
					ZoneInfo item = ZoneInfo.DeserializeZoneInfo((ByteBuf)(_buf));
					((CPubServerInfo)(this)).ZoneList.Add(item);
					num2 += 1;
					goto IL_00f5;
				}
				case 3:
					{
						((CPubServerInfo)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
						((CPubServerInfo)(this)).Description = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_00f5:
					num = 2;
					break;
				}
			}
		}

		public static CPubServerInfo DeserializeCPubServerInfo(ByteBuf _buf)
		{
			return new CPubServerInfo(_buf);
		}

		public override int GetTypeId()
		{
			return 543490676;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<ZoneInfo>.Enumerator enumerator = ((CPubServerInfo)(this)).ZoneList.GetEnumerator();
				try
				{
					ZoneInfo zoneInfo = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
							{
								ZoneInfo current = enumerator.Current;
								if (current == null)
								{
									zoneInfo = current;
									num = 2;
								}
								else
								{
									zoneInfo = current;
									num = 3;
								}
								continue;
							}
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							case 3:
								((ZoneInfo)(zoneInfo)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<ZoneInfo>.Enumerator enumerator = ((CPubServerInfo)(this)).ZoneList.GetEnumerator();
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
							default:
							{
								ZoneInfo current = enumerator.Current;
								if (current == null)
								{
									zoneInfo = current;
									num = 1;
								}
								else
								{
									zoneInfo = current;
									num = 3;
								}
								continue;
							}
							case 3:
								((ZoneInfo)(zoneInfo)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							case 1:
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
			string[] array = new string[13];
			array[0] = "{ ID:";
			array[1] = ((CPubServerInfo)(this)).ID.ToString();
			array[2] = ",Type:";
			array[3] = ((CPubServerInfo)(this)).Type.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Url:";
			array[5] = ((CPubServerInfo)(this)).Url;
			array[6] = ",ZoneList:";
			array[7] = StringUtil.CollectionToString((IEnumerable<ZoneInfo>)(((CPubServerInfo)(this)).ZoneList));
			array[8] = ",Name:";
			array[9] = ((CPubServerInfo)(this)).Name;
			array[10] = ",Description:";
			array[11] = ((CPubServerInfo)(this)).Description;
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CPubServerInfo)(this)).Name.ToString();
		}
	}
}
