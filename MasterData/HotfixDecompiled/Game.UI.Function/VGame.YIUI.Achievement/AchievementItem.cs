namespace VGame.YIUI.Achievement
{
	public sealed class AchievementItem : AchievementItemBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnClickBtn>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public AchievementItem <>4__this;

			private int <claimingAchievementId>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AchievementItem achievementItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 14 : 3);
					ZoneAchievementRewardResp zoneAchievementRewardResp2 = default;
					AwardNotify awardNotify = default;
					ZoneAchievementInfo zoneAchievementInfo = default;
					object obj4 = default;
					NetworkResult<ZoneAchievementRewardResp> networkResult = default;
					ZoneAchievementRewardResp zoneAchievementRewardResp4 = default;
					ETTask<NetworkResult<ZoneAchievementRewardResp>> awaiter = default;
					object obj = default;
					Action<ZoneAchievementInfo> action = default;
					while (true)
					{
						object obj3;
						object obj2;
						switch (num2)
						{
						case 11:
							if (!AchievementItemData.HasClaimableReward((achievementItem._currentData.AchievementID)))
							{
								break;
							}
							num2 = 10;
							continue;
						case 21:
							obj3 = ((ZoneAchievementRewardResp)(zoneAchievementRewardResp2)).Achieve;
							goto IL_0487;
						case 7:
							if (((RepeatedField<ItemMsg>)(((AwardNotify)(awardNotify)).AwardItem)).Count > 0)
							{
								num2 = 13;
								continue;
							}
							goto IL_0357;
						case 17:
							zoneAchievementInfo = (ZoneAchievementInfo)obj4;
							if (zoneAchievementInfo == null)
							{
								break;
							}
							num2 = 15;
							continue;
						case 0:
						{
							ZoneAchievementRewardResp zoneAchievementRewardResp3 = ((NetworkResult<ZoneAchievementRewardResp>*)((nint)(&networkResult)))->Data;
							if (zoneAchievementRewardResp3 == null)
							{
								zoneAchievementRewardResp4 = zoneAchievementRewardResp3;
								num2 = 20;
							}
							else
							{
								zoneAchievementRewardResp4 = zoneAchievementRewardResp3;
								num2 = 5;
							}
							continue;
						}
						case 3:
							awaiter = (ETTask<NetworkResult<ZoneAchievementRewardResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dd;
						case 2:
							awardNotify = (AwardNotify)obj;
							if (awardNotify != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0357;
						case 5:
							obj2 = ((ZoneAchievementRewardResp)(zoneAchievementRewardResp4)).AwardNofity;
							goto IL_045d;
						case 6:
							if (achievementItem._currentData.Status == (AchievementItemStatus)(1))
							{
								num2 = 11;
								continue;
							}
							break;
						case 15:
							if (((ZoneAchievementInfo)(zoneAchievementInfo)).AchieveId != <claimingAchievementId>5__2)
							{
								break;
							}
							num2 = 4;
							continue;
						case 12:
						{
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((267804423));
							UIHelper.ShowTips((string)("成就领取失败"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 8:
							networkResult = ((ETTask<NetworkResult<ZoneAchievementRewardResp>>)(awaiter)).GetResult();
							num2 = (((NetworkResult<ZoneAchievementRewardResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 0 : 12);
							continue;
						case 9:
							break;
						case 1:
						{
							ZoneAchievementRewardResp zoneAchievementRewardResp = ((NetworkResult<ZoneAchievementRewardResp>*)((nint)(&networkResult)))->Data;
							if (zoneAchievementRewardResp == null)
							{
								zoneAchievementRewardResp2 = zoneAchievementRewardResp;
								num2 = 19;
							}
							else
							{
								zoneAchievementRewardResp2 = zoneAchievementRewardResp;
								num2 = 21;
							}
							continue;
						}
						case 19:
							obj3 = null;
							goto IL_0487;
						case 16:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 13:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowAwardNotifyUI evt_ShowAwardNotifyUI = new Evt_ShowAwardNotifyUI
							{
								AwardItems = ((AwardNotify)(awardNotify)).AwardItem
							};
							TraceRt.ViewEnter((381869319));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowAwardNotifyUI));
							TraceRt.ViewExit();
							goto IL_0357;
						}
						case 18:
							action(zoneAchievementInfo);
							break;
						default:
							if (achievementItem._currentData != null)
							{
								num2 = 6;
								continue;
							}
							break;
						case 4:
						{
							Action<ZoneAchievementInfo> getAwardChanged = achievementItem.GetAwardChanged;
							if (getAwardChanged == null)
							{
								action = getAwardChanged;
								num2 = 9;
							}
							else
							{
								action = getAwardChanged;
								num2 = 18;
							}
							continue;
						}
						case 20:
							obj2 = null;
							goto IL_045d;
						case 10:
							{
								<claimingAchievementId>5__2 = achievementItem._currentData.AchievementID;
								ZoneAchievementRewardReq zoneAchievementRewardReq = new ZoneAchievementRewardReq();
								((ZoneAchievementRewardReq)(zoneAchievementRewardReq)).Id = (<claimingAchievementId>5__2);
								((ZoneAchievementRewardReq)(zoneAchievementRewardReq)).Type = (ExprUtility.Xor((-2097817526), (-2097817525)));
								ZoneAchievementRewardReq zoneAchievementRewardReq2 = zoneAchievementRewardReq;
								awaiter = ((ETTask<NetworkResult<ZoneAchievementRewardResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneAchievementRewardResp>(((uint)(51412995)), (IMsg)(zoneAchievementRewardReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneAchievementRewardResp>>)(awaiter)).IsCompleted)
								{
									num2 = 16;
									continue;
								}
								goto IL_00dd;
							}
							IL_00dd:
							num2 = 8;
							continue;
							IL_0357:
							num2 = 1;
							continue;
							IL_0487:
							obj4 = obj3;
							num2 = 17;
							continue;
							IL_045d:
							obj = obj2;
							num2 = 2;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshRewards>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AchievementItem <>4__this;

			public List<cfg.TaskConf.Reward> cfgRewardList;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AchievementItem achievementItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<cfg.TaskConf.Reward>)(cfgRewardList), (PooledUIElementCollection<Item_GoodsNew>)(achievementItem.rewardsList), (Action<cfg.TaskConf.Reward, Item_GoodsNew, int>)(new Action<cfg.TaskConf.Reward, Item_GoodsNew, int>(achievementItem.SetDataAction)), (RectTransform)(((AchievementItemBase)(achievementItem)).u_ComNode_LayoutRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00e3;
						case 0:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e3;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (achievementItem.rewardsList != null)
							{
								num2 = 3;
								continue;
							}
							break;
						case 4:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_00e3:
							num2 = 4;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private PooledUIElementCollection<Item_GoodsNew> rewardsList;

		private const int HideStateNameId = 300582;

		private const int HideStateInfoId = 300583;

		public Action<ZoneAchievementInfo> GetAwardChanged;

		private AchievementItemData _currentData;

		private static readonly List<cfg.TaskConf.Reward> s_EmptyTaskRewards = new List<cfg.TaskConf.Reward>();

		protected override void Initialize()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					rewardsList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_GoodsNew>((UIBase)(this));
					if (((AchievementItemBase)(this)).u_UIBtn_Option != null)
					{
						break;
					}
					return;
				case 1:
					((Btn_Common_Mid)(((AchievementItemBase)(this)).u_UIBtn_Option)).SetBtnAction((UnityAction)(new UnityAction(OnClickBtn)));
					return;
				}
				num = 1;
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
			int num = 1;
			PooledUIElementCollection<Item_GoodsNew> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((PooledUIElementCollection<Item_GoodsNew>)(pooledUIElementCollection)).Clear();
					return;
				}
				PooledUIElementCollection<Item_GoodsNew> pooledUIElementCollection2 = rewardsList;
				if (pooledUIElementCollection2 == null)
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 2;
				}
				else
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 0;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 0;
			PooledUIElementCollection<Item_GoodsNew> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 3;
					continue;
				case 2:
					((PooledUIElementCollection<Item_GoodsNew>)(pooledUIElementCollection)).Dispose();
					goto case 1;
				case 3:
					rewardsList = null;
					return;
				}
				PooledUIElementCollection<Item_GoodsNew> pooledUIElementCollection2 = rewardsList;
				if (pooledUIElementCollection2 == null)
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 1;
				}
				else
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 2;
				}
			}
		}

		public void UpdateData(AchievementItemData data)
		{
			int num = 10;
			AchievementItem achievementItem5 = default;
			object obj4 = default;
			object obj = default;
			AchievementItem achievementItem = default;
			bool flag = default;
			int num2 = default;
			CAchievement cAchievement = default;
			AchievementItem achievementItem3 = default;
			cfg.TaskConf.CTaskData cTaskData2 = default;
			while (true)
			{
				int num3;
				AchievementItem achievementItem4;
				object obj3;
				AchievementItem achievementItem2;
				object obj2;
				switch (num)
				{
				case 15:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0619;
				case 7:
					achievementItem4 = achievementItem5;
					obj3 = obj4;
					if (obj3 == null)
					{
						obj = obj3;
						achievementItem = achievementItem4;
						num = 3;
						break;
					}
					goto IL_0661;
				case 2:
					flag = (byte)num2 != 0;
					((GameObject)(((UnityEngine.Component)(((AchievementItemBase)(this)).u_ComItem_RedPointRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((AchievementItemBase)(this)).u_ComU_btnGetRewardObj)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((AchievementItemBase)(this)).u_ComU_btnGoObj)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((UIDataValueBase<string>)(((AchievementItemBase)(this)).u_DataAchievementName)).SetValue((string)(((CAchievement)(cAchievement)).Name), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((TMP_Text)(((AchievementItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI)).text = (string)(((CAchievement)(cAchievement)).Desc);
					((UIDataValueBase<string>)(((AchievementItemBase)(this)).u_DataCompleteTime)).SetValue((string)(data.CompleteTime), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((UIStateBinder)(((AchievementItemBase)(this)).u_ComLevelSwitching)).ApplyState((ExprUtility.Subtract(((int)((CAchievement)(cAchievement)).StatusLevel), (1))));
					num = ((data.Status != AchievementItemStatus.None) ? 5 : 12);
					break;
				case 5:
					((AchievementItemBase)(this)).ApplyStateUnlocked((AchievementItemBase.EUnlocked)(ExprUtility.Multiply((-1691519837), (0))));
					num = ((data.Status != (AchievementItemStatus)2 && flag) ? 6 : 11);
					break;
				case 12:
					((AchievementItemBase)(this)).ApplyStateUnlocked((AchievementItemBase.EUnlocked)(ExprUtility.Xor((-2097817526), (-2097817525))));
					if (((AchievementItemBase)(this)).u_UIBtn_Option != null)
					{
						num = 13;
						break;
					}
					goto IL_009c;
				case 11:
					((GameObject)(((UnityEngine.Component)(((AchievementItemBase)(this)).u_ComNode_TimeRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((UIDataValueBase<bool>)(((AchievementItemBase)(this)).u_DataShowRewardBtn)).SetValue((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (((AchievementItemBase)(this)).u_UIBtn_Option != null)
					{
						num = 17;
						break;
					}
					goto IL_03d3;
				default:
					cAchievement = ((TbAchievement)(((Tables)(CfgManager.tables)).TbAchievement)).GetOrDefault((data.AchievementID));
					if (cAchievement == null)
					{
						return;
					}
					num = 19;
					break;
				case 3:
					achievementItem4 = achievementItem;
					obj3 = s_EmptyTaskRewards;
					goto IL_0661;
				case 14:
					((GameObject)(((AchievementItemBase)(this)).u_UIBtn_Option.OwnerGameObject)).SetActive((((byte)(1))) != 0);
					((Btn_Common_Mid)(((AchievementItemBase)(this)).u_UIBtn_Option)).SetBtnName((string)("领取"));
					goto IL_03d3;
				case 18:
					num3 = (AchievementItemData.HasClaimableReward((data.AchievementID)) ? 1 : 0);
					goto IL_0619;
				case 19:
					num = ((data.Status == (AchievementItemStatus)(1)) ? 18 : 15);
					break;
				case 16:
					((UIStateBinder)(((AchievementItemBase)(this)).u_ComLevelSwitching)).ApplyState((3));
					((UIDataValueBase<string>)(((AchievementItemBase)(this)).u_DataAchievementName)).SetValue((string)(Lang.GetText((300582), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((TMP_Text)(((AchievementItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI)).SetText((string)(Lang.GetText((300583), (((byte)(0))) != 0)), (((byte)(1))) != 0);
					goto IL_03d3;
				case 13:
					((GameObject)(((AchievementItemBase)(this)).u_UIBtn_Option.OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_009c;
				case 6:
					((GameObject)(((UnityEngine.Component)(((AchievementItemBase)(this)).u_ComNode_TimeRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((UIDataValueBase<bool>)(((AchievementItemBase)(this)).u_DataShowRewardBtn)).SetValue((((byte)(0))) != 0, (((byte)(0))) != 0, (((byte)(1))) != 0);
					if (((AchievementItemBase)(this)).u_UIBtn_Option != null)
					{
						num = 14;
						break;
					}
					goto IL_03d3;
				case 0:
					achievementItem2 = achievementItem3;
					obj2 = ((cfg.TaskConf.CTaskData)(cTaskData2)).RewardList;
					goto IL_0643;
				case 8:
				{
					_currentData = data;
					cfg.TaskConf.CTaskData cTaskData = ((CAchievement)(cAchievement)).TaskID_Ref;
					if (cTaskData == null)
					{
						cTaskData2 = cTaskData;
						achievementItem3 = this;
						num = 4;
					}
					else
					{
						cTaskData2 = cTaskData;
						achievementItem3 = this;
						num = 0;
					}
					break;
				}
				case 17:
					((GameObject)(((AchievementItemBase)(this)).u_UIBtn_Option.OwnerGameObject)).SetActive((((byte)(0))) != 0);
					goto IL_03d3;
				case 1:
					((GameObject)(((UnityEngine.Component)(((AchievementItemBase)(this)).u_ComNode_TimeRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					if (((CAchievement)(cAchievement)).IsHideState == (1))
					{
						num = 16;
						break;
					}
					goto IL_03d3;
				case 4:
					achievementItem2 = achievementItem3;
					obj2 = null;
					goto IL_0643;
				case 9:
					{
						((AchievementItem)(achievementItem)).GetAward((List<cfg.TaskConf.Reward>)(obj));
						return;
					}
					IL_0661:
					obj = obj3;
					achievementItem = achievementItem4;
					num = 9;
					break;
					IL_009c:
					num = 1;
					break;
					IL_0643:
					obj4 = obj2;
					achievementItem5 = achievementItem2;
					num = 7;
					break;
					IL_0619:
					num2 = num3;
					num = 2;
					break;
					IL_03d3:
					num = 8;
					break;
				}
			}
		}

		private void GetAward(List<cfg.TaskConf.Reward> cfgRewardList)
		{
			((ETTask)(((AchievementItem)(this)).RefreshRewards((List<cfg.TaskConf.Reward>)(cfgRewardList)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<RefreshRewards>d__13))]
		private unsafe ETTask RefreshRewards(List<cfg.TaskConf.Reward> cfgRewardList)
		{
			<RefreshRewards>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.cfgRewardList = cfgRewardList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetDataAction(cfg.TaskConf.Reward data, Item_GoodsNew item, int arg3)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Item_GoodsNew)(item)).ChangeStatus((((byte)(1))) != 0);
					return;
				default:
					((Item_GoodsNew)(item)).InitializeByItemId((((cfg.TaskConf.Reward)(data)).ItemId), (((cfg.TaskConf.Reward)(data)).Count));
					num = ((_currentData.Status == (AchievementItemStatus)2) ? 1 : 0);
					break;
				case 0:
					((Item_GoodsNew)(item)).ChangeStatus2();
					return;
				}
			}
		}

		private void RefreshRender(bool newValue, bool oldValue)
		{
		}

		[AsyncStateMachine(typeof(<OnClickBtn>d__16))]
		public void OnClickBtn()
		{
			<OnClickBtn>d__16 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		protected override void OnEventOnClickBtnAction()
		{
		}
	}
}
