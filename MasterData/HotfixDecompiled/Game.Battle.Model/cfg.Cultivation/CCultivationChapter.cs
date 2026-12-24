namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationChapter : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Order")]
		[LubanName("Order")]
		private int __Order;

		[fsSerializeAs("CultivationScriptID")]
		[LubanName("CultivationScriptID")]
		private int __CultivationScriptID;

		[fsSerializeAs("StoryScriptID")]
		[LubanName("StoryScriptID")]
		private int __StoryScriptID;

		[fsSerializeAs("NameTextID")]
		[LubanName("NameTextID")]
		private int __NameTextID;

		public const int __ID__ = 1800384514;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public int Order
		{
			get
			{
				return __Order;
			}
			set
			{
				__Order = value;
			}
		}

		public int CultivationScriptID
		{
			get
			{
				return __CultivationScriptID;
			}
			set
			{
				__CultivationScriptID = value;
			}
		}

		public CCultivationScript CultivationScriptID_Ref { get; private set; }

		public int StoryScriptID
		{
			get
			{
				return __StoryScriptID;
			}
			set
			{
				__StoryScriptID = value;
			}
		}

		public CCultivationScript StoryScriptID_Ref { get; private set; }

		public int NameTextID
		{
			get
			{
				return __NameTextID;
			}
			set
			{
				__NameTextID = value;
			}
		}

		public Text NameTextID_Ref { get; private set; }

		public CCultivationChapter(ByteBuf _buf)
		{
			((cfg.Cultivation.CCultivationChapter)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationChapter)(this)).Order = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationChapter)(this)).CultivationScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationChapter)(this)).StoryScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationChapter)(this)).NameTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.CCultivationChapter)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationChapter)(this)).Order = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationChapter)(this)).CultivationScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationChapter)(this)).StoryScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationChapter)(this)).NameTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CCultivationChapter DeserializeCCultivationChapter(ByteBuf _buf)
		{
			return new CCultivationChapter(_buf);
		}

		public override int GetTypeId()
		{
			return 1800384514;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Cultivation.CCultivationChapter)(this)).CultivationScriptID_Ref = (cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(_tables["Cultivation.TbCultivationScript"] as TbCultivationScript)).GetOrDefault((((cfg.Cultivation.CCultivationChapter)(this)).CultivationScriptID)));
			((cfg.Cultivation.CCultivationChapter)(this)).StoryScriptID_Ref = (cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(_tables["Cultivation.TbCultivationScript"] as TbCultivationScript)).GetOrDefault((((cfg.Cultivation.CCultivationChapter)(this)).StoryScriptID)));
			((cfg.Cultivation.CCultivationChapter)(this)).NameTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.Cultivation.CCultivationChapter)(this)).NameTextID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[0] = "{ ID:";
			array[1] = ((cfg.Cultivation.CCultivationChapter)(this)).ID.ToString();
			array[2] = ",Order:";
			array[3] = ((cfg.Cultivation.CCultivationChapter)(this)).Order.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",CultivationScriptID:";
			array[5] = ((cfg.Cultivation.CCultivationChapter)(this)).CultivationScriptID.ToString();
			array[6] = ",StoryScriptID:";
			array[7] = ((cfg.Cultivation.CCultivationChapter)(this)).StoryScriptID.ToString();
			array[8] = ",NameTextID:";
			array[9] = ((cfg.Cultivation.CCultivationChapter)(this)).NameTextID.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Cultivation.CCultivationChapter)(this)).NameTextID.ToString();
		}
	}
}
