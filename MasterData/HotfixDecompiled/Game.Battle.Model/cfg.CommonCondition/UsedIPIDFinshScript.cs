namespace cfg.CommonCondition
{
	[Serializable]
	[Name("角色数量", 0)]
	public sealed class UsedIPIDFinshScript : CultivationConditionBase
	{
		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("IpidNum")]
		[LubanName("IpidNum")]
		private int __IpidNum;

		public const int __ID__ = 1132667278;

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

		public int IpidNum
		{
			get
			{
				return __IpidNum;
			}
			set
			{
				__IpidNum = value;
			}
		}

		public UsedIPIDFinshScript(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.UsedIPIDFinshScript)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.UsedIPIDFinshScript)(this)).IpidNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.UsedIPIDFinshScript)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.UsedIPIDFinshScript)(this)).IpidNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public static UsedIPIDFinshScript DeserializeUsedIPIDFinshScript(ByteBuf _buf)
		{
			return new UsedIPIDFinshScript(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-830666143), (-857933746));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonCondition.UsedIPIDFinshScript)(this)).ScriptID_Ref = (cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(_tables["Cultivation.TbCultivationScript"] as cfg.Cultivation.TbCultivationScript)).GetOrDefault((((cfg.CommonCondition.UsedIPIDFinshScript)(this)).ScriptID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ScriptID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonCondition.UsedIPIDFinshScript)(this)).ScriptID.ToString();
			array[2] = ",IpidNum:";
			array[3] = ((cfg.CommonCondition.UsedIPIDFinshScript)(this)).IpidNum.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
