namespace cfg.Cultivation
{
	[Serializable]
	public sealed class ScriptDifficultyItem : BeanBase
	{
		[fsSerializeAs("Difficulty")]
		[LubanName("Difficulty")]
		private int __Difficulty;

		[fsSerializeAs("CommissionDuration")]
		[LubanName("CommissionDuration")]
		private int __CommissionDuration;

		[fsSerializeAs("MemoryCardPointThreshold")]
		[LubanName("MemoryCardPointThreshold")]
		private int __MemoryCardPointThreshold;

		[fsSerializeAs("AdditionTimes")]
		[LubanName("AdditionTimes")]
		private int __AdditionTimes;

		[fsSerializeAs("points")]
		[LubanName("points")]
		private int __points;

		[fsSerializeAs("ScoreMatchPassThreshold")]
		[LubanName("ScoreMatchPassThreshold")]
		private int __ScoreMatchPassThreshold;

		[fsSerializeAs("fans")]
		[LubanName("fans")]
		private int __fans;

		[fsSerializeAs("ShopLevel")]
		[LubanName("ShopLevel")]
		private int __ShopLevel;

		[fsSerializeAs("Txt_Content")]
		[LubanName("Txt_Content")]
		private int __Txt_Content;

		[fsSerializeAs("Txt_Tips")]
		[LubanName("Txt_Tips")]
		private int __Txt_Tips;

		[fsSerializeAs("Txt_PopupTips")]
		[LubanName("Txt_PopupTips")]
		private int __Txt_PopupTips;

		[fsSerializeAs("LockScheduleID")]
		[LubanName("LockScheduleID")]
		private int __LockScheduleID;

		[fsSerializeAs("LockTextID")]
		[LubanName("LockTextID")]
		private int __LockTextID;

		public const int __ID__ = -1767485927;

		public int Difficulty
		{
			get
			{
				return __Difficulty;
			}
			set
			{
				__Difficulty = value;
			}
		}

		public int CommissionDuration
		{
			get
			{
				return __CommissionDuration;
			}
			set
			{
				__CommissionDuration = value;
			}
		}

		public int MemoryCardPointThreshold
		{
			get
			{
				return __MemoryCardPointThreshold;
			}
			set
			{
				__MemoryCardPointThreshold = value;
			}
		}

		public int AdditionTimes
		{
			get
			{
				return __AdditionTimes;
			}
			set
			{
				__AdditionTimes = value;
			}
		}

		public int Points
		{
			get
			{
				return __points;
			}
			set
			{
				__points = value;
			}
		}

		public int ScoreMatchPassThreshold
		{
			get
			{
				return __ScoreMatchPassThreshold;
			}
			set
			{
				__ScoreMatchPassThreshold = value;
			}
		}

		public int Fans
		{
			get
			{
				return __fans;
			}
			set
			{
				__fans = value;
			}
		}

		public int ShopLevel
		{
			get
			{
				return __ShopLevel;
			}
			set
			{
				__ShopLevel = value;
			}
		}

		public int TxtContent
		{
			get
			{
				return __Txt_Content;
			}
			set
			{
				__Txt_Content = value;
			}
		}

		public Text TxtContent_Ref { get; private set; }

		public int TxtTips
		{
			get
			{
				return __Txt_Tips;
			}
			set
			{
				__Txt_Tips = value;
			}
		}

		public Text TxtTips_Ref { get; private set; }

		public int TxtPopupTips
		{
			get
			{
				return __Txt_PopupTips;
			}
			set
			{
				__Txt_PopupTips = value;
			}
		}

		public Text TxtPopupTips_Ref { get; private set; }

		public int LockScheduleID
		{
			get
			{
				return __LockScheduleID;
			}
			set
			{
				__LockScheduleID = value;
			}
		}

		public CCultivationSchedule LockScheduleID_Ref { get; private set; }

		public int LockTextID
		{
			get
			{
				return __LockTextID;
			}
			set
			{
				__LockTextID = value;
			}
		}

		public Text LockTextID_Ref { get; private set; }

