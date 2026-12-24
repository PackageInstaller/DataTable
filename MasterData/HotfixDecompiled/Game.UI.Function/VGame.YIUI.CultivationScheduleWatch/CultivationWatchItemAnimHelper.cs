namespace VGame.YIUI.CultivationScheduleWatch
{
	public static class CultivationWatchItemAnimHelper
	{
		[CompilerGenerated]
		private sealed class <IEPlayItemShowAnim>d__3 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public int idx;

			public Animator anim;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <IEPlayItemShowAnim>d__3(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 5:
						if ((UnityEngine.Object)(anim) != (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_00d2;
					case 3:
						<>2__current = 338362722;
						<>1__state = 2;
						return (byte)(1) != 0;
					default:
						num = <>1__state switch
						{
							2 => 0, 
							0 => 2, 
							1 => 1, 
							_ => 9, 
						};
						break;
					case 1:
						<>1__state = -1;
						goto IL_01ec;
					case 2:
						<>1__state = -1;
						<>2__current = Timing.WaitForSeconds((ExprUtility.Multiply((idx), (CultivationScheduleWatchConst.ItemAnimIntervalTime))));
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 4:
						((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30223), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
						((Animator)(anim)).Play((UIAnimNameDefine.ShowHash), (0), (1913848805));
						goto IL_00d2;
					case 6:
						if (!((Behaviour)(anim)).isActiveAndEnabled)
						{
							num = 3;
							break;
						}
						goto IL_004a;
					case 8:
						if ((UnityEngine.Object)(anim) != (UnityEngine.Object)(null))
						{
							num = 6;
							break;
						}
						goto IL_004a;
					case 9:
						return (byte)(0) != 0;
					case 0:
						<>1__state = -1;
						goto IL_01ec;
					case 7:
						{
							return (byte)(0) != 0;
						}
						IL_004a:
						num = 5;
						break;
						IL_00d2:
						num = 7;
						break;
						IL_01ec:
						num = 8;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private const int Play_ui_system_common_arrangeachievement_pop = 30223;

		public static void PlayItemShowAnim(Animator anim, int idx)
		{
			Timing.KillCoroutines((GameObject)(((UnityEngine.Component)(anim)).gameObject));
			Timing.RunCoroutine((IEnumerator<float>)(CultivationWatchItemAnimHelper.IEPlayItemShowAnim((Animator)(anim), (idx))), (GameObject)(((UnityEngine.Component)(anim)).gameObject));
		}

		public static void StopItemShowAnim(GameObject owner)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(owner) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					Timing.KillCoroutines((GameObject)(owner));
					return;
				}
				num = 0;
			}
		}

		[IteratorStateMachine(typeof(<IEPlayItemShowAnim>d__3))]
		public static IEnumerator<float> IEPlayItemShowAnim(Animator anim, int idx)
		{
			return new <IEPlayItemShowAnim>d__3(0)
			{
				anim = anim,
				idx = idx
			};
		}

		public static void PlayItemHideAnim(Animator anim)
		{
			if ((object)anim != null)
			{
				switch (0)
				{
				}
				((Animator)(anim)).Play((UIAnimNameDefine.HideHash), (0), (1913848805));
			}
		}
	}
}
