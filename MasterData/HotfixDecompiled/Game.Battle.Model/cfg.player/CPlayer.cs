namespace cfg.player
{
	[Serializable]
	[Name("玩家", 0)]
	public sealed class CPlayer : cfg.unit.CUnit
	{
		public const int __ID__ = 864371447;

		public CPlayer(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CPlayer DeserializeCPlayer(ByteBuf _buf)
		{
			return new CPlayer(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-652247087), (1472188487));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.unit.CUnit)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.unit.CUnit)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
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
			array[12] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.unit.CUnit)(this)).EditorName.ToString();
		}
	}
}
