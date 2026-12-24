namespace cfg.SystemJump
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSystemJumpConf : BeanBase
	{
		[fsSerializeAs("JumpId")]
		[LubanName("JumpId")]
		private int __JumpId;

		[fsSerializeAs("NavigationSystem")]
		[LubanName("NavigationSystem")]
		private cfg.SysCommon.ESystemDomainType __NavigationSystem;

		[fsSerializeAs("NavigationPanel")]
		[LubanName("NavigationPanel")]
		private string __NavigationPanel;

		[fsSerializeAs("RequiredUnlockedSystem")]
		[LubanName("RequiredUnlockedSystem")]
		private cfg.SysCommon.ESystemType __RequiredUnlockedSystem;

		[fsSerializeAs("Parameter1")]
		[LubanName("Parameter1")]
		private string __Parameter1;

		[fsSerializeAs("Parameter2")]
		[LubanName("Parameter2")]
		private string __Parameter2;

		[fsSerializeAs("Parameter3")]
		[LubanName("Parameter3")]
		private string __Parameter3;

		[fsSerializeAs("Parameter4")]
		[LubanName("Parameter4")]
		private string __Parameter4;

		[fsSerializeAs("Parameter5")]
		[LubanName("Parameter5")]
		private string __Parameter5;

		public const int __ID__ = -1374802413;

		public int JumpId
		{
			get
			{
				return __JumpId;
			}
			set
			{
				__JumpId = value;
			}
		}

		public cfg.SysCommon.ESystemDomainType NavigationSystem
		{
			get
			{
				return __NavigationSystem;
			}
			set
			{
				__NavigationSystem = value;
			}
		}

		public string NavigationPanel
		{
			get
			{
				return __NavigationPanel;
			}
			set
			{
				__NavigationPanel = value;
			}
		}

		public cfg.SysCommon.ESystemType RequiredUnlockedSystem
		{
			get
			{
				return __RequiredUnlockedSystem;
			}
			set
			{
				__RequiredUnlockedSystem = value;
			}
		}

		public string Parameter1
		{
			get
			{
				return __Parameter1;
			}
			set
			{
				__Parameter1 = value;
			}
		}

		public string Parameter2
		{
			get
			{
				return __Parameter2;
			}
			set
			{
				__Parameter2 = value;
			}
		}

		public string Parameter3
		{
			get
			{
				return __Parameter3;
			}
			set
			{
				__Parameter3 = value;
			}
		}

		public string Parameter4
		{
			get
			{
				return __Parameter4;
			}
			set
			{
				__Parameter4 = value;
			}
		}

		public string Parameter5
		{
			get
			{
				return __Parameter5;
			}
			set
			{
				__Parameter5 = value;
			}
		}

		public CSystemJumpConf(ByteBuf _buf)
		{
			((cfg.SystemJump.CSystemJumpConf)(this)).JumpId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.SystemJump.CSystemJumpConf)(this)).NavigationSystem = (cfg.SysCommon.ESystemDomainType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.SystemJump.CSystemJumpConf)(this)).NavigationPanel = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.SystemJump.CSystemJumpConf)(this)).RequiredUnlockedSystem = (cfg.SysCommon.ESystemType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.SystemJump.CSystemJumpConf)(this)).Parameter1 = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.SystemJump.CSystemJumpConf)(this)).Parameter2 = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.SystemJump.CSystemJumpConf)(this)).Parameter3 = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.SystemJump.CSystemJumpConf)(this)).Parameter4 = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.SystemJump.CSystemJumpConf)(this)).Parameter5 = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.SystemJump.CSystemJumpConf)(this)).JumpId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.SystemJump.CSystemJumpConf)(this)).NavigationSystem = (cfg.SysCommon.ESystemDomainType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.SystemJump.CSystemJumpConf)(this)).NavigationPanel = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.SystemJump.CSystemJumpConf)(this)).RequiredUnlockedSystem = (cfg.SysCommon.ESystemType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.SystemJump.CSystemJumpConf)(this)).Parameter1 = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.SystemJump.CSystemJumpConf)(this)).Parameter2 = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.SystemJump.CSystemJumpConf)(this)).Parameter3 = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.SystemJump.CSystemJumpConf)(this)).Parameter4 = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.SystemJump.CSystemJumpConf)(this)).Parameter5 = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CSystemJumpConf DeserializeCSystemJumpConf(ByteBuf _buf)
		{
			return new CSystemJumpConf(_buf);
		}

		public override int GetTypeId()
		{
			return -1374802413;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ JumpId:";
			array[1] = ((cfg.SystemJump.CSystemJumpConf)(this)).JumpId.ToString();
			array[2] = ",NavigationSystem:";
			array[3] = ((cfg.SystemJump.CSystemJumpConf)(this)).NavigationSystem.ToString();
			array[4] = ",NavigationPanel:";
			array[5] = ((cfg.SystemJump.CSystemJumpConf)(this)).NavigationPanel;
			array[6] = ",RequiredUnlockedSystem:";
			array[7] = ((cfg.SystemJump.CSystemJumpConf)(this)).RequiredUnlockedSystem.ToString();
			array[8] = ",Parameter1:";
			array[9] = ((cfg.SystemJump.CSystemJumpConf)(this)).Parameter1;
			array[10] = ",Parameter2:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((cfg.SystemJump.CSystemJumpConf)(this)).Parameter2;
			array[12] = ",Parameter3:";
			array[13] = ((cfg.SystemJump.CSystemJumpConf)(this)).Parameter3;
			array[14] = ",Parameter4:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.SystemJump.CSystemJumpConf)(this)).Parameter4;
			array[16] = ",Parameter5:";
			array[17] = ((cfg.SystemJump.CSystemJumpConf)(this)).Parameter5;
			array[18] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
