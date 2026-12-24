namespace cfg.CommonEffect
{
	[Serializable]
	[Name("雇佣兵", 0)]
	public sealed class GainMercenaryBeforeStart : CultivationEffectBase
	{
		[fsSerializeAs("ChessID")]
		[LubanName("ChessID")]
		private int __ChessID;

		[fsSerializeAs("Level")]
		[LubanName("Level")]
		private int __Level;

		[fsSerializeAs("MercenaryScriptID")]
		[LubanName("MercenaryScriptID")]
		private int __MercenaryScriptID;

		[fsSerializeAs("MessageID")]
		[LubanName("MessageID")]
		private int __MessageID;

		[fsSerializeAs("GoOutTextID")]
		[LubanName("GoOutTextID")]
		private int __GoOutTextID;

		public const int __ID__ = -523616834;

		public int ChessID
		{
			get
			{
				return __ChessID;
			}
			set
			{
				__ChessID = value;
			}
		}

		public cfg.Board.CChess ChessID_Ref { get; private set; }

		public int Level
		{
			get
			{
				return __Level;
			}
			set
			{
				__Level = value;
			}
		}

		public int MercenaryScriptID
		{
			get
			{
				return __MercenaryScriptID;
			}
			set
			{
				__MercenaryScriptID = value;
			}
		}

		public cfg.story.CTbStoryLogic MercenaryScriptID_Ref { get; private set; }

		public int MessageID
		{
			get
			{
				return __MessageID;
			}
			set
			{
				__MessageID = value;
			}
		}

		public cfg.story.CTbStoryLogic MessageID_Ref { get; private set; }

		public int GoOutTextID
		{
			get
			{
				return __GoOutTextID;
			}
			set
			{
				__GoOutTextID = value;
			}
		}

		public Text GoOutTextID_Ref { get; private set; }

		public GainMercenaryBeforeStart(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).ChessID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).MercenaryScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).MessageID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).GoOutTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).ChessID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).MercenaryScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).MessageID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).GoOutTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static GainMercenaryBeforeStart DeserializeGainMercenaryBeforeStart(ByteBuf _buf)
		{
			return new GainMercenaryBeforeStart(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((854486577), (-769371249));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).ChessID_Ref = (cfg.Board.CChess)(((cfg.Board.TbChess)(_tables["Board.TbChess"] as cfg.Board.TbChess)).GetOrDefault((((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).ChessID)));
			((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).MercenaryScriptID_Ref = (cfg.story.CTbStoryLogic)(((cfg.story.TbStoryLogic)(_tables["story.TbStoryLogic"] as cfg.story.TbStoryLogic)).GetOrDefault((((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).MercenaryScriptID)));
			((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).MessageID_Ref = (cfg.story.CTbStoryLogic)(((cfg.story.TbStoryLogic)(_tables["story.TbStoryLogic"] as cfg.story.TbStoryLogic)).GetOrDefault((((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).MessageID)));
			((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).GoOutTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).GoOutTextID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[0] = "{ ChessID:";
			array[1] = ((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).ChessID.ToString();
			array[2] = ",Level:";
			array[3] = ((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).Level.ToString();
			array[4] = ",MercenaryScriptID:";
			array[5] = ((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).MercenaryScriptID.ToString();
			array[6] = ",MessageID:";
			array[7] = ((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).MessageID.ToString();
			array[8] = ",GoOutTextID:";
			array[9] = ((cfg.CommonEffect.GainMercenaryBeforeStart)(this)).GoOutTextID.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
