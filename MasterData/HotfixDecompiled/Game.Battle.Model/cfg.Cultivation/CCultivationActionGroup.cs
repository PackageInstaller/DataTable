namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationActionGroup : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("show0")]
		[LubanName("show0")]
		private string __show0;

		[fsSerializeAs("idle1")]
		[LubanName("idle1")]
		private string __idle1;

		[fsSerializeAs("idle2")]
		[LubanName("idle2")]
		private string __idle2;

		[fsSerializeAs("commonshow1")]
		[LubanName("commonshow1")]
		private string __commonshow1;

		[fsSerializeAs("commonshow2")]
		[LubanName("commonshow2")]
		private string __commonshow2;

		[fsSerializeAs("scheduleshow")]
		[LubanName("scheduleshow")]
		private string __scheduleshow;

		[fsSerializeAs("BlendCutscene1")]
		[LubanName("BlendCutscene1")]
		private string __BlendCutscene1;

		[fsSerializeAs("BlendCutscene2")]
		[LubanName("BlendCutscene2")]
		private string __BlendCutscene2;

		[fsSerializeAs("BlendCutscene3")]
		[LubanName("BlendCutscene3")]
		private string __BlendCutscene3;

		[fsSerializeAs("BlendCutscene4")]
		[LubanName("BlendCutscene4")]
		private string __BlendCutscene4;

		public const int __ID__ = 461064990;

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

		public string Show0
		{
			get
			{
				return __show0;
			}
			set
			{
				__show0 = value;
			}
		}

		public string Idle1
		{
			get
			{
				return __idle1;
			}
			set
			{
				__idle1 = value;
			}
		}

		public string Idle2
		{
			get
			{
				return __idle2;
			}
			set
			{
				__idle2 = value;
			}
		}

		public string Commonshow1
		{
			get
			{
				return __commonshow1;
			}
			set
			{
				__commonshow1 = value;
			}
		}

		public string Commonshow2
		{
			get
			{
				return __commonshow2;
			}
			set
			{
				__commonshow2 = value;
			}
		}

		public string Scheduleshow
		{
			get
			{
				return __scheduleshow;
			}
			set
			{
				__scheduleshow = value;
			}
		}

		public string BlendCutscene1
		{
			get
			{
				return __BlendCutscene1;
			}
			set
			{
				__BlendCutscene1 = value;
			}
		}

		public string BlendCutscene2
		{
			get
			{
				return __BlendCutscene2;
			}
			set
			{
				__BlendCutscene2 = value;
			}
		}

		public string BlendCutscene3
		{
			get
			{
				return __BlendCutscene3;
			}
			set
			{
				__BlendCutscene3 = value;
			}
		}

		public string BlendCutscene4
		{
			get
			{
				return __BlendCutscene4;
			}
			set
			{
				__BlendCutscene4 = value;
			}
		}

		public CCultivationActionGroup(ByteBuf _buf)
		{
			((CCultivationActionGroup)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionGroup)(this)).Show0 = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).Idle1 = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).Idle2 = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).Commonshow1 = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).Commonshow2 = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).Scheduleshow = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).BlendCutscene1 = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).BlendCutscene2 = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).BlendCutscene3 = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).BlendCutscene4 = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CCultivationActionGroup)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionGroup)(this)).Show0 = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).Idle1 = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).Idle2 = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).Commonshow1 = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).Commonshow2 = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).Scheduleshow = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).BlendCutscene1 = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).BlendCutscene2 = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).BlendCutscene3 = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivationActionGroup)(this)).BlendCutscene4 = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CCultivationActionGroup DeserializeCCultivationActionGroup(ByteBuf _buf)
		{
			return new CCultivationActionGroup(_buf);
		}

		public override int GetTypeId()
		{
			return 121558417 ^ 0x1C459E8F;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[23];
			array[0] = "{ ID:";
			array[1] = ((CCultivationActionGroup)(this)).ID.ToString();
			array[2] = ",Show0:";
			array[3] = ((CCultivationActionGroup)(this)).Show0;
			array[4] = ",Idle1:";
			array[5] = ((CCultivationActionGroup)(this)).Idle1;
			array[6] = ",Idle2:";
			array[7] = ((CCultivationActionGroup)(this)).Idle2;
			array[8] = ",Commonshow1:";
			array[9] = ((CCultivationActionGroup)(this)).Commonshow1;
			array[ExprUtility.Add((-201418147), (201418157))] = ",Commonshow2:";
			array[11] = ((CCultivationActionGroup)(this)).Commonshow2;
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",Scheduleshow:";
			array[13] = ((CCultivationActionGroup)(this)).Scheduleshow;
			array[14] = ",BlendCutscene1:";
			array[0x7FE0CA88 ^ 2145438343] = ((CCultivationActionGroup)(this)).BlendCutscene1;
			array[16] = ",BlendCutscene2:";
			array[17] = ((CCultivationActionGroup)(this)).BlendCutscene2;
			array[18] = ",BlendCutscene3:";
			array[ExprUtility.Add((-603827156), (603827175))] = ((CCultivationActionGroup)(this)).BlendCutscene3;
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",BlendCutscene4:";
			array[ExprUtility.Add((-225272162), (225272183))] = ((CCultivationActionGroup)(this)).BlendCutscene4;
			array[22] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
