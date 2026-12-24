namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class Action : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private EActionType __id;

		[fsSerializeAs("break_level")]
		[LubanName("break_level")]
		private int __break_level;

		[fsSerializeAs("group")]
		[LubanName("group")]
		private EActionGroup __group;

		[fsSerializeAs("follow_ai")]
		[LubanName("follow_ai")]
		private string __follow_ai;

		[fsSerializeAs("state_type")]
		[LubanName("state_type")]
		private EActionStateType __state_type;

		[fsSerializeAs("default_key")]
		[LubanName("default_key")]
		private string __default_key;

		[fsSerializeAs("default_exit_act")]
		[LubanName("default_exit_act")]
		private EActionType __default_exit_act;

		public const int __ID__ = -445036274;

		public EActionType Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public int BreakLevel
		{
			get
			{
				return __break_level;
			}
			set
			{
				__break_level = value;
			}
		}

		public EActionGroup Group
		{
			get
			{
				return __group;
			}
			set
			{
				__group = value;
			}
		}

		public string FollowAi
		{
			get
			{
				return __follow_ai;
			}
			set
			{
				__follow_ai = value;
			}
		}

		public EActionStateType StateType
		{
			get
			{
				return __state_type;
			}
			set
			{
				__state_type = value;
			}
		}

		public string DefaultKey
		{
			get
			{
				return __default_key;
			}
			set
			{
				__default_key = value;
			}
		}

		public EActionType DefaultExitAct
		{
			get
			{
				return __default_exit_act;
			}
			set
			{
				__default_exit_act = value;
			}
		}

		public Action(ByteBuf _buf)
		{
			((cfg.action.Action)(this)).Id = (cfg.action.EActionType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.action.Action)(this)).BreakLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.action.Action)(this)).Group = (cfg.action.EActionGroup)(((ByteBuf)(_buf)).ReadInt());
			((cfg.action.Action)(this)).FollowAi = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.action.Action)(this)).StateType = (cfg.action.EActionStateType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.action.Action)(this)).DefaultKey = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.action.Action)(this)).DefaultExitAct = (cfg.action.EActionType)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.action.Action)(this)).Id = (cfg.action.EActionType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.action.Action)(this)).BreakLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.action.Action)(this)).Group = (cfg.action.EActionGroup)(((ByteBuf)(_buf)).ReadInt());
			((cfg.action.Action)(this)).FollowAi = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.action.Action)(this)).StateType = (cfg.action.EActionStateType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.action.Action)(this)).DefaultKey = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.action.Action)(this)).DefaultExitAct = (cfg.action.EActionType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static Action DeserializeAction(ByteBuf _buf)
		{
			return new Action(_buf);
		}

		public override int GetTypeId()
		{
			return -445036274;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.action.Action)(this)).Id.ToString();
			array[2] = ",BreakLevel:";
			array[3] = ((cfg.action.Action)(this)).BreakLevel.ToString();
			array[4] = ",Group:";
			array[5] = ((cfg.action.Action)(this)).Group.ToString();
			array[6] = ",FollowAi:";
			array[7] = ((cfg.action.Action)(this)).FollowAi;
			array[8] = ",StateType:";
			array[9] = ((cfg.action.Action)(this)).StateType.ToString();
			array[10] = ",DefaultKey:";
			array[11] = ((cfg.action.Action)(this)).DefaultKey;
			array[12] = ",DefaultExitAct:";
			array[13] = ((cfg.action.Action)(this)).DefaultExitAct.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
