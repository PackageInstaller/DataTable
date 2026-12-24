namespace VGame.YIUI.CultivationSchedule
{
	public sealed class CultivationScheduleTip : CultivationScheduleTipBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnim>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleTip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleTip cultivationScheduleTip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0140;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Animator)(((CultivationScheduleTipBase)(cultivationScheduleTip)).u_ComCultivationScheduleTipAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0140;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0140:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAnim>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationScheduleTip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationScheduleTip cultivationScheduleTip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((Animator)(((CultivationScheduleTipBase)(cultivationScheduleTip)).u_ComCultivationScheduleTipAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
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

		private CultivationCharacterData _character;

		private Vector2 _shift;

		public void UpdateSchedules(CultivationCharacterData character, Transform root = null)
		{
			switch ((character != null) ? 0 : 1)
			{
			default:
				Log.Error((string)("CultivationScheduleTip.UpdateSchedules: character is null"));
				((UIBase)(this)).SetActive((((byte)(0))) != 0);
				break;
			case 0:
				_character = character;
				((CultivationScheduleTip)(this)).UpdateInterval();
				((CultivationScheduleTip)(this)).SetShift((Transform)(root));
				((CultivationScheduleTip)(this)).UpdatePosition((Transform)(root));
				break;
			}
		}

		public void UpdatePosition(Transform root)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(root) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					Vector2 vector = (Vector2)(((Transform)(((Transform)(OwnerRectTransform)).parent)).InverseTransformPoint((((Transform)(root)).position)));
					vector = (vector) - (_shift);
					((Transform)(OwnerRectTransform)).localPosition = ((Vector3)(vector));
					return;
				}
				}
				num = 0;
			}
		}

		public unsafe void SetShift(Transform root)
		{
			int num = 5;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					Rect rect = ((RectTransform)(rectTransform)).rect;
					float num2 = ((Rect*)((nint)(&rect)))->xMin;
					float x = ((RectTransform)(OwnerRectTransform)).anchoredPosition.x;
					float x2 = ((RectTransform)(OwnerRectTransform)).pivot.x;
					rect = ((RectTransform)(OwnerRectTransform)).rect;
					num = ((x - x2 * ((Rect*)((nint)(&rect)))->width - CultivationConstants.ScheduleStatusScheduleTipShiftOverviewLeft.x < num2) ? 2 : 0);
					break;
				}
				case 2:
					_shift = CultivationConstants.ScheduleStatusScheduleTipShiftOverviewRight;
					return;
				default:
					if ((UnityEngine.Object)(root) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 3:
				{
					rectTransform = ((UnityEngine.Component)(YIUIFramework.Singleton<PanelMgr>.Inst.UICanvas)).transform as RectTransform;
					Vector2 vector = (Vector2)(((Transform)(((Transform)(OwnerRectTransform)).parent)).InverseTransformPoint((((Transform)(root)).position)));
					((Transform)(OwnerRectTransform)).localPosition = ((Vector3)(vector));
					num = ((!(UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null)) ? 4 : 1);
					break;
				}
				case 0:
					_shift = CultivationConstants.ScheduleStatusScheduleTipShiftOverviewLeft;
					return;
				case 4:
					Log.Error((string)("CultivationScheduleTip.SetShift: canvasRect is null"));
					return;
				}
			}
		}

		private void SetScheduleActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((CultivationScheduleTipBase)(this)).u_ComSchedule_LiveYIUIPrefabSlot)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationScheduleTipBase)(this)).u_ComSchedule_TrainingYIUIPrefabSlot)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationScheduleTipBase)(this)).u_ComSchedule_RestYIUIPrefabSlot)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationScheduleTipBase)(this)).u_ComSchedule_DateYIUIPrefabSlot)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(((CultivationScheduleTipBase)(this)).u_ComText_NoScheduleRectTransform)).transform)).parent)).gameObject)).Active((((byte)(0))) != 0);
		}

		private T GetScheduleData<T>(cfg.Cultivation.ECharacterScheduleType scheduleType) where T : class, IScheduleDetailData
		{
			CultivationScheduleComponent self = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
			int scheduleID = ((CultivationCharacterData)(_character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType));
			return self.GetSchedule<T>(scheduleID);
		}

		private void UpdateInterval()
		{
			int num = 3;
			CultivationRestData cultivationRestData = default;
			CultivationTrainingData cultivationTrainingData = default;
			CultivationDateData cultivationDateData = default;
			CultivationLiveData cultivationLiveData = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((GameObject)(((UnityEngine.Component)(((CultivationScheduleTipBase)(this)).u_ComSchedule_RestYIUIPrefabSlot)).gameObject)).SetActive(((((CultivationCharacterData)(_character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(8)) ? ((byte)1) : ((byte)0))) != 0);
					((CultivationScheduleItem)(((CultivationScheduleTipBase)(this)).UuiScheduleItemItemRest)).UpdateSchedule((IScheduleDetailData)(cultivationRestData));
					goto IL_002c;
				default:
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((CultivationScheduleTip)(this)).SetScheduleActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num = (((CultivationCharacterData)(_character)).IsScheduledAny() ? 6 : 0);
					break;
				case 4:
					((GameObject)(((UnityEngine.Component)(((CultivationScheduleTipBase)(this)).u_ComSchedule_TrainingYIUIPrefabSlot)).gameObject)).SetActive(((((CultivationCharacterData)(_character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411)))) ? ((byte)1) : ((byte)0))) != 0);
					((CultivationScheduleItem)(((CultivationScheduleTipBase)(this)).UuiScheduleItemItemTraining)).UpdateSchedule((IScheduleDetailData)(cultivationTrainingData));
					goto IL_010d;
				case 0:
					((GameObject)(((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(((CultivationScheduleTipBase)(this)).u_ComText_NoScheduleRectTransform)).transform)).parent)).gameObject)).Active((((byte)(1))) != 0);
					return;
				case 2:
					((GameObject)(((UnityEngine.Component)(((CultivationScheduleTipBase)(this)).u_ComSchedule_DateYIUIPrefabSlot)).gameObject)).SetActive(((((CultivationCharacterData)(_character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(16)) ? ((byte)1) : ((byte)0))) != 0);
					((CultivationScheduleItem)(((CultivationScheduleTipBase)(this)).UuiScheduleItemItemDate)).UpdateSchedule((IScheduleDetailData)(cultivationDateData));
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(((CultivationScheduleTipBase)(this)).u_ComSchedule_LiveYIUIPrefabSlot)).gameObject)).SetActive(((((CultivationCharacterData)(_character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2)) ? ((byte)1) : ((byte)0))) != 0);
					((CultivationScheduleItem)(((CultivationScheduleTipBase)(this)).UuiScheduleItemItemLive)).UpdateSchedule((IScheduleDetailData)(cultivationLiveData));
					goto IL_009b;
				case 6:
					{
						cultivationLiveData = ((CultivationScheduleTip)(this)).GetScheduleData<CultivationLiveData>((cfg.Cultivation.ECharacterScheduleType)(2));
						cultivationTrainingData = ((CultivationScheduleTip)(this)).GetScheduleData<CultivationTrainingData>((cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411))));
						cultivationRestData = ((CultivationScheduleTip)(this)).GetScheduleData<CultivationRestData>((cfg.Cultivation.ECharacterScheduleType)(8));
						cultivationDateData = ((CultivationScheduleTip)(this)).GetScheduleData<CultivationDateData>((cfg.Cultivation.ECharacterScheduleType)(16));
						if (cultivationLiveData != null)
						{
							num = 1;
							break;
						}
						goto IL_009b;
					}
					IL_009b:
					if (cultivationTrainingData != null)
					{
						num = 4;
						break;
					}
					goto IL_010d;
					IL_010d:
					if (cultivationRestData != null)
					{
						num = 5;
						break;
					}
					goto IL_002c;
					IL_002c:
					if (cultivationDateData != null)
					{
						num = 2;
						break;
					}
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayHideAnim>d__8))]
		public unsafe ETTask PlayHideAnim()
		{
			<PlayHideAnim>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayShowAnim>d__9))]
		public unsafe ETTask PlayShowAnim()
		{
			<PlayShowAnim>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
