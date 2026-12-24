namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorFaceCombinAssetsTable : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("FileName")]
		[LubanName("FileName")]
		private string __FileName;

		[fsSerializeAs("Detail")]
		[LubanName("Detail")]
		private string __Detail;

		[fsSerializeAs("Personality")]
		[LubanName("Personality")]
		private string __Personality;

		[fsSerializeAs("Emotion")]
		[LubanName("Emotion")]
		private string __Emotion;

		[fsSerializeAs("IsReady")]
		[LubanName("IsReady")]
		private bool __IsReady;

		[fsSerializeAs("EyesAndBrowID")]
		[LubanName("EyesAndBrowID")]
		private int __EyesAndBrowID;

		[fsSerializeAs("MouthIdleID")]
		[LubanName("MouthIdleID")]
		private int __MouthIdleID;

		[fsSerializeAs("MouthTalkID")]
		[LubanName("MouthTalkID")]
		private int __MouthTalkID;

		[fsSerializeAs("StartWithCloseEyes")]
		[LubanName("StartWithCloseEyes")]
		private bool __StartWithCloseEyes;

		[fsSerializeAs("Sentiment")]
		[LubanName("Sentiment")]
		private string __Sentiment;

		public const int __ID__ = 961293841;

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

		public string FileName
		{
			get
			{
				return __FileName;
			}
			set
			{
				__FileName = value;
			}
		}

		public string Detail
		{
			get
			{
				return __Detail;
			}
			set
			{
				__Detail = value;
			}
		}

		public string Personality
		{
			get
			{
				return __Personality;
			}
			set
			{
				__Personality = value;
			}
		}

		public string Emotion
		{
			get
			{
				return __Emotion;
			}
			set
			{
				__Emotion = value;
			}
		}

		public bool IsReady
		{
			get
			{
				return __IsReady;
			}
			set
			{
				__IsReady = value;
			}
		}

		public int EyesAndBrowID
		{
			get
			{
				return __EyesAndBrowID;
			}
			set
			{
				__EyesAndBrowID = value;
			}
		}

		public int MouthIdleID
		{
			get
			{
				return __MouthIdleID;
			}
			set
			{
				__MouthIdleID = value;
			}
		}

		public int MouthTalkID
		{
			get
			{
				return __MouthTalkID;
			}
			set
			{
				__MouthTalkID = value;
			}
		}

		public bool StartWithCloseEyes
		{
			get
			{
				return __StartWithCloseEyes;
			}
			set
			{
				__StartWithCloseEyes = value;
			}
		}

		public string Sentiment
		{
			get
			{
				return __Sentiment;
			}
			set
			{
				__Sentiment = value;
			}
		}

		public CEditorFaceCombinAssetsTable(ByteBuf _buf)
		{
			((CEditorFaceCombinAssetsTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorFaceCombinAssetsTable)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceCombinAssetsTable)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceCombinAssetsTable)(this)).Personality = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceCombinAssetsTable)(this)).Emotion = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceCombinAssetsTable)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorFaceCombinAssetsTable)(this)).EyesAndBrowID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorFaceCombinAssetsTable)(this)).MouthIdleID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorFaceCombinAssetsTable)(this)).MouthTalkID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorFaceCombinAssetsTable)(this)).StartWithCloseEyes = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorFaceCombinAssetsTable)(this)).Sentiment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorFaceCombinAssetsTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorFaceCombinAssetsTable)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceCombinAssetsTable)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceCombinAssetsTable)(this)).Personality = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceCombinAssetsTable)(this)).Emotion = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceCombinAssetsTable)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorFaceCombinAssetsTable)(this)).EyesAndBrowID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorFaceCombinAssetsTable)(this)).MouthIdleID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorFaceCombinAssetsTable)(this)).MouthTalkID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorFaceCombinAssetsTable)(this)).StartWithCloseEyes = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorFaceCombinAssetsTable)(this)).Sentiment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CEditorFaceCombinAssetsTable DeserializeCEditorFaceCombinAssetsTable(ByteBuf _buf)
		{
			return new CEditorFaceCombinAssetsTable(_buf);
		}

		public override int GetTypeId()
		{
			return 961293841;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[23];
			array[0] = "{ ID:";
			array[1] = ((CEditorFaceCombinAssetsTable)(this)).ID.ToString();
			array[2] = ",FileName:";
			array[3] = ((CEditorFaceCombinAssetsTable)(this)).FileName;
			array[4] = ",Detail:";
			array[5] = ((CEditorFaceCombinAssetsTable)(this)).Detail;
			array[6] = ",Personality:";
			array[7] = ((CEditorFaceCombinAssetsTable)(this)).Personality;
			array[8] = ",Emotion:";
			array[9] = ((CEditorFaceCombinAssetsTable)(this)).Emotion;
			array[ExprUtility.Add((-201418147), (201418157))] = ",IsReady:";
			array[11] = ((CEditorFaceCombinAssetsTable)(this)).IsReady.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",EyesAndBrowID:";
			array[13] = ((CEditorFaceCombinAssetsTable)(this)).EyesAndBrowID.ToString();
			array[14] = ",MouthIdleID:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((CEditorFaceCombinAssetsTable)(this)).MouthIdleID.ToString();
			array[16] = ",MouthTalkID:";
			array[17] = ((CEditorFaceCombinAssetsTable)(this)).MouthTalkID.ToString();
			array[18] = ",StartWithCloseEyes:";
			array[19] = ((CEditorFaceCombinAssetsTable)(this)).StartWithCloseEyes.ToString();
			array[20] = ",Sentiment:";
			array[21] = ((CEditorFaceCombinAssetsTable)(this)).Sentiment;
			array[22] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEditorFaceCombinAssetsTable)(this)).FileName.ToString();
		}
	}
}
