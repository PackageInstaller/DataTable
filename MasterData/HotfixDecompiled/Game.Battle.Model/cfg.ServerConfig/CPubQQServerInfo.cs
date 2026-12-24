namespace cfg.ServerConfig
{
	[Serializable]
	[Name("", 0)]
	public sealed class CPubQQServerInfo : BeanBase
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

		public const int __ID__ = -965214252;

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

		public CPubQQServerInfo(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((CPubQQServerInfo)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((CPubQQServerInfo)(this)).Type = (EServerEnvType)(((ByteBuf)(_buf)).ReadInt());
					((CPubQQServerInfo)(this)).Url = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPubQQServerInfo)(this)).ZoneList = (List<ZoneInfo>)(new List<ZoneInfo>(num3));
					num2 = 0;
					goto IL_00fe;
				case 0:
				{
					ZoneInfo item = ZoneInfo.DeserializeZoneInfo((ByteBuf)(_buf));
					((CPubQQServerInfo)(this)).ZoneList.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00fe;
				}
				case 1:
					num = ((num2 < num3) ? 0 : 3);
					break;
				case 3:
					{
						((CPubQQServerInfo)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
						((CPubQQServerInfo)(this)).Description = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_00fe:
					num = 1;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 >= num3) ? 3 : 0);
					break;
				default:
					((CPubQQServerInfo)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((CPubQQServerInfo)(this)).Type = (EServerEnvType)(((ByteBuf)(_buf)).ReadInt());
					((CPubQQServerInfo)(this)).Url = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPubQQServerInfo)(this)).ZoneList = (List<ZoneInfo>)(new List<ZoneInfo>(num3));
					num2 = 0;
					goto IL_00f5;
				case 0:
				{
					ZoneInfo item = ZoneInfo.DeserializeZoneInfo((ByteBuf)(_buf));
					((CPubQQServerInfo)(this)).ZoneList.Add(item);
					num2 += 1;
					goto IL_00f5;
				}
				case 3:
					{
						((CPubQQServerInfo)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
						((CPubQQServerInfo)(this)).Description = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_00f5:
					num = 1;
					break;
				}
			}
		}

		public static CPubQQServerInfo DeserializeCPubQQServerInfo(ByteBuf _buf)
		{
			return new CPubQQServerInfo(_buf);
		}

		public override int GetTypeId()
		{
			return -965214252;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<ZoneInfo>.Enumerator enumerator = ((CPubQQServerInfo)(this)).ZoneList.GetEnumerator();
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
									num = 3;
								}
								continue;
							}
							case 3:
								((ZoneInfo)(zoneInfo)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<ZoneInfo>.Enumerator enumerator = ((CPubQQServerInfo)(this)).ZoneList.GetEnumerator();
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
							case 3:
								((ZoneInfo)(zoneInfo)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 2:
								break;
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
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CPubQQServerInfo)(this)).ID.ToString();
			array[2] = ",Type:";
			array[3] = ((CPubQQServerInfo)(this)).Type.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Url:";
			array[5] = ((CPubQQServerInfo)(this)).Url;
			array[6] = ",ZoneList:";
			array[7] = StringUtil.CollectionToString((IEnumerable<ZoneInfo>)(((CPubQQServerInfo)(this)).ZoneList));
			array[8] = ",Name:";
			array[9] = ((CPubQQServerInfo)(this)).Name;
			array[10] = ",Description:";
			array[11] = ((CPubQQServerInfo)(this)).Description;
			array[12] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CPubQQServerInfo)(this)).Name.ToString();
		}
	}
}
