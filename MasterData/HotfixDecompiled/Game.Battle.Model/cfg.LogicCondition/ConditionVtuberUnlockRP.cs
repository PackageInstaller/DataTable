namespace cfg.LogicCondition
{
	[Serializable]
	[Name("判断Vtuber是否解锁RP", 0)]
	public sealed class ConditionVtuberUnlockRP : ConditionBase
	{
		[fsSerializeAs("IpID")]
		[LubanName("IpID")]
		private cfg.ip_character.IPCharacterEnum __IpID;

		[fsSerializeAs("MustUnlockRP")]
		[LubanName("MustUnlockRP")]
		private bool __MustUnlockRP;

		public const int __ID__ = 439688900;

		public cfg.ip_character.IPCharacterEnum IpID
		{
			get
			{
				return __IpID;
			}
			set
			{
				__IpID = value;
			}
		}

		public bool MustUnlockRP
		{
			get
			{
				return __MustUnlockRP;
			}
			set
			{
				__MustUnlockRP = value;
			}
		}

		public ConditionVtuberUnlockRP(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionVtuberUnlockRP)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionVtuberUnlockRP)(this)).MustUnlockRP = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionVtuberUnlockRP)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionVtuberUnlockRP)(this)).MustUnlockRP = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static ConditionVtuberUnlockRP DeserializeConditionVtuberUnlockRP(ByteBuf _buf)
		{
			return new ConditionVtuberUnlockRP(_buf);
		}

		public override int GetTypeId()
		{
			return 439688900;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.LogicCondition.ConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.LogicCondition.ConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ IpID:";
			array[1] = ((cfg.LogicCondition.ConditionVtuberUnlockRP)(this)).IpID.ToString();
			array[2] = ",MustUnlockRP:";
			array[3] = ((cfg.LogicCondition.ConditionVtuberUnlockRP)(this)).MustUnlockRP.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
