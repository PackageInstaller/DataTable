namespace StoryFlowSys
{
	[Serializable]
	[ExecuteAlways]
	public class HandheldManage : MonoBehaviour, IStoryFlowActorComponent
	{
		[CompilerGenerated]
		private sealed class <ResolveClipPendingReleaseAfterFrames>d__25 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public HandheldManage <>4__this;

			private int <remainingFrames>5__2;

			object IEnumerator<object>.Current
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
			public <ResolveClipPendingReleaseAfterFrames>d__25(int <>1__state)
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
				int num2 = default;
				HandheldManage handheldManage = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						num = ((num2 != (1)) ? 5 : 1);
						break;
					case 5:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 4:
						<>2__current = null;
						<>1__state = 1;
						return (byte)(1) != 0;
					case 9:
						if (((LogicPerformGraphBase)(handheldManage.animMaster.animSystem)).IsDormant)
						{
							goto IL_0074;
						}
						goto IL_0145;
					case 11:
						<>1__state = -1;
						<remainingFrames>5__2 = Mathf.Max((1), (PendingReleaseFrames));
						goto IL_0074;
					case 1:
						<>1__state = -1;
						if ((UnityEngine.Object)(handheldManage.animMaster) != (UnityEngine.Object)(null))
						{
							num = 7;
							break;
						}
						goto IL_0145;
					case 6:
						num = ((<remainingFrames>5__2 <= 0) ? 0 : 4);
						break;
					case 2:
					{
						int num3 = <remainingFrames>5__2;
						<remainingFrames>5__2 = num3 - (1);
						goto IL_0074;
					}
					default:
						num2 = <>1__state;
						handheldManage = <>4__this;
						num = ((num2 != 0) ? 3 : 11);
						break;
					case 7:
						if ((UnityEngine.Object)(handheldManage.animMaster.animSystem) != (UnityEngine.Object)(null))
						{
							num = 9;
							break;
						}
						goto IL_0145;
					case 8:
						if (PendingReleaseHoldCondition())
						{
							goto IL_0074;
						}
						goto IL_01da;
					case 0:
						{
							handheldManage._pendingFallbackCoroutine = null;
							((HandheldManage)(handheldManage)).ResolveClipPendingReleaseNow((2147483647));
							return (byte)(0) != 0;
						}
						IL_0145:
						if (PendingReleaseHoldCondition != null)
						{
							num = 8;
							break;
						}
						goto IL_01da;
						IL_01da:
						num = 2;
						break;
						IL_0074:
						num = 6;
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

		[CompilerGenerated]
		private sealed class <ResolveClipPendingReleaseNextFrame>d__24 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public HandheldManage <>4__this;

			object IEnumerator<object>.Current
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
			public <ResolveClipPendingReleaseNextFrame>d__24(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 2;
				HandheldManage handheldManage = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 7:
						if ((UnityEngine.Object)(handheldManage.animMaster.animSystem) != (UnityEngine.Object)(null))
						{
							num = 5;
							break;
						}
						goto IL_00c1;
					case 4:
						<>2__current = null;
						<>1__state = 1;
						return (byte)(1) != 0;
					default:
						num2 = <>1__state;
						handheldManage = <>4__this;
						num = ((num2 == 0) ? 0 : 6);
						break;
					case 3:
						<>1__state = -1;
						if ((UnityEngine.Object)(handheldManage.animMaster) != (UnityEngine.Object)(null))
						{
							num = 7;
							break;
						}
						goto IL_00c1;
					case 0:
						<>1__state = -1;
						goto IL_0106;
					case 8:
						return (byte)(0) != 0;
					case 5:
						if (!((LogicPerformGraphBase)(handheldManage.animMaster.animSystem)).IsDormant)
						{
							goto IL_00c1;
						}
						goto IL_0106;
					case 6:
						num = ((num2 == (1)) ? 3 : 8);
						break;
					case 1:
						{
							handheldManage._resolvePendingCoroutine = null;
							int resolveUpToSequence = handheldManage._resolveUpToSequence;
							handheldManage._resolveUpToSequence = 0;
							((HandheldManage)(handheldManage)).ResolveClipPendingReleaseNow((resolveUpToSequence));
							return (byte)(0) != 0;
						}
						IL_00c1:
						num = 1;
						break;
						IL_0106:
						num = 4;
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

		public CharacterPerformMaster animMaster;

		public Dictionary<int, HandHoldContext> HandHoldContexts = new Dictionary<int, HandHoldContext>();

		private RefCounterManager clipHandheldObjectRefCounterManager = new RefCounterManager();

		private int _rightHandWriterSlot = -1;

		private bool _rightHandOverWritedByClip;

		private int _leftHandWriterSlot = -1;

		private bool _leftHandOverWritedByClip;

		private Coroutine _resolvePendingCoroutine;

		private Coroutine _pendingFallbackCoroutine;

		public static int PendingReleaseFrames = 3;

		public static Func<bool> PendingReleaseHoldCondition;

		private static int s_pendingSequence;

		private int _resolveUpToSequence;

		private const int BodyRelevanceGraphKeyOffset = 1048576;

		public static int CurrentPendingSequence => s_pendingSequence;

		private void InitHandHoldContextOfIndex(int index)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (HandHoldContexts == null)
					{
						num = 3;
						break;
					}
					goto IL_0040;
				case 2:
					HandHoldContexts[index] = new HandHoldContext();
					return;
				case 3:
					HandHoldContexts = new Dictionary<int, HandHoldContext>();
					goto IL_0040;
				case 1:
					if (HandHoldContexts[index] == null)
					{
						num = 2;
						break;
					}
					return;
				case 4:
					HandHoldContexts.Add(index, new HandHoldContext());
					return;
				case 5:
					{
						num = (HandHoldContexts.ContainsKey(index) ? 1 : 4);
						break;
					}
					IL_0040:
					num = 5;
					break;
				}
			}
		}

		public void ClipRelevanceSetHandHoldState(int index, HandHoldState holdState)
		{
			((HandheldManage)(this)).ClipRelevanceSetHandHoldState((index), (HandHoldState)(holdState), (null));
		}

		public void ClipRelevanceSetHandHoldState(int index, HandHoldState holdState, object owner)
		{
			int num = 3;
			HandHoldState handHoldState = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					((HandheldManage)(this)).HandheldObjectAnimPlay((index), (GameObject)(HandHoldContexts[index].clipRelevanceHandHoldObject), (HandHoldState)(HandHoldContexts[index].clipRelevanceHandheldState), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_008d;
				case 9:
					HandHoldContexts[index].prevClipRelevanceHandheldState = HandHoldContexts[index].clipRelevanceHandheldState;
					HandHoldContexts[index].clipRelevanceHandheldState = handHoldState;
					num = ((!HandHoldContexts[index].clipRelevanceHandheldState.useHoldObject) ? 1 : 2);
					break;
				case 1:
					((HandheldManage)(this)).ClipRelevanceClearHandHoldState((index));
					return;
				case 2:
					if (((HandheldManage)(this)).HandHeldCanBlendToNext((HandHoldState)(HandHoldContexts[index].clipRelevanceHandheldState), (HandHoldState)(HandHoldContexts[index].prevClipRelevanceHandheldState)))
					{
						num = 5;
						break;
					}
					goto IL_0280;
				case 6:
					if (!(UnityEngine.Object)(animMaster) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 7:
					((HandheldManage)(this)).BodyRelevanceClearHandHoldState((index));
					goto IL_0117;
				case 11:
					if (((HandheldManage)(this)).HandheldObjectAnimComponentValid((GameObject)(HandHoldContexts[index].clipRelevanceHandHoldObject)))
					{
						num = 10;
						break;
					}
					goto IL_0280;
				case 5:
					if (((HandheldManage)(this)).ClipRelevanceHandIsHolding((index)))
					{
						num = 11;
						break;
					}
					goto IL_0280;
				case 8:
					((HandheldManage)(this)).ClipRelevanceLoadNewHandHoldObject((index));
					goto IL_008d;
				default:
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("ClipRelevanceSetHandHoldState index "), (index))), (((byte)(0))) != 0);
					if (holdState != null)
					{
						num = 6;
						break;
					}
					return;
				case 4:
					((HandheldManage)(this)).InitHandHoldContextOfIndex((index));
					handHoldState = ((HandheldManage)(this)).RepairHandHoldState((HandHoldState)(holdState));
					((HandheldManage)(this)).ResolveClipPendingOnSet((index), (HandHoldState)(handHoldState));
					HandHoldContexts[index].clipRelevanceOwner = owner;
					if (((HandheldManage)(this)).BodyRelevanceHandIsHolding((index)))
					{
						num = 7;
						break;
					}
					goto IL_0117;
				case 0:
					{
						((HandheldManage)(this)).OverClipRelevanceWriteHandAnim((index));
						return;
					}
					IL_008d:
					num = 0;
					break;
					IL_0280:
					num = 8;
					break;
					IL_0117:
					num = 9;
					break;
				}
			}
		}

		private bool ClipRelevanceLoadNewHandHoldObject(int index)
		{
			Transform transform = default;
			HandHoldState clipRelevanceHandheldState = default;
					goto __obf_state_73_default;
			__obf_state_73_7:
				transform = StorySceneManager.FindChildInTransform((Transform)(((UnityEngine.Component)(this)).transform), (string)(clipRelevanceHandheldState.refBoneName), (List<string>)(new List<string>
				{
					StationTemplateDataCollector.namingConvention[(NamingConventionTypes)ExprUtility.Multiply((-1698596379), (-1555418321))],
					StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(12)]
				}));
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_73_6;
				}
				goto IL_0039;
			__obf_state_73_4:
				if (!string.IsNullOrEmpty(clipRelevanceHandheldState.refBoneName))
				{
					goto __obf_state_73_7;
				}
				goto IL_0039;
			__obf_state_73_9:
				if (((RefCounterManager)(clipHandheldObjectRefCounterManager)).GetRefCounter((index), (GameObject)(clipRelevanceHandheldState.holdObject), (string)(clipRelevanceHandheldState.refBoneName)) == 0)
				{
					goto __obf_state_73_1;
				}
				goto IL_02ef;
			__obf_state_73_1:
				{
					((HandheldManage)(this)).BodyRelevanceClearHandHoldState((index));
					((RefCounterManager)(clipHandheldObjectRefCounterManager)).RemoveExceptGameObjectRefCounter((index), (GameObject)(clipRelevanceHandheldState.holdObject), (string)(clipRelevanceHandheldState.refBoneName));
					GameObject gameObject = new GameObject(StoryFlowStringUtility.Concat((string)(clipRelevanceHandheldState.refBoneName), (string)("_HoldHanging")));
					((Transform)(((GameObject)(gameObject)).transform)).parent = (Transform)(transform);
					((Transform)(((GameObject)(gameObject)).transform)).localPosition = (clipRelevanceHandheldState.positionOffset);
					((Transform)(((GameObject)(gameObject)).transform)).localRotation = (Quaternion.Euler((clipRelevanceHandheldState.rotateOffset)));
					((Transform)(((GameObject)(gameObject)).transform)).localScale = (clipRelevanceHandheldState.localscale);
					HandHoldContexts[index].clipRelevanceHandHanging = gameObject;
					HandHoldContexts[index].clipRelevanceHandHoldObject = UnityEngine.Object.Instantiate((GameObject)(clipRelevanceHandheldState.holdObject), (((Transform)(((GameObject)(HandHoldContexts[index].clipRelevanceHandHanging)).transform)).position), (((Transform)(((GameObject)(HandHoldContexts[index].clipRelevanceHandHanging)).transform)).rotation), (Transform)(((GameObject)(HandHoldContexts[index].clipRelevanceHandHanging)).transform));
					((GameObject)(HandHoldContexts[index].clipRelevanceHandHoldObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					CharMaterialController.BindLightFollowSource((GameObject)(HandHoldContexts[index].clipRelevanceHandHoldObject), (Transform)(((UnityEngine.Component)(this)).transform));
					goto IL_02ef;
				}
			__obf_state_73_default:
				clipRelevanceHandheldState = HandHoldContexts[index].clipRelevanceHandheldState;
				if (clipRelevanceHandheldState.useHoldObject)
				{
					goto __obf_state_73_0;
				}
				goto IL_0039;
			__obf_state_73_6:
				if (!((HandheldManage)(this)).HandHeldObjectStateIdentical((HandHoldState)(clipRelevanceHandheldState), (HandHoldState)(HandHoldContexts[index].prevClipRelevanceHandheldState)))
				{
					goto __obf_state_73_2;
				}
				goto IL_02e4;
			__obf_state_73_5:
				((RefCounterManager)(clipHandheldObjectRefCounterManager)).AddRefCounter((index), (GameObject)(clipRelevanceHandheldState.holdObject), (string)(clipRelevanceHandheldState.refBoneName));
				((HandheldManage)(this)).HandheldObjectAnimPlay((index), (GameObject)(HandHoldContexts[index].clipRelevanceHandHoldObject), (HandHoldState)(clipRelevanceHandheldState), (((byte)(1))) != 0);
				return (byte)(1) != 0;
			__obf_state_73_2:
				((HandheldManage)(this)).ClipRelevanceClearHandHoldState((index), (GameObject)(clipRelevanceHandheldState.holdObject), (string)(clipRelevanceHandheldState.refBoneName));
				goto IL_02e4;
			__obf_state_73_0:
				if ((UnityEngine.Object)(clipRelevanceHandheldState.holdObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_73_4;
				}
				goto IL_0039;
			__obf_state_73_8:
				{
					return (byte)(0) != 0;
				}
			IL_02ef:
				goto __obf_state_73_5;
			IL_02e4:
				goto __obf_state_73_9;
			IL_0039:
				goto __obf_state_73_8;


		}

		public void ClipRelevanceClearHandHoldState(int index)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((HandheldManage)(this)).ClearClipRelevanceWriteHandAnim((index));
					if (!((HandheldManage)(this)).KeyAndValueValid((index)))
					{
						return;
					}
					break;
				case 1:
					HandheldManage.DestroyClipRelevanceObjects((HandHoldContext)(HandHoldContexts[index]));
					((RefCounterManager)(clipHandheldObjectRefCounterManager)).RemoveIndexRefCounter((index));
					HandHoldContexts[index].clipRelevancePendingRelease = (byte)(0) != 0;
					return;
				}
				num = 1;
			}
		}

		public void ClipRelevanceClearHandHoldState(int index, GameObject holdObject, string refBoneName)
		{
			HandheldGripper handheldGripper = default;
					goto __obf_state_74_default;
			__obf_state_74_5:
				if ((UnityEngine.Object)(HandHoldContexts[index].clipRelevanceHandHanging) != (UnityEngine.Object)(null))
				{
					goto __obf_state_74_14;
				}
				return;
			__obf_state_74_14:
				StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(HandHoldContexts[index].clipRelevanceHandHanging), (((byte)(1))) != 0);
				HandHoldContexts[index].clipRelevanceHandHanging = null;
				return;
			__obf_state_74_10:
				StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(HandHoldContexts[index].clipRelevanceHandHoldObject), (((byte)(1))) != 0);
				HandHoldContexts[index].clipRelevanceHandHoldObject = null;
				goto IL_0163;
			__obf_state_74_2:
				if ((UnityEngine.Object)(holdObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_74_4;
				}
				goto IL_01f0;
			__obf_state_74_4:
				if (((RefCounterManager)(clipHandheldObjectRefCounterManager)).GetRefCounter((index), (GameObject)(holdObject), (string)(refBoneName)) > 0)
				{
					goto __obf_state_74_7;
				}
				goto IL_01f0;
			__obf_state_74_15:
				if (!string.IsNullOrEmpty(refBoneName))
				{
					goto __obf_state_74_3;
				}
				return;
			__obf_state_74_1:
				((HandheldGripper)(handheldGripper)).DestroyHandHeld();
				goto IL_0234;
			__obf_state_74_8:
				if (string.Equals(HandHoldContexts[index].clipRelevanceHandheldState.refBoneName, refBoneName))
				{
					goto __obf_state_74_12;
				}
				return;
			__obf_state_74_11:
				if ((UnityEngine.Object)(holdObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_74_13;
				}
				goto IL_0051;
			__obf_state_74_12:
				if ((UnityEngine.Object)(HandHoldContexts[index].clipRelevanceHandHoldObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_74_6;
				}
				goto IL_0163;
			__obf_state_74_9:
				if ((UnityEngine.Object)(holdObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_74_15;
				}
				return;
			__obf_state_74_3:
				if ((object)HandHoldContexts[index].clipRelevanceHandheldState.holdObject == holdObject)
				{
					goto __obf_state_74_8;
				}
				return;
			__obf_state_74_default:
				((HandheldManage)(this)).ClearClipRelevanceWriteHandAnim((index));
				if (!((HandheldManage)(this)).KeyAndValueValid((index)))
				{
					return;
				}
				goto __obf_state_74_2;
			__obf_state_74_6:
				handheldGripper = ((GameObject)(HandHoldContexts[index].clipRelevanceHandHoldObject)).GetComponent<HandheldGripper>();
				if ((UnityEngine.Object)(handheldGripper) != (UnityEngine.Object)(null))
				{
					goto __obf_state_74_1;
				}
				goto IL_0234;
			__obf_state_74_7:
				((RefCounterManager)(clipHandheldObjectRefCounterManager)).SubRefCounter((index), (GameObject)(holdObject), (string)(refBoneName));
				goto IL_01f0;
			__obf_state_74_13:
				{
					if (((RefCounterManager)(clipHandheldObjectRefCounterManager)).GetRefCounter((index), (GameObject)(holdObject), (string)(refBoneName)) > 0)
					{
						return;
					}
					goto IL_0051;
				}
			IL_0163:
				goto __obf_state_74_5;
			IL_01f0:
				goto __obf_state_74_11;
			IL_0051:
				goto __obf_state_74_9;
			IL_0234:
				goto __obf_state_74_10;


		}

		private bool ClipRelevanceHandIsHolding(int index)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (UnityEngine.Object)(HandHoldContexts[index].clipRelevanceHandHoldObject) != (UnityEngine.Object)(null);
				case 3:
					num = ((!(UnityEngine.Object)(HandHoldContexts[index].clipRelevanceHandHanging) != (UnityEngine.Object)(null)) ? 0 : 1);
					break;
				default:
					num = (((HandheldManage)(this)).KeyAndValueValid((index)) ? 3 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public bool ClipRelevanceMarkPendingRelease(int index, object owner)
		{
			int num = 0;
			HandHoldContext handHoldContext = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (Application.isPlaying)
					{
						num = 3;
						break;
					}
					goto IL_00fc;
				case 15:
					((HandheldManage)(this)).ClipRelevanceClearHandHoldState((index));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					if (handHoldContext.clipRelevanceOwner != owner)
					{
						num = 1;
						break;
					}
					goto IL_00e6;
				case 5:
					return (byte)(0) != 0;
				case 6:
					handHoldContext = HandHoldContexts[index];
					if (owner != null)
					{
						num = 12;
						break;
					}
					goto IL_00e6;
				case 9:
					return (byte)(0) != 0;
				case 13:
					num = ((!handHoldContext.clipRelevancePendingRelease) ? 7 : 5);
					break;
				case 4:
					handHoldContext.clipRelevancePendingRelease = (byte)(1) != 0;
					handHoldContext.clipRelevancePendingSequence = (s_pendingSequence += 1);
					HandheldManage.SetClipPendingObjectHidden((HandHoldContext)(handHoldContext), (((byte)(1))) != 0);
					if ((UnityEngine.Object)(animMaster) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_01b5;
				default:
					num = (((HandheldManage)(this)).KeyAndValueValid((index)) ? 6 : 9);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					((HandheldManage)(this)).ClearClipRelevanceWriteHandAnim((index));
					goto IL_01b5;
				case 11:
					((MonoBehaviour)(this)).StopCoroutine((Coroutine)(_pendingFallbackCoroutine));
					goto IL_00bf;
				case 8:
					if (_pendingFallbackCoroutine != null)
					{
						num = 11;
						break;
					}
					goto IL_00bf;
				case 14:
					if (((HandheldManage)(this)).ClipRelevanceHandIsHolding((index)))
					{
						num = 4;
						break;
					}
					goto IL_00fc;
				case 3:
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						num = 14;
						break;
					}
					goto IL_00fc;
				case 10:
					{
						_pendingFallbackCoroutine = ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((HandheldManage)(this)).ResolveClipPendingReleaseAfterFrames()));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00bf:
					num = 10;
					break;
					IL_00fc:
					num = 15;
					break;
					IL_01b5:
					num = 8;
					break;
					IL_00e6:
					num = 13;
					break;
				}
			}
		}

		public void ScheduleResolveClipPendingRelease(int upToSequence)
		{
					goto __obf_state_75_default;
			__obf_state_75_4:
				if (!((Behaviour)(this)).isActiveAndEnabled)
				{
					goto IL_00a5;
				}
				goto __obf_state_75_3;
			__obf_state_75_2:
				((HandheldManage)(this)).ResolveClipPendingReleaseNow((upToSequence));
				return;
			__obf_state_75_3:
				_resolveUpToSequence = Mathf.Max((_resolveUpToSequence), (upToSequence));
				if (_resolvePendingCoroutine != null)
				{
					return;
				}
				goto __obf_state_75_1;
			__obf_state_75_0:
				if (Application.isPlaying)
				{
					goto __obf_state_75_4;
				}
				goto IL_00a5;
			__obf_state_75_default:
				if (!((HandheldManage)(this)).HasClipPendingWork())
				{
					return;
				}
				goto __obf_state_75_0;
			__obf_state_75_1:
				{
					_resolvePendingCoroutine = ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((HandheldManage)(this)).ResolveClipPendingReleaseNextFrame()));
					return;
				}
			IL_00a5:
				goto __obf_state_75_2;


		}

		[IteratorStateMachine(typeof(<ResolveClipPendingReleaseNextFrame>d__24))]
		private IEnumerator ResolveClipPendingReleaseNextFrame()
		{
			return new <ResolveClipPendingReleaseNextFrame>d__24(0)
			{
				<>4__this = this
			};
		}

		[IteratorStateMachine(typeof(<ResolveClipPendingReleaseAfterFrames>d__25))]
		private IEnumerator ResolveClipPendingReleaseAfterFrames()
		{
			return new <ResolveClipPendingReleaseAfterFrames>d__25(0)
			{
				<>4__this = this
			};
		}

		private bool HasClipPendingWork()
		{
			int num = 1;
			HandHoldContext current = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((HandHoldContexts == null) ? 0 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				case 2:
				{
					Dictionary<int, HandHoldContext>.ValueCollection.Enumerator enumerator = HandHoldContexts.Values.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00a0:
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									if (current.clipRelevancePendingRelease)
									{
										num = 3;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0061;
								case 3:
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								}
								goto IL_00a0;
								continue;
								end_IL_0061:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
			}
		}

		private void StopClipPendingCoroutines()
		{
					goto __obf_state_76_default;
			__obf_state_76_0:
				((MonoBehaviour)(this)).StopCoroutine((Coroutine)(_pendingFallbackCoroutine));
				_pendingFallbackCoroutine = null;
				return;
			__obf_state_76_2:
				((MonoBehaviour)(this)).StopCoroutine((Coroutine)(_resolvePendingCoroutine));
				_resolvePendingCoroutine = null;
				goto IL_005a;
			__obf_state_76_default:
				if (_resolvePendingCoroutine != null)
				{
					goto __obf_state_76_2;
				}
				goto IL_005a;
			__obf_state_76_3:
				{
					if (_pendingFallbackCoroutine != null)
					{
						goto __obf_state_76_0;
					}
					return;
				}
			IL_005a:
				goto __obf_state_76_3;


		}

		public void ResolveClipPendingReleaseNow(int upToSequence)
		{
			int num = 1;
			HandHoldContext handHoldContext = default;
			int current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (HandHoldContexts != null)
					{
						goto IL_0023;
					}
					break;
				case 0:
				{
					List<int>.Enumerator enumerator = new List<int>(HandHoldContexts.Keys).GetEnumerator();
					try
					{
						while (true)
						{
							IL_00da:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (handHoldContext.clipRelevancePendingSequence <= upToSequence)
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									((HandheldManage)(this)).ReleaseClipPendingSlot((current));
									break;
								case 2:
									handHoldContext = HandHoldContexts[current];
									if (handHoldContext.clipRelevancePendingRelease)
									{
										num = 1;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (((HandheldManage)(this)).KeyAndValueValid((current)))
									{
										num = 2;
										continue;
									}
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									goto end_IL_0051;
								}
								goto IL_00da;
								continue;
								end_IL_0051:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					break;
				}
				}
				break;
				IL_0023:
				num = 0;
			}
			num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((HandheldManage)(this)).StopClipPendingCoroutines();
					return;
				}
				if (!((HandheldManage)(this)).HasClipPendingWork())
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void ResolveClipPendingOnSet(int index, HandHoldState nextState)
		{
			int num = 5;
			HandHoldContext handHoldContext = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					handHoldContext.clipRelevancePendingRelease = (byte)(0) != 0;
					HandheldManage.SetClipPendingObjectHidden((HandHoldContext)(handHoldContext), (((byte)(0))) != 0);
					goto IL_00f5;
				case 3:
					if (((HandheldManage)(this)).HandHeldCanBlendToNext((HandHoldState)(nextState), (HandHoldState)(handHoldContext.clipRelevanceHandheldState)))
					{
						num = 1;
						continue;
					}
					goto IL_00e9;
				case 6:
					((HandheldManage)(this)).StopClipPendingCoroutines();
					return;
				case 0:
					((HandheldManage)(this)).ReleaseClipPendingSlot((index));
					goto IL_00f5;
				case 2:
					if (!((HandheldManage)(this)).HasClipPendingWork())
					{
						num = 6;
						continue;
					}
					return;
				case 1:
					{
						if (((HandheldManage)(this)).ClipRelevanceHandIsHolding((index)))
						{
							num = 4;
							continue;
						}
						goto IL_00e9;
					}
					IL_00f5:
					num = 2;
					continue;
					IL_00e9:
					num = 0;
					continue;
				}
				handHoldContext = HandHoldContexts[index];
				if (handHoldContext.clipRelevancePendingRelease)
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		private void ReleaseClipPendingSlot(int index)
		{
			HandHoldContext handHoldContext = HandHoldContexts[index];
			HandheldManage.DestroyClipRelevanceObjects((HandHoldContext)(handHoldContext));
			((RefCounterManager)(clipHandheldObjectRefCounterManager)).RemoveIndexRefCounter((index));
			handHoldContext.clipRelevancePendingRelease = (byte)(0) != 0;
			handHoldContext.clipRelevanceOwner = null;
		}

		private static void DestroyClipRelevanceObjects(HandHoldContext context)
		{
			HandheldGripper handheldGripper = default;
					goto __obf_state_77_default;
			__obf_state_77_2:
				if ((UnityEngine.Object)(context.clipRelevanceHandHanging) != (UnityEngine.Object)(null))
				{
					goto __obf_state_77_3;
				}
				goto IL_00e5;
			__obf_state_77_0:
				((HandheldGripper)(handheldGripper)).DestroyHandHeld();
				goto IL_0096;
			__obf_state_77_3:
				StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(context.clipRelevanceHandHanging), (((byte)(1))) != 0);
				context.clipRelevanceHandHanging = null;
				goto IL_00e5;
			__obf_state_77_default:
				if ((UnityEngine.Object)(context.clipRelevanceHandHoldObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_77_6;
				}
				goto IL_00da;
			__obf_state_77_6:
				handheldGripper = ((GameObject)(context.clipRelevanceHandHoldObject)).GetComponent<HandheldGripper>();
				if ((UnityEngine.Object)(handheldGripper) != (UnityEngine.Object)(null))
				{
					goto __obf_state_77_0;
				}
				goto IL_0096;
			__obf_state_77_4:
				StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(context.clipRelevanceHandHoldObject), (((byte)(1))) != 0);
				context.clipRelevanceHandHoldObject = null;
				goto IL_00da;
			__obf_state_77_1:
				{
					context.clipRelevanceHiddenRenderers = null;
					return;
				}
			IL_00e5:
				goto __obf_state_77_1;
			IL_00da:
				goto __obf_state_77_2;
			IL_0096:
				goto __obf_state_77_4;


		}

		private static void SetClipPendingObjectHidden(HandHoldContext context, bool hidden)
		{
			int num = 2;
			GameObject clipRelevanceHandHoldObject = default;
			Renderer[] array = default;
			int num2 = default;
			Renderer renderer = default;
			Renderer current = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (context.clipRelevanceHiddenRenderers == null)
					{
						return;
					}
					num = 9;
					break;
				case 5:
					if (context.clipRelevanceHiddenRenderers == null)
					{
						num = 3;
						break;
					}
					goto IL_0176;
				case 3:
					context.clipRelevanceHiddenRenderers = new List<Renderer>();
					goto IL_0176;
				default:
					clipRelevanceHandHoldObject = context.clipRelevanceHandHoldObject;
					if ((UnityEngine.Object)(clipRelevanceHandHoldObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = (hidden ? 5 : 4);
					break;
				case 1:
					array = ((GameObject)(clipRelevanceHandHoldObject)).GetComponentsInChildren<Renderer>((((byte)(1))) != 0);
					num2 = 0;
					goto IL_0038;
				case 7:
					((Renderer)(renderer)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					context.clipRelevanceHiddenRenderers.Add(renderer);
					goto IL_011f;
				case 6:
					renderer = array[num2];
					if (((Renderer)(renderer)).enabled)
					{
						num = 7;
						break;
					}
					goto IL_011f;
				case 0:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 6;
					break;
				case 8:
					num2 += 1;
					goto IL_0038;
				case 9:
					{
						List<Renderer>.Enumerator enumerator = context.clipRelevanceHiddenRenderers.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01d3:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0198;
										}
										num = 2;
										continue;
									case 1:
										((Renderer)(current)).enabled = (((byte)(1))) != 0;
										break;
									default:
										current = enumerator.Current;
										if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_01d3;
									continue;
									end_IL_0198:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						}
						context.clipRelevanceHiddenRenderers = null;
						return;
					}
					IL_0176:
					num = 1;
					break;
					IL_011f:
					num = 8;
					break;
					IL_0038:
					num = 0;
					break;
				}
			}
		}

		public void BodyRelevanceSetHandHoldState(int index, HandHoldState holdState)
		{
			if (holdState == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (((HandheldManage)(this)).HandHeldCanBlendToNext((HandHoldState)(HandHoldContexts[index].bodyRelevanceHandheldState), (HandHoldState)(HandHoldContexts[index].prevBodyRelevanceHandheldState)))
					{
						num = 8;
						break;
					}
					goto IL_01d6;
				case 6:
					((HandheldManage)(this)).InitHandHoldContextOfIndex((index));
					if (((HandheldManage)(this)).ClipRelevanceHandIsHolding((index)))
					{
						num = 4;
						break;
					}
					goto IL_015a;
				case 2:
					HandHoldContexts[index].prevBodyRelevanceHandheldState = HandHoldContexts[index].bodyRelevanceHandheldState;
					HandHoldContexts[index].bodyRelevanceHandheldState = ((HandheldManage)(this)).RepairHandHoldState((HandHoldState)(holdState));
					num = (HandHoldContexts[index].bodyRelevanceHandheldState.useHoldObject ? 9 : 5);
					break;
				case 4:
					if (!HandHoldContexts[index].clipRelevancePendingRelease)
					{
						return;
					}
					goto IL_015a;
				case 8:
					if (((HandheldManage)(this)).BodyRelevanceHandIsHolding((index)))
					{
						num = 3;
						break;
					}
					goto IL_01d6;
				default:
					if (!(UnityEngine.Object)(animMaster) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 10:
					((HandheldManage)(this)).HandheldObjectAnimPlay((HandheldManage.BodyRelevanceGraphKey((index))), (GameObject)(HandHoldContexts[index].bodyRelevanceHandHoldObject), (HandHoldState)(HandHoldContexts[index].bodyRelevanceHandheldState), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_01cb;
				case 5:
					((HandheldManage)(this)).BodyRelevanceClearHandHoldState((index));
					return;
				case 3:
					if (((HandheldManage)(this)).HandheldObjectAnimComponentValid((GameObject)(HandHoldContexts[index].bodyRelevanceHandHoldObject)))
					{
						num = 10;
						break;
					}
					goto IL_01d6;
				case 0:
					((HandheldManage)(this)).BodyRelevanceLoadNewHandHoldObject((index), (HandHoldState)(HandHoldContexts[index].bodyRelevanceHandheldState));
					goto IL_01cb;
				case 7:
					{
						((HandheldManage)(this)).OverBodyRelevanceWriteHandAnim((index));
						return;
					}
					IL_01cb:
					num = 7;
					break;
					IL_01d6:
					num = 0;
					break;
					IL_015a:
					num = 2;
					break;
				}
			}
		}

		private bool BodyRelevanceLoadNewHandHoldObject(int index, HandHoldState holdState)
		{
			Transform transform = default;
					goto __obf_state_78_default;
			__obf_state_78_2:
				if ((UnityEngine.Object)(holdState.holdObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_78_0;
				}
				goto IL_0049;
			__obf_state_78_0:
				if (!string.IsNullOrEmpty(holdState.refBoneName))
				{
					goto __obf_state_78_1;
				}
				goto IL_0049;
			__obf_state_78_5:
				{
					((HandheldManage)(this)).BodyRelevanceClearHandHoldState((index));
					GameObject gameObject = new GameObject(StoryFlowStringUtility.Concat((string)(holdState.refBoneName), (string)("_BodyRelevanceHoldHanging")));
					((Transform)(((GameObject)(gameObject)).transform)).parent = (Transform)(transform);
					((Transform)(((GameObject)(gameObject)).transform)).localPosition = (holdState.positionOffset);
					((Transform)(((GameObject)(gameObject)).transform)).localRotation = (Quaternion.Euler((holdState.rotateOffset)));
					((Transform)(((GameObject)(gameObject)).transform)).localScale = (holdState.localscale);
					HandHoldContexts[index].bodyRelevanceHandHanging = gameObject;
					HandHoldContexts[index].bodyRelevanceHandHoldObject = UnityEngine.Object.Instantiate((GameObject)(holdState.holdObject), (((Transform)(((GameObject)(HandHoldContexts[index].bodyRelevanceHandHanging)).transform)).position), (((Transform)(((GameObject)(HandHoldContexts[index].bodyRelevanceHandHanging)).transform)).rotation), (Transform)(((GameObject)(HandHoldContexts[index].bodyRelevanceHandHanging)).transform));
					((GameObject)(HandHoldContexts[index].bodyRelevanceHandHoldObject)).SetActive((((byte)(1))) != 0);
					CharMaterialController.BindLightFollowSource((GameObject)(HandHoldContexts[index].bodyRelevanceHandHoldObject), (Transform)(((UnityEngine.Component)(this)).transform));
					((HandheldManage)(this)).HandheldObjectAnimPlay((HandheldManage.BodyRelevanceGraphKey((index))), (GameObject)(HandHoldContexts[index].bodyRelevanceHandHoldObject), (HandHoldState)(holdState), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return (byte)(1) != 0;
				}
			__obf_state_78_1:
				transform = StorySceneManager.FindChildInTransform((Transform)(((UnityEngine.Component)(this)).transform), (string)(holdState.refBoneName), (List<string>)(new List<string>
				{
					StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(11)],
					StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(12)]
				}));
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_78_5;
				}
				goto IL_0049;
			__obf_state_78_default:
				if (holdState.useHoldObject)
				{
					goto __obf_state_78_2;
				}
				goto IL_0049;
			__obf_state_78_4:
				{
					return (byte)(0) != 0;
				}
			IL_0049:
				goto __obf_state_78_4;


		}

		public void BodyRelevanceClearHandHoldState(int index)
		{
			HandheldGripper handheldGripper = default;
					goto __obf_state_79_default;
			__obf_state_79_1:
				if ((UnityEngine.Object)(HandHoldContexts[index].bodyRelevanceHandHanging) != (UnityEngine.Object)(null))
				{
					goto __obf_state_79_4;
				}
				return;
			__obf_state_79_default:
				((HandheldManage)(this)).ClearBodyRelevanceWriteHandAnim((index));
				if (!((HandheldManage)(this)).KeyAndValueValid((index)))
				{
					return;
				}
				goto __obf_state_79_0;
			__obf_state_79_0:
				if ((UnityEngine.Object)(HandHoldContexts[index].bodyRelevanceHandHoldObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_79_2;
				}
				goto IL_0075;
			__obf_state_79_4:
				StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(HandHoldContexts[index].bodyRelevanceHandHanging), (((byte)(1))) != 0);
				HandHoldContexts[index].bodyRelevanceHandHanging = null;
				return;
			__obf_state_79_3:
				((HandheldGripper)(handheldGripper)).DestroyHandHeld();
				goto IL_00dd;
			__obf_state_79_2:
				handheldGripper = ((GameObject)(HandHoldContexts[index].bodyRelevanceHandHoldObject)).GetComponent<HandheldGripper>();
				if ((UnityEngine.Object)(handheldGripper) != (UnityEngine.Object)(null))
				{
					goto __obf_state_79_3;
				}
				goto IL_00dd;
			__obf_state_79_5:
				{
					StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(HandHoldContexts[index].bodyRelevanceHandHoldObject), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					HandHoldContexts[index].bodyRelevanceHandHoldObject = null;
					goto IL_0075;
				}
			IL_00dd:
				goto __obf_state_79_5;
			IL_0075:
				goto __obf_state_79_1;


		}

		private bool BodyRelevanceHandIsHolding(int index)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					num = (((HandheldManage)(this)).KeyAndValueValid((index)) ? 0 : 4);
					break;
				case 0:
					num = ((!(UnityEngine.Object)(HandHoldContexts[index].bodyRelevanceHandHanging) != (UnityEngine.Object)(null)) ? 1 : 2);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (UnityEngine.Object)(HandHoldContexts[index].bodyRelevanceHandHoldObject) != (UnityEngine.Object)(null);
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		private static int BodyRelevanceGraphKey(int index)
		{
			return index + 1048576;
		}

		private void HandheldObjectAnimPlay(int graphKey, GameObject obj, HandHoldState state, bool evaluateImmediately)
		{
			HandheldGripper handheldGripper = default;
					goto __obf_state_80_default;
			__obf_state_80_2:
				handheldGripper = ((GameObject)(obj)).GetComponent<HandheldGripper>();
				if ((UnityEngine.Object)(handheldGripper) == (UnityEngine.Object)(null))
				{
					goto __obf_state_80_0;
				}
				goto IL_0076;
			__obf_state_80_default:
				if (!(UnityEngine.Object)(obj) == (UnityEngine.Object)(null) && state != null)
				{
					goto __obf_state_80_2;
				}
				return;
			__obf_state_80_0:
				handheldGripper = ((GameObject)(obj)).AddComponent<HandheldGripper>();
				goto IL_0076;
			__obf_state_80_3:
				{
					CharacterPerformGraph characterPerformGraph = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponent<CharacterPerformGraph>();
					((HandheldGripper)(handheldGripper)).TransToAnim((graphKey), (CharacterPerformGraph)(characterPerformGraph), (SimplePerformConfigMeta)(HandheldManage.BuildHandheldAnimConfig((HandHoldState)(state), (AnimationClip)(state.holdObjectAnim))), ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_0076:
				goto __obf_state_80_3;


		}

		private static SimplePerformConfigMeta BuildHandheldAnimConfig(HandHoldState state, AnimationClip clip)
		{
			return new SimplePerformConfigMeta
			{
				animationClip = clip,
				playingMode = state.playingMode,
				startCutTime = state.startTime,
				startThenLoopMidTime = state.loopStartTime,
				endCutTime = state.endTime,
				transABBlendType = state.holdObjectAnimBlendType,
				transABFullTime = state.holdObjectAnimBlendTime,
				transABCustomCurve = state.holdObjectAnimBlendCurve,
				transStaticBlendType = state.holdObjectAnimStaticBlendType,
				transStaticFullTime = state.holdObjectAnimStaticBlendTime,
				transStaticCustomCurve = state.holdObjectAnimStaticBlendCurve
			};
		}

		private HandHoldState RepairHandHoldState(HandHoldState handHoldState)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (!(UnityEngine.Object)(handHoldState.holdObject) == (UnityEngine.Object)(null))
					{
						goto IL_006b;
					}
					goto IL_00f4;
				case 1:
					handHoldState.holdObjectAnim = null;
					handHoldState.holdObjectAnimBlendToNext = (byte)(0) != 0;
					goto IL_010a;
				case 3:
					handHoldState.useHoldObject = (byte)(0) != 0;
					goto IL_006b;
				case 2:
					if (!handHoldState.useHoldObject)
					{
						num = 6;
						continue;
					}
					goto IL_01d8;
				default:
					if (!string.IsNullOrEmpty(handHoldState.objectID))
					{
						num = 9;
						continue;
					}
					goto IL_00f4;
				case 6:
					handHoldState.objectID = string.Empty;
					handHoldState.holdObject = null;
					handHoldState.useHoldObjectAnim = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_01d8;
				case 0:
					if (!handHoldState.useHoldObjectAnim)
					{
						num = 1;
						continue;
					}
					goto IL_010a;
				case 4:
					if ((UnityEngine.Object)(handHoldState.holdObjectAnim) != (UnityEngine.Object)(null))
					{
						num = 8;
						continue;
					}
					break;
				case 7:
					if (handHoldState.useHoldObjectAnim)
					{
						num = 4;
						continue;
					}
					break;
				case 8:
					{
						handHoldState.startTime = Mathf.Clamp((handHoldState.startTime), (1913848805), (((AnimationClip)(handHoldState.holdObjectAnim)).length));
						handHoldState.endTime = Mathf.Clamp((handHoldState.endTime), (handHoldState.startTime), (((AnimationClip)(handHoldState.holdObjectAnim)).length));
						handHoldState.loopStartTime = Mathf.Clamp((handHoldState.loopStartTime), (handHoldState.startTime), (handHoldState.endTime));
						break;
					}
					IL_010a:
					num = 7;
					continue;
					IL_00f4:
					num = 3;
					continue;
					IL_006b:
					num = 2;
					continue;
					IL_01d8:
					num = 0;
					continue;
				}
				break;
			}
			return handHoldState;
		}

		private void WriteRightHandAnim(HandHoldState state)
		{
			((CharacterPerformMaster)(animMaster)).OverwriteRightHand(((state.useHandAnim ? ((byte)1) : ((byte)0))) != 0, (SimplePerformConfigMeta)(HandheldManage.BuildHandheldAnimConfig((HandHoldState)(state), (AnimationClip)(state.handAnim))));
		}

		private void WriteLeftHandAnim(HandHoldState state)
		{
			((CharacterPerformMaster)(animMaster)).OverwriteLeftHand(((state.useHandAnim ? ((byte)1) : ((byte)0))) != 0, (SimplePerformConfigMeta)(HandheldManage.BuildHandheldAnimConfig((HandHoldState)(state), (AnimationClip)(state.handAnim))));
		}

		private void ClaimRightHand(int slot, HandHoldState state, bool byClip)
		{
			((HandheldManage)(this)).WriteRightHandAnim((HandHoldState)(state));
			_rightHandWriterSlot = slot;
			_rightHandOverWritedByClip = byClip;
		}

		private void ClaimLeftHand(int slot, HandHoldState state, bool byClip)
		{
			((HandheldManage)(this)).WriteLeftHandAnim((HandHoldState)(state));
			_leftHandWriterSlot = slot;
			_leftHandOverWritedByClip = byClip;
		}

		private void ReleaseRightHand()
		{
					goto __obf_state_81_default;
			__obf_state_81_0:
				((CharacterPerformMaster)(animMaster)).OverwriteRightHand((((byte)(0))) != 0, (SimplePerformConfigMeta)(null));
				goto IL_0040;
			__obf_state_81_default:
				if ((UnityEngine.Object)(animMaster) != (UnityEngine.Object)(null))
				{
					goto __obf_state_81_0;
				}
				goto IL_0040;
			__obf_state_81_1:
				{
					_rightHandWriterSlot = -1;
					_rightHandOverWritedByClip = (byte)(0) != 0;
					return;
				}
			IL_0040:
				goto __obf_state_81_1;


		}

		private void ReleaseLeftHand()
		{
					goto __obf_state_82_default;
			__obf_state_82_default:
				if ((UnityEngine.Object)(animMaster) != (UnityEngine.Object)(null))
				{
					goto __obf_state_82_1;
				}
				goto IL_005d;
			__obf_state_82_1:
				((CharacterPerformMaster)(animMaster)).OverwriteLeftHand((((byte)(0))) != 0, (SimplePerformConfigMeta)(null));
				goto IL_005d;
			__obf_state_82_2:
				{
					_leftHandWriterSlot = -1;
					_leftHandOverWritedByClip = (byte)(0) != 0;
					return;
				}
			IL_005d:
				goto __obf_state_82_2;


		}

		private void OverClipRelevanceWriteHandAnim(int index)
		{
			int num;
			if (index != 0)
			{
				num = 10;
				goto IL_0009;
			}
			goto IL_01f5;
			IL_01f5:
			num = 16;
			goto IL_0009;
			IL_0009:
			HandHoldState clipRelevanceHandheldState = default;
			int key = default;
			bool flag = default;
			int num2 = default;
			bool flag2 = default;
			int num5 = default;
			while (true)
			{
				int num3;
				int num4;
				switch (num)
				{
				case 15:
					if (_rightHandWriterSlot == index)
					{
						num = 7;
						continue;
					}
					goto IL_01dc;
				case 3:
					((HandheldManage)(this)).ClaimLeftHand((index), (HandHoldState)(clipRelevanceHandheldState), (((byte)(1))) != 0);
					return;
				case 14:
					if (((HandheldManage)(this)).CheckIsUseLeftHandAnim((HandHoldState)(clipRelevanceHandheldState)))
					{
						num = 4;
						continue;
					}
					goto IL_0257;
				case 7:
					if (_rightHandOverWritedByClip)
					{
						num = 0;
						continue;
					}
					goto IL_01dc;
				case 16:
					clipRelevanceHandheldState = HandHoldContexts[index].clipRelevanceHandheldState;
					key = (1) - index;
					num = (HandHoldContexts.ContainsKey(key) ? 6 : 13);
					continue;
				case 1:
					flag = (byte)num2 != 0;
					num = ((!HandHoldContexts.ContainsKey(key)) ? 11 : 8);
					continue;
				case 8:
					num3 = (((HandheldManage)(this)).CheckIsUseLeftHandAnim((HandHoldState)(HandHoldContexts[key].clipRelevanceHandheldState)) ? 1 : 0);
					goto IL_02d8;
				case 9:
					flag2 = (byte)num5 != 0;
					num = ((!((HandheldManage)(this)).CheckIsUseRightHandAnim((HandHoldState)(clipRelevanceHandheldState)) || (index != 0 && flag)) ? 15 : 12);
					continue;
				case 17:
					if (_leftHandOverWritedByClip)
					{
						num = 5;
						continue;
					}
					return;
				case 0:
					((HandheldManage)(this)).ReleaseRightHand();
					goto IL_01dc;
				case 4:
					if (index == (1) || !flag2)
					{
						num = 3;
						continue;
					}
					goto IL_0257;
				case 12:
					((HandheldManage)(this)).ClaimRightHand((index), (HandHoldState)(clipRelevanceHandheldState), (((byte)(1))) != 0);
					goto IL_01dc;
				case 13:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02ca;
				case 5:
					((HandheldManage)(this)).ReleaseLeftHand();
					return;
				case 6:
					num4 = (((HandheldManage)(this)).CheckIsUseRightHandAnim((HandHoldState)(HandHoldContexts[key].clipRelevanceHandheldState)) ? 1 : 0);
					goto IL_02ca;
				case 11:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02d8;
				case 2:
					{
						if (_leftHandWriterSlot == index)
						{
							num = 17;
							continue;
						}
						return;
					}
					IL_02ca:
					num2 = num4;
					num = 1;
					continue;
					IL_01dc:
					num = 14;
					continue;
					IL_0257:
					num = 2;
					continue;
					IL_02d8:
					num5 = num3;
					num = 9;
					continue;
				}
				break;
			}
			if (index != (1))
			{
				return;
			}
			goto IL_01f5;
		}

		private void ClearClipRelevanceWriteHandAnim(int index)
		{
					goto __obf_state_83_default;
			__obf_state_83_0:
				if (index != (1))
				{
					goto __obf_state_83_1;
				}
				goto IL_00a3;
			__obf_state_83_4:
				((HandheldManage)(this)).ReleaseLeftHand();
				return;
			__obf_state_83_1:
				if (_leftHandOverWritedByClip)
				{
					goto IL_00a3;
				}
				return;
			__obf_state_83_2:
				if (_rightHandOverWritedByClip)
				{
					goto IL_002a;
				}
				goto IL_0098;
			__obf_state_83_6:
				((HandheldManage)(this)).ReleaseRightHand();
				goto IL_0098;
			__obf_state_83_default:
				if (_rightHandWriterSlot == index)
				{
					if (index != 0)
					{
						goto __obf_state_83_2;
					}
					goto IL_002a;
				}
				goto IL_0098;
			__obf_state_83_3:
				{
					if (_leftHandWriterSlot == index)
					{
						goto __obf_state_83_0;
					}
					return;
				}
			IL_00a3:
				goto __obf_state_83_4;
			IL_002a:
				goto __obf_state_83_6;
			IL_0098:
				goto __obf_state_83_3;


		}

		private void OverBodyRelevanceWriteHandAnim(int index)
		{
			int num;
			if (index != 0)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0131;
			IL_01de:
			num = 10;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 9:
					if (((HandheldManage)(this)).CheckIsUseRightHandAnim((HandHoldState)(HandHoldContexts[index].bodyRelevanceHandheldState)))
					{
						num = 16;
						continue;
					}
					return;
				case 10:
					if (index == (1))
					{
						num = 12;
						continue;
					}
					return;
				case 5:
					((HandheldManage)(this)).ClaimRightHand((index), (HandHoldState)(HandHoldContexts[index].bodyRelevanceHandheldState), (((byte)(0))) != 0);
					return;
				case 7:
					((HandheldManage)(this)).ClaimRightHand((index), (HandHoldState)(HandHoldContexts[index].bodyRelevanceHandheldState), (((byte)(0))) != 0);
					goto IL_034e;
				case 11:
					goto IL_013c;
				case 3:
					if (!_rightHandOverWritedByClip)
					{
						num = 8;
						continue;
					}
					return;
				case 17:
					goto IL_01b4;
				case 1:
					goto IL_0220;
				case 8:
					if (((HandheldManage)(this)).CheckIsUseRightHandAnim((HandHoldState)(HandHoldContexts[index].bodyRelevanceHandheldState)))
					{
						num = 7;
						continue;
					}
					goto IL_034e;
				case 13:
					goto IL_026d;
				case 2:
					if (((HandheldManage)(this)).CheckIsUseLeftHandAnim((HandHoldState)(HandHoldContexts[index].bodyRelevanceHandheldState)))
					{
						num = 0;
						continue;
					}
					goto IL_0188;
				case 12:
					if (_leftHandOverWritedByClip)
					{
						return;
					}
					num = 2;
					continue;
				case 14:
					if (!((HandheldManage)(this)).CheckIsUseRightHandAnim((HandHoldState)(HandHoldContexts[0].bodyRelevanceHandheldState)))
					{
						goto IL_019e;
					}
					return;
				case 4:
					goto IL_0304;
				case 16:
					if (HandHoldContexts.ContainsKey(0))
					{
						num = 15;
						continue;
					}
					goto IL_019e;
				case 15:
					if (HandHoldContexts.ContainsKey(0))
					{
						num = 14;
						continue;
					}
					return;
				case 0:
					{
						((HandheldManage)(this)).ClaimLeftHand((index), (HandHoldState)(HandHoldContexts[index].bodyRelevanceHandheldState), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						goto IL_0188;
					}
					IL_019e:
					num = 5;
					continue;
					IL_034e:
					num = 13;
					continue;
					IL_0188:
					num = 9;
					continue;
				}
				break;
				IL_0304:
				if (HandHoldContexts.ContainsKey(ExprUtility.Xor((-2097817526), (-2097817525))))
				{
					num = 17;
					continue;
				}
				goto IL_01de;
				IL_013c:
				if (HandHoldContexts.ContainsKey(1))
				{
					num = 4;
					continue;
				}
				goto IL_020a;
				IL_026d:
				if (((HandheldManage)(this)).CheckIsUseLeftHandAnim((HandHoldState)(HandHoldContexts[index].bodyRelevanceHandheldState)))
				{
					num = 11;
					continue;
				}
				goto IL_01de;
				IL_020a:
				num = 1;
				continue;
				IL_0220:
				((HandheldManage)(this)).ClaimLeftHand((index), (HandHoldState)(HandHoldContexts[index].bodyRelevanceHandheldState), (((byte)(0))) != 0);
				goto IL_01de;
				IL_01b4:
				if (((HandheldManage)(this)).CheckIsUseLeftHandAnim((HandHoldState)(HandHoldContexts[1].bodyRelevanceHandheldState)))
				{
					goto IL_01de;
				}
				goto IL_020a;
			}
			if (index != ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				return;
			}
			goto IL_0131;
			IL_0131:
			if (index == 0)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_01de;
		}

		private void ClearBodyRelevanceWriteHandAnim(int index)
		{
					goto __obf_state_84_default;
			__obf_state_84_default:
				if (_rightHandWriterSlot == index)
				{
					goto __obf_state_84_5;
				}
				goto IL_0046;
			__obf_state_84_1:
				((HandheldManage)(this)).ReleaseRightHand();
				goto IL_0046;
			__obf_state_84_2:
				if (_leftHandWriterSlot == index)
				{
					goto __obf_state_84_3;
				}
				return;
			__obf_state_84_0:
				((HandheldManage)(this)).ReleaseLeftHand();
				return;
			__obf_state_84_5:
				if (!_rightHandOverWritedByClip)
				{
					goto __obf_state_84_1;
				}
				goto IL_0046;
			__obf_state_84_3:
				{
					if (!_leftHandOverWritedByClip)
					{
						goto __obf_state_84_0;
					}
					return;
				}
			IL_0046:
				goto __obf_state_84_2;


		}

		private bool CheckIsUseRightHandAnim(HandHoldState state)
		{
			int num = ((state == null) ? 3 : 0);
					goto __obf_state_85_4;
			__obf_state_85_default:
				return (byte)(0) != 0;
			__obf_state_85_0:
				if (state.useHandAnim)
				{
					goto __obf_state_85_4;
				}
				goto IL_007b;
			__obf_state_85_4:
				if (state.overwriteRightHand)
				{
					goto __obf_state_85_1;
				}
				goto IL_007b;
			__obf_state_85_1:
				return (UnityEngine.Object)(state.handAnim) != (UnityEngine.Object)(null);
			__obf_state_85_2:
				{
					return (byte)(0) != 0;
				}
			IL_007b:
				goto __obf_state_85_2;


		}

		private bool CheckIsUseLeftHandAnim(HandHoldState state)
		{
			int num = ((state == null) ? 4 : 1);
					goto __obf_state_86_default;
			__obf_state_86_0:
				if (state.overwriteLeftHand)
				{
					goto __obf_state_86_3;
				}
				goto IL_005d;
			__obf_state_86_3:
				return (UnityEngine.Object)(state.handAnim) != (UnityEngine.Object)(null);
			__obf_state_86_default:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_86_1:
				if (state.useHandAnim)
				{
					goto __obf_state_86_0;
				}
				goto IL_005d;
			__obf_state_86_2:
				{
					return (byte)(0) != 0;
				}
			IL_005d:
				goto __obf_state_86_2;


		}

		private bool HandHeldCanBlendToNext(HandHoldState newState, HandHoldState prevState)
		{
			int num = ((newState == null || prevState == null) ? 0 : 5);
					goto __obf_state_87_4;
			__obf_state_87_1:
				if (prevState.useHoldObjectAnim)
				{
					goto __obf_state_87_4;
				}
				goto IL_0068;
			__obf_state_87_4:
				return prevState.holdObjectAnimBlendToNext;
			__obf_state_87_default:
				return (byte)(0) != 0;
			__obf_state_87_5:
				if (((HandheldManage)(this)).HandHeldObjectStateIdentical((HandHoldState)(newState), (HandHoldState)(prevState)))
				{
					goto __obf_state_87_2;
				}
				goto IL_0068;
			__obf_state_87_2:
				if (newState.useHoldObjectAnim)
				{
					goto __obf_state_87_1;
				}
				goto IL_0068;
			__obf_state_87_3:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0068:
				goto __obf_state_87_3;


		}

		private bool HandHeldObjectStateIdentical(HandHoldState newState, HandHoldState prevState)
		{
			int num = ((newState != null && prevState != null) ? 3 : 7);
					goto __obf_state_88_4;
			__obf_state_88_11:
				if (!string.IsNullOrEmpty(newState.objectID))
				{
					goto __obf_state_88_8;
				}
				goto IL_0074;
			__obf_state_88_4:
				if (newState.objectID == prevState.objectID)
				{
					goto __obf_state_88_0;
				}
				goto IL_0074;
			__obf_state_88_8:
				if (!string.IsNullOrEmpty(prevState.objectID))
				{
					goto __obf_state_88_4;
				}
				goto IL_0074;
			__obf_state_88_1:
				if ((newState.localscale) == (prevState.localscale))
				{
					goto __obf_state_88_12;
				}
				goto IL_0074;
			__obf_state_88_9:
				if ((newState.positionOffset) == (prevState.positionOffset))
				{
					goto __obf_state_88_10;
				}
				goto IL_0074;
			__obf_state_88_5:
				return prevState.useHoldObject;
			__obf_state_88_10:
				if ((newState.rotateOffset) == (prevState.rotateOffset))
				{
					goto __obf_state_88_1;
				}
				goto IL_0074;
			__obf_state_88_0:
				if (newState.refBoneName == prevState.refBoneName)
				{
					goto __obf_state_88_9;
				}
				goto IL_0074;
			__obf_state_88_default:
				return (byte)(0) != 0;
			__obf_state_88_12:
				if (newState.useHoldObject)
				{
					goto __obf_state_88_5;
				}
				goto IL_0074;
			__obf_state_88_2:
				if ((UnityEngine.Object)(prevState.holdObject))
				{
					goto __obf_state_88_11;
				}
				goto IL_0074;
			__obf_state_88_3:
				if ((UnityEngine.Object)(newState.holdObject))
				{
					goto __obf_state_88_2;
				}
				goto IL_0074;
			__obf_state_88_6:
				{
					return (byte)(0) != 0;
				}
			IL_0074:
				goto __obf_state_88_6;


		}

		private bool HandheldObjectAnimComponentValid(GameObject go)
		{
			int num = 4;
			HandheldGripper handheldGripper = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					handheldGripper = ((GameObject)(go)).GetComponent<HandheldGripper>();
					num = ((!(UnityEngine.Object)(handheldGripper) == (UnityEngine.Object)(null)) ? 2 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					num = ((UnityEngine.Object)(go) == (UnityEngine.Object)(null) ? 3 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					return ((HandheldGripper)(handheldGripper)).SystemValid();
				}
			}
		}

		private bool KeyAndValueValid(int index)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					num = ((HandHoldContexts != null) ? 5 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((HandHoldContexts[index] != null) ? 6 : 3);
					break;
				case 5:
					num = (HandHoldContexts.ContainsKey(index) ? 4 : 0);
					break;
				case 6:
					return (byte)(1) != 0;
				}
			}
		}

		public void ClearAllClipRelevanceHandHold()
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, HandHoldContext>.Enumerator enumerator = HandHoldContexts.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						((HandheldManage)(this)).ClipRelevanceClearHandHoldState((enumerator.Current.Key));
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void ClearAllBodyRelevanceHandHold()
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, HandHoldContext>.Enumerator enumerator = HandHoldContexts.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						((HandheldManage)(this)).BodyRelevanceClearHandHoldState((enumerator.Current.Key));
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		void IStoryFlowActorComponent.OnActorSleep()
		{
		}

		void IStoryFlowActorComponent.OnActorWake()
		{
		}

		void IStoryFlowActorComponent.OnActorSessionEnd()
		{
			((HandheldManage)(this)).UnInitHandHeldManager();
		}

		public void UnInitHandHeldManager()
		{
					goto __obf_state_89_default;
			__obf_state_89_default:
				((HandheldManage)(this)).StopClipPendingCoroutines();
				((HandheldManage)(this)).ClearAllClipRelevanceHandHold();
				((HandheldManage)(this)).ClearAllBodyRelevanceHandHold();
				if (_rightHandWriterSlot >= 0)
				{
					goto __obf_state_89_2;
				}
				goto IL_008d;
			__obf_state_89_1:
				if (_leftHandWriterSlot >= 0)
				{
					goto __obf_state_89_0;
				}
				goto IL_0022;
			__obf_state_89_2:
				((HandheldManage)(this)).ReleaseRightHand();
				goto IL_008d;
			__obf_state_89_0:
				((HandheldManage)(this)).ReleaseLeftHand();
				goto IL_0022;
			__obf_state_89_4:
				{
					HandHoldContexts.Clear();
					_resolveUpToSequence = 0;
					return;
				}
			IL_008d:
				goto __obf_state_89_1;
			IL_0022:
				goto __obf_state_89_4;


		}

		private void OnDisable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((HandheldManage)(this)).StopClipPendingCoroutines();
					if (((HandheldManage)(this)).HasClipPendingWork())
					{
						break;
					}
					return;
				case 0:
					((HandheldManage)(this)).ResolveClipPendingReleaseNow((ExprUtility.Multiply((1818923289), (1456587991))));
					return;
				}
				num = 0;
			}
		}

		private void OnDestroy()
		{
			((HandheldManage)(this)).UnInitHandHeldManager();
		}

		private void OnDrawGizmos()
		{
		}
	}
}
