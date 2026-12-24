namespace VGame.YIUI.Common
{
	public sealed class Item_TeamInfoBoard : Item_TeamInfoBoardBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickBoardAction>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0041;
						default:
							eTTask = ((ETTask)(CultivationViewUtil.OpenDungeonPrepDisplay())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0041;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0041:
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

		private const int titleTextID = 300645;

		private const int totalScoreTextID = 300646;

		private const int scorebuildTextID = 300641;

		private const int gradeTextID = 300647;

		private const int gradeInfoTextID = 300648;

		private const int maxGradeInfoTextID = 300649;

		private const int storyGradeInfoTextID = 300914;

		private const int storyMaxGradeInfoTextID = 300915;

		private const int grandSlamGradeInfoTextID = 300916;

		private const int grandSlamMaxGradeInfoTextID = 300917;

		private const int ParticleTipsTextID = 300255;

		private List<(string title, string content)> _contentDta = new List<(string, string)>();

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_TeamInfoBoardBase)(this)).u_ComLeagueRatingUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickLeagueRating)));
		}

		protected override void OnDestroy()
		{
			((UnityEventBase)(((Button)(((Item_TeamInfoBoardBase)(this)).u_ComLeagueRatingUIButton)).onClick)).RemoveAllListeners();
		}

		protected override void OnEnable()
		{
			((GameObject)(((UnityEngine.Component)(((Item_TeamInfoBoardBase)(this)).u_ComBtn_tipRectTransform)).gameObject)).SetActive(((((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetOpenWithNotEnoughEnergy() ? ((byte)1) : ((byte)0))) != 0);
		}

		public void UpdateRatingScore(int score)
		{
			((TMP_Text)(((Item_TeamInfoBoardBase)(this)).u_ComTxt_Score)).text = (string)(score.ToString());
		}

		public void UpdateRatingGradeName(int nameTextID, int ratingStyleID)
		{
			((Item_Common_Rating)(((Item_TeamInfoBoardBase)(this)).u_UIItem_Common_Rating)).SetData((ratingStyleID));
		}

		public void UpdateTeamNameAndIcon(string teamName, string teamIcon)
		{
			((TMP_Text)(((Item_TeamInfoBoardBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI)).text = (string)(teamName);
			((ETTask)(((Image)(((Item_TeamInfoBoardBase)(this)).u_ComImg_TeamLogoImage)).SetImageSpriteByIconStr((string)(teamIcon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
		}

		private List<(string, string)> GetDes()
		{
			CultivationComponent cultivationComponent = default;
			CultivationRatingData cultivationRatingData = default;
						goto __obf_state_1289_default;
			__obf_state_1289_default:
				cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
				cultivationRatingData = ((CultivationComponent)(cultivationComponent)).GetRating();
				if (Enum.IsDefined(typeof(cfg.Cultivation.EMemoryCardGradeType), cultivationRatingData.Level))
				{
					goto __obf_state_1289_3;
				}
				goto IL_0029;
			__obf_state_1289_1:
				Log.Error((string)(ZString.Format((string)("level or nextLevel not defined level {0},nextLevel {1}"), (cultivationRatingData.Level), (cultivationRatingData.NextLevel))));
				return _contentDta;
			__obf_state_1289_3:
				if (!Enum.IsDefined(typeof(cfg.Cultivation.EMemoryCardGradeType), cultivationRatingData.NextLevel))
				{
					goto IL_0029;
				}
				goto __obf_state_1289_0;
			__obf_state_1289_0:
				{
					cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle = ((cfg.Cultivation.TbCultivationRatingStyle)(((Tables)(CfgManager.tables)).TbCultivationRatingStyle)).GetOrDefault((cfg.Cultivation.EMemoryCardGradeType)(cultivationRatingData.Level));
					_contentDta.Clear();
					string item = ZString.Format((string)(Lang.GetText((300646), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (cultivationRatingData.Score));
					string item2 = ZString.Format((string)(Lang.GetText((300641), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (cultivationRatingData.BattleWinScore + cultivationRatingData.MvpScore), (cultivationRatingData.CardScore), (cultivationRatingData.AttrScore), (cultivationRatingData.FansScore));
					_contentDta.Add((item, item2));
					string item3 = ZString.Format((string)(Lang.GetText((300647), (((byte)(0))) != 0)), (string)(Lang.GetText((((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).GradeName), (((byte)(0))) != 0)));
					_contentDta.Add((item3, ((Item_TeamInfoBoard)(this)).GetGradeInfo((cfg.Cultivation.EScriptType)((int)((CultivationComponent)(cultivationComponent)).GetScriptType()), (CultivationRatingData)(cultivationRatingData))));
					return _contentDta;
				}
			IL_0029:
				goto __obf_state_1289_1;


		}

		private string GetGradeInfo(cfg.Cultivation.EScriptType scriptType, CultivationRatingData ratingInfo)
		{
			int num = 2;
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((scriptType == (cfg.Cultivation.EScriptType)2) ? 4 : 10);
					break;
				default:
					num = ((ratingInfo.NextLevel > ExprUtility.Multiply((-1691519837), (0))) ? 3 : 1);
					break;
				case 5:
					return ZString.Format((string)(Lang.GetText((300914), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (ratingInfo.MaxStateGrade), (string)(text), (num2));
				case 7:
					return ZString.Format((string)(Lang.GetText((300916), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (ratingInfo.MaxStateGrade), (string)(text), (num2));
				case 3:
					text = Lang.GetText((((cfg.Cultivation.CCultivationRatingStyle)(((cfg.Cultivation.TbCultivationRatingStyle)(((Tables)(CfgManager.tables)).TbCultivationRatingStyle)).GetOrDefault((cfg.Cultivation.EMemoryCardGradeType)(ratingInfo.NextLevel)))).GradeName), (((byte)(0))) != 0);
					num2 = ratingInfo.NextGradeScoreLimit - ratingInfo.Score;
					num = ((scriptType == (cfg.Cultivation.EScriptType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 6);
					break;
				case 1:
					num = ((scriptType == (cfg.Cultivation.EScriptType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 0);
					break;
				case 8:
					return ZString.Format((string)(Lang.GetText((300648), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (ratingInfo.CurRecordCardNum), (ratingInfo.MaxStateGrade), (string)(text), (num2));
				case 9:
					return ZString.Format((string)(Lang.GetText((300915), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (ratingInfo.MaxStateGrade));
				case 6:
					num = ((scriptType == (cfg.Cultivation.EScriptType)2) ? 7 : 8);
					break;
				case 4:
					return ZString.Format((string)(Lang.GetText((ExprUtility.Multiply((1227058431), (-175990901))), (((byte)(0))) != 0)), (ratingInfo.MaxStateGrade));
				case 10:
					return ZString.Format((string)(Lang.GetText((300649), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (ratingInfo.CurRecordCardNum), (ratingInfo.MaxStateGrade));
				}
			}
		}

		private void OnClickLeagueRating()
		{
			int num = 2;
			PanelMgr panelMgr4 = default;
			Panel_SmallTipsPanelData panel_SmallTipsPanelData5 = default;
			Panel_SmallTipsPanelData panel_SmallTipsPanelData7 = default;
			PanelMgr panelMgr2 = default;
			Panel_SmallTipsPanelData panel_SmallTipsPanelData2 = default;
			Panel_SmallTipsPanelData panel_SmallTipsPanelData3 = default;
			object warnTipText = default;
			while (true)
			{
				PanelMgr panelMgr3;
				Panel_SmallTipsPanelData panel_SmallTipsPanelData4;
				Panel_SmallTipsPanelData panel_SmallTipsPanelData6;
				string text;
				switch (num)
				{
				case 3:
					panelMgr3 = panelMgr4;
					panel_SmallTipsPanelData4 = panel_SmallTipsPanelData5;
					panel_SmallTipsPanelData6 = panel_SmallTipsPanelData7;
					text = "";
					goto IL_0127;
				case 1:
					panelMgr3 = panelMgr4;
					panel_SmallTipsPanelData4 = panel_SmallTipsPanelData5;
					panel_SmallTipsPanelData6 = panel_SmallTipsPanelData7;
					text = Lang.GetText((1440991736 ^ 0x55E75D27), (((byte)(0))) != 0);
					goto IL_0127;
				case 0:
					{
						PanelMgr panelMgr = panelMgr2;
						Panel_SmallTipsPanelData panel_SmallTipsPanelData = panel_SmallTipsPanelData2;
						panel_SmallTipsPanelData3.warnTipText = (string)warnTipText;
						((ETTask)(((PanelMgr)(panelMgr)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(panel_SmallTipsPanelData), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
						return;
					}
					IL_0127:
					warnTipText = text;
					panel_SmallTipsPanelData3 = panel_SmallTipsPanelData6;
					panel_SmallTipsPanelData2 = panel_SmallTipsPanelData4;
					panelMgr2 = panelMgr3;
					num = 0;
					continue;
				}
				PanelMgr panelMgr5 = YIUIFramework.Singleton<PanelMgr>.Inst;
				Panel_SmallTipsPanelData panel_SmallTipsPanelData8 = new Panel_SmallTipsPanelData
				{
					target = OwnerRectTransform,
					title = Lang.GetText((300645), (((byte)(0))) != 0),
					contentList = ((Item_TeamInfoBoard)(this)).GetDes(),
					corner = (TipsAlignCorner)(1),
					dir = (TipsAlignDir)ExprUtility.Add((2018297415), (-2018297411)),
					offset = new Vector2(1913848805, -607001588)
				};
				if (!((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetOpenWithNotEnoughEnergy())
				{
					panel_SmallTipsPanelData7 = panel_SmallTipsPanelData8;
					panel_SmallTipsPanelData5 = panel_SmallTipsPanelData8;
					panelMgr4 = panelMgr5;
					num = 3;
				}
				else
				{
					panel_SmallTipsPanelData7 = panel_SmallTipsPanelData8;
					panel_SmallTipsPanelData5 = panel_SmallTipsPanelData8;
					panelMgr4 = panelMgr5;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnEventClickBoardAction>d__21))]
		protected unsafe override ETTask OnEventClickBoardAction()
		{
			<OnEventClickBoardAction>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
