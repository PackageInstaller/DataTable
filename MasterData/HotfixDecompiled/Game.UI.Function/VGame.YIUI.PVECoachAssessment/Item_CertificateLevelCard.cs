namespace VGame.YIUI.PVECoachAssessment
{
	public sealed class Item_CertificateLevelCard : Item_CertificateLevelCardBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass18_0
		{
			public Item_CertificateLevelCard <>4__this;

			public cfg.Coach.ECoachGrade rewardGrade;

			internal void <SetCradDataAsync>b__0(string rewardTex, Item_TxtReward item, int _)
			{
				((Item_CertificateLevelCard)(<>4__this)).SetDataAction((string)(rewardTex), (Item_TxtReward)(item), (cfg.Coach.ECoachGrade)((int)rewardGrade));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayCardAnimationAsync>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_CertificateLevelCard <>4__this;

			public string animKey;

			public cfg.Coach.CCoachLevel cardData;

			private int <animSerial>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_CertificateLevelCard item_CertificateLevelCard = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							item_CertificateLevelCard._playingAnimKey = animKey;
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_CertificateLevelCardBase)(item_CertificateLevelCard)).u_ComUIAnimationAdapter)).Play((string)(Item_CertificateLevelCard.ClipOf((string)(animKey))), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01fc;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01fc;
						case 2:
							((UIAnimationAdapter)(((Item_CertificateLevelCardBase)(item_CertificateLevelCard)).u_ComUIAnimationAdapter)).SampleCustomAnimEvent((string)(item_CertificateLevelCard._playingAnimKey), (1908845755));
							((UIAnimationAdapter)(((Item_CertificateLevelCardBase)(item_CertificateLevelCard)).u_ComUIAnimationAdapter)).Stop((string)(Item_CertificateLevelCard.ClipOf((string)(item_CertificateLevelCard._playingAnimKey))));
							goto IL_0191;
						default:
							<animSerial>5__2 = (item_CertificateLevelCard._animSerial += ExprUtility.Xor((-2097817526), (-2097817525)));
							((UIAnimationAdapter)(((Item_CertificateLevelCardBase)(item_CertificateLevelCard)).u_ComUIAnimationAdapter)).StopAll();
							if (!string.IsNullOrEmpty(item_CertificateLevelCard._playingAnimKey))
							{
								num2 = 2;
								continue;
							}
							goto IL_0191;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (<animSerial>5__2 != item_CertificateLevelCard._animSerial)
							{
								break;
							}
							num2 = 1;
							continue;
						case 1:
							{
								((UIAnimationAdapter)(((Item_CertificateLevelCardBase)(item_CertificateLevelCard)).u_ComUIAnimationAdapter)).Stop((string)(Item_CertificateLevelCard.ClipOf((string)(animKey))));
								((Item_CertificateLevelCard)(item_CertificateLevelCard)).ApplyCardGradeIcon((cfg.Coach.ECoachGrade)((int)((cfg.Coach.CCoachLevel)(cardData)).Grade));
								item_CertificateLevelCard._playingAnimKey = "Sweep";
								((ETTask)(((UIAnimationAdapter)(((Item_CertificateLevelCardBase)(item_CertificateLevelCard)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_CertificateLevelCard_Sweep_Light"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
								break;
							}
							IL_01fc:
							num2 = 4;
							continue;
							IL_0191:
							num2 = 0;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SetCradDataAsync>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_CertificateLevelCard <>4__this;

			public cfg.Coach.CCoachLevel cardData;

			public cfg.Coach.CCoachLevel formCardData;

			private int <serial>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_CertificateLevelCard item_CertificateLevelCard = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 4);
					TextMeshProUGUI textMeshProUGUI4 = default;
					<>c__DisplayClass18_0 obj2 = default;
					UIStateBinder uIStateBinder2 = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					bool flag = default;
					TextMeshProUGUI textMeshProUGUI6 = default;
					Item_CertificateLevelCard item_CertificateLevelCard4 = default;
					UIStateBinder uIStateBinder4 = default;
					int num9 = default;
					TextMeshProUGUI textMeshProUGUI8 = default;
					int num6 = default;
					TextMeshProUGUI textMeshProUGUI2 = default;
					int num4 = default;
					Item_CertificateLevelCard item_CertificateLevelCard2 = default;
					object obj = default;
					while (true)
					{
						TextMeshProUGUI textMeshProUGUI9;
						int num7;
						UIStateBinder uIStateBinder3;
						int num8;
						Item_CertificateLevelCard item_CertificateLevelCard3;
						string text;
						TextMeshProUGUI textMeshProUGUI7;
						int num5;
						switch (num2)
						{
						case 15:
							textMeshProUGUI9 = textMeshProUGUI4;
							num7 = ((cfg.Coach.CCoachLevel)(cardData)).Level;
							goto IL_057a;
						default:
							obj2 = new <>c__DisplayClass18_0();
							obj2.<>4__this = <>4__this;
							if (cardData == null)
							{
								break;
							}
							num2 = 11;
							continue;
						case 5:
							uIStateBinder3 = uIStateBinder2;
							num8 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0522;
						case 8:
							((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							if (<serial>5__2 != item_CertificateLevelCard._cardSerial)
							{
								break;
							}
							goto IL_00cb;
						case 16:
						{
							TextMeshProUGUI textMeshProUGUI5 = ((Item_CertificateLevelCardBase)(item_CertificateLevelCard)).u_ComTxt_LowLevel;
							if (!flag)
							{
								textMeshProUGUI6 = textMeshProUGUI5;
								num2 = 10;
							}
							else
							{
								textMeshProUGUI6 = textMeshProUGUI5;
								num2 = 3;
							}
							continue;
						}
						case 17:
							item_CertificateLevelCard3 = item_CertificateLevelCard4;
							text = "Z_D";
							goto IL_05a6;
						case 18:
							uIStateBinder3 = uIStateBinder2;
							num8 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0522;
						case 12:
						{
							cfg.Coach.ECoachGrade eCoachGrade = ((cfg.Coach.CCoachLevel)(formCardData)).Grade;
							cfg.Coach.ECoachGrade eCoachGrade2 = ((cfg.Coach.CCoachLevel)(cardData)).Grade;
							flag = eCoachGrade2 > eCoachGrade;
							((Item_CertificateLevelCard)(item_CertificateLevelCard)).SetCardState(((flag ? ((byte)1) : ((byte)0))) != 0, (cfg.Coach.ECoachGrade)((int)eCoachGrade), (cfg.Coach.ECoachGrade)((int)eCoachGrade2));
							if (eCoachGrade2 == eCoachGrade)
							{
								break;
							}
							num2 = 16;
							continue;
						}
						case 9:
							item_CertificateLevelCard3 = item_CertificateLevelCard4;
							text = "D_Z";
							goto IL_05a6;
						case 10:
							textMeshProUGUI7 = textMeshProUGUI6;
							num5 = ((cfg.Coach.CCoachLevel)(cardData)).Level;
							goto IL_054e;
						case 19:
							((UIStateBinder)(uIStateBinder4)).ApplyState((num9));
							if (item_CertificateLevelCard.dataList.Count > 0)
							{
								num2 = 14;
								continue;
							}
							goto IL_00cb;
						case 2:
						{
							TextMeshProUGUI textMeshProUGUI10 = textMeshProUGUI8;
							int num3 = num6;
							((TMP_Text)(textMeshProUGUI10)).text = (string)(num3.ToString());
							if (!flag)
							{
								item_CertificateLevelCard4 = item_CertificateLevelCard;
								num2 = 17;
							}
							else
							{
								item_CertificateLevelCard4 = item_CertificateLevelCard;
								num2 = 9;
							}
							continue;
						}
						case 13:
							textMeshProUGUI9 = textMeshProUGUI4;
							num7 = ((cfg.Coach.CCoachLevel)(formCardData)).Level;
							goto IL_057a;
						case 11:
						{
							<serial>5__2 = (item_CertificateLevelCard._cardSerial = ExprUtility.Add((item_CertificateLevelCard._cardSerial), (1)));
							item_CertificateLevelCard.dataList.Clear();
							item_CertificateLevelCard.dataList.AddRange(CoachViewUtil.GetUnlockRewardTexts((((cfg.Coach.CCoachLevel)(cardData)).Level)));
							((TMP_Text)(((Item_CertificateLevelCardBase)(item_CertificateLevelCard)).u_ComTxt_LowLevel)).text = (string)(((cfg.Coach.CCoachLevel)(cardData)).Level.ToString());
							((TMP_Text)(((Item_CertificateLevelCardBase)(item_CertificateLevelCard)).u_ComTxt_MiddleLevel)).text = (string)(((cfg.Coach.CCoachLevel)(cardData)).Level.ToString());
							((TMP_Text)(((Item_CertificateLevelCardBase)(item_CertificateLevelCard)).u_ComTxt_HighLevel)).text = (string)(((cfg.Coach.CCoachLevel)(cardData)).Level.ToString());
							((GameObject)(((UnityEngine.Component)(((Item_CertificateLevelCardBase)(item_CertificateLevelCard)).u_ComReceivedRectTransform)).gameObject)).SetActive((((item_CertificateLevelCard._coachComponent.CoachLevel > ((cfg.Coach.CCoachLevel)(cardData)).Level) ? ((byte)1) : ((byte)0))) != 0);
							((UIStateBinder)(((Item_CertificateLevelCardBase)(item_CertificateLevelCard)).u_ComColor)).ApplyState(((int)((cfg.Coach.CCoachLevel)(cardData)).Grade));
							UIStateBinder uIStateBinder = ((Item_CertificateLevelCardBase)(item_CertificateLevelCard)).u_ComRewardResult;
							if (item_CertificateLevelCard.dataList.Count <= 0)
							{
								uIStateBinder2 = uIStateBinder;
								num2 = 18;
							}
							else
							{
								uIStateBinder2 = uIStateBinder;
								num2 = 5;
							}
							continue;
						}
						case 4:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0233;
						case 14:
							obj2.rewardGrade = ((cfg.Coach.CCoachLevel)(cardData)).Grade;
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<string>)(item_CertificateLevelCard.dataList), (PooledUIElementCollection<Item_TxtReward>)(item_CertificateLevelCard.itemList), (Action<string, Item_TxtReward, int>)(new Action<string, Item_TxtReward, int>(obj2.<SetCradDataAsync>b__0)), (RectTransform)(((Item_CertificateLevelCardBase)(item_CertificateLevelCard)).u_ComListRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0233;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							textMeshProUGUI7 = textMeshProUGUI6;
							num5 = ((cfg.Coach.CCoachLevel)(formCardData)).Level;
							goto IL_054e;
						case 1:
						{
							TextMeshProUGUI textMeshProUGUI = textMeshProUGUI2;
							int num3 = num4;
							((TMP_Text)(textMeshProUGUI)).text = (string)(num3.ToString());
							TextMeshProUGUI textMeshProUGUI3 = ((Item_CertificateLevelCardBase)(item_CertificateLevelCard)).u_ComTxt_MiddleLevel;
							if (!flag)
							{
								textMeshProUGUI4 = textMeshProUGUI3;
								num2 = 13;
							}
							else
							{
								textMeshProUGUI4 = textMeshProUGUI3;
								num2 = 15;
							}
							continue;
						}
						case 0:
							{
								((ETTask)(((Item_CertificateLevelCard)(item_CertificateLevelCard2)).PlayCardAnimationAsync((string)(obj), (cfg.Coach.CCoachLevel)(cardData)))).Coroutine();
								break;
							}
							IL_05a6:
							obj = text;
							item_CertificateLevelCard2 = item_CertificateLevelCard3;
							num2 = 0;
							continue;
							IL_057a:
							num6 = num7;
							textMeshProUGUI8 = textMeshProUGUI9;
							num2 = 2;
							continue;
							IL_0233:
							num2 = 8;
							continue;
							IL_00cb:
							num2 = 12;
							continue;
							IL_0522:
							num9 = num8;
							uIStateBinder4 = uIStateBinder3;
							num2 = 19;
							continue;
							IL_054e:
							num4 = num5;
							textMeshProUGUI2 = textMeshProUGUI7;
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

		private int _cardSerial;

		private int _animSerial;

		private const string CardClipPrefix = "UI_Item_CertificateLevelCard_";

		private const string AnimKeyDToZ = "D_Z";

		private const string AnimKeyZToD = "Z_D";

		private const string AnimKeySweep = "Sweep";

		private const string SweepClip = "UI_Item_CertificateLevelCard_Sweep_Light";

		private string _playingAnimKey;

		private List<string> dataList = new List<string>();

		private PooledUIElementCollection<Item_TxtReward> itemList;

		private CoachComponent _coachComponent;

		private static string ClipOf(string animKey)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(animKey == "Sweep"))
					{
						break;
					}
					return "UI_Item_CertificateLevelCard_Sweep_Light";
				case 0:
					return "UI_Item_CertificateLevelCard_" + animKey;
				}
				num = 0;
			}
		}

		protected override void Initialize()
		{
			_coachComponent = ((Entity)(YIUIComponent.ClientScene)).CoachComp();
			itemList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_TxtReward>((UIBase)(this));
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
			int num = 3;
			PooledUIElementCollection<Item_TxtReward> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 1;
					continue;
				case 0:
					((PooledUIElementCollection<Item_TxtReward>)(pooledUIElementCollection)).Dispose();
					goto case 2;
				case 1:
					itemList = null;
					return;
				}
				_cardSerial += ExprUtility.Xor((-2097817526), (-2097817525));
				_animSerial += 1;
				PooledUIElementCollection<Item_TxtReward> pooledUIElementCollection2 = itemList;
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

		public void SetCradData(cfg.Coach.CCoachLevel cardData, cfg.Coach.CCoachLevel formCardData)
		{
			((ETTask)(((Item_CertificateLevelCard)(this)).SetCradDataAsync((cfg.Coach.CCoachLevel)(cardData), (cfg.Coach.CCoachLevel)(formCardData)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<SetCradDataAsync>d__18))]
		private unsafe ETTask SetCradDataAsync(cfg.Coach.CCoachLevel cardData, cfg.Coach.CCoachLevel formCardData)
		{
			<SetCradDataAsync>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.cardData = cardData;
			obj.formCardData = formCardData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetCardState(bool isUpGrade, cfg.Coach.ECoachGrade formGrade, cfg.Coach.ECoachGrade toGrade)
		{
			int num = 0;
			UIStateBinder uIStateBinder5 = default;
			UIStateBinder uIStateBinder6 = default;
			int num3 = default;
			UIStateBinder uIStateBinder3 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder4;
				cfg.Coach.ECoachGrade eCoachGrade2;
				UIStateBinder uIStateBinder2;
				cfg.Coach.ECoachGrade eCoachGrade;
				switch (num)
				{
				default:
				{
					UIStateBinder uIStateBinder8 = ((Item_CertificateLevelCardBase)(this)).u_ComLevel;
					if (!isUpGrade)
					{
						uIStateBinder5 = uIStateBinder8;
						num = 1;
					}
					else
					{
						uIStateBinder5 = uIStateBinder8;
						num = 5;
					}
					break;
				}
				case 6:
				{
					((UIStateBinder)(uIStateBinder6)).ApplyState((num3));
					UIStateBinder uIStateBinder7 = ((Item_CertificateLevelCardBase)(this)).u_ComLevel_High;
					if (!isUpGrade)
					{
						uIStateBinder3 = uIStateBinder7;
						num = 4;
					}
					else
					{
						uIStateBinder3 = uIStateBinder7;
						num = 3;
					}
					break;
				}
				case 5:
					uIStateBinder4 = uIStateBinder5;
					eCoachGrade2 = formGrade;
					goto IL_0082;
				case 1:
					uIStateBinder4 = uIStateBinder5;
					eCoachGrade2 = toGrade;
					goto IL_0082;
				case 3:
					uIStateBinder2 = uIStateBinder3;
					eCoachGrade = toGrade;
					goto IL_00a9;
				case 4:
					uIStateBinder2 = uIStateBinder3;
					eCoachGrade = formGrade;
					goto IL_00a9;
				case 2:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						return;
					}
					IL_00a9:
					num2 = (int)eCoachGrade;
					uIStateBinder = uIStateBinder2;
					num = 2;
					break;
					IL_0082:
					num3 = (int)eCoachGrade2;
					uIStateBinder6 = uIStateBinder4;
					num = 6;
					break;
				}
			}
		}

		private void SetDataAction(string rewardTex, Item_TxtReward item, cfg.Coach.ECoachGrade grade)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Item_TxtReward)(item)).SetTxtReward((cfg.Coach.ECoachGrade)((int)grade), (string)(rewardTex));
					return;
				}
				if (!string.IsNullOrEmpty(rewardTex) && item != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<PlayCardAnimationAsync>d__21))]
		private unsafe ETTask PlayCardAnimationAsync(string animKey, cfg.Coach.CCoachLevel cardData)
		{
			<PlayCardAnimationAsync>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.animKey = animKey;
			obj.cardData = cardData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyCardGradeIcon(cfg.Coach.ECoachGrade grade)
		{
			((GameObject)(((UnityEngine.Component)(((Item_CertificateLevelCardBase)(this)).u_ComUI_Card_TLJ_DRectTransform)).gameObject)).SetActive((((grade == (cfg.Coach.ECoachGrade)(0)) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_CertificateLevelCardBase)(this)).u_ComUI_Card_TLJ_ZRectTransform)).gameObject)).SetActive((((grade == (cfg.Coach.ECoachGrade)(1)) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_CertificateLevelCardBase)(this)).u_ComUI_Card_TLJ_GRectTransform)).gameObject)).SetActive((((grade == (cfg.Coach.ECoachGrade)2) ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
