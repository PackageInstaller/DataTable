namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CAnimationState : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("desc")]
		[LubanName("desc")]
		private string __desc;

		[fsSerializeAs("idle")]
		[LubanName("idle")]
		private int __idle;

		[fsSerializeAs("walk")]
		[LubanName("walk")]
		private int __walk;

		[fsSerializeAs("run")]
		[LubanName("run")]
		private int __run;

		[fsSerializeAs("dash")]
		[LubanName("dash")]
		private int __dash;

		public const int __ID__ = -2042161448;

		public int Id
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

		public string Desc
		{
			get
			{
				return __desc;
			}
			set
			{
				__desc = value;
			}
		}

		public int Idle
		{
			get
			{
				return __idle;
			}
			set
			{
				__idle = value;
			}
		}

		public CAnimationCutscene Idle_Ref { get; private set; }

		public int Walk
		{
			get
			{
				return __walk;
			}
			set
			{
				__walk = value;
			}
		}

		public CAnimationCutscene Walk_Ref { get; private set; }

		public int Run
		{
			get
			{
				return __run;
			}
			set
			{
				__run = value;
			}
		}

		public CAnimationCutscene Run_Ref { get; private set; }

		public int Dash
		{
			get
			{
				return __dash;
			}
			set
			{
				__dash = value;
			}
		}

		public CAnimationCutscene Dash_Ref { get; private set; }

		public CAnimationState(ByteBuf _buf)
		{
			((CAnimationState)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CAnimationState)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((CAnimationState)(this)).Idle = (((ByteBuf)(_buf)).ReadInt());
			((CAnimationState)(this)).Walk = (((ByteBuf)(_buf)).ReadInt());
			((CAnimationState)(this)).Run = (((ByteBuf)(_buf)).ReadInt());
			((CAnimationState)(this)).Dash = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CAnimationState)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CAnimationState)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((CAnimationState)(this)).Idle = (((ByteBuf)(_buf)).ReadInt());
			((CAnimationState)(this)).Walk = (((ByteBuf)(_buf)).ReadInt());
			((CAnimationState)(this)).Run = (((ByteBuf)(_buf)).ReadInt());
			((CAnimationState)(this)).Dash = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CAnimationState DeserializeCAnimationState(ByteBuf _buf)
		{
			return new CAnimationState(_buf);
		}

		public override int GetTypeId()
		{
			return -2042161448;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CAnimationState)(this)).Idle_Ref = (CAnimationCutscene)(((TbAnimationCutscene)(_tables["action.TbAnimationCutscene"] as TbAnimationCutscene)).GetOrDefault((((CAnimationState)(this)).Idle)));
			((CAnimationState)(this)).Walk_Ref = (CAnimationCutscene)(((TbAnimationCutscene)(_tables["action.TbAnimationCutscene"] as TbAnimationCutscene)).GetOrDefault((((CAnimationState)(this)).Walk)));
			((CAnimationState)(this)).Run_Ref = (CAnimationCutscene)(((TbAnimationCutscene)(_tables["action.TbAnimationCutscene"] as TbAnimationCutscene)).GetOrDefault((((CAnimationState)(this)).Run)));
			((CAnimationState)(this)).Dash_Ref = (CAnimationCutscene)(((TbAnimationCutscene)(_tables["action.TbAnimationCutscene"] as TbAnimationCutscene)).GetOrDefault((((CAnimationState)(this)).Dash)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[0] = "{ Id:";
			array[1] = ((CAnimationState)(this)).Id.ToString();
			array[2] = ",Desc:";
			array[3] = ((CAnimationState)(this)).Desc;
			array[4] = ",Idle:";
			array[5] = ((CAnimationState)(this)).Idle.ToString();
			array[6] = ",Walk:";
			array[7] = ((CAnimationState)(this)).Walk.ToString();
			array[8] = ",Run:";
			array[9] = ((CAnimationState)(this)).Run.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",Dash:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CAnimationState)(this)).Dash.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CAnimationState)(this)).Desc.ToString();
		}
	}
}
