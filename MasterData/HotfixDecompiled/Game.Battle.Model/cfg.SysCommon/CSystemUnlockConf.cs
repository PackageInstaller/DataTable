namespace cfg.SysCommon
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSystemUnlockConf : BeanBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private ESystemType __Type;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("Remark")]
		[LubanName("Remark")]
		private string __Remark;

		[fsSerializeAs("TypeName")]
		[LubanName("TypeName")]
		private string __TypeName;

		[fsSerializeAs("TaskList")]
		[LubanName("TaskList")]
		private List<int> __TaskList;

		[fsSerializeAs("LockTextID")]
		[LubanName("LockTextID")]
		private int __LockTextID;

		[fsSerializeAs("DescTextID")]
		[LubanName("DescTextID")]
		private int __DescTextID;

		[fsSerializeAs("ShowTips")]
		[LubanName("ShowTips")]
		private string __ShowTips;

		[fsSerializeAs("RedDot")]
		[LubanName("RedDot")]
		private cfg.RedDot.ERedDot __RedDot;

		public const int __ID__ = -1362921212;

		public ESystemType Type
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

		public string Remark
		{
			get
			{
				return __Remark;
			}
			set
			{
				__Remark = value;
			}
		}

		public string TypeName
		{
			get
			{
				return __TypeName;
			}
			set
			{
				__TypeName = value;
			}
		}

		public List<int> TaskList
		{
			get
			{
				return __TaskList;
			}
			set
			{
				__TaskList = value;
			}
		}

		public List<cfg.TaskConf.CTaskData> TaskList_Ref { get; private set; }

		public int LockTextID
		{
			get
			{
				return __LockTextID;
			}
			set
			{
				__LockTextID = value;
			}
		}

		public int DescTextID
		{
			get
			{
				return __DescTextID;
			}
			set
			{
				__DescTextID = value;
			}
		}

		public string ShowTips
		{
			get
			{
				return __ShowTips;
			}
			set
			{
				__ShowTips = value;
			}
		}

		public cfg.RedDot.ERedDot RedDot
		{
			get
			{
				return __RedDot;
			}
			set
			{
				__RedDot = value;
			}
		}

		public CSystemUnlockConf(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.SysCommon.CSystemUnlockConf)(this)).TaskList.Add(item);
					num2 += 1;
					goto IL_004b;
				}
				default:
					base..ctor();
					((cfg.SysCommon.CSystemUnlockConf)(this)).Type = (cfg.SysCommon.ESystemType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.SysCommon.CSystemUnlockConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.SysCommon.CSystemUnlockConf)(this)).Remark = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.SysCommon.CSystemUnlockConf)(this)).TypeName = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.SysCommon.CSystemUnlockConf)(this)).TaskList = (List<int>)(new List<int>(num3));
					num2 = 0;
					goto IL_004b;
				case 1:
					num = ((num2 < num3) ? 0 : 3);
					break;
				case 3:
					{
						((cfg.SysCommon.CSystemUnlockConf)(this)).LockTextID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.SysCommon.CSystemUnlockConf)(this)).DescTextID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.SysCommon.CSystemUnlockConf)(this)).ShowTips = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.SysCommon.CSystemUnlockConf)(this)).RedDot = (cfg.RedDot.ERedDot)(((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_004b:
					num = 1;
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
				case 0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.SysCommon.CSystemUnlockConf)(this)).TaskList.Add(item);
					num2 += 1;
					goto IL_00f4;
				}
				default:
					((cfg.SysCommon.CSystemUnlockConf)(this)).Type = (cfg.SysCommon.ESystemType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.SysCommon.CSystemUnlockConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.SysCommon.CSystemUnlockConf)(this)).Remark = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.SysCommon.CSystemUnlockConf)(this)).TypeName = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.SysCommon.CSystemUnlockConf)(this)).TaskList = (List<int>)(new List<int>(num3));
					num2 = 0;
					goto IL_00f4;
				case 2:
					num = ((num2 < num3) ? 0 : 3);
					break;
				case 3:
					{
						((cfg.SysCommon.CSystemUnlockConf)(this)).LockTextID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.SysCommon.CSystemUnlockConf)(this)).DescTextID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.SysCommon.CSystemUnlockConf)(this)).ShowTips = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.SysCommon.CSystemUnlockConf)(this)).RedDot = (cfg.RedDot.ERedDot)(((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_00f4:
					num = 2;
					break;
				}
			}
		}

		public static CSystemUnlockConf DeserializeCSystemUnlockConf(ByteBuf _buf)
		{
			return new CSystemUnlockConf(_buf);
		}

		public override int GetTypeId()
		{
			return -1362921212;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				cfg.TaskConf.TbTaskData tbTaskData = (cfg.TaskConf.TbTaskData)_tables["TaskConf.TbTaskData"];
				((cfg.SysCommon.CSystemUnlockConf)(this)).TaskList_Ref = (List<cfg.TaskConf.CTaskData>)(new List<cfg.TaskConf.CTaskData>());
				List<int>.Enumerator enumerator = ((cfg.SysCommon.CSystemUnlockConf)(this)).TaskList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						int current = enumerator.Current;
						((cfg.SysCommon.CSystemUnlockConf)(this)).TaskList_Ref.Add(((cfg.TaskConf.TbTaskData)(tbTaskData)).GetOrDefault((current)));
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
		}

		public override string ToString()
		{
			string[] array = new string[19];
			array[0] = "{ Type:";
			array[1] = ((cfg.SysCommon.CSystemUnlockConf)(this)).Type.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.SysCommon.CSystemUnlockConf)(this)).Name;
			array[4] = ",Remark:";
			array[5] = ((cfg.SysCommon.CSystemUnlockConf)(this)).Remark;
			array[6] = ",TypeName:";
			array[7] = ((cfg.SysCommon.CSystemUnlockConf)(this)).TypeName;
			array[8] = ",TaskList:";
			array[9] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.SysCommon.CSystemUnlockConf)(this)).TaskList));
			array[10] = ",LockTextID:";
			array[11] = ((cfg.SysCommon.CSystemUnlockConf)(this)).LockTextID.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",DescTextID:";
			array[13] = ((cfg.SysCommon.CSystemUnlockConf)(this)).DescTextID.ToString();
			array[14] = ",ShowTips:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.SysCommon.CSystemUnlockConf)(this)).ShowTips;
			array[16] = ",RedDot:";
			array[17] = ((cfg.SysCommon.CSystemUnlockConf)(this)).RedDot.ToString();
			array[18] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.SysCommon.CSystemUnlockConf)(this)).Name.ToString();
		}
	}
}
