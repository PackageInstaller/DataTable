namespace cfg.NewbieGuideConf
{
	[Serializable]
	public sealed class TutorialCard : BeanBase
	{
		[fsSerializeAs("Index")]
		[LubanName("Index")]
		private int __Index;

		[fsSerializeAs("TitleTextID")]
		[LubanName("TitleTextID")]
		private int __TitleTextID;

		[fsSerializeAs("DescriptionTextID")]
		[LubanName("DescriptionTextID")]
		private int __DescriptionTextID;

		[fsSerializeAs("ImagePath")]
		[LubanName("ImagePath")]
		private string __ImagePath;

		[fsSerializeAs("IconPath")]
		[LubanName("IconPath")]
		private string __IconPath;

		public const int __ID__ = -1697294406;

		public int Index
		{
			get
			{
				return __Index;
			}
			set
			{
				__Index = value;
			}
		}

		public int TitleTextID
		{
			get
			{
				return __TitleTextID;
			}
			set
			{
				__TitleTextID = value;
			}
		}

		public int DescriptionTextID
		{
			get
			{
				return __DescriptionTextID;
			}
			set
			{
				__DescriptionTextID = value;
			}
		}

		public string ImagePath
		{
			get
			{
				return __ImagePath;
			}
			set
			{
				__ImagePath = value;
			}
		}

		public string IconPath
		{
			get
			{
				return __IconPath;
			}
			set
			{
				__IconPath = value;
			}
		}

		public TutorialCard(ByteBuf _buf)
		{
			((TutorialCard)(this)).Index = (((ByteBuf)(_buf)).ReadInt());
			((TutorialCard)(this)).TitleTextID = (((ByteBuf)(_buf)).ReadInt());
			((TutorialCard)(this)).DescriptionTextID = (((ByteBuf)(_buf)).ReadInt());
			((TutorialCard)(this)).ImagePath = (string)(((ByteBuf)(_buf)).ReadString());
			((TutorialCard)(this)).IconPath = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((TutorialCard)(this)).Index = (((ByteBuf)(_buf)).ReadInt());
			((TutorialCard)(this)).TitleTextID = (((ByteBuf)(_buf)).ReadInt());
			((TutorialCard)(this)).DescriptionTextID = (((ByteBuf)(_buf)).ReadInt());
			((TutorialCard)(this)).ImagePath = (string)(((ByteBuf)(_buf)).ReadString());
			((TutorialCard)(this)).IconPath = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static TutorialCard DeserializeTutorialCard(ByteBuf _buf)
		{
			return new TutorialCard(_buf);
		}

		public override int GetTypeId()
		{
			return -1697294406;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Index:";
			array[1] = ((TutorialCard)(this)).Index.ToString();
			array[2] = ",TitleTextID:";
			array[3] = ((TutorialCard)(this)).TitleTextID.ToString();
			array[4] = ",DescriptionTextID:";
			array[5] = ((TutorialCard)(this)).DescriptionTextID.ToString();
			array[6] = ",ImagePath:";
			array[7] = ((TutorialCard)(this)).ImagePath;
			array[8] = ",IconPath:";
			array[9] = ((TutorialCard)(this)).IconPath;
			array[ExprUtility.Add((-201418147), (201418157))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((TutorialCard)(this)).DescriptionTextID.ToString();
		}
	}
}
