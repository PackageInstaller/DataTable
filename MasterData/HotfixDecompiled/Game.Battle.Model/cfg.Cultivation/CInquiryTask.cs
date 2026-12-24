namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CInquiryTask : BeanBase
	{
		[fsSerializeAs("TaskID")]
		[LubanName("TaskID")]
		private int __TaskID;

		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("InquiryTaskType")]
		[LubanName("InquiryTaskType")]
		private EInquiryTaskType __InquiryTaskType;

		[fsSerializeAs("InquiryTextID")]
		[LubanName("InquiryTextID")]
		private int __InquiryTextID;

		[fsSerializeAs("Num")]
		[LubanName("Num")]
		private int __Num;

		public const int __ID__ = 1693414025;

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

		public int ScriptID
		{
			get
			{
				return __ScriptID;
			}
			set
			{
				__ScriptID = value;
			}
		}

		public EInquiryTaskType InquiryTaskType
		{
			get
			{
				return __InquiryTaskType;
			}
			set
			{
				__InquiryTaskType = value;
			}
		}

		public int InquiryTextID
		{
			get
			{
				return __InquiryTextID;
			}
			set
			{
				__InquiryTextID = value;
			}
		}

		public Text InquiryTextID_Ref { get; private set; }

		public int Num
		{
			get
			{
				return __Num;
			}
			set
			{
				__Num = value;
			}
		}

		public CInquiryTask(ByteBuf _buf)
		{
			((cfg.Cultivation.CInquiryTask)(this)).TaskID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CInquiryTask)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CInquiryTask)(this)).InquiryTaskType = (cfg.Cultivation.EInquiryTaskType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CInquiryTask)(this)).InquiryTextID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CInquiryTask)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.CInquiryTask)(this)).TaskID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CInquiryTask)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CInquiryTask)(this)).InquiryTaskType = (cfg.Cultivation.EInquiryTaskType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CInquiryTask)(this)).InquiryTextID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CInquiryTask)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CInquiryTask DeserializeCInquiryTask(ByteBuf _buf)
		{
			return new CInquiryTask(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-1879483341), (-1274987949));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Cultivation.CInquiryTask)(this)).InquiryTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.Cultivation.CInquiryTask)(this)).InquiryTextID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Multiply((-1698596379), (-1555418321))];
			array[0] = "{ TaskID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Cultivation.CInquiryTask)(this)).TaskID.ToString();
			array[2] = ",ScriptID:";
			array[3] = ((cfg.Cultivation.CInquiryTask)(this)).ScriptID.ToString();
			array[4] = ",InquiryTaskType:";
			array[5] = ((cfg.Cultivation.CInquiryTask)(this)).InquiryTaskType.ToString();
			array[6] = ",InquiryTextID:";
			array[7] = ((cfg.Cultivation.CInquiryTask)(this)).InquiryTextID.ToString();
			array[8] = ",Num:";
			array[9] = ((cfg.Cultivation.CInquiryTask)(this)).Num.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
