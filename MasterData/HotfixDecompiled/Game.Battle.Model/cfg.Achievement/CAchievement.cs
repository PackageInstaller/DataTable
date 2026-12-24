namespace cfg.Achievement
{
	[Serializable]
	[Name("", 0)]
	public sealed class CAchievement : BeanBase
	{
		[fsSerializeAs("Id")]
		[LubanName("Id")]
		private int __Id;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		[fsSerializeAs("StatusLevel")]
		[LubanName("StatusLevel")]
		private ERarity __StatusLevel;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("Desc")]
		[LubanName("Desc")]
		private string __Desc;

		[fsSerializeAs("ShowType")]
		[LubanName("ShowType")]
		private EShowType __ShowType;

		[fsSerializeAs("NextId")]
		[LubanName("NextId")]
		private int __NextId;

		[fsSerializeAs("IsHideState")]
		[LubanName("IsHideState")]
		private int __IsHideState;

		[fsSerializeAs("TaskID")]
		[LubanName("TaskID")]
		private int __TaskID;

		[fsSerializeAs("SysId")]
		[LubanName("SysId")]
		private int __SysId;

		[fsSerializeAs("SysJump")]
		[LubanName("SysJump")]
		private string __SysJump;

		[fsSerializeAs("Order")]
		[LubanName("Order")]
		private int __Order;

		public const int __ID__ = 836346731;

		public int Id
		{
			get
			{
				return __Id;
			}
			set
			{
				__Id = value;
			}
		}

		public string Icon
		{
			get
			{
				return __Icon;
			}
			set
			{
				__Icon = value;
			}
		}

		public ERarity StatusLevel
		{
			get
			{
				return __StatusLevel;
			}
			set
			{
				__StatusLevel = value;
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

		public EShowType ShowType
		{
			get
			{
				return __ShowType;
			}
			set
			{
				__ShowType = value;
			}
		}

		public int NextId
		{
			get
			{
				return __NextId;
			}
			set
			{
				__NextId = value;
			}
		}

		public int IsHideState
		{
			get
			{
				return __IsHideState;
			}
			set
			{
				__IsHideState = value;
			}
		}

		public int TaskID
		{
			get
			{
				return __TaskID;
			}
			set
			{
				__TaskID = value;
			}
		}

		public cfg.TaskConf.CTaskData TaskID_Ref { get; private set; }

		public int SysId
		{
			get
			{
				return __SysId;
			}
			set
			{
				__SysId = value;
			}
		}

		public string SysJump
		{
			get
			{
				return __SysJump;
			}
			set
			{
				__SysJump = value;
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

		public CAchievement(ByteBuf _buf)
		{
			((cfg.Achievement.CAchievement)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Achievement.CAchievement)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Achievement.CAchievement)(this)).StatusLevel = (cfg.Achievement.ERarity)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Achievement.CAchievement)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Achievement.CAchievement)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Achievement.CAchievement)(this)).ShowType = (cfg.Achievement.EShowType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Achievement.CAchievement)(this)).NextId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Achievement.CAchievement)(this)).IsHideState = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Achievement.CAchievement)(this)).TaskID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Achievement.CAchievement)(this)).SysId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Achievement.CAchievement)(this)).SysJump = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Achievement.CAchievement)(this)).Order = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Achievement.CAchievement)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Achievement.CAchievement)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Achievement.CAchievement)(this)).StatusLevel = (cfg.Achievement.ERarity)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Achievement.CAchievement)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Achievement.CAchievement)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Achievement.CAchievement)(this)).ShowType = (cfg.Achievement.EShowType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Achievement.CAchievement)(this)).NextId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Achievement.CAchievement)(this)).IsHideState = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Achievement.CAchievement)(this)).TaskID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Achievement.CAchievement)(this)).SysId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Achievement.CAchievement)(this)).SysJump = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Achievement.CAchievement)(this)).Order = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CAchievement DeserializeCAchievement(ByteBuf _buf)
		{
			return new CAchievement(_buf);
		}

		public override int GetTypeId()
		{
			return 0x1F622344 ^ 784039983;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Achievement.CAchievement)(this)).TaskID_Ref = (cfg.TaskConf.CTaskData)(((cfg.TaskConf.TbTaskData)(_tables["TaskConf.TbTaskData"] as cfg.TaskConf.TbTaskData)).GetOrDefault((((cfg.Achievement.CAchievement)(this)).TaskID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[25];
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Achievement.CAchievement)(this)).Id.ToString();
			array[2] = ",Icon:";
			array[3] = ((cfg.Achievement.CAchievement)(this)).Icon;
			array[4] = ",StatusLevel:";
			array[5] = ((cfg.Achievement.CAchievement)(this)).StatusLevel.ToString();
			array[6] = ",Name:";
			array[7] = ((cfg.Achievement.CAchievement)(this)).Name;
			array[8] = ",Desc:";
			array[9] = ((cfg.Achievement.CAchievement)(this)).Desc;
			array[10] = ",ShowType:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((cfg.Achievement.CAchievement)(this)).ShowType.ToString();
			array[12] = ",NextId:";
			array[13] = ((cfg.Achievement.CAchievement)(this)).NextId.ToString();
			array[14] = ",IsHideState:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((cfg.Achievement.CAchievement)(this)).IsHideState.ToString();
			array[16] = ",TaskID:";
			array[17] = ((cfg.Achievement.CAchievement)(this)).TaskID.ToString();
			array[18] = ",SysId:";
			array[19] = ((cfg.Achievement.CAchievement)(this)).SysId.ToString();
			array[20] = ",SysJump:";
			array[21] = ((cfg.Achievement.CAchievement)(this)).SysJump;
			array[22] = ",Order:";
			array[23] = ((cfg.Achievement.CAchievement)(this)).Order.ToString();
			array[24] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Achievement.CAchievement)(this)).Name.ToString();
		}
	}
}
