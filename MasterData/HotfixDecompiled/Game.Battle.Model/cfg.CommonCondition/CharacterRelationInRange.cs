namespace cfg.CommonCondition
{
	[Serializable]
	[Name("指定队友关系值在区间内", 0)]
	public sealed class CharacterRelationInRange : CultivationStatusConditionBase
	{
		[fsSerializeAs("Min")]
		[LubanName("Min")]
		private int __Min;

		[fsSerializeAs("Max")]
		[LubanName("Max")]
		private int __Max;

		[fsSerializeAs("IpId")]
		[LubanName("IpId")]
		private cfg.ip_character.IPCharacterEnum __IpId;

		public const int __ID__ = -215565295;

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

		public cfg.ip_character.IPCharacterEnum IpId
		{
			get
			{
				return __IpId;
			}
			set
			{
				__IpId = value;
			}
		}

		public CharacterRelationInRange(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CharacterRelationInRange)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CharacterRelationInRange)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CharacterRelationInRange)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CharacterRelationInRange)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CharacterRelationInRange)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CharacterRelationInRange)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CharacterRelationInRange DeserializeCharacterRelationInRange(ByteBuf _buf)
		{
			return new CharacterRelationInRange(_buf);
		}

		public override int GetTypeId()
		{
			return -215565295;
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
			array[0] = "{ Min:";
			array[1] = ((cfg.CommonCondition.CharacterRelationInRange)(this)).Min.ToString();
			array[2] = ",Max:";
			array[3] = ((cfg.CommonCondition.CharacterRelationInRange)(this)).Max.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",IpId:";
			array[5] = ((cfg.CommonCondition.CharacterRelationInRange)(this)).IpId.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
