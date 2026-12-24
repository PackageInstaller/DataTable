namespace cfg.character
{
	[Serializable]
	[Name("元件", 0)]
	public sealed class CBattleItem : CBaseCharacter
	{
		public const int __ID__ = -1871461047;

		public CBattleItem(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CBattleItem DeserializeCBattleItem(ByteBuf _buf)
		{
			return new CBattleItem(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((703004658), (-1181402437));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.character.CBaseCharacter)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.character.CBaseCharacter)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[17];
			array[0] = "{ Id:";
			array[1] = ((cfg.unit.CUnit)(this)).Id.ToString();
			array[2] = ",Tags:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.tag.ETagId>)(((cfg.unit.CUnit)(this)).Tags));
			array[4] = ",EditorName:";
			array[5] = ((cfg.unit.CUnit)(this)).EditorName;
			array[6] = ",Prefab:";
			array[7] = ((cfg.unit.CUnit)(this)).Prefab;
			array[8] = ",Fsm:";
			array[9] = ((cfg.unit.CUnit)(this)).Fsm.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",Name:";
			array[11] = ((cfg.unit.CUnit)(this)).Name;
			array[12] = ",Effect:";
			array[13] = ((cfg.character.CBaseCharacter)(this)).Effect;
			array[14] = ",ActionMap:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = StringUtil.CollectionToString((IDictionary<cfg.action.EActionType, int>)(((cfg.character.CBaseCharacter)(this)).ActionMap));
			array[16] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.unit.CUnit)(this)).EditorName.ToString();
		}
	}
}
