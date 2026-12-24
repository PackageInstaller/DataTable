namespace cfg.GloryMemory
{
	[Serializable]
	[Name("荣耀回忆-勋章", 0)]
	public sealed class CGloryMemoryBadge : BeanBase
	{
		[fsSerializeAs("BadgeID")]
		[LubanName("BadgeID")]
		private int __BadgeID;

		[fsSerializeAs("TeamID")]
		[LubanName("TeamID")]
		private cfg.TeamName.TeamID __TeamID;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("IconName")]
		[LubanName("IconName")]
		private string __IconName;

		[fsSerializeAs("Desc")]
		[LubanName("Desc")]
		private string __Desc;

		[fsSerializeAs("BadgeAwardType")]
		[LubanName("BadgeAwardType")]
		private EBadgeAwardType __BadgeAwardType;

		[fsSerializeAs("ItemTextID")]
		[LubanName("ItemTextID")]
		private int __ItemTextID;

		[fsSerializeAs("Order")]
		[LubanName("Order")]
		private int __Order;

		[fsSerializeAs("TaskList")]
		[LubanName("TaskList")]
		private List<int> __TaskList;

		public const int __ID__ = -981185000;

		public int BadgeID
		{
			get
			{
				return __BadgeID;
			}
			set
			{
				__BadgeID = value;
			}
		}

		public cfg.TeamName.TeamID TeamID
		{
			get
			{
				return __TeamID;
			}
			set
			{
				__TeamID = value;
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

		public string IconName
		{
			get
			{
				return __IconName;
			}
			set
			{
				__IconName = value;
			}
		}

		public string Desc
		{
			get
			{
				return __Desc;
			}
			set
			{
				__Desc = value;
			}
		}

		public EBadgeAwardType BadgeAwardType
		{
			get
			{
				return __BadgeAwardType;
			}
			set
			{
				__BadgeAwardType = value;
			}
		}

		public int ItemTextID
		{
			get
			{
				return __ItemTextID;
			}
			set
			{
				__ItemTextID = value;
			}
		}

		public int Order
		{
			get
			{
				return __Order;
			}
			set
			{
				__Order = value;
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

		public CGloryMemoryBadge(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= num3)
					{
						return;
					}
					num = 2;
					continue;
				default:
					base..ctor();
					((cfg.GloryMemory.CGloryMemoryBadge)(this)).BadgeID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.GloryMemory.CGloryMemoryBadge)(this)).TeamID = (cfg.TeamName.TeamID)(((ByteBuf)(_buf)).ReadInt());
					((cfg.GloryMemory.CGloryMemoryBadge)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.GloryMemory.CGloryMemoryBadge)(this)).IconName = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.GloryMemory.CGloryMemoryBadge)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.GloryMemory.CGloryMemoryBadge)(this)).BadgeAwardType = (cfg.EBadgeAwardType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.GloryMemory.CGloryMemoryBadge)(this)).ItemTextID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.GloryMemory.CGloryMemoryBadge)(this)).Order = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.GloryMemory.CGloryMemoryBadge)(this)).TaskList = (List<int>)(new List<int>(num3));
					num2 = 0;
					break;
				case 2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.GloryMemory.CGloryMemoryBadge)(this)).TaskList.Add(item);
					num2 += 1;
					break;
				}
				}
				num = 1;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1628_default;
			__obf_state_1628_default:
				((cfg.GloryMemory.CGloryMemoryBadge)(this)).BadgeID = (((ByteBuf)(_buf)).ReadInt());
				((cfg.GloryMemory.CGloryMemoryBadge)(this)).TeamID = (cfg.TeamName.TeamID)(((ByteBuf)(_buf)).ReadInt());
				((cfg.GloryMemory.CGloryMemoryBadge)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
				((cfg.GloryMemory.CGloryMemoryBadge)(this)).IconName = (string)(((ByteBuf)(_buf)).ReadString());
				((cfg.GloryMemory.CGloryMemoryBadge)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
				((cfg.GloryMemory.CGloryMemoryBadge)(this)).BadgeAwardType = (cfg.EBadgeAwardType)(((ByteBuf)(_buf)).ReadInt());
				((cfg.GloryMemory.CGloryMemoryBadge)(this)).ItemTextID = (((ByteBuf)(_buf)).ReadInt());
				((cfg.GloryMemory.CGloryMemoryBadge)(this)).Order = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.GloryMemory.CGloryMemoryBadge)(this)).TaskList = (List<int>)(new List<int>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1628_1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.GloryMemory.CGloryMemoryBadge)(this)).TaskList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_001a;
				}
			__obf_state_1628_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1628_1;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1628_0;


		}

		public static CGloryMemoryBadge DeserializeCGloryMemoryBadge(ByteBuf _buf)
		{
			return new CGloryMemoryBadge(_buf);
		}

		public override int GetTypeId()
		{
			return -981185000;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[19];
			array[0] = "{ BadgeID:";
			array[1] = ((cfg.GloryMemory.CGloryMemoryBadge)(this)).BadgeID.ToString();
			array[2] = ",TeamID:";
			array[3] = ((cfg.GloryMemory.CGloryMemoryBadge)(this)).TeamID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Name:";
			array[5] = ((cfg.GloryMemory.CGloryMemoryBadge)(this)).Name;
			array[6] = ",IconName:";
			array[7] = ((cfg.GloryMemory.CGloryMemoryBadge)(this)).IconName;
			array[8] = ",Desc:";
			array[9] = ((cfg.GloryMemory.CGloryMemoryBadge)(this)).Desc;
			array[10] = ",BadgeAwardType:";
			array[11] = ((cfg.GloryMemory.CGloryMemoryBadge)(this)).BadgeAwardType.ToString();
			array[12] = ",ItemTextID:";
			array[13] = ((cfg.GloryMemory.CGloryMemoryBadge)(this)).ItemTextID.ToString();
			array[14] = ",Order:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.GloryMemory.CGloryMemoryBadge)(this)).Order.ToString();
			array[16] = ",TaskList:";
			array[17] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.GloryMemory.CGloryMemoryBadge)(this)).TaskList));
			array[18] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.GloryMemory.CGloryMemoryBadge)(this)).Name.ToString();
		}
	}
}
