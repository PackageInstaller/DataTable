namespace VGame.YIUI.PVEMatchLoading
{
	[PanelEvent]
	public sealed class PVEMatchLoadingPanel : PVEMatchLoadingPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVEMatchLoadingPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVEMatchLoadingPanel pVEMatchLoadingPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_007d;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007d;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((PVEMatchLoadingPanel)(pVEMatchLoadingPanel)).InitTeamInfo();
								flag = (byte)(1) != 0;
								break;
							}
							IL_007d:
							num2 = 3;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshBadges>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IReadOnlyList<int> badgeIds;

			public PooledUIElementCollection<Item_Medal> items;

			public PVEMatchLoadingPanel <>4__this;

			public YIUIMatchUIElementSlot slot;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVEMatchLoadingPanel pVEMatchLoadingPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0059;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<int>)(badgeIds), (PooledUIElementCollection<Item_Medal>)(items), (Action<int, Item_Medal, int>)(new Action<int, Item_Medal, int>(pVEMatchLoadingPanel.SetBadgeItemData)), (RectTransform)(slot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0059;
						case 1:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_0059:
							num2 = 1;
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private int _lastCompleteState = -1;

		private PooledUIElementCollection<Item_Medal> _mineBadgeList;

		private PooledUIElementCollection<Item_Medal> _enemyBadgeList;

		private Tips_SkillDetail _badgeTips;

		private int _curBadgeTipsId = -1;

		private const int SoundVsLoading = 30206;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((PVEMatchLoadingPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/PVEMatchLoading/Prefabs/DependentRes/Item_Medal.prefab");
			lstRes.Add("VGameUI/BattleTopHud/Prefabs/Tips_SkillDetail.prefab");
		}

		protected override void Initialize()
		{
			_mineBadgeList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Medal>((UIBase)(this));
			_enemyBadgeList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Medal>((UIBase)(this));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_LoadingProgress>)(new Action<Evt_LoadingProgress>(OnLoadingProgress)), (((byte)(0))) != 0);
			((PVEMatchLoadingPanel)(this)).ResetProgress();
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_LoadingProgress>)(new Action<Evt_LoadingProgress>(OnLoadingProgress)));
		}

		protected override void OnDestroy()
		{
			int num = 1;
			PooledUIElementCollection<Item_Medal> pooledUIElementCollection = default;
			PooledUIElementCollection<Item_Medal> pooledUIElementCollection2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 4;
					break;
				case 0:
					num = 2;
					break;
				case 4:
				{
					_mineBadgeList = null;
					PooledUIElementCollection<Item_Medal> enemyBadgeList = _enemyBadgeList;
					if (enemyBadgeList == null)
					{
						pooledUIElementCollection = enemyBadgeList;
						num = 0;
					}
					else
					{
						pooledUIElementCollection = enemyBadgeList;
						num = 6;
					}
					break;
				}
				case 5:
					((PooledUIElementCollection<Item_Medal>)(pooledUIElementCollection2)).Dispose();
					goto case 3;
				default:
				{
					PooledUIElementCollection<Item_Medal> mineBadgeList = _mineBadgeList;
					if (mineBadgeList == null)
					{
						pooledUIElementCollection2 = mineBadgeList;
						num = 3;
					}
					else
					{
						pooledUIElementCollection2 = mineBadgeList;
						num = 5;
					}
					break;
				}
				case 6:
					((PooledUIElementCollection<Item_Medal>)(pooledUIElementCollection)).Dispose();
					goto case 0;
				case 2:
					_enemyBadgeList = null;
					_badgeTips = null;
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30206), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
		}

		private void InitTeamInfo()
		{
			int num = 2;
			DungeonComponent dungeonComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					dungeonComponent = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<DungeonComponent>();
					num = ((dungeonComponent != null) ? 1 : 0);
					break;
				case 0:
					Log.LogError((string)("[PVEMatchLoadingPanel] DungeonComponent 不存在，无法初始化队伍信息"));
					return;
				case 1:
					((PVEMatchLoadingPanel)(this)).RefreshTeamSide((((byte)(1))) != 0, (DungeonComponent)(dungeonComponent), (TextMeshProUGUI)(((PVEMatchLoadingPanelBase)(this)).u_ComMineName), (Image)(((PVEMatchLoadingPanelBase)(this)).u_ComMineIcon), (Item_Battle_Rating)(((PVEMatchLoadingPanelBase)(this)).u_UIItem_Battle_Rating_1));
					((PVEMatchLoadingPanel)(this)).RefreshTeamSide((((byte)(0))) != 0, (DungeonComponent)(dungeonComponent), (TextMeshProUGUI)(((PVEMatchLoadingPanelBase)(this)).u_ComEnemyName), (Image)(((PVEMatchLoadingPanelBase)(this)).u_ComEnemyIcon), (Item_Battle_Rating)(((PVEMatchLoadingPanelBase)(this)).u_UIItem_Battle_Rating_2));
					((ETTask)(((PVEMatchLoadingPanel)(this)).RefreshBadges((IReadOnlyList<int>)(((DungeonComponent)(dungeonComponent)).GetTeamBadgeDisplayList((((byte)(1))) != 0)), (PooledUIElementCollection<Item_Medal>)(_mineBadgeList), (YIUIMatchUIElementSlot)(((PVEMatchLoadingPanelBase)(this)).u_ComLayout_MineBadgeYIUIMatchUIElementSlot)))).Coroutine();
					((ETTask)(((PVEMatchLoadingPanel)(this)).RefreshBadges((IReadOnlyList<int>)(((DungeonComponent)(dungeonComponent)).GetTeamBadgeDisplayList((((byte)(0))) != 0)), (PooledUIElementCollection<Item_Medal>)(_enemyBadgeList), (YIUIMatchUIElementSlot)(((PVEMatchLoadingPanelBase)(this)).u_ComLayout_EnemyBadgeYIUIMatchUIElementSlot)))).Coroutine();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<RefreshBadges>d__15))]
		private unsafe ETTask RefreshBadges(IReadOnlyList<int> badgeIds, PooledUIElementCollection<Item_Medal> items, YIUIMatchUIElementSlot slot)
		{
			<RefreshBadges>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.badgeIds = badgeIds;
			obj.items = items;
			obj.slot = slot;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetBadgeItemData(int badgeId, Item_Medal item, int index)
		{
			item.OnBadgeClicked = (int _) =>
			{
				((PVEMatchLoadingPanel)(this)).ShowBadgeTips((Item_Medal)(item), (badgeId));
			};
			((Item_Medal)(item)).SetData((badgeId));
		}

		private void ShowBadgeTips(Item_Medal item, int badgeId)
		{
			CGloryMemoryBadge cGloryMemoryBadge = default;
						goto __obf_state_360_default;
			__obf_state_360_7:
				cGloryMemoryBadge = ((TbGloryMemoryBadge)(((Tables)(CfgManager.tables)).TbGloryMemoryBadge)).GetOrDefault((badgeId));
				if (cGloryMemoryBadge == null)
				{
					return;
				}
				goto __obf_state_360_0;
			__obf_state_360_5:
				_badgeTips = YIUIFactory.Instantiate<Tips_SkillDetail>((RectTransform)(OwnerRectTransform));
				goto IL_0063;
			__obf_state_360_6:
				if (_badgeTips == null)
				{
					goto __obf_state_360_5;
				}
				goto IL_0063;
			__obf_state_360_1:
				if (((UIBase)(_badgeTips)).ActiveSelf)
				{
					goto __obf_state_360_4;
				}
				goto IL_00ee;
			__obf_state_360_4:
				if (_curBadgeTipsId == badgeId)
				{
					goto __obf_state_360_2;
				}
				goto IL_00ee;
			__obf_state_360_2:
				((PVEMatchLoadingPanel)(this)).HideBadgeTips();
				return;
			__obf_state_360_0:
				if (_badgeTips != null)
				{
					goto __obf_state_360_1;
				}
				goto IL_00ee;
			__obf_state_360_default:
				if (badgeId != -1)
				{
					goto __obf_state_360_7;
				}
				return;
			__obf_state_360_3:
				{
					_curBadgeTipsId = badgeId;
					((Tips_SkillDetail)(_badgeTips)).Show((RectTransform)(item.OwnerRectTransform), (string)(((ETextStyle)(4)).ReplaceColor((string)(((CGloryMemoryBadge)(cGloryMemoryBadge)).Name))), (string)(((CGloryMemoryBadge)(cGloryMemoryBadge)).Desc), (TipsAlignCorner)(2), (TipsAlignDir)(2), (1913848805), (1913848805));
					return;
				}
			IL_0063:
				goto __obf_state_360_3;
			IL_00ee:
				goto __obf_state_360_6;


		}

		private void HideBadgeTips()
		{
			int num = 2;
			Tips_SkillDetail tips_SkillDetail = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((Tips_SkillDetail)(tips_SkillDetail)).Hide();
					return;
				}
				_curBadgeTipsId = -1;
				Tips_SkillDetail badgeTips = _badgeTips;
				if (badgeTips == null)
				{
					tips_SkillDetail = badgeTips;
					num = 1;
				}
				else
				{
					tips_SkillDetail = badgeTips;
					num = 0;
				}
			}
		}

		private void RefreshTeamSide(bool isPlayer, DungeonComponent dungeon, TextMeshProUGUI nameTxt, Image icon, Item_Battle_Rating ratingItem)
		{
			int num = 4;
			string text = default;
			object obj5 = default;
			cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle = default;
			DungeonTeamData dungeonTeamData = default;
			GloryMemoryDungeonData gloryMemoryDungeonData = default;
			object obj4 = default;
			GloryMemoryDungeonData gloryMemoryDungeonData2 = default;
			DungeonTeamData dungeonTeamData3 = default;
			object obj2 = default;
			while (true)
			{
				DungeonTeamData dungeonTeamData2;
				object obj;
				object obj3;
				switch (num)
				{
				case 1:
					text = (string)obj5;
					if (cCultivationRatingStyle == null)
					{
						num = 11;
						break;
					}
					goto IL_01f0;
				case 0:
					dungeonTeamData2 = dungeon.EnemyTeamData;
					goto IL_0209;
				case 12:
					obj = null;
					goto IL_023d;
				case 11:
					if (string.IsNullOrEmpty(text))
					{
						num = 3;
						break;
					}
					goto IL_01f0;
				case 7:
				{
					GloryMemoryDungeonData gloryData2 = dungeonTeamData.GloryData;
					if (gloryData2 == null)
					{
						gloryMemoryDungeonData = gloryData2;
						num = 12;
					}
					else
					{
						gloryMemoryDungeonData = gloryData2;
						num = 10;
					}
					break;
				}
				case 6:
					((Item_Battle_Rating)(ratingItem)).SetRating((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle), (string)(text));
					if (((GameObject)(ratingItem.OwnerGameObject)).activeSelf)
					{
						num = 5;
						break;
					}
					return;
				case 8:
					num = ((obj4 == null) ? 14 : 7);
					break;
				case 9:
					obj3 = gloryMemoryDungeonData2.RatingNameOverride;
					goto IL_0264;
				case 14:
					((UIBase)(ratingItem)).SetActive((((byte)(0))) != 0);
					return;
				case 2:
					dungeonTeamData = dungeonTeamData3;
					obj4 = dungeonTeamData?.SaveData;
					num = 8;
					break;
				default:
					((TMP_Text)(nameTxt)).SetText((string)(((DungeonComponent)(dungeon)).GetTeamName(((isPlayer ? ((byte)1) : ((byte)0))) != 0)), (((byte)(1))) != 0);
					((ETTask)(((Image)(icon)).SetImageSpriteByIconStr((string)(((DungeonComponent)(dungeon)).GetTeamIcon(((isPlayer ? ((byte)1) : ((byte)0))) != 0)), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					if (isPlayer)
					{
						dungeonTeamData2 = dungeon.PlayerTeamData;
						goto IL_0209;
					}
					num = 0;
					break;
				case 3:
					(cCultivationRatingStyle, text) = Item_Battle_Rating.GetTeamRating((VGame.Battle.Model.TeamExtraBuildData)(dungeonTeamData.ExtraBuildData));
					goto IL_01f0;
				case 15:
					obj3 = null;
					goto IL_0264;
				case 13:
				{
					cCultivationRatingStyle = (cfg.Cultivation.CCultivationRatingStyle)obj2;
					GloryMemoryDungeonData gloryData = dungeonTeamData.GloryData;
					if (gloryData == null)
					{
						gloryMemoryDungeonData2 = gloryData;
						num = 15;
					}
					else
					{
						gloryMemoryDungeonData2 = gloryData;
						num = 9;
					}
					break;
				}
				case 10:
					obj = gloryMemoryDungeonData.RatingStyle;
					goto IL_023d;
				case 5:
					{
						((Item_Battle_Rating)(ratingItem)).PlayShowAnim();
						return;
					}
					IL_0209:
					dungeonTeamData3 = dungeonTeamData2;
					num = 2;
					break;
					IL_01f0:
					num = 6;
					break;
					IL_0264:
					obj5 = obj3;
					num = 1;
					break;
					IL_023d:
					obj2 = obj;
					num = 13;
					break;
				}
			}
		}

		private void ResetProgress()
		{
						goto __obf_state_361_default;
			__obf_state_361_default:
				if ((UnityEngine.Object)(((PVEMatchLoadingPanelBase)(this)).u_ComPrg_PercentageSlider) != (UnityEngine.Object)(null))
				{
					goto __obf_state_361_4;
				}
				goto IL_004c;
			__obf_state_361_4:
				((UnityEngine.UI.Slider)(((PVEMatchLoadingPanelBase)(this)).u_ComPrg_PercentageSlider)).value = (1913848805);
				goto IL_004c;
			__obf_state_361_0:
				((TMP_Text)(((PVEMatchLoadingPanelBase)(this)).u_ComTxt_PercentTextMeshProUGUI)).SetText((string)("0.0%"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_00bd;
			__obf_state_361_1:
				if ((UnityEngine.Object)(((PVEMatchLoadingPanelBase)(this)).u_ComTxt_PercentTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					goto __obf_state_361_0;
				}
				goto IL_00bd;
			__obf_state_361_3:
				{
					((PVEMatchLoadingPanel)(this)).SetComplete((PVEMatchLoadingPanelBase.EComplete)(0));
					return;
				}
			IL_004c:
				goto __obf_state_361_1;
			IL_00bd:
				goto __obf_state_361_3;


		}

		private void OnLoadingProgress(Evt_LoadingProgress loadingProgress)
		{
			int num = 5;
			PVEMatchLoadingPanel pVEMatchLoadingPanel3 = default;
			PVEMatchLoadingPanel pVEMatchLoadingPanel = default;
			int num2 = default;
			while (true)
			{
				PVEMatchLoadingPanel pVEMatchLoadingPanel2;
				int num3;
				switch (num)
				{
				case 2:
					pVEMatchLoadingPanel2 = pVEMatchLoadingPanel3;
					num3 = 1;
					goto IL_0127;
				case 4:
				{
					float num4 = Mathf.Clamp01((loadingProgress.Percent));
					((UnityEngine.UI.Slider)(((PVEMatchLoadingPanelBase)(this)).u_ComPrg_PercentageSlider)).value = (num4);
					((TMP_Text)(((PVEMatchLoadingPanelBase)(this)).u_ComTxt_PercentTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0:0.0}%"), (num4 * -1148162845))), (((byte)(1))) != 0);
					if (!(num4 >= 1908845755))
					{
						pVEMatchLoadingPanel3 = this;
						num = 3;
					}
					else
					{
						pVEMatchLoadingPanel3 = this;
						num = 2;
					}
					break;
				}
				case 1:
					if (!(UnityEngine.Object)(((PVEMatchLoadingPanelBase)(this)).u_ComTxt_PercentTextMeshProUGUI) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 3:
					pVEMatchLoadingPanel2 = pVEMatchLoadingPanel3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0127;
				default:
					if ((UnityEngine.Object)(((PVEMatchLoadingPanelBase)(this)).u_ComPrg_PercentageSlider) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 0:
					{
						((PVEMatchLoadingPanel)(pVEMatchLoadingPanel)).SetComplete((PVEMatchLoadingPanelBase.EComplete)(num2));
						return;
					}
					IL_0127:
					num2 = num3;
					pVEMatchLoadingPanel = pVEMatchLoadingPanel2;
					num = 0;
					break;
				}
			}
		}

		private void SetComplete(EComplete state)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_lastCompleteState == (int)state)
					{
						return;
					}
					break;
				case 0:
					_lastCompleteState = (int)state;
					((PVEMatchLoadingPanelBase)(this)).ApplyStateComplete((PVEMatchLoadingPanelBase.EComplete)((int)state));
					return;
				}
				num = 0;
			}
		}
	}
}
