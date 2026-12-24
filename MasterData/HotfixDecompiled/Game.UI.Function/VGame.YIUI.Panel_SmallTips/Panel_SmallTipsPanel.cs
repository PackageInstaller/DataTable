namespace VGame.YIUI.Panel_SmallTips
{
	[PanelEvent]
	public sealed class Panel_SmallTipsPanel : Panel_SmallTipsPanelBase, IYIUIOpen<RectTransform, string, string>, IYIUIOpen, IYIUIOpen<RectTransform, string, string, TipsAlignCorner, TipsAlignDir>, IYIUIOpen<RectTransform, string, List<(string, string)>, TipsAlignCorner, TipsAlignDir>, IYIUIOpen<Vector3, int, string>, IYIUIOpen<Vector3, int, string, Transform>, IYIUIOpen<Panel_SmallTipsPanelData>, IYIUIOpen<Panel_SmallTipsParagraphData>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0088;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0088;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0088:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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
		private struct <OnOpen>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Panel_SmallTipsPanel <>4__this;

			public RectTransform p1;

			public string des;

			public string title;

			public TipsAlignCorner p4;

			public TipsAlignDir p5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_SmallTipsPanel panel_SmallTipsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 5);
					Tips_BuffDetail tips_BuffDetail = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num2 = 1;
							continue;
						default:
						{
							((Panel_SmallTipsPanel)(panel_SmallTipsPanel)).ApplyPenetrationBlock((Transform)(p1), (((byte)(1))) != 0, (Func<Vector2, bool>)(null));
							Tips_BuffDetail buffDetailTips = panel_SmallTipsPanel._buffDetailTips;
							if (buffDetailTips == null)
							{
								tips_BuffDetail = buffDetailTips;
								num2 = 4;
							}
							else
							{
								tips_BuffDetail = buffDetailTips;
								num2 = 2;
							}
							continue;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((UIBase)(tips_BuffDetail)).SetActive((((byte)(0))) != 0);
							goto case 4;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006b;
						case 1:
							((Tips_SkillDetail)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UITips_SkillDetail)).Hide();
							((UIBase)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UITips_UnlockCondition)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							eTTask = ((ETTask)(((Panel_SmallTips)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UIPanel_SmallTips)).Show((RectTransform)(p1), (string)(des), (string)(title), (TipsAlignCorner)((int)p4), (TipsAlignDir)((int)p5), (1913848805), (1913848805), (default), (string)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (default)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_006b;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_006b:
							num2 = 6;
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
		private struct <OnOpen>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Panel_SmallTipsPanel <>4__this;

			public RectTransform p1;

			public string title;

			public List<(string, string)> content;

			public TipsAlignCorner p4;

			public TipsAlignDir p5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_SmallTipsPanel panel_SmallTipsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 4 : 5);
					ETTask eTTask = default;
					Tips_BuffDetail tips_BuffDetail = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005f;
						case 1:
							((UIBase)(tips_BuffDetail)).SetActive((((byte)(0))) != 0);
							goto case 0;
						default:
						{
							((Panel_SmallTipsPanel)(panel_SmallTipsPanel)).ApplyPenetrationBlock((Transform)(p1), (((byte)(1))) != 0, (Func<Vector2, bool>)(null));
							Tips_BuffDetail buffDetailTips = panel_SmallTipsPanel._buffDetailTips;
							if (buffDetailTips == null)
							{
								tips_BuffDetail = buffDetailTips;
								num2 = 0;
							}
							else
							{
								tips_BuffDetail = buffDetailTips;
								num2 = 1;
							}
							continue;
						}
						case 6:
							((Tips_SkillDetail)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UITips_SkillDetail)).Hide();
							((UIBase)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UITips_UnlockCondition)).SetActive((((byte)(0))) != 0);
							eTTask = ((ETTask)(((Panel_SmallTips)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UIPanel_SmallTips)).Show((RectTransform)(p1), (string)(title), (List<(string, string)>)(content), (TipsAlignCorner)((int)p4), (TipsAlignDir)((int)p5), (1913848805), (1913848805), (default), (string)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (default)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_005f;
						case 0:
							num2 = 6;
							continue;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_005f:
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Panel_SmallTipsPanel <>4__this;

			public RectTransform p1;

			public string des;

			public string title;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_SmallTipsPanel panel_SmallTipsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 6 : 2);
					ETTask eTTask = default;
					Tips_BuffDetail tips_BuffDetail = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((Tips_SkillDetail)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UITips_SkillDetail)).Hide();
							((UIBase)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UITips_UnlockCondition)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							eTTask = ((ETTask)(((Panel_SmallTips)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UIPanel_SmallTips)).Show((RectTransform)(p1), (string)(des), (string)(title), (TipsAlignCorner)(1), (TipsAlignDir)(0), (1913848805), (1913848805), (default), (string)(null), (((byte)(0))) != 0, (default)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01c8;
						default:
						{
							((Panel_SmallTipsPanel)(panel_SmallTipsPanel)).ApplyPenetrationBlock((Transform)(p1), (((byte)(1))) != 0, (Func<Vector2, bool>)(null));
							Tips_BuffDetail buffDetailTips = panel_SmallTipsPanel._buffDetailTips;
							if (buffDetailTips == null)
							{
								tips_BuffDetail = buffDetailTips;
								num2 = 1;
							}
							else
							{
								tips_BuffDetail = buffDetailTips;
								num2 = 0;
							}
							continue;
						}
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c8;
						case 1:
							num2 = 5;
							continue;
						case 0:
							((UIBase)(tips_BuffDetail)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto case 1;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_01c8:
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
				<>1__state = -2;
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
		private struct <OnOpen>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Panel_SmallTipsPanel <>4__this;

			public Panel_SmallTipsPanelData p1;

			private bool <showUnlockCondition>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_SmallTipsPanel panel_SmallTipsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 11 : 15);
					Panel_SmallTipsPanel panel_SmallTipsPanel4 = default;
					Transform transform = default;
					Tips_BuffDetail tips_BuffDetail = default;
					ETTask eTTask = default;
					Panel_SmallTipsPanel panel_SmallTipsPanel3 = default;
					TipsExtraBounds tipsExtraBounds = default;
					while (true)
					{
						Panel_SmallTipsPanel panel_SmallTipsPanel2;
						object obj;
						switch (num2)
						{
						case 7:
						{
							((Panel_SmallTipsPanel)(panel_SmallTipsPanel4)).ApplyPenetrationBlock((Transform)(transform), ((p1.allowClickThrough ? ((byte)1) : ((byte)0))) != 0, (Func<Vector2, bool>)(p1.trySwitchOnMaskClick));
							Tips_BuffDetail buffDetailTips = panel_SmallTipsPanel._buffDetailTips;
							if (buffDetailTips == null)
							{
								tips_BuffDetail = buffDetailTips;
								num2 = 20;
							}
							else
							{
								tips_BuffDetail = buffDetailTips;
								num2 = 19;
							}
							continue;
						}
						case 19:
							((UIBase)(tips_BuffDetail)).SetActive((((byte)(0))) != 0);
							goto case 20;
						case 22:
							((ETTask)(eTTask)).GetResult();
							goto IL_06a4;
						case 20:
							num2 = 14;
							continue;
						case 12:
							((ETTask)(eTTask)).GetResult();
							goto IL_06a4;
						case 16:
							num2 = ((p1.contentList == null) ? 10 : 9);
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 18:
							((Panel_SmallTipsPanel)(panel_SmallTipsPanel)).LayoutTipsUnlockCondition();
							goto IL_01d9;
						case 13:
							if (!(UnityEngine.Object)(p1.trigger) != (UnityEngine.Object)(null))
							{
								panel_SmallTipsPanel3 = panel_SmallTipsPanel;
								num2 = 3;
							}
							else
							{
								panel_SmallTipsPanel3 = panel_SmallTipsPanel;
								num2 = 2;
							}
							continue;
						case 17:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((Tips_SkillDetail)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UITips_SkillDetail)).Hide();
							<showUnlockCondition>5__2 = (string.IsNullOrEmpty(p1.unlockConditionText) ? 1 : 0) == 0;
							((UIBase)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UITips_UnlockCondition)).SetActive(((<showUnlockCondition>5__2 ? ((byte)1) : ((byte)0))) != 0);
							tipsExtraBounds = default;
							if (<showUnlockCondition>5__2)
							{
								num2 = 21;
								continue;
							}
							goto IL_037c;
						case 9:
							eTTask = ((ETTask)(((Panel_SmallTips)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UIPanel_SmallTips)).Show((RectTransform)(p1.target), (string)(p1.title), (List<(string, string)>)(p1.contentList), (TipsAlignCorner)((int)p1.corner), (TipsAlignDir)((int)p1.dir), (p1.offset.x), (p1.offset.y), (tipsExtraBounds), (string)(p1.warnTipText), ((p1.pivotOnVisualCorner ? ((byte)1) : ((byte)0))) != 0, (new VGame.YIUI.Common.Panel_SmallTips.LayoutOverride
							{
								FixedWidth = p1.fixedWidth,
								MinHeight = p1.minHeightOverride,
								Description = p1.descriptionText
							})))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0116;
						case 1:
						{
							((UIBase)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UITips_UnlockCondition)).SetActive((((byte)(0))) != 0);
							((UIBase)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UIPanel_SmallTips)).SetActive((((byte)(0))) != 0);
							string text = ((ETextStyle)(4)).ReplaceColor((string)(p1.title));
							((Tips_SkillDetail)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UITips_SkillDetail)).Show((RectTransform)(p1.target), (string)(text), (string)(p1.desc), (TipsAlignCorner)((int)p1.corner), (TipsAlignDir)((int)p1.dir), (p1.offset.x), (p1.offset.y));
							flag = (byte)(1) != 0;
							break;
						}
						case 14:
							num2 = (p1.useSkillDetail ? 1 : 6);
							continue;
						case 10:
							eTTask = ((ETTask)(((Panel_SmallTips)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UIPanel_SmallTips)).Show((RectTransform)(p1.target), (string)(p1.desc), (string)(p1.title), (TipsAlignCorner)((int)p1.corner), (TipsAlignDir)((int)p1.dir), (p1.offset.x), (p1.offset.y), (tipsExtraBounds), (string)(p1.warnTipText), ((p1.pivotOnVisualCorner ? ((byte)1) : ((byte)0))) != 0, (new VGame.YIUI.Common.Panel_SmallTips.LayoutOverride
							{
								FixedWidth = p1.fixedWidth,
								MinHeight = p1.minHeightOverride,
								Description = p1.descriptionText
							})))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_012e;
						default:
							num2 = ((num == (1)) ? 0 : 13);
							continue;
						case 21:
						{
							((Tips_UnlockCondition)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UITips_UnlockCondition)).SetData((string)(p1.unlockConditionText));
							((Tips_UnlockConditionBase)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UITips_UnlockCondition)).ApplyStateSwitchBackground((Tips_UnlockConditionBase.ESwitchBackground)(1));
							LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UITips_UnlockCondition.OwnerRectTransform));
							RectTransform rectTransform = ((Tips_UnlockConditionBase)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UITips_UnlockCondition)).u_ComImg_BgRectTransform;
							float num3 = 1913848805;
							Rect rect = ((RectTransform)(rectTransform)).rect;
							float num4 = ((Rect*)((nint)(&rect)))->width;
							rect = ((RectTransform)(((Panel_SmallTipsPanelBase)(panel_SmallTipsPanel)).u_UIPanel_SmallTips.OwnerRectTransform)).rect;
							float right = Mathf.Max((num3), (num4 - ((Rect*)((nint)(&rect)))->width));
							float left = 1913848805;
							float num5 = 1913848805;
							rect = ((RectTransform)(rectTransform)).rect;
							tipsExtraBounds = new TipsExtraBounds(left, right, Mathf.Max((num5), (ExprUtility.Add((((Rect*)((nint)(&rect)))->height), (1759051491)))), 1913848805);
							goto IL_037c;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012e;
						case 8:
							if (<showUnlockCondition>5__2)
							{
								num2 = 18;
								continue;
							}
							goto IL_01d9;
						case 2:
							panel_SmallTipsPanel2 = panel_SmallTipsPanel3;
							obj = p1.trigger;
							goto IL_077b;
						case 3:
							panel_SmallTipsPanel2 = panel_SmallTipsPanel3;
							obj = p1.target;
							goto IL_077b;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0116;
						case 5:
							{
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_077b:
							transform = (Transform)obj;
							panel_SmallTipsPanel4 = panel_SmallTipsPanel2;
							num2 = 7;
							continue;
							IL_01d9:
							num2 = 5;
							continue;
							IL_012e:
							num2 = 22;
							continue;
							IL_0116:
							num2 = 12;
							continue;
							IL_037c:
							num2 = 16;
							continue;
							IL_06a4:
							num2 = 8;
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
				<>1__state = -2;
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
		private struct <OnOpen>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Panel_SmallTipsPanel <>4__this;

			public Vector3 anchor;

			public int textId;

			public string title;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_SmallTipsPanel panel_SmallTipsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0086;
						default:
							eTTask = ((ETTask<bool>)(((Panel_SmallTipsPanel)(panel_SmallTipsPanel)).OnOpen((anchor), (textId), (string)(title), (Transform)(null)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0086;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0086:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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
		private struct <OnOpen>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Panel_SmallTipsPanel <>4__this;

			public Transform trigger;

			public int textId;

			public string title;

			public Vector3 anchor;

			private Tips_BuffDetail <tips>5__2;

			private UICameraMgr <uiCamera>5__3;

			private Vector2 <canvasSize>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_SmallTipsPanel panel_SmallTipsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 6 : 5);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							((Panel_SmallTipsPanel)(panel_SmallTipsPanel)).ApplyPenetrationBlock((Transform)(trigger), (((byte)(1))) != 0, (Func<Vector2, bool>)(null));
							<tips>5__2 = ((Panel_SmallTipsPanel)(panel_SmallTipsPanel)).PrepareBuffDetailTips();
							((RectTransform)(<tips>5__2.OwnerRectTransform)).pivot = (Vector2.one);
							((RectTransform)(((Tips_BuffDetailBase)(<tips>5__2)).u_ComNode_TipsRectTransform)).anchoredPosition = (Vector2.zero);
							<uiCamera>5__3 = UICameraMgr.Instance;
							<canvasSize>5__4 = ((UICameraMgr)(<uiCamera>5__3)).GetCanvasSize();
							float num3 = <canvasSize>5__4.y - -21897952;
							eTTask = ((ETTask<bool>)(((Tips_BuffDetail)(<tips>5__2)).SetAttributeText((textId), (string)(title), (num3)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_022a;
						}
						case 3:
						{
							Vector2 vector = ((UICameraMgr)(<uiCamera>5__3)).UIPosToCanvasPos((anchor));
							Rect rect = ((RectTransform)(((Tips_BuffDetailBase)(<tips>5__2)).u_ComNode_TipsRectTransform)).rect;
							Vector2 vector2 = ((Rect*)((nint)(&rect)))->size;
							vector.x = Mathf.Max((vector2.x + -649406715), (vector.x - -649406715));
							vector.y = Mathf.Min((<canvasSize>5__4.y - -649406715), (Mathf.Max((ExprUtility.Add((vector2.y), (-649406715))), (vector.y))));
							((RectTransform)(<tips>5__2.OwnerRectTransform)).anchoredPosition = (vector);
							((Panel_SmallTipsPanel)(panel_SmallTipsPanel)).FinishBuffDetailTips();
							goto IL_02d3;
						}
						case 2:
							if (((UIBase)(<tips>5__2)).ActiveSelf)
							{
								num2 = 3;
								continue;
							}
							goto IL_02d3;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_022a;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 2;
								continue;
							}
							goto IL_02d3;
						case 0:
							{
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_022a:
							num2 = 1;
							continue;
							IL_02d3:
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
					<tips>5__2 = null;
					<uiCamera>5__3 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<tips>5__2 = null;
				<uiCamera>5__3 = null;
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
		private struct <OnOpen>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Panel_SmallTipsPanel <>4__this;

			public Panel_SmallTipsParagraphData p1;

			private Tips_BuffDetail <tips>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_SmallTipsPanel panel_SmallTipsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						2 => 11, 
						0 => 17, 
						1 => 3, 
						_ => 21, 
					};
					ETTask<bool> eTTask = default;
					Panel_SmallTipsPanel panel_SmallTipsPanel4 = default;
					Transform transform = default;
					string text = default;
					object obj2 = default;
					Panel_SmallTipsPanel panel_SmallTipsPanel3 = default;
					while (true)
					{
						string text2;
						bool flag2;
						Panel_SmallTipsPanel panel_SmallTipsPanel2;
						object obj;
						switch (num2)
						{
						case 6:
							text2 = p1.content;
							goto IL_060f;
						case 10:
							text2 = Lang.GetText((p1.textId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_060f;
						case 0:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 15:
							((Panel_SmallTipsPanel)(panel_SmallTipsPanel4)).ApplyPenetrationBlock((Transform)(transform), (((byte)(1))) != 0, (Func<Vector2, bool>)(null));
							num2 = (p1.useSkillDetail ? 5 : 9);
							continue;
						case 12:
							eTTask = ((ETTask<bool>)(((Tips_BuffDetail)(<tips>5__2)).ShowTextParagraphs((string)(text), (string)(p1.title), (p1.anchor), (TipsAlignCorner)((int)p1.corner), (p1.offset.x), (p1.offset.y), (p1.extra), ((p1.pivotOnVisualCorner ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_0495;
						case 11:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0495;
						case 5:
							eTTask = ((ETTask<bool>)(((Panel_SmallTipsPanel)(panel_SmallTipsPanel)).OnOpen((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
							{
								target = p1.target,
								trigger = p1.trigger,
								title = p1.title,
								desc = p1.content,
								useSkillDetail = ((byte)(1) != 0),
								corner = p1.corner,
								dir = p1.dir,
								offset = p1.offset
							})))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_042f;
						case 19:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							flag2 = ((ETTask<bool>)(eTTask)).GetResult();
							goto IL_05d7;
						case 18:
							text = (string)obj2;
							num2 = ((!(UnityEngine.Object)(p1.target) != (UnityEngine.Object)(null)) ? 12 : 8);
							continue;
						case 9:
							<tips>5__2 = ((Panel_SmallTipsPanel)(panel_SmallTipsPanel)).PrepareBuffDetailTips();
							num2 = ((p1.textId > 0) ? 10 : 6);
							continue;
						case 17:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_042f;
						case 13:
							if (((UIBase)(<tips>5__2)).ActiveSelf)
							{
								num2 = 1;
								continue;
							}
							goto IL_0447;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_033e;
						case 20:
							panel_SmallTipsPanel2 = panel_SmallTipsPanel3;
							obj = p1.trigger;
							goto IL_05ff;
						default:
							if (!(UnityEngine.Object)(p1.trigger) != (UnityEngine.Object)(null))
							{
								panel_SmallTipsPanel3 = panel_SmallTipsPanel;
								num2 = 2;
							}
							else
							{
								panel_SmallTipsPanel3 = panel_SmallTipsPanel;
								num2 = 20;
							}
							continue;
						case 16:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask = ((ETTask<bool>)(((Tips_BuffDetail)(<tips>5__2)).ShowTextParagraphs((string)(text), (string)(p1.title), (RectTransform)(p1.target), (TipsAlignCorner)((int)p1.corner), (TipsAlignDir)((int)p1.dir), (p1.offset.x), (p1.offset.y), (p1.extra), ((p1.pivotOnVisualCorner ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_033e;
						case 14:
							flag2 = ((ETTask<bool>)(eTTask)).GetResult();
							goto IL_05d7;
						case 1:
							((Panel_SmallTipsPanel)(panel_SmallTipsPanel)).FinishBuffDetailTips();
							goto IL_0447;
						case 2:
							panel_SmallTipsPanel2 = panel_SmallTipsPanel3;
							obj = p1.target;
							goto IL_05ff;
						case 22:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_042f:
							num2 = 0;
							continue;
							IL_05ff:
							transform = (Transform)obj;
							panel_SmallTipsPanel4 = panel_SmallTipsPanel2;
							num2 = 15;
							continue;
							IL_033e:
							num2 = 4;
							continue;
							IL_0495:
							num2 = 14;
							continue;
							IL_05d7:
							if (flag2)
							{
								num2 = 13;
								continue;
							}
							goto IL_0447;
							IL_060f:
							obj2 = text2;
							num2 = 18;
							continue;
							IL_0447:
							num2 = 22;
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
					<tips>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<tips>5__2 = null;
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

		private const float UnlockConditionYOffset = -15f;

		private const float AttributeTipsMargin = 10f;

		private Tips_BuffDetail _buffDetailTips;

		private CanvasGroup _buffDetailTipsGroup;

		private Func<Vector2, bool> _trySwitchOnMaskClick;

		private Transform currentTrigger;

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ClickEventPenetration)(((Panel_SmallTipsPanelBase)(this)).u_ComBGCloseClickEventPenetration)).ClearBlockRoots();
					return;
				}
				_trySwitchOnMaskClick = null;
				currentTrigger = null;
				((Tips_SkillDetail)(((Panel_SmallTipsPanelBase)(this)).u_UITips_SkillDetail)).Hide();
				if ((UnityEngine.Object)(((Panel_SmallTipsPanelBase)(this)).u_ComBGCloseClickEventPenetration) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Panel_SmallTipsPanelBase)(this)).u_ComBGCloseClickEventPenetration) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((ClickEventPenetration)(((Panel_SmallTipsPanelBase)(this)).u_ComBGCloseClickEventPenetration)).ClearBlockRoots();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventCloseAction()
		{
			int num = 2;
			int num3 = default;
			Func<Vector2, bool> func = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					num2 = 0;
					goto IL_0080;
				case 1:
					if (num3 == 0)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					num2 = (func((Vector2)(Input.mousePosition)) ? 1 : 0);
					goto IL_0080;
				case 4:
					{
						((ETTask)(((BasePanel)(this)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
						return;
					}
					IL_0080:
					num3 = num2;
					num = 1;
					continue;
				}
				Func<Vector2, bool> trySwitchOnMaskClick = _trySwitchOnMaskClick;
				if (trySwitchOnMaskClick == null)
				{
					func = trySwitchOnMaskClick;
					num = 0;
				}
				else
				{
					func = trySwitchOnMaskClick;
					num = 3;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		public unsafe ETTask<bool> OnOpen(RectTransform p1, string des, string title, TipsAlignCorner p4, TipsAlignDir p5)
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.des = des;
			obj.title = title;
			obj.p4 = p4;
			obj.p5 = p5;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__13))]
		public unsafe ETTask<bool> OnOpen(RectTransform p1, string title, List<(string, string)> content, TipsAlignCorner p4, TipsAlignDir p5)
		{
			<OnOpen>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.title = title;
			obj.content = content;
			obj.p4 = p4;
			obj.p5 = p5;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(RectTransform p1, string des, string title)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.des = des;
			obj.title = title;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public bool TryRefreshSkillDetail(Panel_SmallTipsPanelData data)
		{
						goto __obf_state_466_default;
			__obf_state_466_3:
				if (data.useSkillDetail)
				{
					goto __obf_state_466_0;
				}
				goto IL_0044;
			__obf_state_466_1:
				return (byte)(0) != 0;
			__obf_state_466_default:
				if (((UIBase)(this)).ActiveSelf)
				{
					goto __obf_state_466_2;
				}
				goto IL_0044;
			__obf_state_466_2:
				if (_trySwitchOnMaskClick != null)
				{
					goto __obf_state_466_3;
				}
				goto IL_0044;
			__obf_state_466_0:
				{
					((ETTask<bool>)(((Panel_SmallTipsPanel)(this)).OnOpen((Panel_SmallTipsPanelData)(data)))).Coroutine();
					return (byte)(1) != 0;
				}
			IL_0044:
				goto __obf_state_466_1;


		}

		public bool IsTriggeredBy(Transform trigger)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (UnityEngine.Object)(currentTrigger) == (UnityEngine.Object)(trigger);
				case 0:
					return (byte)(0) != 0;
				}
				num = ((!(UnityEngine.Object)(trigger) != (UnityEngine.Object)(null)) ? 0 : 2);
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__17))]
		public unsafe ETTask<bool> OnOpen(Panel_SmallTipsPanelData p1)
		{
			<OnOpen>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__18))]
		public unsafe ETTask<bool> OnOpen(Vector3 anchor, int textId, string title)
		{
			<OnOpen>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.anchor = anchor;
			obj.textId = textId;
			obj.title = title;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__19))]
		public unsafe ETTask<bool> OnOpen(Vector3 anchor, int textId, string title, Transform trigger)
		{
			<OnOpen>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.anchor = anchor;
			obj.textId = textId;
			obj.title = title;
			obj.trigger = trigger;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__20))]
		public unsafe ETTask<bool> OnOpen(Panel_SmallTipsParagraphData p1)
		{
			<OnOpen>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyPenetrationBlock(Transform trigger, bool allowClickThrough = true, Func<Vector2, bool> trySwitchOnMaskClick = null)
		{
			_trySwitchOnMaskClick = trySwitchOnMaskClick;
			currentTrigger = trigger;
			((ClickEventPenetration)(((Panel_SmallTipsPanelBase)(this)).u_ComBGCloseClickEventPenetration)).SetEventPenetration(((allowClickThrough ? ((byte)1) : ((byte)0))) != 0);
			((ClickEventPenetration)(((Panel_SmallTipsPanelBase)(this)).u_ComBGCloseClickEventPenetration)).SetBlockRoot((Transform)(trigger));
		}

		private Tips_BuffDetail PrepareBuffDetailTips()
		{
						goto __obf_state_467_default;
			__obf_state_467_1:
				{
					_buffDetailTips = YIUIFactory.Instantiate<Tips_BuffDetail>((RectTransform)(OwnerRectTransform));
					_buffDetailTipsGroup = ((GameObject)(_buffDetailTips.OwnerGameObject)).AddComponent<CanvasGroup>();
					RectTransform ownerRectTransform = _buffDetailTips.OwnerRectTransform;
					Vector2 vector;
					((RectTransform)(ownerRectTransform)).anchorMax = (vector = Vector2.zero);
					((RectTransform)(ownerRectTransform)).anchorMin = (vector);
					goto IL_008c;
				}
			__obf_state_467_default:
				if (_buffDetailTips == null)
				{
					goto __obf_state_467_1;
				}
				goto IL_008c;
			__obf_state_467_0:
				{
					((Tips_SkillDetail)(((Panel_SmallTipsPanelBase)(this)).u_UITips_SkillDetail)).Hide();
					((UIBase)(((Panel_SmallTipsPanelBase)(this)).u_UITips_UnlockCondition)).SetActive((((byte)(0))) != 0);
					((UIBase)(((Panel_SmallTipsPanelBase)(this)).u_UIPanel_SmallTips)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((CanvasGroup)(_buffDetailTipsGroup)).alpha = (1913848805);
					((CanvasGroup)(_buffDetailTipsGroup)).blocksRaycasts = (((byte)(0))) != 0;
					((UIBase)(_buffDetailTips)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return _buffDetailTips;
				}
			IL_008c:
				goto __obf_state_467_0;


		}

		private void FinishBuffDetailTips()
		{
			((CanvasGroup)(_buffDetailTipsGroup)).blocksRaycasts = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
			((CanvasGroup)(_buffDetailTipsGroup)).alpha = (1908845755);
			((ETTask)(((UIBase)(_buffDetailTips)).PlayByAnimEventShow())).Coroutine();
		}

		private unsafe void LayoutTipsUnlockCondition()
		{
			RectTransform ownerRectTransform = ((Panel_SmallTipsPanelBase)(this)).u_UIPanel_SmallTips.OwnerRectTransform;
			RectTransform ownerRectTransform2 = ((Panel_SmallTipsPanelBase)(this)).u_UITips_UnlockCondition.OwnerRectTransform;
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(ownerRectTransform));
			Vector2 vector = ((RectTransform)(ownerRectTransform)).anchoredPosition;
			Rect rect = ((RectTransform)(ownerRectTransform)).rect;
			float x = ((Rect*)((nint)(&rect)))->min.x;
			rect = ((RectTransform)(ownerRectTransform)).rect;
			Vector2 vector2 = (vector) + (new Vector2(x, ((Rect*)((nint)(&rect)))->max.y));
			((RectTransform)(ownerRectTransform2)).pivot = (Vector2.zero);
			((RectTransform)(ownerRectTransform2)).anchoredPosition = ((vector2) + (new Vector2(1913848805, 1759051491)));
		}
	}
}
