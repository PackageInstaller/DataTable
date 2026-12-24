namespace cfg.CommonEffect
{
	[Serializable]
	[Name("修改角色日程属性", 0)]
	public sealed class ModifyScheduleCharacterAttr : CultivationEffectBase
	{
		[fsSerializeAs("AttributeType")]
		[LubanName("AttributeType")]
		private cfg.Cultivation.EAttributeType __AttributeType;

		public const int __ID__ = 328513335;

		public cfg.Cultivation.EAttributeType AttributeType
		{
			get
			{
				return __AttributeType;
			}
			set
			{
				__AttributeType = value;
			}
		}

		public ModifyScheduleCharacterAttr(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.ModifyScheduleCharacterAttr)(this)).AttributeType = (cfg.Cultivation.EAttributeType)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ModifyScheduleCharacterAttr)(this)).AttributeType = (cfg.Cultivation.EAttributeType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static ModifyScheduleCharacterAttr DeserializeModifyScheduleCharacterAttr(ByteBuf _buf)
		{
			return new ModifyScheduleCharacterAttr(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((1998699793), (819646407));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ AttributeType:" + ((cfg.CommonEffect.ModifyScheduleCharacterAttr)(this)).AttributeType.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
