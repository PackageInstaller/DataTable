namespace VGame.Function.MyIdol
{
	[FriendOf(typeof(MyIdolRunningComponent))]
	public static class MyIdolRunningComponentSystem
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<SupportLetterData> <>9__3_0;

			internal int <GetDefaultSupportLetterComparer>b__3_0(SupportLetterData lhs, SupportLetterData rhs)
			{
				return rhs.Num.CompareTo(lhs.Num);
			}
		}

		public static void SyncFromMyIdolMainInfo(this MyIdolRunningComponent self, ZoneMyidolMainInfo info)
		{
			int num = 2;
			MyIdolRunningComponent myIdolRunningComponent12 = default;
			ZoneMyidolStreamerInfo zoneMyidolStreamerInfo5 = default;
			MyIdolRunningComponent myIdolRunningComponent7 = default;
			long totalLetterCount = default;
			ZoneMyidolStreamerInfo zoneMyidolStreamerInfo3 = default;
			MyIdolRunningComponent myIdolRunningComponent9 = default;
			MyIdolRunningComponent myIdolRunningComponent6 = default;
			object obj = default;
			ZoneMyidolStreamerInfo zoneMyidolStreamerInfo2 = default;
			MyIdolRunningComponent myIdolRunningComponent3 = default;
			MyIdolRunningComponent myIdolRunningComponent4 = default;
			MyIdolRunningComponent myIdolRunningComponent10 = default;
			long lastReceiveTimestamp = default;
			ZoneMyidolPlayerInfo zoneMyidolPlayerInfo2 = default;
			MyIdolRunningComponent myIdolRunningComponent = default;
			int num2 = default;
			while (true)
			{
				MyIdolRunningComponent myIdolRunningComponent11;
				object obj2;
				MyIdolRunningComponent myIdolRunningComponent5;
				int num4;
				MyIdolRunningComponent myIdolRunningComponent8;
				long num5;
				MyIdolRunningComponent myIdolRunningComponent2;
				long num3;
				switch (num)
				{
				case 1:
					myIdolRunningComponent11 = myIdolRunningComponent12;
					obj2 = ((ZoneMyidolStreamerInfo)(zoneMyidolStreamerInfo5)).TagDistribution;
					goto IL_01e6;
				case 4:
					myIdolRunningComponent11 = myIdolRunningComponent12;
					obj2 = null;
					goto IL_01e6;
				case 5:
				{
					myIdolRunningComponent7.TotalLetterCount = totalLetterCount;
					ZoneMyidolStreamerInfo zoneMyidolStreamerInfo6 = ((ZoneMyidolMainInfo)(info)).StreamerInfo;
					if (zoneMyidolStreamerInfo6 == null)
					{
						zoneMyidolStreamerInfo3 = zoneMyidolStreamerInfo6;
						myIdolRunningComponent9 = self;
						num = 6;
					}
					else
					{
						zoneMyidolStreamerInfo3 = zoneMyidolStreamerInfo6;
						myIdolRunningComponent9 = self;
						num = 14;
					}
					break;
				}
				case 10:
				{
					myIdolRunningComponent6.Letters = ServerDataConverter.ToSortedList((IEnumerable<MyidolTagDistributionItem>)(obj), (Func<MyidolTagDistributionItem, SupportLetterData>)(new Func<MyidolTagDistributionItem, SupportLetterData>(GetSupportLetterDataFromServer)), (Comparer<SupportLetterData>)(MyIdolRunningComponentSystem.GetDefaultSupportLetterComparer()));
					ZoneMyidolStreamerInfo zoneMyidolStreamerInfo = ((ZoneMyidolMainInfo)(info)).StreamerInfo;
					if (zoneMyidolStreamerInfo == null)
					{
						zoneMyidolStreamerInfo2 = zoneMyidolStreamerInfo;
						myIdolRunningComponent3 = self;
						num = 11;
					}
					else
					{
						zoneMyidolStreamerInfo2 = zoneMyidolStreamerInfo;
						myIdolRunningComponent3 = self;
						num = 12;
					}
					break;
				}
				case 0:
					myIdolRunningComponent5 = myIdolRunningComponent4;
					num4 = 0;
					goto IL_026c;
				case 3:
				{
					ZoneMyidolStreamerInfo zoneMyidolStreamerInfo4 = ((ZoneMyidolMainInfo)(info)).StreamerInfo;
					if (zoneMyidolStreamerInfo4 == null)
					{
						zoneMyidolStreamerInfo5 = zoneMyidolStreamerInfo4;
						myIdolRunningComponent12 = self;
						num = 4;
					}
					else
					{
						zoneMyidolStreamerInfo5 = zoneMyidolStreamerInfo4;
						myIdolRunningComponent12 = self;
						num = 1;
					}
					break;
				}
				default:
					num = ((!((PlayerComponent)(((Entity)(self)).PlayerComp())).IsStreamerAccount()) ? 8 : 3);
					break;
				case 13:
					myIdolRunningComponent10.LastReceiveTimestamp = lastReceiveTimestamp;
					self.StreamerGetCDSec = ((ZoneMyidolMainInfo)(info)).StreamerGetCdSec;
					return;
				case 6:
					myIdolRunningComponent8 = myIdolRunningComponent9;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_023f;
				case 14:
					myIdolRunningComponent8 = myIdolRunningComponent9;
					num5 = ((ZoneMyidolStreamerInfo)(zoneMyidolStreamerInfo3)).LastCalcTimestamp;
					goto IL_023f;
				case 7:
					myIdolRunningComponent5 = myIdolRunningComponent4;
					num4 = ((ZoneMyidolPlayerInfo)(zoneMyidolPlayerInfo2)).LetterExp;
					goto IL_026c;
				case 12:
					myIdolRunningComponent2 = myIdolRunningComponent3;
					num3 = ((ZoneMyidolStreamerInfo)(zoneMyidolStreamerInfo2)).TotalDisplayLetterNum;
					goto IL_0212;
				case 8:
				{
					ZoneMyidolPlayerInfo zoneMyidolPlayerInfo = ((ZoneMyidolMainInfo)(info)).PlayerInfo;
					if (zoneMyidolPlayerInfo == null)
					{
						zoneMyidolPlayerInfo2 = zoneMyidolPlayerInfo;
						myIdolRunningComponent4 = self;
						num = 0;
					}
					else
					{
						zoneMyidolPlayerInfo2 = zoneMyidolPlayerInfo;
						myIdolRunningComponent4 = self;
						num = 7;
					}
					break;
				}
				case 11:
					myIdolRunningComponent2 = myIdolRunningComponent3;
					num3 = 0;
					goto IL_0212;
				case 9:
					{
						myIdolRunningComponent.LetterExp = num2;
						self.CanFollowIdols = ServerDataConverter.ToList((IEnumerable<int>)(((ZoneMyidolMainInfo)(info)).CanFollowList), (Func<int, cfg.ip_character.IPCharacterEnum>)(new Func<int, cfg.ip_character.IPCharacterEnum>(GetCanFollowIdolDataFromServer)));
						return;
					}
					IL_026c:
					num2 = num4;
					myIdolRunningComponent = myIdolRunningComponent5;
					num = 9;
					break;
					IL_0212:
					totalLetterCount = num3;
					myIdolRunningComponent7 = myIdolRunningComponent2;
					num = 5;
					break;
					IL_023f:
					lastReceiveTimestamp = num5;
					myIdolRunningComponent10 = myIdolRunningComponent8;
					num = 13;
					break;
					IL_01e6:
					obj = obj2;
					myIdolRunningComponent6 = myIdolRunningComponent11;
					num = 10;
					break;
				}
			}
		}

		public static void SyncFromMyIdolStreamerReward(this MyIdolRunningComponent self, ZoneStreamerMyidolRewardResp info)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PlayerComponent)(((Entity)(self)).PlayerComp())).IsStreamerAccount())
					{
						break;
					}
					return;
				case 1:
					self.Letters = ServerDataConverter.ToSortedList((IEnumerable<MyidolTagDistributionItem>)(((ZoneStreamerMyidolRewardResp)(info)).TagDistribution), (Func<MyidolTagDistributionItem, SupportLetterData>)(new Func<MyidolTagDistributionItem, SupportLetterData>(GetSupportLetterDataFromServer)), (Comparer<SupportLetterData>)(MyIdolRunningComponentSystem.GetDefaultSupportLetterComparer()));
					self.TotalLetterCount = ((ZoneStreamerMyidolRewardResp)(info)).TotalDisplayLetterNum;
					self.LastReceiveTimestamp = ((ZoneStreamerMyidolRewardResp)(info)).LastCalcTimestamp;
					return;
				}
				num = 1;
			}
		}

		private static cfg.ip_character.IPCharacterEnum GetCanFollowIdolDataFromServer(int ipId)
		{
			return (cfg.ip_character.IPCharacterEnum)ipId;
		}

		private static Comparer<SupportLetterData> GetDefaultSupportLetterComparer()
		{
			int num = 1;
			Comparison<SupportLetterData> comparison = default;
			while (true)
			{
				Comparison<SupportLetterData> comparison2;
				switch (num)
				{
				default:
					comparison2 = <>c.<>9__3_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						num = 2;
						break;
					}
					goto IL_004f;
				case 2:
					comparison2 = (<>c.<>9__3_0 = (SupportLetterData lhs, SupportLetterData rhs) => rhs.Num.CompareTo(lhs.Num));
					goto IL_004f;
				case 0:
					{
						return Comparer<SupportLetterData>.Create(comparison);
					}
					IL_004f:
					comparison = comparison2;
					num = 0;
					break;
				}
			}
		}

		internal static SupportLetterData GetSupportLetterDataFromServer(MyidolTagDistributionItem info)
		{
			return new SupportLetterData
			{
				ID = ((MyidolTagDistributionItem)(info)).TagId,
				Num = ((MyidolTagDistributionItem)(info)).Count
			};
		}

		public static long GetLetterExp(this MyIdolRunningComponent self)
		{
			return self.LetterExp;
		}

		public static List<SupportLetterData> GetSupportLetters(this MyIdolRunningComponent self)
		{
			return self.Letters;
		}

		public static long GetTotalSupportLetterCount(this MyIdolRunningComponent self)
		{
			return self.TotalLetterCount;
		}

		public static long GetLastReceiveTimestamp(this MyIdolRunningComponent self)
		{
			return self.LastReceiveTimestamp;
		}

		public static int GetStreamerGetCDSec(this MyIdolRunningComponent self)
		{
			return self.StreamerGetCDSec;
		}

		public static List<cfg.ip_character.IPCharacterEnum> GetCanFollowIdols(this MyIdolRunningComponent self)
		{
			return self.CanFollowIdols;
		}

		public static bool TryGetVideoMuteResult(this MyIdolRunningComponent self)
		{
			return ((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).GetBoolAccountPref((string)("MyIdolVideoMuteResult"), (((byte)(0))) != 0);
		}

		public static void SetVideoMuteResult(this MyIdolRunningComponent self, bool result)
		{
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).SetBoolAccountPref((string)("MyIdolVideoMuteResult"), ((result ? ((byte)1) : ((byte)0))) != 0, (string)("default"));
		}
	}
}
