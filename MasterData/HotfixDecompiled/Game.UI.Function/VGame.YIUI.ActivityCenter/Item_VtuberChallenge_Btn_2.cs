namespace VGame.YIUI.ActivityCenter
{
	public sealed class Item_VtuberChallenge_Btn_2 : Item_VtuberChallenge_Btn_2Base
	{
		private ZoneAct2BatchInfo m_Batch;

		private int m_Current;

		private int m_Max;

		private bool m_IsEntertainment;

		private UnlockCountdown m_Countdown;

		protected override void Initialize()
		{
			m_Countdown = new UnlockCountdown(() => ((ZoneAct2BatchInfo)(m_Batch)).GetBeginTimeSec(), (long remainSec) =>
			{
				((TMP_Text)(((Item_VtuberChallenge_Btn_2Base)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)(((Item_VtuberChallenge_Btn_2)(this)).GetLockedTimeText((remainSec)));
			}, RefreshUnlocked);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			int num = 1;
			UnlockCountdown unlockCountdown = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((UnlockCountdown)(unlockCountdown)).Stop();
					return;
				}
				UnlockCountdown countdown = m_Countdown;
				if (countdown == null)
				{
					unlockCountdown = countdown;
					num = 0;
				}
				else
				{
					unlockCountdown = countdown;
					num = 2;
				}
			}
		}

		protected override void OnEventClickAction()
		{
			int num = 5;
			ActivityCenterComponent activityCenterComponent = default;
			object obj2 = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 4:
					num = ((ExprUtility.Subtract((ExprUtility.Multiply((((ZoneAct2BatchInfo)(m_Batch)).GetBeginTimeSec()), (1000))), (TimeHelper.ServerNow())) > 0) ? 13 : 0);
					break;
				case 1:
				{
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30014), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					ActivityCenterComponent activityCenterComponent2 = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					if (activityCenterComponent2 == null)
					{
						activityCenterComponent = activityCenterComponent2;
						num = 8;
					}
					else
					{
						activityCenterComponent = activityCenterComponent2;
						num = 7;
					}
					break;
				}
				case 8:
					num = 2;
					break;
				case 11:
					num = (m_IsEntertainment ? 3 : 1);
					break;
				case 10:
					text = UnlockCountdown.GetUnlockDaysTips((((ZoneAct2BatchInfo)(m_Batch)).GetBeginTimeSec()));
					goto IL_0380;
				case 0:
					num = (((Item_VtuberChallenge_Btn_2)(this)).IsBatchEnded() ? 12 : 11);
					break;
				case 12:
				{
					string text2 = Lang.GetText((1500004), (((byte)(0))) != 0);
					int num4 = 0;
					int num5 = 0;
					TraceRt.ViewEnter((350548509));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					Log.LogInfo((string)("[ActivityCenter][VtuberChallenge] FinalBoss click ignored: batch={0} already ended endTime={1}"), (((ZoneAct2BatchInfo)(m_Batch)).BatchId), (((CActivityInfo)(((ZoneAct2BatchInfo)(m_Batch)).ActivityInfo)).ThisBatchEndTime));
					return;
				}
				default:
					if (m_Batch == null)
					{
						return;
					}
					num = 4;
					break;
				case 13:
					num = ((!m_IsEntertainment) ? 10 : 6);
					break;
				case 9:
				{
					object obj = obj2;
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((440287307));
					UIHelper.ShowTips((string)(obj), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					Log.LogInfo((string)("[ActivityCenter][VtuberChallenge] FinalBoss click ignored: not unlocked batch={0} remainMs={1}"), (((ZoneAct2BatchInfo)(m_Batch)).BatchId), (((ZoneAct2BatchInfo)(m_Batch)).GetBeginTimeSec() * ExprUtility.Multiply((654786763), (-1431824712)) - TimeHelper.ServerNow()));
					return;
				}
				case 7:
					((ActivityCenterComponent)(activityCenterComponent)).MarkVtuberBatchRead((ZoneAct2BatchInfo)(m_Batch));
					goto case 8;
				case 6:
					text = UnlockCountdown.GetOpenDateText((((ZoneAct2BatchInfo)(m_Batch)).GetBeginTimeSec()));
					goto IL_0380;
				case 3:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					((Item_VtuberChallenge_Btn_2)(this)).OpenEntertainmentLiveUrl();
					return;
				case 2:
					{
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<FinalChallengePanel, ZoneAct2BatchInfo, int, int>((ZoneAct2BatchInfo)(m_Batch), (m_Current), (m_Max), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
						return;
					}
					IL_0380:
					obj2 = text;
					num = 9;
					break;
				}
			}
		}

		public void RefreshRedDot()
		{
			int num = 2;
			int num5 = default;
			VGameRedDotBindSingle vGameRedDotBindSingle3 = default;
			ActivityCenterComponent activityCenterComponent = default;
			VGameRedDotBindSingle vGameRedDotBindSingle = default;
			int num2 = default;
			while (true)
			{
				int num4;
				VGameRedDotBindSingle vGameRedDotBindSingle2;
				int num3;
				switch (num)
				{
				case 6:
				{
					bool flag = (byte)num5 != 0;
					VGameRedDotBindSingle vGameRedDotBindSingle4 = ((Item_VtuberChallenge_Btn_2Base)(this)).u_ComVGameRedDotBindSingleVGameRedDotBindSingle;
					if (!flag)
					{
						vGameRedDotBindSingle3 = vGameRedDotBindSingle4;
						num = 4;
					}
					else
					{
						vGameRedDotBindSingle3 = vGameRedDotBindSingle4;
						num = 1;
					}
					break;
				}
				case 0:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c0;
				default:
					activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					num = ((m_Batch != null && activityCenterComponent != null) ? 3 : 0);
					break;
				case 3:
					num4 = (((ActivityCenterComponent)(activityCenterComponent)).IsVtuberBatchRedDot((ZoneAct2BatchInfo)(m_Batch)) ? 1 : 0);
					goto IL_00c0;
				case 1:
					vGameRedDotBindSingle2 = vGameRedDotBindSingle3;
					num3 = 1;
					goto IL_00e6;
				case 4:
					vGameRedDotBindSingle2 = vGameRedDotBindSingle3;
					num3 = 0;
					goto IL_00e6;
				case 5:
					{
						((VGameRedDotBindSingle)(vGameRedDotBindSingle)).ApplyCount((num2));
						return;
					}
					IL_00e6:
					num2 = num3;
					vGameRedDotBindSingle = vGameRedDotBindSingle2;
					num = 5;
					break;
					IL_00c0:
					num5 = num4;
					num = 6;
					break;
				}
			}
		}

		public void SetTitle(string title)
		{
			if (title == null)
			{
				title = string.Empty;
			}
			switch (0)
			{
			}
			((TMP_Text)(((Item_VtuberChallenge_Btn_2Base)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(title);
		}

		public void SetData(ZoneAct2BatchInfo batch, int current, int max)
		{
			m_IsEntertainment = (byte)(0) != 0;
			((Item_VtuberChallenge_Btn_2)(this)).ApplyBatch((ZoneAct2BatchInfo)(batch), (current), (max));
		}

		public void SetEntertainmentData(ZoneAct2BatchInfo batch)
		{
			m_IsEntertainment = (byte)(1) != 0;
			((Item_VtuberChallenge_Btn_2)(this)).ApplyBatch((ZoneAct2BatchInfo)(batch), (0), (0));
		}

		private void ApplyBatch(ZoneAct2BatchInfo batch, int current, int max)
		{
			int num = 4;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Item_VtuberChallenge_Btn_2Base)(this)).ApplyStateIsLocked((Item_VtuberChallenge_Btn_2Base.EIsLocked)(0));
					((VGameRedDotBindSingle)(((Item_VtuberChallenge_Btn_2Base)(this)).u_ComVGameRedDotBindSingleVGameRedDotBindSingle)).ApplyCount((0));
					((UnlockCountdown)(m_Countdown)).Start((num2));
					return;
				default:
					((UnlockCountdown)(m_Countdown)).Stop();
					m_Batch = batch;
					m_Current = current;
					m_Max = max;
					num = ((batch != null) ? 1 : 3);
					break;
				case 3:
					((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 1:
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					num2 = ExprUtility.Subtract((((ZoneAct2BatchInfo)(batch)).GetBeginTimeSec() * ExprUtility.Multiply((654786763), (-1431824712))), (TimeHelper.ServerNow()));
					num = ((num2 > 0) ? 0 : 6);
					break;
				case 5:
					((Item_VtuberChallenge_Btn_2Base)(this)).ApplyStateIsLocked((Item_VtuberChallenge_Btn_2Base.EIsLocked)(ExprUtility.Multiply((-1691519837), (0))));
					((VGameRedDotBindSingle)(((Item_VtuberChallenge_Btn_2Base)(this)).u_ComVGameRedDotBindSingleVGameRedDotBindSingle)).ApplyCount((ExprUtility.Multiply((-1691519837), (0))));
					((TMP_Text)(((Item_VtuberChallenge_Btn_2Base)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)(Lang.GetText((1500004), (((byte)(0))) != 0));
					return;
				case 6:
					num = (((Item_VtuberChallenge_Btn_2)(this)).IsBatchEnded() ? 5 : 2);
					break;
				case 2:
					((Item_VtuberChallenge_Btn_2)(this)).RefreshUnlocked();
					return;
				}
			}
		}

		private string GetLockedTimeText(long remainSec)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return UnlockCountdown.GetUnlockText((remainSec));
				case 0:
					return UnlockCountdown.GetOpenDateText((((ZoneAct2BatchInfo)(m_Batch)).GetBeginTimeSec()));
				}
				num = ((!m_IsEntertainment) ? 1 : 0);
			}
		}

		private bool IsBatchEnded()
		{
			int num = 2;
			CActivityInfo cActivityInfo = default;
			object obj2 = default;
			ZoneAct2BatchInfo zoneAct2BatchInfo = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					if (((CActivityInfo)(cActivityInfo)).ThisBatchEndTime > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					goto IL_00bf;
				case 3:
					return ((((CActivityInfo)(cActivityInfo)).ThisBatchEndTime * (1000) - TimeHelper.ServerNow() > 0) ? 1 : 0) == 0;
				case 1:
					cActivityInfo = (CActivityInfo)obj2;
					if (cActivityInfo != null)
					{
						num = 5;
						continue;
					}
					goto IL_00bf;
				case 4:
					obj = ((ZoneAct2BatchInfo)(zoneAct2BatchInfo)).ActivityInfo;
					goto IL_00f8;
				case 0:
					obj = null;
					goto IL_00f8;
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_00f8:
					obj2 = obj;
					num = 1;
					continue;
					IL_00bf:
					num = 6;
					continue;
				}
				ZoneAct2BatchInfo batch = m_Batch;
				if (batch == null)
				{
					zoneAct2BatchInfo = batch;
					num = 0;
				}
				else
				{
					zoneAct2BatchInfo = batch;
					num = 4;
				}
			}
		}

		private void RefreshUnlocked()
		{
			int num = 1;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 0:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = "前往观看";
					goto IL_0073;
				case 3:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = "前往挑战";
					goto IL_0073;
				case 2:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						((Item_VtuberChallenge_Btn_2)(this)).RefreshRedDot();
						return;
					}
					IL_0073:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 2;
					continue;
				}
				((Item_VtuberChallenge_Btn_2Base)(this)).ApplyStateIsLocked((Item_VtuberChallenge_Btn_2Base.EIsLocked)(1));
				TextMeshProUGUI textMeshProUGUI4 = ((Item_VtuberChallenge_Btn_2Base)(this)).u_ComTxt_TimeTextMeshProUGUI;
				if (!m_IsEntertainment)
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 3;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 0;
				}
			}
		}

		private void OpenEntertainmentLiveUrl()
		{
			int num = 9;
			string text = default;
			RepeatedField<ActivityMemberInfoItem> repeatedField = default;
			int num2 = default;
			ActivityCenterComponent activityCenterComponent = default;
			object obj2 = default;
			CActivityInfo cActivityInfo = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					num = (string.IsNullOrEmpty(text) ? 14 : 0);
					continue;
				case 11:
					text = ((ActivityMemberInfoItem)(((RepeatedField<ActivityMemberInfoItem>)(repeatedField))[(num2)])).LiveUrl;
					goto IL_00ed;
				case 13:
					obj = null;
					goto IL_0208;
				case 6:
					num = 12;
					continue;
				case 3:
					if (num2 >= ((RepeatedField<ActivityMemberInfoItem>)(repeatedField)).Count)
					{
						goto IL_00ed;
					}
					num = 4;
					continue;
				case 14:
					Log.LogError((string)("[ActivityCenter][VtuberChallenge] Entertainment click ignored: batch={0} LiveUrl 未配置"), (((ZoneAct2BatchInfo)(m_Batch)).BatchId));
					return;
				case 4:
					if (((RepeatedField<ActivityMemberInfoItem>)(repeatedField))[(num2)] != null)
					{
						num = 10;
						continue;
					}
					goto IL_01a6;
				case 0:
				{
					ActivityCenterComponent activityCenterComponent2 = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					if (activityCenterComponent2 == null)
					{
						activityCenterComponent = activityCenterComponent2;
						num = 6;
					}
					else
					{
						activityCenterComponent = activityCenterComponent2;
						num = 7;
					}
					continue;
				}
				case 1:
					repeatedField = (RepeatedField<ActivityMemberInfoItem>)obj2;
					if (repeatedField != null)
					{
						num = 8;
						continue;
					}
					goto IL_00ed;
				case 10:
					if (!string.IsNullOrEmpty(((ActivityMemberInfoItem)(((RepeatedField<ActivityMemberInfoItem>)(repeatedField))[(num2)])).LiveUrl))
					{
						num = 11;
						continue;
					}
					goto IL_01a6;
				case 8:
					num2 = 0;
					goto IL_006b;
				case 15:
					obj = ((CActivityInfo)(cActivityInfo)).ActivityMemberInfoList;
					goto IL_0208;
				case 7:
					((ActivityCenterComponent)(activityCenterComponent)).MarkVtuberEntertainmentRead((ZoneAct2BatchInfo)(m_Batch));
					goto case 6;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_006b;
				case 12:
					{
						VtuberChallengeOss.SubmitEnterLive((string)(text));
						((WebViewSDKModule)(((SDKManager)(SDKManager.Instance)).GetModule<WebViewSDKModule>())).OpenEmbeddedUrl((string)(text), (MSDKWebViewOrientation)(3), (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
						return;
					}
					IL_006b:
					num = 3;
					continue;
					IL_0208:
					obj2 = obj;
					num = 1;
					continue;
					IL_00ed:
					num = 5;
					continue;
					IL_01a6:
					num = 2;
					continue;
				}
				text = null;
				CActivityInfo cActivityInfo2 = ((ZoneAct2BatchInfo)(m_Batch)).ActivityInfo;
				if (cActivityInfo2 == null)
				{
					cActivityInfo = cActivityInfo2;
					num = 13;
				}
				else
				{
					cActivityInfo = cActivityInfo2;
					num = 15;
				}
			}
		}
	}
}
