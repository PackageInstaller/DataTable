namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorBodyAssetsTable : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("StoryIndex")]
		[LubanName("StoryIndex")]
		private int __StoryIndex;

		[fsSerializeAs("Header")]
		[LubanName("Header")]
		private string __Header;

		[fsSerializeAs("FileName")]
		[LubanName("FileName")]
		private string __FileName;

		[fsSerializeAs("StandardFileName")]
		[LubanName("StandardFileName")]
		private string __StandardFileName;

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

		[fsSerializeAs("IsLoop")]
		[LubanName("IsLoop")]
		private bool __IsLoop;

		[fsSerializeAs("Posture")]
		[LubanName("Posture")]
		private string __Posture;

		[fsSerializeAs("HasBodyRotate")]
		[LubanName("HasBodyRotate")]
		private bool __HasBodyRotate;

		[fsSerializeAs("HasBodyMove")]
		[LubanName("HasBodyMove")]
		private bool __HasBodyMove;

		[fsSerializeAs("PlayRate")]
		[LubanName("PlayRate")]
		private bool __PlayRate;

		[fsSerializeAs("HasPostureChange")]
		[LubanName("HasPostureChange")]
		private bool __HasPostureChange;

		[fsSerializeAs("CanMirror")]
		[LubanName("CanMirror")]
		private bool __CanMirror;

		[fsSerializeAs("EndPoseTouchTwoHand")]
		[LubanName("EndPoseTouchTwoHand")]
		private bool __EndPoseTouchTwoHand;

		[fsSerializeAs("EndPoseTouthRHandWithLArm")]
		[LubanName("EndPoseTouthRHandWithLArm")]
		private bool __EndPoseTouthRHandWithLArm;

		[fsSerializeAs("EndPoseTouthRHandWithBody")]
		[LubanName("EndPoseTouthRHandWithBody")]
		private bool __EndPoseTouthRHandWithBody;

		[fsSerializeAs("EndPoseTouthLHandWithRArm")]
		[LubanName("EndPoseTouthLHandWithRArm")]
		private bool __EndPoseTouthLHandWithRArm;

		[fsSerializeAs("EndPoseTouthLHandWithBody")]
		[LubanName("EndPoseTouthLHandWithBody")]
		private bool __EndPoseTouthLHandWithBody;

		[fsSerializeAs("UpperBodySignificantMovement")]
		[LubanName("UpperBodySignificantMovement")]
		private bool __UpperBodySignificantMovement;

		[fsSerializeAs("UpperBodyFastMovement")]
		[LubanName("UpperBodyFastMovement")]
		private bool __UpperBodyFastMovement;

		[fsSerializeAs("LowerBodyMovement")]
		[LubanName("LowerBodyMovement")]
		private bool __LowerBodyMovement;

		[fsSerializeAs("Avatar")]
		[LubanName("Avatar")]
		private string __Avatar;

		public const int __ID__ = -51221902;

		public string FinalFileName
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((CEditorBodyAssetsTable)(this)).StandardFileName;
					case 1:
						return ((CEditorBodyAssetsTable)(this)).FileName;
					}
					num = ((!string.IsNullOrEmpty(((CEditorBodyAssetsTable)(this)).StandardFileName)) ? 0 : 1);
				}
			}
		}

		public string PreviewName
		{
			get
			{
				object[] array = new object[4];
				array[0] = ((CEditorBodyAssetsTable)(this)).ID;
				array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CEditorBodyAssetsTable)(this)).Header;
				array[2] = ((CEditorBodyAssetsTable)(this)).Detail;
				array[3] = ((CEditorBodyAssetsTable)(this)).FinalFileName;
				return string.Format("{0}|{1}|{2} [{3}]", array);
			}
		}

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

		public int StoryID
		{
			get
			{
				return __StoryID;
			}
			set
			{
				__StoryID = value;
			}
		}

		public int StoryIndex
		{
			get
			{
				return __StoryIndex;
			}
			set
			{
				__StoryIndex = value;
			}
		}

		public string Header
		{
			get
			{
				return __Header;
			}
			set
			{
				__Header = value;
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

		public string StandardFileName
		{
			get
			{
				return __StandardFileName;
			}
			set
			{
				__StandardFileName = value;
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

		public bool IsLoop
		{
			get
			{
				return __IsLoop;
			}
			set
			{
				__IsLoop = value;
			}
		}

		public string Posture
		{
			get
			{
				return __Posture;
			}
			set
			{
				__Posture = value;
			}
		}

		public bool HasBodyRotate
		{
			get
			{
				return __HasBodyRotate;
			}
			set
			{
				__HasBodyRotate = value;
			}
		}

		public bool HasBodyMove
		{
			get
			{
				return __HasBodyMove;
			}
			set
			{
				__HasBodyMove = value;
			}
		}

		public bool PlayRate
		{
			get
			{
				return __PlayRate;
			}
			set
			{
				__PlayRate = value;
			}
		}

		public bool HasPostureChange
		{
			get
			{
				return __HasPostureChange;
			}
			set
			{
				__HasPostureChange = value;
			}
		}

		public bool CanMirror
		{
			get
			{
				return __CanMirror;
			}
			set
			{
				__CanMirror = value;
			}
		}

		public bool EndPoseTouchTwoHand
		{
			get
			{
				return __EndPoseTouchTwoHand;
			}
			set
			{
				__EndPoseTouchTwoHand = value;
			}
		}

		public bool EndPoseTouthRHandWithLArm
		{
			get
			{
				return __EndPoseTouthRHandWithLArm;
			}
			set
			{
				__EndPoseTouthRHandWithLArm = value;
			}
		}

		public bool EndPoseTouthRHandWithBody
		{
			get
			{
				return __EndPoseTouthRHandWithBody;
			}
			set
			{
				__EndPoseTouthRHandWithBody = value;
			}
		}

		public bool EndPoseTouthLHandWithRArm
		{
			get
			{
				return __EndPoseTouthLHandWithRArm;
			}
			set
			{
				__EndPoseTouthLHandWithRArm = value;
			}
		}

		public bool EndPoseTouthLHandWithBody
		{
			get
			{
				return __EndPoseTouthLHandWithBody;
			}
			set
			{
				__EndPoseTouthLHandWithBody = value;
			}
		}

		public bool UpperBodySignificantMovement
		{
			get
			{
				return __UpperBodySignificantMovement;
			}
			set
			{
				__UpperBodySignificantMovement = value;
			}
		}

		public bool UpperBodyFastMovement
		{
			get
			{
				return __UpperBodyFastMovement;
			}
			set
			{
				__UpperBodyFastMovement = value;
			}
		}

		public bool LowerBodyMovement
		{
			get
			{
				return __LowerBodyMovement;
			}
			set
			{
				__LowerBodyMovement = value;
			}
		}

		public string Avatar
		{
			get
			{
				return __Avatar;
			}
			set
			{
				__Avatar = value;
			}
		}

		public CEditorBodyAssetsTable(ByteBuf _buf)
		{
			((CEditorBodyAssetsTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyAssetsTable)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyAssetsTable)(this)).StoryIndex = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyAssetsTable)(this)).Header = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyAssetsTable)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyAssetsTable)(this)).StandardFileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyAssetsTable)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyAssetsTable)(this)).Personality = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyAssetsTable)(this)).Emotion = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyAssetsTable)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).IsLoop = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).Posture = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyAssetsTable)(this)).HasBodyRotate = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).HasBodyMove = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).PlayRate = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).HasPostureChange = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).CanMirror = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).EndPoseTouchTwoHand = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).EndPoseTouthRHandWithLArm = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).EndPoseTouthRHandWithBody = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).EndPoseTouthLHandWithRArm = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).EndPoseTouthLHandWithBody = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).UpperBodySignificantMovement = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).UpperBodyFastMovement = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).LowerBodyMovement = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).Avatar = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorBodyAssetsTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyAssetsTable)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyAssetsTable)(this)).StoryIndex = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyAssetsTable)(this)).Header = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyAssetsTable)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyAssetsTable)(this)).StandardFileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyAssetsTable)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyAssetsTable)(this)).Personality = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyAssetsTable)(this)).Emotion = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyAssetsTable)(this)).IsReady = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).IsLoop = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).Posture = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyAssetsTable)(this)).HasBodyRotate = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).HasBodyMove = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).PlayRate = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).HasPostureChange = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).CanMirror = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).EndPoseTouchTwoHand = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).EndPoseTouthRHandWithLArm = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).EndPoseTouthRHandWithBody = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).EndPoseTouthLHandWithRArm = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).EndPoseTouthLHandWithBody = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).UpperBodySignificantMovement = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).UpperBodyFastMovement = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).LowerBodyMovement = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CEditorBodyAssetsTable)(this)).Avatar = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CEditorBodyAssetsTable DeserializeCEditorBodyAssetsTable(ByteBuf _buf)
		{
			return new CEditorBodyAssetsTable(_buf);
		}

		public override int GetTypeId()
		{
			return -51221902;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Xor((-913963586), (-913963637))];
			array[0] = "{ ID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CEditorBodyAssetsTable)(this)).ID.ToString();
			array[2] = ",StoryID:";
			array[3] = ((CEditorBodyAssetsTable)(this)).StoryID.ToString();
			array[4] = ",StoryIndex:";
			array[5] = ((CEditorBodyAssetsTable)(this)).StoryIndex.ToString();
			array[6] = ",Header:";
			array[7] = ((CEditorBodyAssetsTable)(this)).Header;
			array[8] = ",FileName:";
			array[9] = ((CEditorBodyAssetsTable)(this)).FileName;
			array[10] = ",StandardFileName:";
			array[11] = ((CEditorBodyAssetsTable)(this)).StandardFileName;
			array[12] = ",Detail:";
			array[13] = ((CEditorBodyAssetsTable)(this)).Detail;
			array[14] = ",Personality:";
			array[0x7FE0CA88 ^ 2145438343] = ((CEditorBodyAssetsTable)(this)).Personality;
			array[16] = ",Emotion:";
			array[17] = ((CEditorBodyAssetsTable)(this)).Emotion;
			array[18] = ",IsReady:";
			array[ExprUtility.Add((-603827156), (603827175))] = ((CEditorBodyAssetsTable)(this)).IsReady.ToString();
			array[20] = ",IsLoop:";
			array[21] = ((CEditorBodyAssetsTable)(this)).IsLoop.ToString();
			array[22] = ",Posture:";
			array[23] = ((CEditorBodyAssetsTable)(this)).Posture;
			array[24] = ",HasBodyRotate:";
			array[25] = ((CEditorBodyAssetsTable)(this)).HasBodyRotate.ToString();
			array[26] = ",HasBodyMove:";
			array[0x663CB294 ^ 1715253903] = ((CEditorBodyAssetsTable)(this)).HasBodyMove.ToString();
			array[28] = ",PlayRate:";
			array[29] = ((CEditorBodyAssetsTable)(this)).PlayRate.ToString();
			array[0x23965891 ^ 597055631] = ",HasPostureChange:";
			array[ExprUtility.Add((-883016648), (883016679))] = ((CEditorBodyAssetsTable)(this)).HasPostureChange.ToString();
			array[32] = ",CanMirror:";
			array[ExprUtility.Add((-1712765078), (1712765111))] = ((CEditorBodyAssetsTable)(this)).CanMirror.ToString();
			array[34] = ",EndPoseTouchTwoHand:";
			array[ExprUtility.Multiply((-1468429859), (1466438143))] = ((CEditorBodyAssetsTable)(this)).EndPoseTouchTwoHand.ToString();
			array[36] = ",EndPoseTouthRHandWithLArm:";
			array[37] = ((CEditorBodyAssetsTable)(this)).EndPoseTouthRHandWithLArm.ToString();
			array[38] = ",EndPoseTouthRHandWithBody:";
			array[39] = ((CEditorBodyAssetsTable)(this)).EndPoseTouthRHandWithBody.ToString();
			array[40] = ",EndPoseTouthLHandWithRArm:";
			array[41] = ((CEditorBodyAssetsTable)(this)).EndPoseTouthLHandWithRArm.ToString();
			array[42] = ",EndPoseTouthLHandWithBody:";
			array[43] = ((CEditorBodyAssetsTable)(this)).EndPoseTouthLHandWithBody.ToString();
			array[44] = ",UpperBodySignificantMovement:";
			array[45] = ((CEditorBodyAssetsTable)(this)).UpperBodySignificantMovement.ToString();
			array[46] = ",UpperBodyFastMovement:";
			array[47] = ((CEditorBodyAssetsTable)(this)).UpperBodyFastMovement.ToString();
			array[2107430259 ^ 0x7D9CD543] = ",LowerBodyMovement:";
			array[49] = ((CEditorBodyAssetsTable)(this)).LowerBodyMovement.ToString();
			array[50] = ",Avatar:";
			array[51] = ((CEditorBodyAssetsTable)(this)).Avatar;
			array[52] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEditorBodyAssetsTable)(this)).FileName.ToString();
		}
	}
}
