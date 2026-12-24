namespace VGame.Model.SDK
{
	public class NoticeSDKModule : SDKModuleBase
	{
		private sealed class NoticeDataComparer : IComparer<NoticeData>
		{
			public int Compare(NoticeData x, NoticeData y)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return 1;
					case 5:
					{
						int num3 = ((NoticeData)(y)).Weight.CompareTo(((NoticeData)(x)).Weight);
						if (num3 != 0)
						{
							return num3;
						}
						num = 4;
						continue;
					}
					case 0:
					{
						int num2 = ((NoticeData)(x)).NoticeType.CompareTo(((NoticeData)(y)).NoticeType);
						if (num2 == 0)
						{
							num = 5;
							continue;
						}
						return num2;
					}
					case 3:
						return 0;
					case 4:
						return ((NoticeData)(y)).NoticeId.CompareTo(((NoticeData)(x)).NoticeId);
					}
					if (x == y)
					{
						num = 3;
					}
					else if (x != null)
					{
						if (y == null)
						{
							return -1;
						}
						num = 0;
					}
					else
					{
						num = 1;
					}
				}
			}
		}

		private sealed class NoticeExtraMeta
		{
			public string ImageName { get; set; } = string.Empty;

			public string IconImageName { get; set; } = string.Empty;

			public int? NoticeType { get; set; }

			public int? Weight { get; set; }

			public string Branch { get; set; } = string.Empty;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<NoticeData, bool> <>9__16_0;

			public static Func<NoticeData, bool> <>9__16_1;

			public static Func<NoticeData, bool> <>9__19_0;

			public static Func<NoticeData, bool> <>9__33_0;

			internal bool <OnNoticeRetEvent>b__16_0(NoticeData n)
			{
				return ((NoticeData)(n)).DisplayCategory == (NoticeDisplayCategory)ExprUtility.Xor((-2097817526), (-2097817525));
			}

			internal bool <OnNoticeRetEvent>b__16_1(NoticeData n)
			{
				return ((NoticeData)(n)).DisplayCategory == (NoticeDisplayCategory)2;
			}

			internal bool <FilterByBranch>b__19_0(NoticeData n)
			{
				return (string.IsNullOrEmpty(((NoticeData)(n)).Branch) ? 1 : 0) == 0;
			}

			internal bool <SortNotices>b__33_0(NoticeData n)
			{
				return n != null;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public NoticeDisplayCategory category;

			internal bool <GetNoticesByDisplayCategory>b__0(NoticeData n)
			{
				return ((n == null) ? 0 : 1) switch
				{
					0 => (byte)(0) != 0, 
					_ => ((NoticeData)(n)).DisplayCategory == category, 
				};
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass19_0
		{
			public string currentBranch;

			internal bool <FilterByBranch>b__1(NoticeData n)
			{
				return NoticeSDKModule.IsBranchMatch((string)(((NoticeData)(n)).Branch), (string)(currentBranch));
			}
		}

		private const int PreLoginNoticeTypeCode = 1000;

		private const int PostLoginNoticeTypeCode = 2000;

		private const int ImageNoticeContentTypeCode = 2;

		private const string BranchTag = "";

		private static readonly NoticeDataComparer NoticeComparer = new NoticeDataComparer();

		private readonly List<NoticeData> _cachedNoticeData = new List<NoticeData>();

		public override string ModuleName => "Notice";

		public override void Initialize(Scene scene)
		{
			((SDKModuleBase)(this)).Initialize((Scene)(scene));
			_cachedNoticeData.Clear();
			MSDKNotice.NoticeRetEvent += (OnMSDKRetEventHandler<MSDKNoticeRet>)(new OnMSDKRetEventHandler<MSDKNoticeRet>(OnNoticeRetEvent));
			((NoticeSDKModule)(this)).LoadCommonNotice();
		}

		public override void Dispose()
		{
			MSDKNotice.NoticeRetEvent -= (OnMSDKRetEventHandler<MSDKNoticeRet>)(new OnMSDKRetEventHandler<MSDKNoticeRet>(OnNoticeRetEvent));
			_cachedNoticeData.Clear();
			((SDKModuleBase)(this)).Dispose();
		}

		public void LoadCommonNotice()
		{
			((NoticeSDKModule)(this)).LoadNotice((string)("CommonNotice"));
		}

		public void LoadNotice(string noticeGroup)
		{
			string text = "zh-CN";
			int num = 156;
			string text2 = "";
			MSDKNotice.LoadNoticeData((string)(noticeGroup), (string)(text), (num), (string)(text2), (string)(string.Empty));
		}

		public List<NoticeData> GetPreLoginNotices()
		{
			return ((NoticeSDKModule)(this)).GetNoticesByDisplayCategory((NoticeDisplayCategory)(1));
		}

		public List<NoticeData> GetPostLoginNotices()
		{
			return ((NoticeSDKModule)(this)).GetNoticesByDisplayCategory((NoticeDisplayCategory)(2));
		}

		public List<NoticeData> GetNoticesByDisplayCategory(NoticeDisplayCategory category)
		{
			int num = 2;
			<>c__DisplayClass14_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return NoticeSDKModule.SortNotices((IEnumerable<NoticeData>)(_cachedNoticeData));
				case 0:
					return NoticeSDKModule.SortNotices((IEnumerable<NoticeData>)(((IEnumerable<NoticeData>)(_cachedNoticeData)).Where((Func<NoticeData, bool>)(new Func<NoticeData, bool>(obj.<GetNoticesByDisplayCategory>b__0)))));
				}
				obj = new <>c__DisplayClass14_0();
				obj.category = category;
				num = ((obj.category != NoticeDisplayCategory.Unknown) ? 0 : 1);
			}
		}

		public List<NoticeData> GetAllNotices()
		{
			return NoticeSDKModule.SortNotices((IEnumerable<NoticeData>)(_cachedNoticeData));
		}

		public void OnNoticeRetEvent(MSDKNoticeRet noticeRet)
		{
			int num = 0;
			string text = default;
			object obj = default;
			int num4 = default;
			object obj2 = default;
			List<NoticeData> list = default;
			Func<NoticeData, bool> func2 = default;
			List<NoticeData> list3 = default;
			int num2 = default;
			Func<NoticeData, bool> func3 = default;
			List<NoticeData> list4 = default;
			int num3 = default;
			while (true)
			{
				object obj3;
				int num5;
				string text2;
				List<NoticeData> list2;
				Func<NoticeData, bool> func;
				List<NoticeData> list5;
				Func<NoticeData, bool> func4;
				switch (num)
				{
				case 12:
					Log.LogInfo((string)(ZString.Format((string)("[SDK] Notice Callback - MethodTag:{0}, MethodNameId:{1}"), (string)(text), (((MSDKBaseRet)(noticeRet)).MethodNameId))));
					obj3 = "[SDK] Notice Result - RetCode:{0}, RetMsg:{1}";
					num5 = ((MSDKBaseRet)(noticeRet)).RetCode;
					text2 = ((MSDKBaseRet)(noticeRet)).RetMsg;
					if (text2 == null)
					{
						obj = text2;
						num4 = num5;
						obj2 = obj3;
						num = 5;
						break;
					}
					goto IL_0305;
				case 8:
					_ = list[ExprUtility.Multiply((-1691519837), (0))];
					goto IL_0092;
				case 10:
					Log.LogInfo((string)(ZString.Format((string)("[SDK] Notice Count:{0}"), (((MSDKNoticeRet)(noticeRet)).NoticeInfoList.Count))));
					list = NoticeSDKModule.SortNotices((IEnumerable<NoticeData>)(NoticeSDKModule.FilterByBranch((List<NoticeData>)(((NoticeSDKModule)(this)).ConvertNoticeData((List<MSDKNoticeInfo>)(((MSDKNoticeRet)(noticeRet)).NoticeInfoList))), (string)(""))));
					_cachedNoticeData.Clear();
					_cachedNoticeData.AddRange(list);
					((NoticeSDKModule)(this)).GetPreLoginNotices();
					((NoticeSDKModule)(this)).GetPostLoginNotices();
					list2 = list;
					func = <>c.<>9__16_0;
					if (func == null)
					{
						func2 = func;
						list3 = list2;
						num = 3;
						break;
					}
					goto IL_0327;
				case 1:
					num2 = ((IEnumerable<NoticeData>)(list3)).Count((Func<NoticeData, bool>)(func2));
					list5 = list;
					func4 = <>c.<>9__16_1;
					if (func4 == null)
					{
						func3 = func4;
						list4 = list5;
						num = 7;
						break;
					}
					goto IL_0347;
				case 11:
					_cachedNoticeData.Clear();
					Log.LogInfo((string)("[SDK] Notice List is empty or null"));
					((NoticeSDKModule)(this)).FireNoticeFinishEvent((new Evt_LoadNoticeFinish
					{
						RawNoticeInfoList = new List<MSDKNoticeInfo>(),
						NoticeDataList = new List<NoticeData>()
					}));
					return;
				case 5:
					obj3 = obj2;
					num5 = num4;
					text2 = "null";
					goto IL_0305;
				case 7:
					list5 = list4;
					func4 = (<>c.<>9__16_1 = (NoticeData n) => ((NoticeData)(n)).DisplayCategory == (NoticeDisplayCategory)2);
					goto IL_0347;
				case 3:
					list2 = list3;
					func = (<>c.<>9__16_0 = (NoticeData n) => ((NoticeData)(n)).DisplayCategory == (NoticeDisplayCategory)ExprUtility.Xor((-2097817526), (-2097817525)));
					goto IL_0327;
				case 2:
					Log.LogInfo((string)(ZString.Format((string)(obj2), (num4), (string)(obj))));
					if (((MSDKNoticeRet)(noticeRet)).NoticeInfoList != null)
					{
						num = 6;
						break;
					}
					goto IL_02db;
				case 9:
					num3 = ((IEnumerable<NoticeData>)(list4)).Count((Func<NoticeData, bool>)(func3));
					if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						break;
					}
					goto IL_0092;
				case 6:
					if (((MSDKNoticeRet)(noticeRet)).NoticeInfoList.Count != 0)
					{
						num = 10;
						break;
					}
					goto IL_02db;
				default:
					text = "";
					if (((MSDKBaseRet)(noticeRet)).MethodNameId == 611)
					{
						text = "LoadNotice";
					}
					num = 12;
					break;
				case 4:
					{
						Log.LogInfo((string)(ZString.Format((string)("[SDK] Notice Category Summary - PreLogin:{0}, PostLogin:{1}"), (num2), (num3))));
						((NoticeSDKModule)(this)).FireNoticeFinishEvent((new Evt_LoadNoticeFinish
						{
							RawNoticeInfoList = ((MSDKNoticeRet)(noticeRet)).NoticeInfoList,
							NoticeDataList = new List<NoticeData>(list)
						}));
						return;
					}
					IL_0305:
					obj = text2;
					num4 = num5;
					obj2 = obj3;
					num = 2;
					break;
					IL_0327:
					func2 = func;
					list3 = list2;
					num = 1;
					break;
					IL_0092:
					num = 4;
					break;
					IL_02db:
					num = 11;
					break;
					IL_0347:
					func3 = func4;
					list4 = list5;
					num = 9;
					break;
				}
			}
		}

		private void FireNoticeFinishEvent(Evt_LoadNoticeFinish evt)
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((SDKModuleBase)(this))._Scene == null) ? 1 : 2);
					break;
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt));
					return;
				case 1:
					Log.LogError((string)("[SDK] Scene is null, cannot fire notice finish event"));
					return;
				case 2:
					eventDispatcherComponent = ((Entity)(((SDKModuleBase)(this))._Scene)).GetComponent<EventDispatcherComponent>();
					num = ((eventDispatcherComponent != null) ? 4 : 0);
					break;
				case 0:
					Log.LogError((string)("[SDK] EventDispatcherComponent not found on Scene"));
					return;
				}
			}
		}

		private List<NoticeData> ConvertNoticeData(List<MSDKNoticeInfo> noticeInfoList)
		{
			if (noticeInfoList != null)
			{
				int num = 1;
				MSDKNoticeInfo current = default;
				NoticeData noticeData = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						List<NoticeData> list = new List<NoticeData>(noticeInfoList.Count);
						List<MSDKNoticeInfo>.Enumerator enumerator = noticeInfoList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 0;
											continue;
										}
										break;
									case 2:
										list.Add(noticeData);
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										return list;
									case 0:
										noticeData = ((NoticeSDKModule)(this)).BuildNoticeData((MSDKNoticeInfo)(current));
										if (noticeData != null)
										{
											num = 2;
											continue;
										}
										break;
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
					if (noticeInfoList.Count == 0)
					{
						break;
					}
					num = 0;
				}
			}
			return new List<NoticeData>();
		}

		private static List<NoticeData> FilterByBranch(List<NoticeData> notices, string currentBranch)
		{
			int num = 1;
			<>c__DisplayClass19_0 obj5 = default;
			object obj4 = default;
			int count = default;
			Func<NoticeData, bool> func2 = default;
			List<NoticeData> list3 = default;
			List<NoticeData> result = default;
			int num2 = default;
			List<NoticeData> list = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				string text;
				List<NoticeData> list2;
				Func<NoticeData, bool> func;
				List<NoticeData> list4;
				switch (num)
				{
				default:
					obj5 = new <>c__DisplayClass19_0();
					obj5.currentBranch = currentBranch;
					if (notices != null)
					{
						num = 4;
						break;
					}
					goto IL_0125;
				case 7:
					obj3 = obj4;
					text = obj5.currentBranch;
					goto IL_0195;
				case 8:
					count = notices.Count;
					list2 = notices;
					func = <>c.<>9__19_0;
					if (func == null)
					{
						func2 = func;
						list3 = list2;
						num = 2;
						break;
					}
					goto IL_0169;
				case 0:
					list4 = notices;
					if (list4 == null)
					{
						result = list4;
						num = 9;
						break;
					}
					goto IL_014b;
				case 6:
					num2 = ((IEnumerable<NoticeData>)(list3)).Count((Func<NoticeData, bool>)(func2));
					list = ((IEnumerable<NoticeData>)(((IEnumerable<NoticeData>)(notices)).Where((Func<NoticeData, bool>)(new Func<NoticeData, bool>(obj5.<FilterByBranch>b__1))))).ToList();
					if (!string.IsNullOrWhiteSpace(obj5.currentBranch))
					{
						obj4 = "[SDK] Notice Branch Filter - CurBranch:{0} Before:{1} Tagged:{2} After:{3}";
						num = 7;
					}
					else
					{
						obj4 = "[SDK] Notice Branch Filter - CurBranch:{0} Before:{1} Tagged:{2} After:{3}";
						num = 10;
					}
					break;
				case 9:
					list4 = new List<NoticeData>();
					goto IL_014b;
				case 5:
					return result;
				case 10:
					obj3 = obj4;
					text = "<empty>";
					goto IL_0195;
				case 4:
					if (notices.Count == 0)
					{
						goto IL_0125;
					}
					num = 8;
					break;
				case 2:
					list2 = list3;
					func = (<>c.<>9__19_0 = (NoticeData n) => (string.IsNullOrEmpty(((NoticeData)(n)).Branch) ? 1 : 0) == 0);
					goto IL_0169;
				case 3:
					{
						Log.LogInfo((string)(ZString.Format((string)(obj), (string)(obj2), (count), (num2), (list.Count))));
						return list;
					}
					IL_0169:
					func2 = func;
					list3 = list2;
					num = 6;
					break;
					IL_0195:
					obj2 = text;
					obj = obj3;
					num = 3;
					break;
					IL_014b:
					result = list4;
					num = 5;
					break;
					IL_0125:
					num = 0;
					break;
				}
			}
		}

		private static bool IsBranchMatch(string extraBranch, string currentBranch)
		{
			int num = 4;
			string text2 = default;
			object obj = default;
			string text = default;
			object obj2 = default;
			while (true)
			{
				string text3;
				string text4;
				switch (num)
				{
				case 7:
					text2 = (string)obj;
					if (!string.IsNullOrWhiteSpace(extraBranch))
					{
						num = 6;
						break;
					}
					text3 = string.Empty;
					goto IL_0170;
				case 2:
					num = ((text.Length > 0) ? 8 : 9);
					break;
				case 11:
					return text.Length == ExprUtility.Multiply((-1691519837), (0));
				case 10:
					num = ((text2.Length != 0) ? 2 : 11);
					break;
				case 3:
					text4 = currentBranch.Trim();
					goto IL_0164;
				case 1:
					text = (string)obj2;
					if (!(text == "*"))
					{
						num = 5;
						break;
					}
					goto IL_0159;
				case 8:
					return string.Equals(text, text2, (StringComparison)5);
				default:
					if (!string.IsNullOrWhiteSpace(currentBranch))
					{
						num = 3;
						break;
					}
					text4 = string.Empty;
					goto IL_0164;
				case 6:
					text3 = extraBranch.Trim();
					goto IL_0170;
				case 0:
					return (byte)(1) != 0;
				case 5:
					if (!string.Equals(text, "all", (StringComparison)5))
					{
						num = 10;
						break;
					}
					goto IL_0159;
				case 9:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0170:
					obj2 = text3;
					num = 1;
					break;
					IL_0159:
					num = 0;
					break;
					IL_0164:
					obj = text4;
					num = 7;
					break;
				}
			}
		}

		private NoticeData BuildNoticeData(MSDKNoticeInfo noticeInfo)
		{
			int num = 6;
			NoticeData noticeData9 = default;
			NoticeData noticeData11 = default;
			NoticeData noticeData13 = default;
			NoticeData noticeData12 = default;
			object obj2 = default;
			NoticeExtraMeta noticeExtraMeta = default;
			int? num4 = default;
			NoticeData noticeData5 = default;
			NoticeData noticeData7 = default;
			MSDKNoticeTextInfo mSDKNoticeTextInfo = default;
			NoticeData noticeData2 = default;
			NoticeData noticeData3 = default;
			int num2 = default;
			while (true)
			{
				NoticeData noticeData8;
				NoticeData noticeData10;
				int num3;
				NoticeData noticeData4;
				NoticeData noticeData6;
				object obj;
				switch (num)
				{
				case 3:
					noticeData8 = noticeData9;
					noticeData10 = noticeData11;
					num3 = ((MSDKNoticeInfo)(noticeInfo)).Order;
					goto IL_01e4;
				case 2:
				{
					NoticeData noticeData14 = noticeData13;
					((NoticeData)(noticeData12)).Content = (string)(NoticeSDKModule.SafeTrim((string)(obj2)));
					((NoticeData)(noticeData14)).ImageName = (string)(NoticeSDKModule.ExtractImageName((MSDKNoticeInfo)(noticeInfo), (NoticeSDKModule.NoticeExtraMeta)(noticeExtraMeta)));
					((NoticeData)(noticeData14)).IconImageName = (string)(NoticeSDKModule.ExtractIconImageName((MSDKNoticeInfo)(noticeInfo), (NoticeSDKModule.NoticeExtraMeta)(noticeExtraMeta)));
					((NoticeData)(noticeData14)).NoticePicUrl = (string)(NoticeSDKModule.ExtractNoticePicUrl((MSDKNoticeInfo)(noticeInfo)));
					((NoticeData)(noticeData14)).NoticePicUrls = (List<string>)(NoticeSDKModule.ExtractAllNoticePicUrls((MSDKNoticeInfo)(noticeInfo)));
					num4 = ((NoticeSDKModule.NoticeExtraMeta)(noticeExtraMeta)).Weight;
					if (!num4.HasValue)
					{
						noticeData11 = noticeData14;
						noticeData9 = noticeData14;
						num = 3;
					}
					else
					{
						noticeData11 = noticeData14;
						noticeData9 = noticeData14;
						num = 4;
					}
					continue;
				}
				case 4:
					noticeData8 = noticeData9;
					noticeData10 = noticeData11;
					num3 = num4.GetValueOrDefault();
					goto IL_01e4;
				case 1:
					noticeData4 = noticeData5;
					noticeData6 = noticeData7;
					obj = null;
					goto IL_01b5;
				case 5:
					noticeData4 = noticeData5;
					noticeData6 = noticeData7;
					obj = ((MSDKNoticeTextInfo)(mSDKNoticeTextInfo)).NoticeContent;
					goto IL_01b5;
				case 0:
					{
						NoticeData noticeData = noticeData2;
						((NoticeData)(noticeData3)).Weight = (num2);
						((NoticeData)(noticeData)).DisplayCategory = (NoticeDisplayCategory)((int)NoticeSDKModule.ResolveDisplayCategory((((MSDKNoticeInfo)(noticeInfo)).NoticeType)));
						((NoticeData)(noticeData)).Branch = (string)(((NoticeSDKModule.NoticeExtraMeta)(noticeExtraMeta)).Branch);
						return noticeData;
					}
					IL_01e4:
					num2 = num3;
					noticeData3 = noticeData10;
					noticeData2 = noticeData8;
					num = 0;
					continue;
					IL_01b5:
					obj2 = obj;
					noticeData12 = noticeData6;
					noticeData13 = noticeData4;
					num = 2;
					continue;
				}
				noticeExtraMeta = ((NoticeSDKModule)(this)).ParseNoticeExtra((string)(((MSDKNoticeInfo)(noticeInfo)).ExtraJson));
				NoticeData noticeData15 = new NoticeData();
				((NoticeData)(noticeData15)).NoticeId = (((MSDKNoticeInfo)(noticeInfo)).NoticeId);
				((NoticeData)(noticeData15)).RawNoticeType = (((MSDKNoticeInfo)(noticeInfo)).NoticeType);
				num4 = ((NoticeSDKModule.NoticeExtraMeta)(noticeExtraMeta)).NoticeType;
				((NoticeData)(noticeData15)).NoticeType = (num4.GetValueOrDefault());
				((NoticeData)(noticeData15)).Title = (string)(NoticeSDKModule.ResolveNoticeTitle((MSDKNoticeInfo)(noticeInfo)));
				MSDKNoticeTextInfo mSDKNoticeTextInfo2 = ((MSDKNoticeInfo)(noticeInfo)).TextInfo;
				if (mSDKNoticeTextInfo2 == null)
				{
					mSDKNoticeTextInfo = mSDKNoticeTextInfo2;
					noticeData7 = noticeData15;
					noticeData5 = noticeData15;
					num = 1;
				}
				else
				{
					mSDKNoticeTextInfo = mSDKNoticeTextInfo2;
					noticeData7 = noticeData15;
					noticeData5 = noticeData15;
					num = 5;
				}
			}
		}

		private NoticeExtraMeta ParseNoticeExtra(string extraJson)
		{
			switch (0)
			{
			default:
				if (string.IsNullOrWhiteSpace(extraJson))
				{
					return new NoticeExtraMeta();
				}
				try
				{
					switch (0)
					{
					default:
					{
						JObject jObject = JObject.Parse((string)(extraJson));
						NoticeExtraMeta noticeExtraMeta = new NoticeExtraMeta();
						((NoticeSDKModule.NoticeExtraMeta)(noticeExtraMeta)).ImageName = (string)(NoticeSDKModule.SafeTrim((string)(((JToken)(jObject)).Value<string>(("imageName")))));
						((NoticeSDKModule.NoticeExtraMeta)(noticeExtraMeta)).IconImageName = (string)(NoticeSDKModule.SafeTrim((string)(((JToken)(jObject)).Value<string>(("iconImageName")))));
						((NoticeSDKModule.NoticeExtraMeta)(noticeExtraMeta)).NoticeType = (((JToken)(jObject)).Value<int>(("noticeType")));
						((NoticeSDKModule.NoticeExtraMeta)(noticeExtraMeta)).Weight = (((JToken)(jObject)).Value<int>(("weight")));
						((NoticeSDKModule.NoticeExtraMeta)(noticeExtraMeta)).Branch = (string)(NoticeSDKModule.SafeTrim((string)(((JToken)(jObject)).Value<string>(("branch")))));
						return noticeExtraMeta;
					}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					default:
					{
						Exception ex2 = ex;
						Log.LogWarning((string)(ZString.Format((string)("[SDK] Notice extra parse failed: {0}"), (string)(ex2.Message))));
						return new NoticeExtraMeta();
					}
					}
				}
			}
		}

		private static NoticeDisplayCategory ResolveDisplayCategory(int noticeType)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (NoticeDisplayCategory)ExprUtility.Xor((-2097817526), (-2097817525));
				default:
					num = ((noticeType == 1000) ? 3 : 0);
					break;
				case 0:
					if (noticeType != 2000)
					{
						num = 1;
						break;
					}
					return (NoticeDisplayCategory)2;
				case 1:
					return (NoticeDisplayCategory)(0);
				}
			}
		}

		private static string ResolveNoticeTitle(MSDKNoticeInfo noticeInfo)
		{
			if (noticeInfo != null)
			{
				int num = 8;
				object value = default;
				MSDKNoticePictureInfo mSDKNoticePictureInfo = default;
				MSDKNoticeTextInfo mSDKNoticeTextInfo2 = default;
				object obj = default;
				while (true)
				{
					object obj3;
					object obj2;
					switch (num)
					{
					case 0:
						obj3 = null;
						goto IL_0115;
					case 3:
						if (!string.IsNullOrWhiteSpace((string)value))
						{
							num = 5;
							break;
						}
						goto IL_004c;
					case 7:
						mSDKNoticePictureInfo = NoticeSDKModule.GetPrimaryPictureInfo((MSDKNoticeInfo)(noticeInfo));
						if (mSDKNoticePictureInfo != null)
						{
							num = 2;
							break;
						}
						obj2 = null;
						goto IL_00f1;
					case 6:
						obj3 = ((MSDKNoticeTextInfo)(mSDKNoticeTextInfo2)).NoticeTitle;
						goto IL_0115;
					case 1:
					{
						MSDKNoticeTextInfo mSDKNoticeTextInfo = ((MSDKNoticeInfo)(noticeInfo)).TextInfo;
						if (mSDKNoticeTextInfo == null)
						{
							mSDKNoticeTextInfo2 = mSDKNoticeTextInfo;
							num = 0;
						}
						else
						{
							mSDKNoticeTextInfo2 = mSDKNoticeTextInfo;
							num = 6;
						}
						break;
					}
					default:
						if (((MSDKNoticeInfo)(noticeInfo)).ContentType == 2)
						{
							num = 7;
							break;
						}
						goto IL_004c;
					case 5:
						return ((MSDKNoticePictureInfo)(mSDKNoticePictureInfo)).NoticePicTitle.Trim();
					case 2:
						obj2 = ((MSDKNoticePictureInfo)(mSDKNoticePictureInfo)).NoticePicTitle;
						goto IL_00f1;
					case 4:
						{
							return NoticeSDKModule.SafeTrim((string)(obj));
						}
						IL_0115:
						obj = obj3;
						num = 4;
						break;
						IL_004c:
						num = 1;
						break;
						IL_00f1:
						value = obj2;
						num = 3;
						break;
					}
				}
			}
			return string.Empty;
		}

		private static string ExtractNoticePicUrl(MSDKNoticeInfo noticeInfo)
		{
			int num = 0;
			MSDKNoticePictureInfo mSDKNoticePictureInfo = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = ((MSDKNoticePictureInfo)(mSDKNoticePictureInfo)).NoticePicUrl;
					goto IL_005a;
				case 2:
					obj2 = null;
					goto IL_005a;
				case 1:
					{
						return NoticeSDKModule.SafeTrim((string)(obj));
					}
					IL_005a:
					obj = obj2;
					num = 1;
					continue;
				}
				MSDKNoticePictureInfo mSDKNoticePictureInfo2 = NoticeSDKModule.GetPrimaryPictureInfo((MSDKNoticeInfo)(noticeInfo));
				if (mSDKNoticePictureInfo2 == null)
				{
					mSDKNoticePictureInfo = mSDKNoticePictureInfo2;
					num = 2;
				}
				else
				{
					mSDKNoticePictureInfo = mSDKNoticePictureInfo2;
					num = 3;
				}
			}
		}

		private static List<string> ExtractAllNoticePicUrls(MSDKNoticeInfo noticeInfo)
		{
			int num = 1;
			object obj3 = default;
			List<string> list = default;
			string text = default;
			object obj2 = default;
			MSDKNoticePictureInfo mSDKNoticePictureInfo = default;
			while (true)
			{
				object obj4;
				switch (num)
				{
				case 3:
					if (obj3 != null)
					{
						num = 2;
						break;
					}
					goto IL_0058;
				case 4:
					obj4 = ((MSDKNoticeInfo)(noticeInfo)).PicUrlList;
					goto IL_0079;
				default:
					list = new List<string>();
					if (noticeInfo != null)
					{
						num = 4;
						break;
					}
					obj4 = null;
					goto IL_0079;
				case 2:
					if (((MSDKNoticeInfo)(noticeInfo)).PicUrlList.Count != 0)
					{
						num = 0;
						break;
					}
					goto IL_0058;
				case 0:
					{
						List<MSDKNoticePictureInfo>.Enumerator enumerator = ((MSDKNoticeInfo)(noticeInfo)).PicUrlList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									object obj;
									switch (num)
									{
									case 1:
										text = NoticeSDKModule.SafeTrim((string)(obj2));
										if (!string.IsNullOrEmpty(text))
										{
											num = 0;
											continue;
										}
										break;
									case 2:
										obj = ((MSDKNoticePictureInfo)(mSDKNoticePictureInfo)).NoticePicUrl;
										goto IL_013b;
									case 0:
										list.Add(text);
										break;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										return list;
									case 5:
										obj = null;
										goto IL_013b;
									default:
										{
											MSDKNoticePictureInfo current = enumerator.Current;
											if (current == null)
											{
												mSDKNoticePictureInfo = current;
												num = 5;
											}
											else
											{
												mSDKNoticePictureInfo = current;
												num = 2;
											}
											continue;
										}
										IL_013b:
										obj2 = obj;
										num = 1;
										continue;
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0079:
					obj3 = obj4;
					num = 3;
					break;
					IL_0058:
					return list;
				}
			}
		}

		private static MSDKNoticePictureInfo GetPrimaryPictureInfo(MSDKNoticeInfo noticeInfo)
		{
			object obj;
			if (noticeInfo == null)
			{
				obj = null;
				goto IL_0068;
			}
			int num = 2;
			goto IL_0008;
			IL_0008:
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (obj2 != null)
					{
						num = 3;
						continue;
					}
					goto IL_004d;
				case 3:
					if (((MSDKNoticeInfo)(noticeInfo)).PicUrlList.Count != 0)
					{
						num = 0;
						continue;
					}
					goto IL_004d;
				case 0:
					{
						return ((MSDKNoticeInfo)(noticeInfo)).PicUrlList[0];
					}
					IL_004d:
					return null;
				}
				break;
			}
			obj = ((MSDKNoticeInfo)(noticeInfo)).PicUrlList;
			goto IL_0068;
			IL_0068:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		private unsafe static int? TryReadInt(JObject json, params string[] keys)
		{
			int num;
			if (json != null && keys != null)
			{
				num = 11;
				goto IL_000c;
			}
			goto IL_018c;
			IL_000c:
			JToken jToken = default;
			string text2 = default;
			string[] array = default;
			int num2 = default;
			string text = default;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((JToken)(jToken)).Type == (JTokenType)7)
					{
						goto IL_01a3;
					}
					num = 13;
					continue;
				case 8:
					if (((JToken)(jToken)).Type != (JTokenType)6)
					{
						num = 7;
						continue;
					}
					goto IL_01a3;
				case 10:
					if (((JObject)(json)).TryGetValue((string)(text2), (StringComparison)(5), out *(JToken?*)((UIntPtr)(&jToken))) && jToken != null)
					{
						num = 14;
						continue;
					}
					goto IL_0104;
				case 0:
					return ((IEnumerable<JToken>)(jToken)).Value<int>();
				case 15:
					text2 = array[num2];
					if (!string.IsNullOrWhiteSpace(text2))
					{
						num = 10;
						continue;
					}
					goto IL_0104;
				case 14:
					if (((JToken)(jToken)).Type != (JTokenType)(10))
					{
						num = 8;
						continue;
					}
					goto IL_0104;
				case 4:
					text = ((IEnumerable<JToken>)(jToken)).Value<string>();
					if (!string.IsNullOrWhiteSpace(text))
					{
						num = 6;
						continue;
					}
					goto IL_0104;
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0180;
				case 2:
					return result;
				case 1:
					num = ((num2 >= array.Length) ? 5 : 15);
					continue;
				case 12:
					return null;
				case 13:
					if (((JToken)(jToken)).Type == (JTokenType)8)
					{
						num = 4;
						continue;
					}
					goto IL_0104;
				case 9:
					array = keys;
					num2 = 0;
					goto IL_0180;
				case 6:
					if (int.TryParse(text.Trim(), out result))
					{
						num = 2;
						continue;
					}
					goto IL_0104;
				case 5:
					{
						return null;
					}
					IL_01a3:
					num = 0;
					continue;
					IL_0180:
					num = 1;
					continue;
					IL_0104:
					num = 3;
					continue;
				}
				if (keys.Length != 0)
				{
					num = 9;
					continue;
				}
				break;
			}
			goto IL_018c;
			IL_018c:
			num = 12;
			goto IL_000c;
		}

		private static string ExtractImageName(MSDKNoticeInfo noticeInfo, NoticeExtraMeta extraMeta)
		{
			int num;
			if (extraMeta != null)
			{
				num = 3;
				goto IL_0008;
			}
			object obj = null;
			goto IL_00cc;
			IL_0008:
			MSDKNoticePictureInfo mSDKNoticePictureInfo = default;
			object value = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return ((MSDKNoticePictureInfo)(mSDKNoticePictureInfo)).NoticePicTitle.Trim();
				case 0:
					num = ((!string.IsNullOrWhiteSpace(((MSDKNoticePictureInfo)(mSDKNoticePictureInfo)).NoticePicTitle)) ? 5 : 2);
					continue;
				case 4:
					mSDKNoticePictureInfo = NoticeSDKModule.GetPrimaryPictureInfo((MSDKNoticeInfo)(noticeInfo));
					if (mSDKNoticePictureInfo != null)
					{
						num = 0;
						continue;
					}
					return string.Empty;
				case 6:
					return ((NoticeSDKModule.NoticeExtraMeta)(extraMeta)).ImageName;
				case 1:
					num = ((!string.IsNullOrEmpty((string)value)) ? 6 : 4);
					continue;
				case 2:
					return NoticeSDKModule.ExtractPictureFileName((string)(((MSDKNoticePictureInfo)(mSDKNoticePictureInfo)).NoticePicUrl));
				}
				break;
			}
			obj = ((NoticeSDKModule.NoticeExtraMeta)(extraMeta)).ImageName;
			goto IL_00cc;
			IL_00cc:
			value = obj;
			num = 1;
			goto IL_0008;
		}

		private static string ExtractIconImageName(MSDKNoticeInfo noticeInfo, NoticeExtraMeta extraMeta)
		{
			int num;
			if (extraMeta != null)
			{
				num = 1;
				goto IL_0008;
			}
			object obj = null;
			goto IL_0063;
			IL_0008:
			object value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (string.IsNullOrEmpty((string)value) ? 2 : 3);
					continue;
				case 3:
					return ((NoticeSDKModule.NoticeExtraMeta)(extraMeta)).IconImageName;
				case 2:
					return NoticeSDKModule.ExtractImageName((MSDKNoticeInfo)(noticeInfo), (NoticeSDKModule.NoticeExtraMeta)(extraMeta));
				}
				break;
			}
			obj = ((NoticeSDKModule.NoticeExtraMeta)(extraMeta)).IconImageName;
			goto IL_0063;
			IL_0063:
			value = obj;
			num = 0;
			goto IL_0008;
		}

		private static string ExtractPictureFileName(string url)
		{
			int num2 = default;
						goto __obf_state_1227_default;
			__obf_state_1227_default:
				if (string.IsNullOrWhiteSpace(url))
				{
					return string.Empty;
				}
				goto __obf_state_1227_3;
			__obf_state_1227_4:
				return url.Trim();
			__obf_state_1227_3:
				{
					int val = url.LastIndexOf("/", (StringComparison)ExprUtility.Add((2018297415), (-2018297411)));
					int val2 = url.LastIndexOf("\\", (StringComparison)(4));
					num2 = Math.Max(val, val2);
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1227_0;
					}
					goto IL_0022;
				}
			__obf_state_1227_0:
				if (num2 < ExprUtility.Subtract((url.Length), (1)))
				{
					goto __obf_state_1227_1;
				}
				goto IL_0022;
			__obf_state_1227_1:
				{
					return url.Substring(ExprUtility.Add((num2), (1))).Trim();
				}
			IL_0022:
				goto __obf_state_1227_4;


		}

		private static string SafeTrim(string value)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return value.Trim();
				}
				if (!string.IsNullOrWhiteSpace(value))
				{
					num = 1;
					continue;
				}
				return string.Empty;
			}
		}

		private static List<NoticeData> SortNotices(IEnumerable<NoticeData> notices)
		{
			if (notices != null)
			{
				int num = 1;
				Func<NoticeData, bool> func = default;
				IEnumerable<NoticeData> enumerable = default;
				while (true)
				{
					IEnumerable<NoticeData> enumerable2;
					Func<NoticeData, bool> func2;
					switch (num)
					{
					default:
						enumerable2 = notices;
						func2 = <>c.<>9__33_0;
						if (func2 == null)
						{
							func = func2;
							enumerable = enumerable2;
							num = 2;
							break;
						}
						goto IL_005f;
					case 2:
						enumerable2 = enumerable;
						func2 = (<>c.<>9__33_0 = (NoticeData n) => n != null);
						goto IL_005f;
					case 0:
						{
							List<NoticeData> list = ((IEnumerable<NoticeData>)(((IEnumerable<NoticeData>)(enumerable)).Where((Func<NoticeData, bool>)(func)))).ToList();
							list.Sort(NoticeComparer);
							return list;
						}
						IL_005f:
						func = func2;
						enumerable = enumerable2;
						num = 0;
						break;
					}
				}
			}
			return new List<NoticeData>();
		}
	}
}
