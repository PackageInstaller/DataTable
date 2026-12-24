namespace cfg.Loading
{
	[Serializable]
	[Name("", 0)]
	public sealed class CStoryLoading : BeanBase
	{
		[fsSerializeAs("LoadingID")]
		[LubanName("LoadingID")]
		private int __LoadingID;

		[fsSerializeAs("PreCusceneID")]
		[LubanName("PreCusceneID")]
		private List<int> __PreCusceneID;

		[fsSerializeAs("PreLevelID")]
		[LubanName("PreLevelID")]
		private List<int> __PreLevelID;

		[fsSerializeAs("PreGameSceneID")]
		[LubanName("PreGameSceneID")]
		private int __PreGameSceneID;

		[fsSerializeAs("LoadCusceneID")]
		[LubanName("LoadCusceneID")]
		private List<int> __LoadCusceneID;

		[fsSerializeAs("LoadLevelID")]
		[LubanName("LoadLevelID")]
		private List<int> __LoadLevelID;

		[fsSerializeAs("LoadGameSceneID")]
		[LubanName("LoadGameSceneID")]
		private int __LoadGameSceneID;

		[fsSerializeAs("UIPath")]
		[LubanName("UIPath")]
		private string __UIPath;

		[fsSerializeAs("OpenParam")]
		[LubanName("OpenParam")]
		private LoadingPanelParamBase __OpenParam;

		public const int __ID__ = -2010575592;

		public int LoadingID
		{
			get
			{
				return __LoadingID;
			}
			set
			{
				__LoadingID = value;
			}
		}

		public List<int> PreCusceneID
		{
			get
			{
				return __PreCusceneID;
			}
			set
			{
				__PreCusceneID = value;
			}
		}

		public List<int> PreLevelID
		{
			get
			{
				return __PreLevelID;
			}
			set
			{
				__PreLevelID = value;
			}
		}

		public int PreGameSceneID
		{
			get
			{
				return __PreGameSceneID;
			}
			set
			{
				__PreGameSceneID = value;
			}
		}

		public List<int> LoadCusceneID
		{
			get
			{
				return __LoadCusceneID;
			}
			set
			{
				__LoadCusceneID = value;
			}
		}

		public List<int> LoadLevelID
		{
			get
			{
				return __LoadLevelID;
			}
			set
			{
				__LoadLevelID = value;
			}
		}

		public int LoadGameSceneID
		{
			get
			{
				return __LoadGameSceneID;
			}
			set
			{
				__LoadGameSceneID = value;
			}
		}

		public string UIPath
		{
			get
			{
				return __UIPath;
			}
			set
			{
				__UIPath = value;
			}
		}

		public LoadingPanelParamBase OpenParam
		{
			get
			{
				return __OpenParam;
			}
			set
			{
				__OpenParam = value;
			}
		}

		public CStoryLoading(ByteBuf _buf)
		{
			int num = 0;
			int num9 = default;
			int num8 = default;
			int num5 = default;
			int num4 = default;
			int num6 = default;
			int num7 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((CStoryLoading)(this)).LoadingID = (((ByteBuf)(_buf)).ReadInt());
					num9 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CStoryLoading)(this)).PreCusceneID = (List<int>)(new List<int>(num9));
					num8 = 0;
					goto IL_00d0;
				case 1:
				{
					int item3 = ((ByteBuf)(_buf)).ReadInt();
					((CStoryLoading)(this)).PreCusceneID.Add(item3);
					num8 = ExprUtility.Add((num8), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00d0;
				}
				case 2:
					((CStoryLoading)(this)).PreGameSceneID = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CStoryLoading)(this)).LoadCusceneID = (List<int>)(new List<int>(num5));
					num4 = 0;
					goto IL_00b8;
				case 8:
					num = ((num8 < num9) ? 1 : 13);
					break;
				case 13:
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CStoryLoading)(this)).PreLevelID = (List<int>)(new List<int>(num6));
					num7 = 0;
					goto IL_021b;
				case 14:
				{
					int item4 = ((ByteBuf)(_buf)).ReadInt();
					((CStoryLoading)(this)).LoadCusceneID.Add(item4);
					num4 = ExprUtility.Add((num4), (1));
					goto IL_00b8;
				}
				case 3:
					num = ((num3 < num2) ? 11 : 9);
					break;
				case 11:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((CStoryLoading)(this)).LoadLevelID.Add(item2);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_018a;
				}
				case 9:
					((CStoryLoading)(this)).LoadGameSceneID = (((ByteBuf)(_buf)).ReadInt());
					((CStoryLoading)(this)).UIPath = (string)(((ByteBuf)(_buf)).ReadString());
					num = ((!((ByteBuf)(_buf)).ReadBool()) ? 12 : 7);
					break;
				case 4:
					num = ((num7 >= num6) ? 2 : 5);
					break;
				case 5:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((CStoryLoading)(this)).PreLevelID.Add(item);
					num7 += 1;
					goto IL_021b;
				}
				case 10:
					num = ((num4 >= num5) ? 6 : 14);
					break;
				case 6:
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CStoryLoading)(this)).LoadLevelID = (List<int>)(new List<int>(num2));
					num3 = 0;
					goto IL_018a;
				case 7:
					((CStoryLoading)(this)).OpenParam = (LoadingPanelParamBase)(LoadingPanelParamBase.DeserializeLoadingPanelParamBase((ByteBuf)(_buf)));
					return;
				case 12:
					{
						((CStoryLoading)(this)).OpenParam = (LoadingPanelParamBase)(null);
						return;
					}
					IL_021b:
					num = 4;
					break;
					IL_00d0:
					num = 8;
					break;
					IL_018a:
					num = 3;
					break;
					IL_00b8:
					num = 10;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num6 = default;
			int num7 = default;
			int num9 = default;
			int num8 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((num6 < num7) ? 5 : 3);
					break;
				case 3:
					((CStoryLoading)(this)).PreGameSceneID = (((ByteBuf)(_buf)).ReadInt());
					num9 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CStoryLoading)(this)).LoadCusceneID = (List<int>)(new List<int>(num9));
					num8 = 0;
					goto IL_0119;
				case 9:
				{
					int item3 = ((ByteBuf)(_buf)).ReadInt();
					((CStoryLoading)(this)).LoadCusceneID.Add(item3);
					num8 += 1;
					goto IL_0119;
				}
				case 4:
					num = ((num3 >= num4) ? 1 : 8);
					break;
				case 2:
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CStoryLoading)(this)).LoadLevelID = (List<int>)(new List<int>(num4));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f3;
				case 7:
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CStoryLoading)(this)).PreLevelID = (List<int>)(new List<int>(num7));
					num6 = 0;
					goto IL_0387;
				case 8:
				{
					int item4 = ((ByteBuf)(_buf)).ReadInt();
					((CStoryLoading)(this)).LoadLevelID.Add(item4);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00f3;
				}
				case 12:
					num = ((num8 >= num9) ? 2 : 9);
					break;
				default:
					((CStoryLoading)(this)).LoadingID = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CStoryLoading)(this)).PreCusceneID = (List<int>)(new List<int>(num5));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0178;
				case 5:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((CStoryLoading)(this)).PreLevelID.Add(item2);
					num6 += 1;
					goto IL_0387;
				}
				case 11:
					num = ((num2 < num5) ? 13 : 7);
					break;
				case 1:
					((CStoryLoading)(this)).LoadGameSceneID = (((ByteBuf)(_buf)).ReadInt());
					((CStoryLoading)(this)).UIPath = (string)(((ByteBuf)(_buf)).ReadString());
					num = ((!((ByteBuf)(_buf)).ReadBool()) ? 14 : 10);
					break;
				case 13:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((CStoryLoading)(this)).PreCusceneID.Add(item);
					num2 += 1;
					goto IL_0178;
				}
				case 10:
					((CStoryLoading)(this)).OpenParam = (LoadingPanelParamBase)(LoadingPanelParamBase.DeserializeLoadingPanelParamBase((ByteBuf)(_buf)));
					return;
				case 14:
					{
						((CStoryLoading)(this)).OpenParam = (LoadingPanelParamBase)(null);
						return;
					}
					IL_00f3:
					num = 4;
					break;
					IL_0119:
					num = 12;
					break;
					IL_0178:
					num = 11;
					break;
					IL_0387:
					num = 6;
					break;
				}
			}
		}

		public static CStoryLoading DeserializeCStoryLoading(ByteBuf _buf)
		{
			return new CStoryLoading(_buf);
		}

		public override int GetTypeId()
		{
			return -2010575592;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 0;
			LoadingPanelParamBase loadingPanelParamBase = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((LoadingPanelParamBase)(loadingPanelParamBase)).Resolve((Dictionary<string, object>)(_tables));
					return;
				}
				LoadingPanelParamBase loadingPanelParamBase2 = ((CStoryLoading)(this)).OpenParam;
				if (loadingPanelParamBase2 == null)
				{
					loadingPanelParamBase = loadingPanelParamBase2;
					num = 1;
				}
				else
				{
					loadingPanelParamBase = loadingPanelParamBase2;
					num = 2;
				}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 0;
			LoadingPanelParamBase loadingPanelParamBase = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((LoadingPanelParamBase)(loadingPanelParamBase)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
				LoadingPanelParamBase loadingPanelParamBase2 = ((CStoryLoading)(this)).OpenParam;
				if (loadingPanelParamBase2 == null)
				{
					loadingPanelParamBase = loadingPanelParamBase2;
					num = 1;
				}
				else
				{
					loadingPanelParamBase = loadingPanelParamBase2;
					num = 2;
				}
			}
		}

		public override string ToString()
		{
			int num = 1;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			LoadingPanelParamBase loadingPanelParamBase = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				switch (num)
				{
				case 0:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_0206;
				case 2:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = loadingPanelParamBase.ToString();
					goto IL_0206;
				case 3:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[18] = ",}";
						return string.Concat(array);
					}
					IL_0206:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 3;
					continue;
				}
				string[] array8 = new string[19];
				array8[ExprUtility.Multiply((-1691519837), (0))] = "{ LoadingID:";
				array8[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CStoryLoading)(this)).LoadingID.ToString();
				array8[2] = ",PreCusceneID:";
				array8[3] = StringUtil.CollectionToString((IEnumerable<int>)(((CStoryLoading)(this)).PreCusceneID));
				array8[4] = ",PreLevelID:";
				array8[5] = StringUtil.CollectionToString((IEnumerable<int>)(((CStoryLoading)(this)).PreLevelID));
				array8[6] = ",PreGameSceneID:";
				array8[7] = ((CStoryLoading)(this)).PreGameSceneID.ToString();
				array8[8] = ",LoadCusceneID:";
				array8[9] = StringUtil.CollectionToString((IEnumerable<int>)(((CStoryLoading)(this)).LoadCusceneID));
				array8[10] = ",LoadLevelID:";
				array8[11] = StringUtil.CollectionToString((IEnumerable<int>)(((CStoryLoading)(this)).LoadLevelID));
				array8[12] = ",LoadGameSceneID:";
				array8[13] = ((CStoryLoading)(this)).LoadGameSceneID.ToString();
				array8[14] = ",UIPath:";
				array8[0x7FE0CA88 ^ 2145438343] = ((CStoryLoading)(this)).UIPath;
				array8[16] = ",OpenParam:";
				int num5 = 17;
				LoadingPanelParamBase loadingPanelParamBase2 = ((CStoryLoading)(this)).OpenParam;
				if (loadingPanelParamBase2 == null)
				{
					loadingPanelParamBase = loadingPanelParamBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 0;
				}
				else
				{
					loadingPanelParamBase = loadingPanelParamBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 2;
				}
			}
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
