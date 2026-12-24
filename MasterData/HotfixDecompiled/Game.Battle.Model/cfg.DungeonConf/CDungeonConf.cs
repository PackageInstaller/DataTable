namespace cfg.DungeonConf
{
	[Serializable]
	[Name("", 0)]
	public sealed class CDungeonConf : BeanBase
	{
		[fsSerializeAs("DungeonID")]
		[LubanName("DungeonID")]
		private int __DungeonID;

		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private EDungeonType __Type;

		[fsSerializeAs("LevelID")]
		[LubanName("LevelID")]
		private int __LevelID;

		[fsSerializeAs("Enemy")]
		[LubanName("Enemy")]
		private int __Enemy;

		[fsSerializeAs("Explosion")]
		[LubanName("Explosion")]
		private int __Explosion;

		[fsSerializeAs("IntervalCommentary")]
		[LubanName("IntervalCommentary")]
		private int __IntervalCommentary;

		[fsSerializeAs("FinishType")]
		[LubanName("FinishType")]
		private EBattleFinishType __FinishType;

		public const int __ID__ = 2023836619;

		public int DungeonID
		{
			get
			{
				return __DungeonID;
			}
			set
			{
				__DungeonID = value;
			}
		}

		public EDungeonType Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public int LevelID
		{
			get
			{
				return __LevelID;
			}
			set
			{
				__LevelID = value;
			}
		}

		public int Enemy
		{
			get
			{
				return __Enemy;
			}
			set
			{
				__Enemy = value;
			}
		}

		public int Explosion
		{
			get
			{
				return __Explosion;
			}
			set
			{
				__Explosion = value;
			}
		}

		public int IntervalCommentary
		{
			get
			{
				return __IntervalCommentary;
			}
			set
			{
				__IntervalCommentary = value;
			}
		}

		public EBattleFinishType FinishType
		{
			get
			{
				return __FinishType;
			}
			set
			{
				__FinishType = value;
			}
		}

		public CDungeonConf(ByteBuf _buf)
		{
			((cfg.DungeonConf.CDungeonConf)(this)).DungeonID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.DungeonConf.CDungeonConf)(this)).Type = (cfg.DungeonConf.EDungeonType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.DungeonConf.CDungeonConf)(this)).LevelID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.DungeonConf.CDungeonConf)(this)).Enemy = (((ByteBuf)(_buf)).ReadInt());
			((cfg.DungeonConf.CDungeonConf)(this)).Explosion = (((ByteBuf)(_buf)).ReadInt());
			((cfg.DungeonConf.CDungeonConf)(this)).IntervalCommentary = (((ByteBuf)(_buf)).ReadInt());
			((cfg.DungeonConf.CDungeonConf)(this)).FinishType = (cfg.DungeonConf.EBattleFinishType)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.DungeonConf.CDungeonConf)(this)).DungeonID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.DungeonConf.CDungeonConf)(this)).Type = (cfg.DungeonConf.EDungeonType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.DungeonConf.CDungeonConf)(this)).LevelID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.DungeonConf.CDungeonConf)(this)).Enemy = (((ByteBuf)(_buf)).ReadInt());
			((cfg.DungeonConf.CDungeonConf)(this)).Explosion = (((ByteBuf)(_buf)).ReadInt());
			((cfg.DungeonConf.CDungeonConf)(this)).IntervalCommentary = (((ByteBuf)(_buf)).ReadInt());
			((cfg.DungeonConf.CDungeonConf)(this)).FinishType = (cfg.DungeonConf.EBattleFinishType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CDungeonConf DeserializeCDungeonConf(ByteBuf _buf)
		{
			return new CDungeonConf(_buf);
		}

		public override int GetTypeId()
		{
			return 2023836619;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[0] = "{ DungeonID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.DungeonConf.CDungeonConf)(this)).DungeonID.ToString();
			array[2] = ",Type:";
			array[3] = ((cfg.DungeonConf.CDungeonConf)(this)).Type.ToString();
			array[4] = ",LevelID:";
			array[5] = ((cfg.DungeonConf.CDungeonConf)(this)).LevelID.ToString();
			array[6] = ",Enemy:";
			array[7] = ((cfg.DungeonConf.CDungeonConf)(this)).Enemy.ToString();
			array[8] = ",Explosion:";
			array[9] = ((cfg.DungeonConf.CDungeonConf)(this)).Explosion.ToString();
			array[10] = ",IntervalCommentary:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((cfg.DungeonConf.CDungeonConf)(this)).IntervalCommentary.ToString();
			array[12] = ",FinishType:";
			array[13] = ((cfg.DungeonConf.CDungeonConf)(this)).FinishType.ToString();
			array[14] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
