namespace VGame.YIUI.ActivityCenter
{
	public sealed class Item_VtuberChallenge_Btn_1 : Item_VtuberChallenge_Btn_1Base
	{
		private ZoneAct2BatchInfo m_Batch;

		private UnlockCountdown m_Countdown;

		protected override void Initialize()
		{
			m_Countdown = new UnlockCountdown(() => ((ZoneAct2BatchInfo)(m_Batch)).GetBeginTimeSec(), (long remainSec) =>
			{
				((TMP_Text)(((Item_VtuberChallenge_Btn_1Base)(this)).u_ComTxt_StatusTextMeshProUGUI)).text = (string)(UnlockCountdown.GetUnlockText((remainSec)));
			}, RefreshUnlocked);
		}

		protected override void OnDestroy()
		{
			int num = 0;
			UnlockCountdown unlockCountdown = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((UnlockCountdown)(unlockCountdown)).Stop();
					return;
				}
				UnlockCountdown countdown = m_Countdown;
				if (countdown == null)
				{
					unlockCountdown = countdown;
					num = 2;
				}
				else
				{
					unlockCountdown = countdown;
					num = 1;
				}
			}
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

		protected override void OnEventClickAction()
		{
			int num = 5;
			ActivityCenterComponent activityCenterComponent2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_Batch == null)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					if (!((ZoneAct2BatchInfo)(m_Batch)).CanEnterByOpenTime())
					{
						return;
					}
					num = 4;
					break;
				case 1:
					num = 3;
					break;
				case 2:
					((ActivityCenterComponent)(activityCenterComponent2)).MarkVtuberBatchRead((ZoneAct2BatchInfo)(m_Batch));
					goto case 1;
				case 4:
				{
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((1966246577), (1069259934))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					ActivityCenterComponent activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					if (activityCenterComponent == null)
					{
						activityCenterComponent2 = activityCenterComponent;
						num = 1;
					}
					else
					{
						activityCenterComponent2 = activityCenterComponent;
						num = 2;
					}
					break;
				}
				case 3:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<NormalChallengePanel, ZoneAct2BatchInfo, int>((ZoneAct2BatchInfo)(m_Batch), (0), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
			}
		}

		public void RefreshRedDot()
		{
			int num = 5;
			VGameRedDotBindSingle vGameRedDotBindSingle3 = default;
			int num4 = default;
			ActivityCenterComponent activityCenterComponent = default;
			VGameRedDotBindSingle vGameRedDotBindSingle = default;
			int num2 = default;
			while (true)
			{
				VGameRedDotBindSingle vGameRedDotBindSingle2;
				int num3;
				int num5;
				switch (num)
				{
				case 3:
					vGameRedDotBindSingle2 = vGameRedDotBindSingle3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00fb;
				case 2:
				{
					bool flag = (byte)num4 != 0;
					VGameRedDotBindSingle vGameRedDotBindSingle4 = ((Item_VtuberChallenge_Btn_1Base)(this)).u_ComVGameRedDotBindSingleVGameRedDotBindSingle;
					if (!flag)
					{
						vGameRedDotBindSingle3 = vGameRedDotBindSingle4;
						num = 0;
					}
					else
					{
						vGameRedDotBindSingle3 = vGameRedDotBindSingle4;
						num = 3;
					}
					break;
				}
				case 0:
					vGameRedDotBindSingle2 = vGameRedDotBindSingle3;
					num3 = 0;
					goto IL_00fb;
				case 1:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d5;
				case 6:
					num5 = (((ActivityCenterComponent)(activityCenterComponent)).IsVtuberBatchRedDot((ZoneAct2BatchInfo)(m_Batch)) ? 1 : 0);
					goto IL_00d5;
				default:
					activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					num = ((m_Batch != null && activityCenterComponent != null) ? 6 : 1);
					break;
				case 4:
					{
						((VGameRedDotBindSingle)(vGameRedDotBindSingle)).ApplyCount((num2));
						return;
					}
					IL_00fb:
					num2 = num3;
					vGameRedDotBindSingle = vGameRedDotBindSingle2;
					num = 4;
					break;
					IL_00d5:
					num4 = num5;
					num = 2;
					break;
				}
			}
		}

		public void SetData(ZoneAct2BatchInfo batch)
		{
			int num = 1;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((Item_VtuberChallenge_Btn_1Base)(this)).ApplyStateIsLocked((Item_VtuberChallenge_Btn_1Base.EIsLocked)(0));
					((VGameRedDotBindSingle)(((Item_VtuberChallenge_Btn_1Base)(this)).u_ComVGameRedDotBindSingleVGameRedDotBindSingle)).ApplyCount((0));
					((TMP_Text)(((Item_VtuberChallenge_Btn_1Base)(this)).u_ComTxt_StatusTextMeshProUGUI)).text = (string)(Lang.GetText((1500004), (((byte)(0))) != 0));
					return;
				case 4:
					((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Item_VtuberChallenge_Btn_1)(this)).RefreshTeamInfo();
					num2 = ExprUtility.Multiply((((ZoneAct2BatchInfo)(batch)).GetBeginTimeSec()), (ExprUtility.Multiply((654786763), (-1431824712)))) - TimeHelper.ServerNow();
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 2);
					break;
				default:
					((UnlockCountdown)(m_Countdown)).Stop();
					m_Batch = batch;
					num = ((batch == null) ? 3 : 4);
					break;
				case 2:
					((Item_VtuberChallenge_Btn_1Base)(this)).ApplyStateIsLocked((Item_VtuberChallenge_Btn_1Base.EIsLocked)(0));
					((VGameRedDotBindSingle)(((Item_VtuberChallenge_Btn_1Base)(this)).u_ComVGameRedDotBindSingleVGameRedDotBindSingle)).ApplyCount((0));
					((UnlockCountdown)(m_Countdown)).Start((num2));
					return;
				case 3:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 0:
					num = (((Item_VtuberChallenge_Btn_1)(this)).IsBatchEnded() ? 5 : 6);
					break;
				case 6:
					((Item_VtuberChallenge_Btn_1)(this)).RefreshUnlocked();
					return;
				}
			}
		}

		private void RefreshTeamInfo()
		{
			int num = 6;
			CActivityInfo cActivityInfo = default;
			CTeamsNameConf cTeamsNameConf = default;
			while (true)
			{
				switch (num)
				{
				default:
					cActivityInfo = ((ZoneAct2BatchInfo)(m_Batch)).ActivityInfo;
					num = ((cActivityInfo == null) ? 5 : 1);
					break;
				case 3:
					((ETTask)(((Image)(((Item_VtuberChallenge_Btn_1Base)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CTeamsNameConf)(cTeamsNameConf)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					return;
				case 1:
					cTeamsNameConf = ((TBTeamsNameConf)(((Tables)(CfgManager.tables)).TBTeamsNameConf)).GetOrDefault((cfg.TeamName.TeamID)((int)((CActivityInfo)(cActivityInfo)).ShownTeamID));
					num = ((cTeamsNameConf == null) ? 0 : 4);
					break;
				case 5:
					Log.LogError((string)(ZString.Format((string)("[ActivityCenter][VtuberChallenge] ActivityInfo 为空，无法刷新队伍信息 batchId={0}"), (((ZoneAct2BatchInfo)(m_Batch)).BatchId))));
					((Item_VtuberChallenge_Btn_1)(this)).ClearTeamInfo();
					return;
				case 0:
					Log.LogError((string)(ZString.Format((string)("[ActivityCenter][VtuberChallenge] 队伍名配置不存在 batchId={0} shownTeamID={1}"), (((ZoneAct2BatchInfo)(m_Batch)).BatchId), (Cfg.Teamname.TeamID)((int)((CActivityInfo)(cActivityInfo)).ShownTeamID))));
					((Item_VtuberChallenge_Btn_1)(this)).ClearTeamInfo();
					return;
				case 4:
					((TMP_Text)(((Item_VtuberChallenge_Btn_1Base)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(((CTeamsNameConf)(cTeamsNameConf)).Name);
					num = ((!string.IsNullOrEmpty(((CTeamsNameConf)(cTeamsNameConf)).IconSmall)) ? 3 : 2);
					break;
				case 2:
					Log.LogError((string)(ZString.Format((string)("[ActivityCenter][VtuberChallenge] 队伍小图标配置为空 batchId={0} shownTeamID={1}"), (((ZoneAct2BatchInfo)(m_Batch)).BatchId), (Cfg.Teamname.TeamID)((int)((CActivityInfo)(cActivityInfo)).ShownTeamID))));
					((Image)(((Item_VtuberChallenge_Btn_1Base)(this)).u_ComImg_IconImage)).sprite = (Sprite)(null);
					return;
				}
			}
		}

		private void ClearTeamInfo()
		{
			((TMP_Text)(((Item_VtuberChallenge_Btn_1Base)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(string.Empty);
			((Image)(((Item_VtuberChallenge_Btn_1Base)(this)).u_ComImg_IconImage)).sprite = (Sprite)(null);
		}

		private bool IsBatchEnded()
		{
			int num = 0;
			CActivityInfo cActivityInfo = default;
			ZoneAct2BatchInfo zoneAct2BatchInfo = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					return ((ExprUtility.Subtract((ExprUtility.Multiply((((CActivityInfo)(cActivityInfo)).ThisBatchEndTime), (1000))), (TimeHelper.ServerNow())) > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0) == 0;
				case 4:
					if (((CActivityInfo)(cActivityInfo)).ThisBatchEndTime > 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d7;
				case 1:
					obj = ((ZoneAct2BatchInfo)(zoneAct2BatchInfo)).ActivityInfo;
					goto IL_010a;
				case 2:
					cActivityInfo = (CActivityInfo)obj2;
					if (cActivityInfo != null)
					{
						num = 4;
						continue;
					}
					goto IL_00d7;
				case 5:
					obj = null;
					goto IL_010a;
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_00d7:
					num = 6;
					continue;
					IL_010a:
					obj2 = obj;
					num = 2;
					continue;
				}
				ZoneAct2BatchInfo batch = m_Batch;
				if (batch == null)
				{
					zoneAct2BatchInfo = batch;
					num = 5;
				}
				else
				{
					zoneAct2BatchInfo = batch;
					num = 1;
				}
			}
		}

		private void RefreshUnlocked()
		{
			switch (0)
			{
			default:
			{
				((Item_VtuberChallenge_Btn_1Base)(this)).ApplyStateIsLocked((Item_VtuberChallenge_Btn_1Base.EIsLocked)(ExprUtility.Xor((-2097817526), (-2097817525))));
				RepeatedField<ZoneAct2VtuberBrief> repeatedField = ((ZoneAct2BatchInfo)(m_Batch)).VtuberList;
				int num = ((RepeatedField<ZoneAct2VtuberBrief>)(repeatedField)).Count;
				int num2 = ExprUtility.Multiply((-1691519837), (0));
				int num3;
				using (IEnumerator<ZoneAct2VtuberBrief> enumerator = repeatedField.GetEnumerator())
				{
					while (true)
					{
						IL_00c6:
						num3 = 2;
						while (true)
						{
							switch (num3)
							{
							default:
								if (((ZoneAct2VtuberBrief)(enumerator.Current)).Status == (EnumAct2VtuberStatus)2)
								{
									num3 = 1;
									continue;
								}
								break;
							case 1:
								num2 = ExprUtility.Add((num2), (1));
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num3 = 0;
									continue;
								}
								goto end_IL_0078;
							}
							goto IL_00c6;
							continue;
							end_IL_0078:
							break;
						}
						break;
					}
				}
				num3 = 2;
				TextMeshProUGUI textMeshProUGUI3 = default;
				TextMeshProUGUI textMeshProUGUI = default;
				object obj = default;
				while (true)
				{
					TextMeshProUGUI textMeshProUGUI4;
					string text;
					TextMeshProUGUI textMeshProUGUI2;
					switch (num3)
					{
					case 4:
						textMeshProUGUI4 = textMeshProUGUI3;
						text = ZString.Format((string)("挑战 {0}/{1}"), (num2), (num));
						goto IL_0199;
					case 3:
						textMeshProUGUI2 = textMeshProUGUI3;
						if (num2 < num)
						{
							goto IL_017f;
						}
						textMeshProUGUI3 = textMeshProUGUI2;
						num3 = 1;
						break;
					case 1:
						textMeshProUGUI4 = textMeshProUGUI3;
						text = ZString.Format((string)("通关 {0}/{1}"), (num2), (num));
						goto IL_0199;
					default:
						textMeshProUGUI2 = ((Item_VtuberChallenge_Btn_1Base)(this)).u_ComTxt_StatusTextMeshProUGUI;
						if (num > ExprUtility.Multiply((-1691519837), (0)))
						{
							textMeshProUGUI3 = textMeshProUGUI2;
							num3 = 3;
							break;
						}
						goto IL_017f;
					case 0:
						{
							((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
							((Item_VtuberChallenge_Btn_1)(this)).RefreshRedDot();
							return;
						}
						IL_017f:
						textMeshProUGUI3 = textMeshProUGUI2;
						num3 = 4;
						break;
						IL_0199:
						obj = text;
						textMeshProUGUI = textMeshProUGUI4;
						num3 = 0;
						break;
					}
				}
			}
			}
		}
	}
}
