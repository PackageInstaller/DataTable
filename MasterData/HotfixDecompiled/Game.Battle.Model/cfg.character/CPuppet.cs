namespace cfg.character
{
	[Serializable]
	[Name("傀儡", 0)]
	public sealed class CPuppet : CBaseCharacter
	{
		public const int __ID__ = -1071178094;

		public CPuppet(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CPuppet DeserializeCPuppet(ByteBuf _buf)
		{
			return new CPuppet(_buf);
		}

		public override int GetTypeId()
		{
			return -1071178094;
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
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",EditorName:";
			array[5] = ((cfg.unit.CUnit)(this)).EditorName;
			array[6] = ",Prefab:";
			array[7] = ((cfg.unit.CUnit)(this)).Prefab;
			array[8] = ",Fsm:";
			array[9] = ((cfg.unit.CUnit)(this)).Fsm.ToString();
			array[10] = ",Name:";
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
