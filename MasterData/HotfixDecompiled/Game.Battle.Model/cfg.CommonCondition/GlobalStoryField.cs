namespace cfg.CommonCondition
{
	[Serializable]
	[Name("全局变量值", 0)]
	public sealed class GlobalStoryField : CultivationStatusConditionBase
	{
		[fsSerializeAs("FieldName")]
		[LubanName("FieldName")]
		private cfg.dialogue.GlobalStoryFieldType __FieldName;

		[fsSerializeAs("Min")]
		[LubanName("Min")]
		private int __Min;

		[fsSerializeAs("Max")]
		[LubanName("Max")]
		private int __Max;

		public const int __ID__ = -156166138;

		public cfg.dialogue.GlobalStoryFieldType FieldName
		{
			get
			{
				return __FieldName;
			}
			set
			{
				__FieldName = value;
			}
		}

		public int Min
		{
			get
			{
				return __Min;
			}
			set
			{
				__Min = value;
			}
		}

		public int Max
		{
			get
			{
				return __Max;
			}
			set
			{
				__Max = value;
			}
		}

		public GlobalStoryField(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.GlobalStoryField)(this)).FieldName = (cfg.dialogue.GlobalStoryFieldType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.GlobalStoryField)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.GlobalStoryField)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.GlobalStoryField)(this)).FieldName = (cfg.dialogue.GlobalStoryFieldType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.GlobalStoryField)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.GlobalStoryField)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
		}

		public static GlobalStoryField DeserializeGlobalStoryField(ByteBuf _buf)
		{
			return new GlobalStoryField(_buf);
		}

		public override int GetTypeId()
		{
			return -156166138;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ FieldName:";
			array[1] = ((cfg.CommonCondition.GlobalStoryField)(this)).FieldName.ToString();
			array[2] = ",Min:";
			array[3] = ((cfg.CommonCondition.GlobalStoryField)(this)).Min.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Max:";
			array[5] = ((cfg.CommonCondition.GlobalStoryField)(this)).Max.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.CommonCondition.GlobalStoryField)(this)).FieldName.ToString();
		}
	}
}
