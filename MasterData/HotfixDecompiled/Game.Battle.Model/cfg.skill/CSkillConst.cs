namespace cfg.skill
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSkillConst : BeanBase
	{
		[fsSerializeAs("player_fsm")]
		[LubanName("player_fsm")]
		private int __player_fsm;

		[fsSerializeAs("battle_item_fsm")]
		[LubanName("battle_item_fsm")]
		private int __battle_item_fsm;

		public const int __ID__ = 1996061720;

		public int PlayerFsm
		{
			get
			{
				return __player_fsm;
			}
			set
			{
				__player_fsm = value;
			}
		}

		public int BattleItemFsm
		{
			get
			{
				return __battle_item_fsm;
			}
			set
			{
				__battle_item_fsm = value;
			}
		}

		public CSkillConst(ByteBuf _buf)
		{
			((CSkillConst)(this)).PlayerFsm = (((ByteBuf)(_buf)).ReadInt());
			((CSkillConst)(this)).BattleItemFsm = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CSkillConst)(this)).PlayerFsm = (((ByteBuf)(_buf)).ReadInt());
			((CSkillConst)(this)).BattleItemFsm = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CSkillConst DeserializeCSkillConst(ByteBuf _buf)
		{
			return new CSkillConst(_buf);
		}

		public override int GetTypeId()
		{
			return 1996061720;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ PlayerFsm:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CSkillConst)(this)).PlayerFsm.ToString();
			array[2] = ",BattleItemFsm:";
			array[3] = ((CSkillConst)(this)).BattleItemFsm.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