		public ScriptDifficultyItem(ByteBuf _buf)
		{
			((cfg.Cultivation.ScriptDifficultyItem)(this)).Difficulty = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).CommissionDuration = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).MemoryCardPointThreshold = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).AdditionTimes = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).Points = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).ScoreMatchPassThreshold = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).Fans = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).ShopLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).TxtContent = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).TxtTips = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).TxtPopupTips = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).LockScheduleID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).LockTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.ScriptDifficultyItem)(this)).Difficulty = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).CommissionDuration = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).MemoryCardPointThreshold = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).AdditionTimes = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).Points = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).ScoreMatchPassThreshold = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).Fans = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).ShopLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).TxtContent = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).TxtTips = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).TxtPopupTips = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).LockScheduleID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptDifficultyItem)(this)).LockTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ScriptDifficultyItem DeserializeScriptDifficultyItem(ByteBuf _buf)
		{
			return new ScriptDifficultyItem(_buf);
		}

		public override int GetTypeId()
		{
			return -1767485927;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Cultivation.ScriptDifficultyItem)(this)).TxtContent_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.Cultivation.ScriptDifficultyItem)(this)).TxtContent)));
			((cfg.Cultivation.ScriptDifficultyItem)(this)).TxtTips_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.Cultivation.ScriptDifficultyItem)(this)).TxtTips)));
			((cfg.Cultivation.ScriptDifficultyItem)(this)).TxtPopupTips_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.Cultivation.ScriptDifficultyItem)(this)).TxtPopupTips)));
			((cfg.Cultivation.ScriptDifficultyItem)(this)).LockScheduleID_Ref = (cfg.Cultivation.CCultivationSchedule)(((cfg.Cultivation.TbCultivationSchedule)(_tables["Cultivation.TbCultivationSchedule"] as TbCultivationSchedule)).GetOrDefault((((cfg.Cultivation.ScriptDifficultyItem)(this)).LockScheduleID)));
			((cfg.Cultivation.ScriptDifficultyItem)(this)).LockTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.Cultivation.ScriptDifficultyItem)(this)).LockTextID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[0x663CB294 ^ 1715253903];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Difficulty:";
			array[1] = ((cfg.Cultivation.ScriptDifficultyItem)(this)).Difficulty.ToString();
			array[2] = ",CommissionDuration:";
			array[3] = ((cfg.Cultivation.ScriptDifficultyItem)(this)).CommissionDuration.ToString();
			array[4] = ",MemoryCardPointThreshold:";
			array[5] = ((cfg.Cultivation.ScriptDifficultyItem)(this)).MemoryCardPointThreshold.ToString();
			array[6] = ",AdditionTimes:";
			array[7] = ((cfg.Cultivation.ScriptDifficultyItem)(this)).AdditionTimes.ToString();
			array[8] = ",Points:";
			array[9] = ((cfg.Cultivation.ScriptDifficultyItem)(this)).Points.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",ScoreMatchPassThreshold:";
			array[11] = ((cfg.Cultivation.ScriptDifficultyItem)(this)).ScoreMatchPassThreshold.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",Fans:";
			array[13] = ((cfg.Cultivation.ScriptDifficultyItem)(this)).Fans.ToString();
			array[14] = ",ShopLevel:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((cfg.Cultivation.ScriptDifficultyItem)(this)).ShopLevel.ToString();
			array[16] = ",TxtContent:";
			array[17] = ((cfg.Cultivation.ScriptDifficultyItem)(this)).TxtContent.ToString();
			array[18] = ",TxtTips:";
			array[19] = ((cfg.Cultivation.ScriptDifficultyItem)(this)).TxtTips.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",TxtPopupTips:";
			array[21] = ((cfg.Cultivation.ScriptDifficultyItem)(this)).TxtPopupTips.ToString();
			array[22] = ",LockScheduleID:";
			array[23] = ((cfg.Cultivation.ScriptDifficultyItem)(this)).LockScheduleID.ToString();
			array[ExprUtility.Xor((-1461353317), (-1461353341))] = ",LockTextID:";
			array[25] = ((cfg.Cultivation.ScriptDifficultyItem)(this)).LockTextID.ToString();
			array[26] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
