namespace cfg.item
{
	[Serializable]
	[Name("物品", 0)]
	public sealed class Item : cfg.unit.CUnit
	{
		[fsSerializeAs("desc")]
		[LubanName("desc")]
		private string __desc;

		[fsSerializeAs("icon")]
		[LubanName("icon")]
		private string __icon;

		public const int __ID__ = 2107285806;

		public string Desc
		{
			get
			{
				return __desc;
			}
			set
			{
				__desc = value;
			}
		}

		public string Icon
		{
			get
			{
				return __icon;
			}
			set
			{
				__icon = value;
			}
		}

		public Item(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.item.Item)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.item.Item)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.item.Item)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.item.Item)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static Item DeserializeItem(ByteBuf _buf)
		{
			return new Item(_buf);
		}

		public override int GetTypeId()
		{
			return 2107285806;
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
			array[10] = ",Name:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((cfg.unit.CUnit)(this)).Name;
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",Desc:";
			array[13] = ((cfg.item.Item)(this)).Desc;
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",Icon:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((cfg.item.Item)(this)).Icon;
			array[16] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.unit.CUnit)(this)).EditorName.ToString();
		}
	}
}
