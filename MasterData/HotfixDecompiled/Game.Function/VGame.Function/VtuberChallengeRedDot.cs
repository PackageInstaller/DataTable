namespace VGame.Function
{
	public static class VtuberChallengeRedDot
	{
		private const string KeyPrefix = "VtuberChallenge.RedDot.";

		public static bool IsFinalBattleBatch(ZoneAct2BatchInfo batch)
		{
			int num;
			if (batch != null)
			{
				num = 3;
				goto IL_0008;
			}
			object obj = null;
			goto IL_0068;
			IL_0008:
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((CActivityInfo)(((ZoneAct2BatchInfo)(batch)).ActivityInfo)).IsFinalBattle;
				case 0:
					num = ((obj2 == null) ? 2 : 1);
					continue;
				case 2:
					return (byte)(0) != 0;
				}
				break;
			}
			obj = ((ZoneAct2BatchInfo)(batch)).ActivityInfo;
			goto IL_0068;
			IL_0068:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}

		public static bool IsNormalBatch(ZoneAct2BatchInfo batch)
		{
			int num;
			if (batch != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_002c;
			IL_002c:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return (VtuberChallengeRedDot.IsEntertainmentBatch((CActivityInfo)(((ZoneAct2BatchInfo)(batch)).ActivityInfo), (ZoneAct2BatchInfo)(batch)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return (byte)(0) != 0;
				}
				if (VtuberChallengeRedDot.IsFinalBattleBatch((ZoneAct2BatchInfo)(batch)))
				{
					break;
				}
				num = 1;
			}
			goto IL_002c;
		}

		public static bool IsEntertainmentBatch(CActivityInfo info, ZoneAct2BatchInfo batch)
		{
			int num;
			if (info != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0070;
			IL_0070:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(batch)).VtuberList)).Count == ExprUtility.Multiply((-1691519837), (0));
				case 3:
					return (byte)(0) != 0;
				case 2:
					return ((CActivityInfo)(info)).ShownTeamID == (Cfg.Teamname.TeamID)(0);
				}
				if (((CActivityInfo)(info)).IsFinalBattle)
				{
					break;
				}
				num = ((batch == null) ? 2 : 0);
			}
			goto IL_0070;
		}

		public static bool HasRedDot(LocalStorageComponent storage, int actId, ActivityData data, IReadOnlyList<CActivityInfo> batchList, long actEndTimeSec, long nowMs)
		{
			int num = 14;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			ZoneAct2Detail zoneAct2Detail = default;
			RepeatedField<ZoneAct2BatchInfo> repeatedField = default;
			int num2 = default;
			int num3 = default;
			ZoneAct2BatchInfo zoneAct2BatchInfo = default;
			int num5 = default;
			LocalStorageComponent localStorageComponent2 = default;
			LocalStorageComponent localStorageComponent3 = default;
			int num6 = default;
			object obj3 = default;
			object obj4 = default;
			while (true)
			{
				object obj;
				LocalStorageComponent localStorageComponent;
				int num4;
				object obj2;
				switch (num)
				{
				case 1:
				{
					ZoneAct2Detail zoneAct2Detail2 = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).Act2Detail;
					if (zoneAct2Detail2 == null)
					{
						zoneAct2Detail = zoneAct2Detail2;
						num = 21;
					}
					else
					{
						zoneAct2Detail = zoneAct2Detail2;
						num = 0;
					}
					break;
				}
				case 5:
					if (((RepeatedField<ZoneAct2BatchInfo>)(repeatedField)).Count > 0)
					{
						num = 7;
						break;
					}
					goto IL_008c;
				case 4:
					num2 = 0;
					goto IL_01c6;
				case 18:
				{
					ZoneAct2BatchInfo zoneAct2BatchInfo2 = ((RepeatedField<ZoneAct2BatchInfo>)(repeatedField))[(num3)];
					if (zoneAct2BatchInfo2 == null)
					{
						zoneAct2BatchInfo = zoneAct2BatchInfo2;
						num5 = actId;
						localStorageComponent2 = storage;
						num = 3;
					}
					else
					{
						zoneAct2BatchInfo = zoneAct2BatchInfo2;
						num5 = actId;
						localStorageComponent2 = storage;
						num = 12;
					}
					break;
				}
				case 15:
					num = (VtuberChallengeRedDot.IsBatchRedDot((LocalStorageComponent)(localStorageComponent3), (num6), (CActivityInfo)(obj3), (ZoneAct2BatchInfo)(((RepeatedField<ZoneAct2BatchInfo>)(repeatedField))[(num3)]), (nowMs)) ? 23 : 13);
					break;
				case 21:
					obj = null;
					goto IL_034e;
				case 12:
					localStorageComponent = localStorageComponent2;
					num4 = num5;
					obj2 = ((ZoneAct2BatchInfo)(zoneAct2BatchInfo)).ActivityInfo;
					goto IL_037d;
				default:
					if (VtuberChallengeRedDot.IsActEnded((actEndTimeSec), (nowMs)))
					{
						num = 16;
						break;
					}
					if (data == null)
					{
						obj = null;
						goto IL_034e;
					}
					num = 24;
					break;
				case 22:
					obj = null;
					goto IL_034e;
				case 11:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					localStorageComponent = localStorageComponent2;
					num4 = num5;
					obj2 = null;
					goto IL_037d;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 24:
				{
					ZoneActClientDetailInfo detail = data.Detail;
					if (detail == null)
					{
						zoneActClientDetailInfo = detail;
						num = 22;
					}
					else
					{
						zoneActClientDetailInfo = detail;
						num = 1;
					}
					break;
				}
				case 17:
					num = ((!VtuberChallengeRedDot.IsBatchRedDot((LocalStorageComponent)(storage), (actId), (CActivityInfo)(batchList[num2]), (ZoneAct2BatchInfo)(null), (nowMs))) ? 2 : 11);
					break;
				case 20:
					repeatedField = (RepeatedField<ZoneAct2BatchInfo>)obj4;
					if (repeatedField != null)
					{
						num = 5;
						break;
					}
					goto IL_008c;
				case 16:
					return (byte)(0) != 0;
				case 13:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_02eb;
				case 23:
					return (byte)(1) != 0;
				case 19:
					num = ((num3 < ((RepeatedField<ZoneAct2BatchInfo>)(repeatedField)).Count) ? 18 : 6);
					break;
				case 0:
					obj = ((ZoneAct2Detail)(zoneAct2Detail)).BatchList;
					goto IL_034e;
				case 7:
					num3 = 0;
					goto IL_02eb;
				case 2:
					num2 += 1;
					goto IL_01c6;
				case 6:
					return VtuberChallengeRedDot.HasClaimableTaskReward((ActivityData)(data));
				case 8:
					num = ((num2 >= batchList.Count) ? 9 : 17);
					break;
				case 9:
					{
						return (byte)(0) != 0;
					}
					IL_008c:
					num = ((batchList == null) ? 10 : 4);
					break;
					IL_037d:
					obj3 = obj2;
					num6 = num4;
					localStorageComponent3 = localStorageComponent;
					num = 15;
					break;
					IL_02eb:
					num = 19;
					break;
					IL_034e:
					obj4 = obj;
					num = 20;
					break;
					IL_01c6:
					num = 8;
					break;
				}
			}
		}

		public static bool HasClaimableTaskReward(ActivityData data)
		{
			int num;
			if (data != null)
			{
				num = 10;
				goto IL_000b;
			}
			object obj = null;
			goto IL_017f;
			IL_000b:
			int num2 = default;
			RepeatedField<ZoneActTaskDataItemMsg> repeatedField = default;
			ZoneActTaskDataItemMsg zoneActTaskDataItemMsg = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 8:
					num = ((num2 < ((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField)).Count) ? 2 : 6);
					continue;
				case 11:
					num2 = 0;
					goto IL_0095;
				case 2:
					zoneActTaskDataItemMsg = ((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField))[(num2)];
					if (zoneActTaskDataItemMsg != null)
					{
						num = 0;
						continue;
					}
					goto IL_013b;
				default:
				{
					ZoneActClientDetailInfo detail = data.Detail;
					if (detail == null)
					{
						zoneActClientDetailInfo = detail;
						num = 3;
					}
					else
					{
						zoneActClientDetailInfo = detail;
						num = 9;
					}
					continue;
				}
				case 4:
					num2 += 1;
					goto IL_0095;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					obj = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).TaskList;
					break;
				case 0:
					if (((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg)).Status == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						continue;
					}
					goto IL_013b;
				case 3:
					obj = null;
					break;
				case 5:
					repeatedField = (RepeatedField<ZoneActTaskDataItemMsg>)obj2;
					num = ((repeatedField == null) ? 7 : 11);
					continue;
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_013b:
					num = 4;
					continue;
					IL_0095:
					num = 8;
					continue;
				}
				break;
			}
			goto IL_017f;
			IL_017f:
			obj2 = obj;
			num = 5;
			goto IL_000b;
		}

		public static bool IsBatchRedDot(LocalStorageComponent storage, int actId, CActivityInfo info, ZoneAct2BatchInfo batch, long nowMs)
		{
			int num = 13;
			int num3 = default;
			ActivityMemberInfoItem activityMemberInfoItem = default;
			RepeatedField<ActivityMemberInfoItem> repeatedField2 = default;
			RepeatedField<ZoneAct2VtuberBrief> repeatedField = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num3 += 1;
					goto IL_0099;
				case 10:
					if (VtuberChallengeRedDot.CanShowLiveRedDot((ZoneAct2BatchInfo)(batch), ((int)((ActivityMemberInfoItem)(activityMemberInfoItem)).Ipid)))
					{
						num = 2;
						break;
					}
					goto IL_00e8;
				case 19:
					activityMemberInfoItem = ((RepeatedField<ActivityMemberInfoItem>)(repeatedField2))[(num3)];
					if (VtuberChallengeRedDot.IsMemberLive((CActivityInfo)(info), (ActivityMemberInfoItem)(activityMemberInfoItem), (nowMs)))
					{
						num = 10;
						break;
					}
					goto IL_00e8;
				case 7:
					if (VtuberChallengeRedDot.IsEntertainmentBatch((CActivityInfo)(info), (ZoneAct2BatchInfo)(batch)))
					{
						goto IL_0063;
					}
					num = 11;
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(1) != 0;
				case 17:
					num = ((!VtuberChallengeRedDot.IsVtuberQuestRedDot((LocalStorageComponent)(storage), (actId), (ZoneAct2BatchInfo)(batch), (ZoneAct2VtuberBrief)(((RepeatedField<ZoneAct2VtuberBrief>)(repeatedField))[(num2)]))) ? 15 : 14);
					break;
				default:
					num = (VtuberChallengeRedDot.IsBatchOpen((CActivityInfo)(info), (nowMs)) ? 5 : 3);
					break;
				case 14:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					if (!((CActivityInfo)(info)).IsFinalBattle)
					{
						num = 7;
						break;
					}
					goto IL_0063;
				case 11:
					repeatedField2 = ((CActivityInfo)(info)).ActivityMemberInfoList;
					num3 = 0;
					goto IL_0099;
				case 0:
					repeatedField = ((ZoneAct2BatchInfo)(batch)).VtuberList;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_014f;
				case 16:
					if (num2 < ((RepeatedField<ZoneAct2VtuberBrief>)(repeatedField)).Count)
					{
						num = 17;
						break;
					}
					goto IL_0137;
				case 6:
					if (num3 >= ((RepeatedField<ActivityMemberInfoItem>)(repeatedField2)).Count)
					{
						if (batch != null)
						{
							num = 0;
							break;
						}
						goto IL_0137;
					}
					num = 19;
					break;
				case 2:
					if (!VtuberChallengeRedDot.IsRead((LocalStorageComponent)(storage), (string)(VtuberChallengeRedDot.VtuberKey((actId), (((CActivityInfo)(info)).ID), ((int)((ActivityMemberInfoItem)(activityMemberInfoItem)).Ipid)))))
					{
						num = 18;
						break;
					}
					goto IL_00e8;
				case 15:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_014f;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((!VtuberChallengeRedDot.IsRead((LocalStorageComponent)(storage), (string)(VtuberChallengeRedDot.BatchKey((actId), (((CActivityInfo)(info)).ID))))) ? 8 : 1);
					break;
				case 18:
					return (byte)(1) != 0;
				case 12:
					{
						return (byte)(0) != 0;
					}
					IL_0099:
					num = 6;
					break;
					IL_0137:
					num = 12;
					break;
					IL_0063:
					num = 9;
					break;
					IL_014f:
					num = 16;
					break;
					IL_00e8:
					num = 4;
					break;
				}
			}
		}

		public static bool IsVtuberRedDot(LocalStorageComponent storage, int actId, ZoneAct2BatchInfo batch, ZoneAct2VtuberBrief vtuber, long nowMs)
		{
			int num;
			if (batch != null)
			{
				num = 1;
				goto IL_000b;
			}
			object obj = null;
			goto IL_0179;
			IL_000b:
			CActivityInfo cActivityInfo = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					cActivityInfo = (CActivityInfo)obj2;
					num = ((cActivityInfo != null && vtuber != null) ? 5 : 8);
					continue;
				case 7:
				{
					ActivityMemberInfoItem activityMemberInfoItem = VtuberChallengeRedDot.FindMemberInfo((CActivityInfo)(cActivityInfo), (((ZoneAct2VtuberBrief)(vtuber)).VtuberIpId));
					num = ((!VtuberChallengeRedDot.IsMemberLive((CActivityInfo)(cActivityInfo), (ActivityMemberInfoItem)(activityMemberInfoItem), (nowMs))) ? 4 : 0);
					continue;
				}
				case 9:
					return (byte)(1) != 0;
				case 6:
					num = ((((ZoneAct2VtuberBrief)(vtuber)).Status == EnumAct2VtuberStatus.EAct2VtuberStatusNotSubmit) ? 7 : 2);
					continue;
				case 2:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = (VtuberChallengeRedDot.IsVtuberQuestRedDot((LocalStorageComponent)(storage), (actId), (ZoneAct2BatchInfo)(batch), (ZoneAct2VtuberBrief)(vtuber)) ? 9 : 6);
					continue;
				case 0:
					return (VtuberChallengeRedDot.IsRead((LocalStorageComponent)(storage), (string)(VtuberChallengeRedDot.VtuberKey((actId), (((CActivityInfo)(cActivityInfo)).ID), (((ZoneAct2VtuberBrief)(vtuber)).VtuberIpId)))) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 4:
					return (byte)(0) != 0;
				}
				break;
			}
			obj = ((ZoneAct2BatchInfo)(batch)).ActivityInfo;
			goto IL_0179;
			IL_0179:
			obj2 = obj;
			num = 3;
			goto IL_000b;
		}

		public static bool IsVtuberQuestRedDot(LocalStorageComponent storage, int actId, ZoneAct2BatchInfo batch, ZoneAct2VtuberBrief vtuber)
		{
			object obj;
			if (batch == null)
			{
				obj = null;
				goto IL_0080;
			}
			int num = 0;
			goto IL_0008;
			IL_0008:
			CActivityInfo cActivityInfo = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					cActivityInfo = (CActivityInfo)obj2;
					if (cActivityInfo != null && vtuber != null)
					{
						num = 4;
						continue;
					}
					goto IL_0061;
				case 4:
					if (((ZoneAct2VtuberBrief)(vtuber)).Status != EnumAct2VtuberStatus.EAct2VtuberStatusNotSubmit)
					{
						num = 3;
						continue;
					}
					goto IL_0061;
				case 3:
					{
						return (VtuberChallengeRedDot.IsRead((LocalStorageComponent)(storage), (string)(VtuberChallengeRedDot.QuestKey((actId), (((CActivityInfo)(cActivityInfo)).ID), (((ZoneAct2VtuberBrief)(vtuber)).VtuberIpId)))) ? 1 : 0) == 0;
					}
					IL_0061:
					num = 1;
					continue;
				}
				break;
			}
			obj = ((ZoneAct2BatchInfo)(batch)).ActivityInfo;
			goto IL_0080;
			IL_0080:
			obj2 = obj;
			num = 2;
			goto IL_0008;
		}

		public static bool IsMemberLive(CActivityInfo info, ActivityMemberInfoItem member, long nowMs)
		{
			int num;
			if (info != null && member != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0027;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return nowMs < ExprUtility.Multiply((((ActivityMemberInfoItem)(member)).EndTime), (ExprUtility.Multiply((654786763), (-1431824712))));
				case 4:
					num = ((nowMs >= ((ActivityMemberInfoItem)(member)).BeginTime * (1000)) ? 2 : 0);
					continue;
				case 3:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				}
				if (!string.IsNullOrEmpty(((ActivityMemberInfoItem)(member)).LiveUrl))
				{
					num = 4;
					continue;
				}
				break;
			}
			goto IL_0027;
			IL_0027:
			num = 3;
			goto IL_0008;
		}

		public static bool IsBatchOpen(CActivityInfo info, long nowMs)
		{
			int num = ((info != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((nowMs < ExprUtility.Multiply((((CActivityInfo)(info)).ThisBatchBeginTime), (1000))) ? 0 : 4);
					break;
				case 5:
					return nowMs < ExprUtility.Multiply((((CActivityInfo)(info)).ThisBatchEndTime), (1000));
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((((CActivityInfo)(info)).ThisBatchEndTime <= 0) ? 3 : 5);
					break;
				case 3:
					return (byte)(1) != 0;
				}
			}
		}

		private static bool CanShowLiveRedDot(ZoneAct2BatchInfo batch, int ipId)
		{
			int num;
			if (batch != null)
			{
				num = 5;
				goto IL_000b;
			}
			object obj = null;
			goto IL_014e;
			IL_000b:
			ZoneAct2VtuberBrief zoneAct2VtuberBrief = default;
			RepeatedField<ZoneAct2VtuberBrief> repeatedField = default;
			int num2 = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					zoneAct2VtuberBrief = ((RepeatedField<ZoneAct2VtuberBrief>)(repeatedField))[(num2)];
					if (zoneAct2VtuberBrief != null)
					{
						num = 7;
						continue;
					}
					goto IL_00b7;
				case 6:
					num2 += 1;
					goto IL_0082;
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0082;
				case 3:
					return ((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)).Status == (EnumAct2VtuberStatus)ExprUtility.Multiply((-1691519837), (0));
				case 8:
					return (byte)(1) != 0;
				case 1:
					num = ((num2 >= ((RepeatedField<ZoneAct2VtuberBrief>)(repeatedField)).Count) ? 9 : 0);
					continue;
				case 7:
					if (((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)).VtuberIpId == ipId)
					{
						num = 3;
						continue;
					}
					goto IL_00b7;
				case 2:
					repeatedField = (RepeatedField<ZoneAct2VtuberBrief>)obj2;
					num = ((repeatedField != null) ? 4 : 8);
					continue;
				case 9:
					{
						return (byte)(1) != 0;
					}
					IL_0082:
					num = 1;
					continue;
					IL_00b7:
					num = 6;
					continue;
				}
				break;
			}
			obj = ((ZoneAct2BatchInfo)(batch)).VtuberList;
			goto IL_014e;
			IL_014e:
			obj2 = obj;
			num = 2;
			goto IL_000b;
		}

		public static ActivityMemberInfoItem FindMemberInfo(CActivityInfo info, int ipId)
		{
			int num;
			if (info != null)
			{
				num = 4;
				goto IL_0008;
			}
			object obj = null;
			goto IL_00e8;
			IL_0008:
			ActivityMemberInfoItem activityMemberInfoItem = default;
			RepeatedField<ActivityMemberInfoItem> repeatedField = default;
			int num2 = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					activityMemberInfoItem = ((RepeatedField<ActivityMemberInfoItem>)(repeatedField))[(num2)];
					if (activityMemberInfoItem != null)
					{
						num = 0;
						continue;
					}
					goto IL_0040;
				case 6:
					repeatedField = (RepeatedField<ActivityMemberInfoItem>)obj2;
					if (repeatedField == null)
					{
						return null;
					}
					num = 5;
					continue;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ca;
				case 3:
					if (num2 < ((RepeatedField<ActivityMemberInfoItem>)(repeatedField)).Count)
					{
						num = 2;
						continue;
					}
					return null;
				case 0:
					if (((ActivityMemberInfoItem)(activityMemberInfoItem)).Ipid == (Cfg.IpCharacter.IPCharacterEnum)ipId)
					{
						return activityMemberInfoItem;
					}
					goto IL_0040;
				case 1:
					{
						num2 += 1;
						goto IL_00ca;
					}
					IL_0040:
					num = 1;
					continue;
					IL_00ca:
					num = 3;
					continue;
				}
				break;
			}
			obj = ((CActivityInfo)(info)).ActivityMemberInfoList;
			goto IL_00e8;
			IL_00e8:
			obj2 = obj;
			num = 6;
			goto IL_0008;
		}

		public static bool HasBatchConfig(IReadOnlyList<CActivityInfo> batchList)
		{
			return ((batchList == null) ? 0 : 1) switch
			{
				0 => (byte)(0) != 0, 
				_ => batchList.Count > ExprUtility.Multiply((-1691519837), (0)), 
			};
		}

		private static bool IsActEnded(long actEndTimeSec, long nowMs)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((nowMs < ExprUtility.Multiply((actEndTimeSec), (1000))) ? 1 : 0) == 0;
				case 1:
					return (byte)(0) != 0;
				}
				num = ((actEndTimeSec <= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 2);
			}
		}

		public static long GetNextChangeTimeMs(IReadOnlyList<CActivityInfo> batchList, long actEndTimeSec, long nowMs)
		{
			int num;
			if (batchList != null)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_021e;
			IL_021e:
			num = 3;
			goto IL_000c;
			IL_000c:
			int num4 = default;
			CActivityInfo cActivityInfo = default;
			ActivityMemberInfoItem activityMemberInfoItem = default;
			long num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num4 >= ((RepeatedField<ActivityMemberInfoItem>)(((CActivityInfo)(cActivityInfo)).ActivityMemberInfoList)).Count)
					{
						goto IL_00ba;
					}
					num = 10;
					continue;
				case 9:
					if (!string.IsNullOrEmpty(((ActivityMemberInfoItem)(activityMemberInfoItem)).LiveUrl))
					{
						num = 13;
						continue;
					}
					goto IL_022a;
				case 4:
					if (((CActivityInfo)(cActivityInfo)).ActivityMemberInfoList != null)
					{
						num = 5;
						continue;
					}
					goto IL_00ba;
				case 5:
					num4 = 0;
					goto IL_0283;
				case 11:
					if (!VtuberChallengeRedDot.IsEntertainmentBatch((CActivityInfo)(cActivityInfo), (ZoneAct2BatchInfo)(null)))
					{
						num = 4;
						continue;
					}
					goto IL_00ba;
				case 6:
					num3 = VtuberChallengeRedDot.PickEarlier((num3), (ExprUtility.Multiply((((CActivityInfo)(cActivityInfo)).ThisBatchBeginTime), (ExprUtility.Multiply((654786763), (-1431824712))))), (nowMs));
					num3 = VtuberChallengeRedDot.PickEarlier((num3), (((CActivityInfo)(cActivityInfo)).ThisBatchEndTime * ExprUtility.Multiply((654786763), (-1431824712))), (nowMs));
					if (!((CActivityInfo)(cActivityInfo)).IsFinalBattle)
					{
						num = 11;
						continue;
					}
					goto IL_00ba;
				case 14:
					num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0283;
				case 13:
					num3 = VtuberChallengeRedDot.PickEarlier((num3), (((ActivityMemberInfoItem)(activityMemberInfoItem)).BeginTime * (1000)), (nowMs));
					num3 = VtuberChallengeRedDot.PickEarlier((num3), (ExprUtility.Multiply((((ActivityMemberInfoItem)(activityMemberInfoItem)).EndTime), (1000))), (nowMs));
					goto IL_022a;
				case 7:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01ec;
				case 3:
					return 0;
				case 10:
					activityMemberInfoItem = ((RepeatedField<ActivityMemberInfoItem>)(((CActivityInfo)(cActivityInfo)).ActivityMemberInfoList))[(num4)];
					if (activityMemberInfoItem != null)
					{
						num = 9;
						continue;
					}
					goto IL_022a;
				case 8:
					num3 = VtuberChallengeRedDot.PickEarlier((0), (ExprUtility.Multiply((actEndTimeSec), (1000))), (nowMs));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01ec;
				case 2:
					if (num2 < batchList.Count)
					{
						num = 12;
						continue;
					}
					return num3;
				case 12:
					{
						cActivityInfo = batchList[num2];
						if (cActivityInfo != null)
						{
							num = 6;
							continue;
						}
						goto IL_00ba;
					}
					IL_0283:
					num = 1;
					continue;
					IL_01ec:
					num = 2;
					continue;
					IL_00ba:
					num = 7;
					continue;
					IL_022a:
					num = 14;
					continue;
				}
				if (VtuberChallengeRedDot.IsActEnded((actEndTimeSec), (nowMs)))
				{
					break;
				}
				num = 8;
			}
			goto IL_021e;
		}

		private static long PickEarlier(long current, long candidateMs, long nowMs)
		{
			while (true)
			{
				switch (num)
				{
				case 1:
					if (candidateMs >= current)
					{
						return current;
					}
					break;
				default:
					if (candidateMs > nowMs)
					{
						if (current != 0L)
						{
							goto IL_0033;
						}
						break;
					}
					return current;
				}
				break;
				IL_0033:
				num = 1;
			}
			return candidateMs;
		}

		public static bool MarkBatchRead(LocalStorageComponent storage, int actId, int batchId)
		{
			return VtuberChallengeRedDot.MarkRead((LocalStorageComponent)(storage), (string)(VtuberChallengeRedDot.BatchKey((actId), (batchId))));
		}

		public static bool MarkVtuberRead(LocalStorageComponent storage, int actId, int batchId, int ipId)
		{
			return VtuberChallengeRedDot.MarkRead((LocalStorageComponent)(storage), (string)(VtuberChallengeRedDot.VtuberKey((actId), (batchId), (ipId))));
		}

		public static bool MarkVtuberQuestRead(LocalStorageComponent storage, int actId, int batchId, int ipId)
		{
			return VtuberChallengeRedDot.MarkRead((LocalStorageComponent)(storage), (string)(VtuberChallengeRedDot.QuestKey((actId), (batchId), (ipId))));
		}

		public static bool MarkEntertainmentRead(LocalStorageComponent storage, int actId, CActivityInfo info)
		{
			int num = ((info != null) ? 0 : 3);
			bool flag = default;
			ActivityMemberInfoItem activityMemberInfoItem = default;
			RepeatedField<ActivityMemberInfoItem> repeatedField = default;
			int num2 = default;
						goto __obf_state_7_0;
			__obf_state_7_2:
				flag |= VtuberChallengeRedDot.MarkRead((LocalStorageComponent)(storage), (string)(VtuberChallengeRedDot.VtuberKey((actId), (((CActivityInfo)(info)).ID), ((int)((ActivityMemberInfoItem)(activityMemberInfoItem)).Ipid))));
				goto IL_011f;
			__obf_state_7_default:
				return (byte)(0) != 0;
			__obf_state_7_5:
				activityMemberInfoItem = ((RepeatedField<ActivityMemberInfoItem>)(repeatedField))[(num2)];
				if (activityMemberInfoItem != null)
				{
					goto __obf_state_7_2;
				}
				goto IL_011f;
			__obf_state_7_1:
				if (num2 < ((RepeatedField<ActivityMemberInfoItem>)(repeatedField)).Count)
				{
					goto __obf_state_7_5;
				}
				return flag;
			__obf_state_7_0:
				flag = VtuberChallengeRedDot.MarkRead((LocalStorageComponent)(storage), (string)(VtuberChallengeRedDot.BatchKey((actId), (((CActivityInfo)(info)).ID))));
				repeatedField = ((CActivityInfo)(info)).ActivityMemberInfoList;
				num2 = 0;
				goto IL_0061;
			__obf_state_7_4:
				{
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0061;
				}
			IL_0061:
				goto __obf_state_7_1;
			IL_011f:
				goto __obf_state_7_4;


		}

		public static int ClearAllRead(LocalStorageComponent storage)
		{
			object obj = storage?.AccountPrefsCache;
			int num = 1;
			Dictionary<string, LocalStorageUnit> dictionary = default;
			KeyValuePair<string, LocalStorageUnit> current = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (dictionary.Count == 0)
					{
						goto IL_0034;
					}
					num = 3;
					break;
				default:
					dictionary = (Dictionary<string, LocalStorageUnit>)obj;
					if (dictionary != null)
					{
						num = 2;
						break;
					}
					goto IL_0034;
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 3:
					{
						List<string> list = null;
						Dictionary<string, LocalStorageUnit>.Enumerator enumerator = dictionary.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00ef:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (current.Key.StartsWith("VtuberChallenge.RedDot."))
										{
											if (list == null)
											{
												list = new List<string>();
											}
											num = 3;
											continue;
										}
										break;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0091;
										}
										num = 0;
										continue;
									default:
										current = enumerator.Current;
										if (current.Key != null)
										{
											num = 1;
											continue;
										}
										break;
									case 3:
										list.Add(current.Key);
										break;
									}
									goto IL_00ef;
									continue;
									end_IL_0091:
									break;
								}
								break;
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
						num = ((list != null) ? 2 : 4);
						while (true)
						{
							switch (num)
							{
							default:
								return 0;
							case 2:
								num2 = 0;
								goto IL_018a;
							case 3:
								num = ((num2 >= list.Count) ? 0 : 1);
								break;
							case 1:
								((LocalStorageComponent)(storage)).DeleteAccountPref((string)(list[num2]));
								num2 += 1;
								goto IL_018a;
							case 0:
								{
									((LocalStorageComponent)(storage)).FlushAccountPrefs();
									return list.Count;
								}
								IL_018a:
								num = 3;
								break;
							}
						}
					}
					IL_0034:
					num = 0;
					break;
				}
			}
		}

		private static bool MarkRead(LocalStorageComponent storage, string key)
		{
			int num;
			if (storage != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_004d;
			IL_004d:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					((LocalStorageComponent)(storage)).SetBoolAccountPref((string)(key), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (string)("default"));
					return (byte)(1) != 0;
				}
				if (!VtuberChallengeRedDot.IsRead((LocalStorageComponent)(storage), (string)(key)))
				{
					num = 1;
					continue;
				}
				break;
			}
			goto IL_004d;
		}

		private static bool IsRead(LocalStorageComponent storage, string key)
		{
			return ((storage == null) ? 0 : 1) switch
			{
				0 => (byte)(0) != 0, 
				_ => ((LocalStorageComponent)(storage)).GetBoolAccountPref((string)(key), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0), 
			};
		}

		private static string BatchKey(int actId, int batchId)
		{
			return ZString.Concat((string)("VtuberChallenge.RedDot."), (actId), (string)(".Batch."), (batchId));
		}

		private static string VtuberKey(int actId, int batchId, int ipId)
		{
			return ZString.Concat((string)("VtuberChallenge.RedDot."), (actId), (string)(".Vtuber."), (batchId), (string)("."), (ipId));
		}

		private static string QuestKey(int actId, int batchId, int ipId)
		{
			return ZString.Concat((string)("VtuberChallenge.RedDot."), (actId), (string)(".VtuberQuest."), (batchId), (string)("."), (ipId));
		}
	}
}
