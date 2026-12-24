namespace VGame.YIUI.BattleTopHud
{
	public sealed class Popup_TeamFeatures : Popup_TeamFeaturesBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Hide>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Popup_TeamFeatures <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Popup_TeamFeatures popup_TeamFeatures = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e3;
						default:
							eTTask = ((ETTask)(((UIBase)(popup_TeamFeatures)).PlayByAnimEventHide())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e3;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((UIBase)(popup_TeamFeatures)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_00e3:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Show>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Popup_TeamFeatures <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Popup_TeamFeatures popup_TeamFeatures = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007a;
						default:
							((UIBase)(popup_TeamFeatures)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							eTTask = ((ETTask)(((UIBase)(popup_TeamFeatures)).PlayByAnimEventShow())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_007a;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_007a:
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

		private YIUILoopScroll<int, Item_TeamFeaturesCell> _featureList;

		private HashSet<int> _againstWinFeatureIds;

		private bool _isWide;

		private FP? _totalCost;

		private MaxHeightConstraint _heightConstraint;

		protected override void Initialize()
		{
			_featureList = new YIUILoopScroll<int, Item_TeamFeaturesCell>(((Popup_TeamFeaturesBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, FeatureItemRenderer);
			_heightConstraint = ((UnityEngine.Component)(((Popup_TeamFeaturesBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect)).GetComponent<MaxHeightConstraint>();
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
		}

		public void SetData(List<int> featureIds, HashSet<int> againstWinFeatureIds, bool isWide, FP? totalCost = null)
		{
			int num = 3;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num4 = default;
			Popup_TeamFeatures popup_TeamFeatures3 = default;
			Popup_TeamFeatures popup_TeamFeatures = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject2;
				int num5;
				Popup_TeamFeatures popup_TeamFeatures2;
				int num3;
				switch (num)
				{
				case 6:
					gameObject2 = gameObject3;
					num5 = (((HashSet<int>)(againstWinFeatureIds)).Overlaps((IEnumerable<int>)(featureIds)) ? 1 : 0);
					goto IL_00ff;
				case 1:
					gameObject2 = gameObject3;
					num5 = 0;
					goto IL_00ff;
				case 0:
					((GameObject)(gameObject)).SetActive((((byte)num4)) != 0);
					if (!isWide)
					{
						popup_TeamFeatures3 = this;
						num = 5;
					}
					else
					{
						popup_TeamFeatures3 = this;
						num = 2;
					}
					continue;
				case 2:
					popup_TeamFeatures2 = popup_TeamFeatures3;
					num3 = 0;
					goto IL_0126;
				case 5:
					popup_TeamFeatures2 = popup_TeamFeatures3;
					num3 = 1;
					goto IL_0126;
				case 4:
					{
						((Popup_TeamFeaturesBase)(popup_TeamFeatures)).ApplyStateHyaline((Popup_TeamFeaturesBase.EHyaline)(num2));
						LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(OwnerRectTransform));
						((RectTransform)((RectTransform)((UnityEngine.Component)(((Popup_TeamFeaturesBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect)).transform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(ExprUtility.Xor((-2097817526), (-2097817525))), (((MaxHeightConstraint)(_heightConstraint)).maxHeight));
						((YIUILoopScroll<int, Item_TeamFeaturesCell>)(_featureList)).SetDataRefresh((IList<int>)(featureIds));
						LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(OwnerRectTransform));
						return;
					}
					IL_0126:
					num2 = num3;
					popup_TeamFeatures = popup_TeamFeatures2;
					num = 4;
					continue;
					IL_00ff:
					num4 = num5;
					gameObject = gameObject2;
					num = 0;
					continue;
				}
				_againstWinFeatureIds = againstWinFeatureIds;
				_isWide = isWide;
				_totalCost = totalCost;
				((UIStateBinder)(((Popup_TeamFeaturesBase)(this)).u_ComWidth)).ApplyState(((((isWide ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
				GameObject gameObject4 = ((UnityEngine.Component)(((Popup_TeamFeaturesBase)(this)).u_ComAgainstWinLegendRectTransform)).gameObject;
				if (isWide)
				{
					gameObject3 = gameObject4;
					num = 6;
				}
				else
				{
					gameObject3 = gameObject4;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<Show>d__11))]
		public unsafe ETTask Show()
		{
			<Show>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Hide>d__12))]
		public unsafe ETTask Hide()
		{
			<Hide>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void FeatureItemRenderer(int index, int featureId, Item_TeamFeaturesCell item, bool select)
		{
			((Item_TeamFeaturesCell)(item)).SetData((CFeature)(((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).Get((featureId))), ((((HashSet<int>)(_againstWinFeatureIds)).Contains((featureId)) ? ((byte)1) : ((byte)0))) != 0, ((_isWide ? ((byte)1) : ((byte)0))) != 0, (_totalCost));
		}
	}
}
