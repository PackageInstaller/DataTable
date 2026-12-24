namespace cfg.NewbieGuideConf
{
	[Serializable]
	[Name("", 0)]
	public sealed class CGuideCONST : BeanBase
	{
		[fsSerializeAs("PicturePointPrefabPath")]
		[LubanName("PicturePointPrefabPath")]
		private string __PicturePointPrefabPath;

		[fsSerializeAs("PictureFingerPrefabPath")]
		[LubanName("PictureFingerPrefabPath")]
		private string __PictureFingerPrefabPath;

		[fsSerializeAs("CellBox_UnlockCells_2000031")]
		[LubanName("CellBox_UnlockCells_2000031")]
		private string __CellBox_UnlockCells_2000031;

		[fsSerializeAs("CellBox_UnlockCells_2000081")]
		[LubanName("CellBox_UnlockCells_2000081")]
		private string __CellBox_UnlockCells_2000081;

		[fsSerializeAs("CellBox_UnlockCells_2000092")]
		[LubanName("CellBox_UnlockCells_2000092")]
		private string __CellBox_UnlockCells_2000092;

		[fsSerializeAs("Character_UnlockCount")]
		[LubanName("Character_UnlockCount")]
		private int __Character_UnlockCount;

		[fsSerializeAs("GuideTimeOutTime")]
		[LubanName("GuideTimeOutTime")]
		private int __GuideTimeOutTime;

		[fsSerializeAs("GuideTimeOutClickCount")]
		[LubanName("GuideTimeOutClickCount")]
		private int __GuideTimeOutClickCount;

		[fsSerializeAs("GuideReplayPanelName")]
		[LubanName("GuideReplayPanelName")]
		private string __GuideReplayPanelName;

		[fsSerializeAs("NeedReplayGuideIdList")]
		[LubanName("NeedReplayGuideIdList")]
		private List<int> __NeedReplayGuideIdList;

		public const int __ID__ = -678155042;

		public string PicturePointPrefabPath
		{
			get
			{
				return __PicturePointPrefabPath;
			}
			set
			{
				__PicturePointPrefabPath = value;
			}
		}

		public string PictureFingerPrefabPath
		{
			get
			{
				return __PictureFingerPrefabPath;
			}
			set
			{
				__PictureFingerPrefabPath = value;
			}
		}

		public string CellBoxUnlockCells2000031
		{
			get
			{
				return __CellBox_UnlockCells_2000031;
			}
			set
			{
				__CellBox_UnlockCells_2000031 = value;
			}
		}

		public string CellBoxUnlockCells2000081
		{
			get
			{
				return __CellBox_UnlockCells_2000081;
			}
			set
			{
				__CellBox_UnlockCells_2000081 = value;
			}
		}

		public string CellBoxUnlockCells2000092
		{
			get
			{
				return __CellBox_UnlockCells_2000092;
			}
			set
			{
				__CellBox_UnlockCells_2000092 = value;
			}
		}

		public int CharacterUnlockCount
		{
			get
			{
				return __Character_UnlockCount;
			}
			set
			{
				__Character_UnlockCount = value;
			}
		}

		public int GuideTimeOutTime
		{
			get
			{
				return __GuideTimeOutTime;
			}
			set
			{
				__GuideTimeOutTime = value;
			}
		}

		public int GuideTimeOutClickCount
		{
			get
			{
				return __GuideTimeOutClickCount;
			}
			set
			{
				__GuideTimeOutClickCount = value;
			}
		}

		public string GuideReplayPanelName
		{
			get
			{
				return __GuideReplayPanelName;
			}
			set
			{
				__GuideReplayPanelName = value;
			}
		}

		public List<int> NeedReplayGuideIdList
		{
			get
			{
				return __NeedReplayGuideIdList;
			}
			set
			{
				__NeedReplayGuideIdList = value;
			}
		}

		public CGuideCONST(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1598_default;
			__obf_state_1598_1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((CGuideCONST)(this)).NeedReplayGuideIdList.Add(item);
					num2 += 1;
					goto IL_016b;
				}
			__obf_state_1598_default:
				base..ctor();
				((CGuideCONST)(this)).PicturePointPrefabPath = (string)(((ByteBuf)(_buf)).ReadString());
				((CGuideCONST)(this)).PictureFingerPrefabPath = (string)(((ByteBuf)(_buf)).ReadString());
				((CGuideCONST)(this)).CellBoxUnlockCells2000031 = (string)(((ByteBuf)(_buf)).ReadString());
				((CGuideCONST)(this)).CellBoxUnlockCells2000081 = (string)(((ByteBuf)(_buf)).ReadString());
				((CGuideCONST)(this)).CellBoxUnlockCells2000092 = (string)(((ByteBuf)(_buf)).ReadString());
				((CGuideCONST)(this)).CharacterUnlockCount = (((ByteBuf)(_buf)).ReadInt());
				((CGuideCONST)(this)).GuideTimeOutTime = (((ByteBuf)(_buf)).ReadInt());
				((CGuideCONST)(this)).GuideTimeOutClickCount = (((ByteBuf)(_buf)).ReadInt());
				((CGuideCONST)(this)).GuideReplayPanelName = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CGuideCONST)(this)).NeedReplayGuideIdList = (List<int>)(new List<int>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_016b;
			__obf_state_1598_2:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1598_1;
				}
			IL_016b:
				goto __obf_state_1598_2;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1599_default;
			__obf_state_1599_2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((CGuideCONST)(this)).NeedReplayGuideIdList.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0166;
				}
			__obf_state_1599_default:
				((CGuideCONST)(this)).PicturePointPrefabPath = (string)(((ByteBuf)(_buf)).ReadString());
				((CGuideCONST)(this)).PictureFingerPrefabPath = (string)(((ByteBuf)(_buf)).ReadString());
				((CGuideCONST)(this)).CellBoxUnlockCells2000031 = (string)(((ByteBuf)(_buf)).ReadString());
				((CGuideCONST)(this)).CellBoxUnlockCells2000081 = (string)(((ByteBuf)(_buf)).ReadString());
				((CGuideCONST)(this)).CellBoxUnlockCells2000092 = (string)(((ByteBuf)(_buf)).ReadString());
				((CGuideCONST)(this)).CharacterUnlockCount = (((ByteBuf)(_buf)).ReadInt());
				((CGuideCONST)(this)).GuideTimeOutTime = (((ByteBuf)(_buf)).ReadInt());
				((CGuideCONST)(this)).GuideTimeOutClickCount = (((ByteBuf)(_buf)).ReadInt());
				((CGuideCONST)(this)).GuideReplayPanelName = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CGuideCONST)(this)).NeedReplayGuideIdList = (List<int>)(new List<int>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0166;
			__obf_state_1599_1:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1599_2;
				}
			IL_0166:
				goto __obf_state_1599_1;


		}

		public static CGuideCONST DeserializeCGuideCONST(ByteBuf _buf)
		{
			return new CGuideCONST(_buf);
		}

		public override int GetTypeId()
		{
			return -678155042;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[21];
			array[0] = "{ PicturePointPrefabPath:";
			array[1] = ((CGuideCONST)(this)).PicturePointPrefabPath;
			array[2] = ",PictureFingerPrefabPath:";
			array[3] = ((CGuideCONST)(this)).PictureFingerPrefabPath;
			array[4] = ",CellBoxUnlockCells2000031:";
			array[5] = ((CGuideCONST)(this)).CellBoxUnlockCells2000031;
			array[6] = ",CellBoxUnlockCells2000081:";
			array[7] = ((CGuideCONST)(this)).CellBoxUnlockCells2000081;
			array[8] = ",CellBoxUnlockCells2000092:";
			array[9] = ((CGuideCONST)(this)).CellBoxUnlockCells2000092;
			array[10] = ",CharacterUnlockCount:";
			array[11] = ((CGuideCONST)(this)).CharacterUnlockCount.ToString();
			array[12] = ",GuideTimeOutTime:";
			array[13] = ((CGuideCONST)(this)).GuideTimeOutTime.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",GuideTimeOutClickCount:";
			array[0x7FE0CA88 ^ 2145438343] = ((CGuideCONST)(this)).GuideTimeOutClickCount.ToString();
			array[16] = ",GuideReplayPanelName:";
			array[17] = ((CGuideCONST)(this)).GuideReplayPanelName;
			array[18] = ",NeedReplayGuideIdList:";
			array[19] = StringUtil.CollectionToString((IEnumerable<int>)(((CGuideCONST)(this)).NeedReplayGuideIdList));
			array[20] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CGuideCONST)(this)).GuideReplayPanelName.ToString();
		}
	}
}
