namespace cfg.CommonCondition
{
	[Serializable]
	[Name("剧本调查进度", 0)]
	public sealed class InquiryStoryProgress : CultivationConditionBase
	{
		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("InquiryStoryFinishNum")]
		[LubanName("InquiryStoryFinishNum")]
		private int __InquiryStoryFinishNum;

		public const int __ID__ = 1013500857;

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

		public cfg.Cultivation.CCultivationScript ScriptID_Ref { get; private set; }

		public int InquiryStoryFinishNum
		{
			get
			{
				return __InquiryStoryFinishNum;
			}
			set
			{
				__InquiryStoryFinishNum = value;
			}
		}

		public InquiryStoryProgress(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.InquiryStoryProgress)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.InquiryStoryProgress)(this)).InquiryStoryFinishNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.InquiryStoryProgress)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.InquiryStoryProgress)(this)).InquiryStoryFinishNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public static InquiryStoryProgress DeserializeInquiryStoryProgress(ByteBuf _buf)
		{
			return new InquiryStoryProgress(_buf);
		}

		public override int GetTypeId()
		{
			return 1013500857;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonCondition.InquiryStoryProgress)(this)).ScriptID_Ref = (cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(_tables["Cultivation.TbCultivationScript"] as cfg.Cultivation.TbCultivationScript)).GetOrDefault((((cfg.CommonCondition.InquiryStoryProgress)(this)).ScriptID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ScriptID:";
			array[1] = ((cfg.CommonCondition.InquiryStoryProgress)(this)).ScriptID.ToString();
			array[2] = ",InquiryStoryFinishNum:";
			array[3] = ((cfg.CommonCondition.InquiryStoryProgress)(this)).InquiryStoryFinishNum.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
