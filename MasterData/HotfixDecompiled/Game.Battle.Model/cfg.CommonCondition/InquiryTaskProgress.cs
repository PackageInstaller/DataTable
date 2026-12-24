namespace cfg.CommonCondition
{
	[Serializable]
	[Name("完成前置调查任务数量", 0)]
	public sealed class InquiryTaskProgress : CultivationConditionBase
	{
		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("InquiryTaskFinishNum")]
		[LubanName("InquiryTaskFinishNum")]
		private int __InquiryTaskFinishNum;

		public const int __ID__ = -1991898501;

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

		public int InquiryTaskFinishNum
		{
			get
			{
				return __InquiryTaskFinishNum;
			}
			set
			{
				__InquiryTaskFinishNum = value;
			}
		}

		public InquiryTaskProgress(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.InquiryTaskProgress)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.InquiryTaskProgress)(this)).InquiryTaskFinishNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.InquiryTaskProgress)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.InquiryTaskProgress)(this)).InquiryTaskFinishNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public static InquiryTaskProgress DeserializeInquiryTaskProgress(ByteBuf _buf)
		{
			return new InquiryTaskProgress(_buf);
		}

		public override int GetTypeId()
		{
			return -1991898501;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonCondition.InquiryTaskProgress)(this)).ScriptID_Ref = (cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(_tables["Cultivation.TbCultivationScript"] as cfg.Cultivation.TbCultivationScript)).GetOrDefault((((cfg.CommonCondition.InquiryTaskProgress)(this)).ScriptID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ ScriptID:";
			array[1] = ((cfg.CommonCondition.InquiryTaskProgress)(this)).ScriptID.ToString();
			array[2] = ",InquiryTaskFinishNum:";
			array[3] = ((cfg.CommonCondition.InquiryTaskProgress)(this)).InquiryTaskFinishNum.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
