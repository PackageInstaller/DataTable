namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSignBoardCutscene : BeanBase
	{
		[fsSerializeAs("StandByID")]
		[LubanName("StandByID")]
		private int __StandByID;

		[fsSerializeAs("PlayerACutscene")]
		[LubanName("PlayerACutscene")]
		private string __PlayerACutscene;

		[fsSerializeAs("PlayerBCutscene")]
		[LubanName("PlayerBCutscene")]
		private string __PlayerBCutscene;

		[fsSerializeAs("PlayerCCutscene")]
		[LubanName("PlayerCCutscene")]
		private string __PlayerCCutscene;

		[fsSerializeAs("PlayerDCutscene")]
		[LubanName("PlayerDCutscene")]
		private string __PlayerDCutscene;

		public const int __ID__ = -124364112;

		public int StandByID
		{
			get
			{
				return __StandByID;
			}
			set
			{
				__StandByID = value;
			}
		}

		public CCultivationStandby StandByID_Ref { get; private set; }

		public string PlayerACutscene
		{
			get
			{
				return __PlayerACutscene;
			}
			set
			{
				__PlayerACutscene = value;
			}
		}

		public string PlayerBCutscene
		{
			get
			{
				return __PlayerBCutscene;
			}
			set
			{
				__PlayerBCutscene = value;
			}
		}

		public string PlayerCCutscene
		{
			get
			{
				return __PlayerCCutscene;
			}
			set
			{
				__PlayerCCutscene = value;
			}
		}

		public string PlayerDCutscene
		{
			get
			{
				return __PlayerDCutscene;
			}
			set
			{
				__PlayerDCutscene = value;
			}
		}

		public CSignBoardCutscene(ByteBuf _buf)
		{
			((CSignBoardCutscene)(this)).StandByID = (((ByteBuf)(_buf)).ReadInt());
			((CSignBoardCutscene)(this)).PlayerACutscene = (string)(((ByteBuf)(_buf)).ReadString());
			((CSignBoardCutscene)(this)).PlayerBCutscene = (string)(((ByteBuf)(_buf)).ReadString());
			((CSignBoardCutscene)(this)).PlayerCCutscene = (string)(((ByteBuf)(_buf)).ReadString());
			((CSignBoardCutscene)(this)).PlayerDCutscene = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CSignBoardCutscene)(this)).StandByID = (((ByteBuf)(_buf)).ReadInt());
			((CSignBoardCutscene)(this)).PlayerACutscene = (string)(((ByteBuf)(_buf)).ReadString());
			((CSignBoardCutscene)(this)).PlayerBCutscene = (string)(((ByteBuf)(_buf)).ReadString());
			((CSignBoardCutscene)(this)).PlayerCCutscene = (string)(((ByteBuf)(_buf)).ReadString());
			((CSignBoardCutscene)(this)).PlayerDCutscene = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CSignBoardCutscene DeserializeCSignBoardCutscene(ByteBuf _buf)
		{
			return new CSignBoardCutscene(_buf);
		}

		public override int GetTypeId()
		{
			return -124364112;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CSignBoardCutscene)(this)).StandByID_Ref = (CCultivationStandby)(((TbCultivationStandby)(_tables["Cultivation.TbCultivationStandby"] as TbCultivationStandby)).GetOrDefault((((CSignBoardCutscene)(this)).StandByID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ StandByID:";
			array[1] = ((CSignBoardCutscene)(this)).StandByID.ToString();
			array[2] = ",PlayerACutscene:";
			array[3] = ((CSignBoardCutscene)(this)).PlayerACutscene;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",PlayerBCutscene:";
			array[5] = ((CSignBoardCutscene)(this)).PlayerBCutscene;
			array[6] = ",PlayerCCutscene:";
			array[7] = ((CSignBoardCutscene)(this)).PlayerCCutscene;
			array[8] = ",PlayerDCutscene:";
			array[9] = ((CSignBoardCutscene)(this)).PlayerDCutscene;
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
