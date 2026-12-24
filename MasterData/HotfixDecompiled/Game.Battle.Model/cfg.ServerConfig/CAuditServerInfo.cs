namespace cfg.ServerConfig
{
	[Serializable]
	[Name("", 0)]
	public sealed class CAuditServerInfo : BeanBase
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

		public const int __ID__ = 1938736210;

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

		public CAuditServerInfo(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					ZoneInfo item = ZoneInfo.DeserializeZoneInfo((ByteBuf)(_buf));
					((CAuditServerInfo)(this)).ZoneList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_001e;
				}
				default:
					base..ctor();
					((CAuditServerInfo)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((CAuditServerInfo)(this)).Type = (EServerEnvType)(((ByteBuf)(_buf)).ReadInt());
					((CAuditServerInfo)(this)).Url = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAuditServerInfo)(this)).ZoneList = (List<ZoneInfo>)(new List<ZoneInfo>(num3));
					num2 = 0;
					goto IL_001e;
				case 2:
					num = ((num2 < num3) ? 3 : 0);
					break;
				case 0:
					{
						((CAuditServerInfo)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
						((CAuditServerInfo)(this)).Description = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_001e:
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
				case 3:
				{
					ZoneInfo item = ZoneInfo.DeserializeZoneInfo((ByteBuf)(_buf));
					((CAuditServerInfo)(this)).ZoneList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00d9;
				}
				default:
					((CAuditServerInfo)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((CAuditServerInfo)(this)).Type = (EServerEnvType)(((ByteBuf)(_buf)).ReadInt());
					((CAuditServerInfo)(this)).Url = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAuditServerInfo)(this)).ZoneList = (List<ZoneInfo>)(new List<ZoneInfo>(num3));
					num2 = 0;
					goto IL_00d9;
				case 0:
					num = ((num2 < num3) ? 3 : 2);
					break;
				case 2:
					{
						((CAuditServerInfo)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
						((CAuditServerInfo)(this)).Description = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_00d9:
					num = 0;
					break;
				}
			}
		}

		public static CAuditServerInfo DeserializeCAuditServerInfo(ByteBuf _buf)
		{
			return new CAuditServerInfo(_buf);
		}

		public override int GetTypeId()
		{
			return 1938736210;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<ZoneInfo>.Enumerator enumerator = ((CAuditServerInfo)(this)).ZoneList.GetEnumerator();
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
							case 1:
								break;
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
									num = 0;
								}
								continue;
							}
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 0:
								((ZoneInfo)(zoneInfo)).Resolve((Dictionary<string, object>)(_tables));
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
				List<ZoneInfo>.Enumerator enumerator = ((CAuditServerInfo)(this)).ZoneList.GetEnumerator();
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
									num = 1;
								}
								continue;
							}
							case 1:
								((ZoneInfo)(zoneInfo)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 2:
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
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
			array[1] = ((CAuditServerInfo)(this)).ID.ToString();
			array[2] = ",Type:";
			array[3] = ((CAuditServerInfo)(this)).Type.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Url:";
			array[5] = ((CAuditServerInfo)(this)).Url;
			array[6] = ",ZoneList:";
			array[7] = StringUtil.CollectionToString((IEnumerable<ZoneInfo>)(((CAuditServerInfo)(this)).ZoneList));
			array[8] = ",Name:";
			array[9] = ((CAuditServerInfo)(this)).Name;
			array[ExprUtility.Add((-201418147), (201418157))] = ",Description:";
			array[11] = ((CAuditServerInfo)(this)).Description;
			array[12] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CAuditServerInfo)(this)).Name.ToString();
		}
	}
}
