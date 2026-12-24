namespace cfg.PVPArena
{
	[Serializable]
	[Name("", 0)]
	public sealed class CRandomCellBox : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("weight")]
		[LubanName("weight")]
		private int __weight;

		[fsSerializeAs("cellbox_id")]
		[LubanName("cellbox_id")]
		private int __cellbox_id;

		[fsSerializeAs("award_id")]
		[LubanName("award_id")]
		private int __award_id;

		public const int __ID__ = 1845610292;

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public int Weight
		{
			get
			{
				return __weight;
			}
			set
			{
				__weight = value;
			}
		}

		public int CellboxId
		{
			get
			{
				return __cellbox_id;
			}
			set
			{
				__cellbox_id = value;
			}
		}

		public int AwardId
		{
			get
			{
				return __award_id;
			}
			set
			{
				__award_id = value;
			}
		}

		public CRandomCellBox(ByteBuf _buf)
		{
			((cfg.PVPArena.CRandomCellBox)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PVPArena.CRandomCellBox)(this)).Weight = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PVPArena.CRandomCellBox)(this)).CellboxId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PVPArena.CRandomCellBox)(this)).AwardId = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.PVPArena.CRandomCellBox)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PVPArena.CRandomCellBox)(this)).Weight = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PVPArena.CRandomCellBox)(this)).CellboxId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PVPArena.CRandomCellBox)(this)).AwardId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CRandomCellBox DeserializeCRandomCellBox(ByteBuf _buf)
		{
			return new CRandomCellBox(_buf);
		}

		public override int GetTypeId()
		{
			return 1845610292;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[1] = ((cfg.PVPArena.CRandomCellBox)(this)).Id.ToString();
			array[2] = ",Weight:";
			array[3] = ((cfg.PVPArena.CRandomCellBox)(this)).Weight.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",CellboxId:";
			array[5] = ((cfg.PVPArena.CRandomCellBox)(this)).CellboxId.ToString();
			array[6] = ",AwardId:";
			array[7] = ((cfg.PVPArena.CRandomCellBox)(this)).AwardId.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
