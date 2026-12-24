namespace VGame.ModelView
{
	public static class CutsceneResourceScope
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureReadyForTimeAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Cutscene cutscene;

			public float time;

			private CutsceneStreamingState <state>5__2;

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
					int num2 = ((num != 0) ? 4 : 6);
					ETTask eTTask = default;
					int num3 = default;
					while (true)
					{
						int num4;
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							num4 = (((CutsceneStreamingState)(<state>5__2)).IsRangeReady((((Cutscene)(cutscene)).currentTime), (time)) ? 1 : 0);
							goto IL_01f6;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0069;
						case 3:
							eTTask = ((ETTask)(((CutsceneStreamingState)(<state>5__2)).EnsureRangeAsync((((Cutscene)(cutscene)).currentTime), (time)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0069;
						case 8:
							((ETTask)(eTTask)).GetResult();
							num2 = ((!((CutsceneStreamingState)(<state>5__2)).IsActive) ? 1 : 5);
							continue;
						default:
							num2 = ((!CutsceneResourceScope.TryGetState((Cutscene)(cutscene), out <state>5__2)) ? 7 : 3);
							continue;
						case 7:
							flag = (byte)(1) != 0;
							break;
						case 1:
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_01f6;
						case 2:
							{
								flag = (byte)num3 != 0;
								break;
							}
							IL_0069:
							num2 = 8;
							continue;
							IL_01f6:
							num3 = num4;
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
					<state>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<state>5__2 = null;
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

		private static readonly Dictionary<Cutscene, CutsceneStreamingState> s_streamingStates = new Dictionary<Cutscene, CutsceneStreamingState>();

		public unsafe static void Bind(GameObject cutsceneInstance, CutsceneResourceManifest manifest, string res)
		{
			int num = 36;
			object obj28 = default;
			int num21 = default;
			object obj27 = default;
			object obj56 = default;
			object obj55 = default;
			int num40 = default;
			Story story = default;
			int num25 = default;
			object obj36 = default;
			object obj34 = default;
			bool baselineReady = default;
			AssetScopeBinder.LoaderLease loaderLease2 = default;
			AssetScopeBinder.LoaderLease loaderLease = default;
			bool firstSegmentReady = default;
			CutsceneResourceSegment cutsceneResourceSegment = default;
			int num5 = default;
			string text = default;
			object obj5 = default;
			DisplayNode displayNode = default;
			CutsceneNodeBase cutsceneNodeBase = default;
			object obj14 = default;
			object obj13 = default;
			int num12 = default;
			int num11 = default;
			object obj12 = default;
			object obj20 = default;
			int num16 = default;
			int num14 = default;
			object obj18 = default;
			object obj16 = default;
			object obj23 = default;
			object obj22 = default;
			int num18 = default;
			int num17 = default;
			object obj21 = default;
			object obj39 = default;
			object obj41 = default;
			Cutscene cutscene3 = default;
			int num20 = default;
			object obj26 = default;
			object obj8 = default;
			object obj10 = default;
			int num8 = default;
			int num10 = default;
			object obj61 = default;
			object obj60 = default;
			int num45 = default;
			int num44 = default;
			object obj62 = default;
			object obj37 = default;
			CutsceneStreamingState value = default;
			string text2 = default;
			object obj32 = default;
			object obj43 = default;
			object obj45 = default;
			int num29 = default;
			int num31 = default;
			object obj47 = default;
			int num33 = default;
			object obj50 = default;
			object obj52 = default;
			int num35 = default;
			int num37 = default;
			object obj54 = default;
			int num39 = default;
			Cutscene cutscene = default;
			object obj = default;
			object obj2 = default;
			int num2 = default;
			int num3 = default;
			object obj3 = default;
			int num4 = default;
			object obj4 = default;
			while (true)
			{
				string text5;
				int num6;
				object obj29;
				object obj30;
				int num22;
				int num23;
				object obj31;
				object obj57;
				object obj58;
				int num41;
				int num42;
				object obj59;
				int num43;
				object obj38;
				object obj40;
				int num27;
				object obj24;
				object obj25;
				int num19;
				string text4;
				object obj7;
				object obj9;
				int num7;
				int num9;
				object obj11;
				string text3;
				object obj6;
				object obj33;
				object obj35;
				int num24;
				int num26;
				object obj42;
				object obj44;
				int num28;
				int num30;
				object obj46;
				int num32;
				object obj48;
				switch (num)
				{
				case 40:
					text5 = ZString.Format((string)(obj28), (EDisplayAnimState)(num21), (string)(obj27));
					goto IL_067c;
				case 25:
				{
					object obj63 = obj56;
					object obj64 = obj55;
					int num46 = num40;
					if (story == null)
					{
						num25 = num46;
						obj36 = obj64;
						obj34 = obj63;
						num = 24;
					}
					else
					{
						num25 = num46;
						obj36 = obj64;
						obj34 = obj63;
						num = 45;
					}
					break;
				}
				case 1:
					baselineReady = CutsceneResourceScope.BorrowBaselineResources((ALoader)(loaderLease2.Loader), (CutsceneResourceManifest)(manifest));
					loaderLease = default;
					firstSegmentReady = (byte)(1) != 0;
					if (((CutsceneResourceManifest)(manifest)).TryGetSegment((0), out *(CutsceneResourceSegment*)((UIntPtr)(&cutsceneResourceSegment))))
					{
						num = 15;
						break;
					}
					goto IL_0102;
				case 8:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07ec;
				case 46:
					firstSegmentReady = (byte)num5 != 0;
					goto IL_0102;
				case 20:
					text = (string)obj5;
					displayNode = cutsceneNodeBase as DisplayNode;
					if (displayNode != null)
					{
						num = 21;
						break;
					}
					text5 = string.Empty;
					goto IL_067c;
				case 7:
					obj29 = obj14;
					obj30 = obj13;
					num22 = num12;
					num23 = num11;
					obj31 = obj12;
					if (obj31 == null)
					{
						obj20 = obj31;
						num16 = num23;
						num14 = num22;
						obj18 = obj30;
						obj16 = obj29;
						num = 3;
						break;
					}
					goto IL_0748;
				case 16:
					obj57 = obj23;
					obj58 = obj22;
					num41 = num18;
					num42 = num17;
					obj59 = obj21;
					num43 = -1;
					goto IL_078a;
				case 14:
					obj38 = obj39;
					obj40 = obj41;
					num27 = ((Story)(story)).StoryId;
					goto IL_06aa;
				case 22:
					obj24 = cutscene3.fromNode;
					goto IL_0612;
				case 21:
				{
					EDisplayAnimState animState = displayNode.animState;
					if (displayNode.slotIndices != null)
					{
						num20 = (int)animState;
						obj26 = ", animState={0}, slotIndices=[{1}]";
						num = 43;
					}
					else
					{
						num20 = (int)animState;
						obj26 = ", animState={0}, slotIndices=[{1}]";
						num = 41;
					}
					break;
				}
				case 41:
					obj25 = obj26;
					num19 = num20;
					text4 = string.Empty;
					goto IL_066a;
				default:
					if (!Application.isPlaying)
					{
						return;
					}
					num = 23;
					break;
				case 9:
					obj7 = obj8;
					obj9 = obj10;
					num7 = num8;
					num9 = num10;
					obj11 = null;
					goto IL_071c;
				case 18:
					loaderLease2 = AssetScopeBinder.GetOrBindLoader((UnityEngine.Component)(((GameObject)(cutsceneInstance)).transform), (string)("cutscene"));
					if (((AssetScopeBinder.LoaderLease*)((nint)(&loaderLease2)))->IsValid)
					{
						num = 1;
						break;
					}
					return;
				case 28:
				{
					object obj65 = obj61;
					object obj66 = obj60;
					int num47 = num45;
					int num48 = num44;
					if (cutsceneNodeBase == null)
					{
						num10 = num48;
						num8 = num47;
						obj10 = obj66;
						obj8 = obj65;
						num = 9;
					}
					else
					{
						num10 = num48;
						num8 = num47;
						obj10 = obj66;
						obj8 = obj65;
						num = 4;
					}
					break;
				}
				case 37:
					story = (Story)obj62;
					if (cutsceneNodeBase != null)
					{
						num = 32;
						break;
					}
					text3 = "NoSourceNode";
					goto IL_063c;
				case 31:
					cutsceneNodeBase = obj37 as CutsceneNodeBase;
					if (cutsceneNodeBase != null)
					{
						num = 11;
						break;
					}
					obj6 = null;
					goto IL_0620;
				case 26:
					obj38 = obj39;
					obj40 = obj41;
					num27 = 0;
					goto IL_06aa;
				case 5:
					AssetScopeBinder.Release((loaderLease));
					goto IL_04a7;
				case 44:
					((CutsceneStreamingState)(value)).Cancel();
					goto IL_03af;
				case 10:
					text2 = (string)obj32;
					if (story == null)
					{
						obj41 = res;
						obj39 = "[Story] Cutscene resource manifest missing, res={0}, storyId={1}, logicId={2}, node={3}, nodeIndex={4}, nodeRes={5}, instance={6}, manifestCollection={7}{8}. 清单为空，尚未检查具体依赖资源。";
						num = 26;
					}
					else
					{
						obj41 = res;
						obj39 = "[Story] Cutscene resource manifest missing, res={0}, storyId={1}, logicId={2}, node={3}, nodeIndex={4}, nodeRes={5}, instance={6}, manifestCollection={7}{8}. 清单为空，尚未检查具体依赖资源。";
						num = 14;
					}
					break;
				case 30:
					obj57 = obj23;
					obj58 = obj22;
					num41 = num18;
					num42 = num17;
					obj59 = obj21;
					num43 = ((AScriptBase)(cutsceneNodeBase)).NodeIndex;
					goto IL_078a;
				case 24:
					obj33 = obj34;
					obj35 = obj36;
					num24 = num25;
					num26 = 0;
					goto IL_06e0;
				case 43:
					obj25 = obj26;
					num19 = num20;
					text4 = ZString.Join((string)(","), (List<int>)(displayNode.slotIndices));
					goto IL_066a;
				case 19:
					obj42 = obj43;
					obj44 = obj45;
					num28 = num29;
					num30 = num31;
					obj46 = obj47;
					num32 = num33;
					obj48 = null;
					goto IL_07d2;
				case 42:
				{
					object obj49 = obj50;
					object obj51 = obj52;
					int num34 = num35;
					int num36 = num37;
					object obj53 = obj54;
					int num38 = num39;
					if (cutsceneNodeBase == null)
					{
						num33 = num38;
						obj47 = obj53;
						num31 = num36;
						num29 = num34;
						obj45 = obj51;
						obj43 = obj49;
						num = 19;
					}
					else
					{
						num33 = num38;
						obj47 = obj53;
						num31 = num36;
						num29 = num34;
						obj45 = obj51;
						obj43 = obj49;
						num = 29;
					}
					break;
				}
				case 0:
					text3 = "NotStarted";
					goto IL_063c;
				case 4:
					obj7 = obj8;
					obj9 = obj10;
					num7 = num8;
					num9 = num10;
					obj11 = cutsceneNodeBase.GetType().Name;
					goto IL_071c;
				case 29:
					obj42 = obj43;
					obj44 = obj45;
					num28 = num29;
					num30 = num31;
					obj46 = obj47;
					num32 = num33;
					obj48 = cutsceneNodeBase.res;
					goto IL_07d2;
				case 2:
					if (s_streamingStates.TryGetValue(cutscene, out value))
					{
						num = 44;
						break;
					}
					goto IL_03af;
				case 27:
					cutscene = ((GameObject)(cutsceneInstance)).GetComponent<Cutscene>();
					num = ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null) ? 33 : 2);
					break;
				case 45:
					obj33 = obj34;
					obj35 = obj36;
					num24 = num25;
					num26 = ((Story)(story)).LogicID;
					goto IL_06e0;
				case 23:
					if ((UnityEngine.Object)(cutsceneInstance) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = ((manifest == null) ? 12 : 18);
					break;
				case 3:
					obj29 = obj16;
					obj30 = obj18;
					num22 = num14;
					num23 = num16;
					obj31 = "<none>";
					goto IL_0748;
				case 12:
				{
					Cutscene cutscene2 = ((GameObject)(cutsceneInstance)).GetComponent<Cutscene>();
					if ((object)cutscene2 == null)
					{
						cutscene3 = cutscene2;
						num = 35;
					}
					else
					{
						cutscene3 = cutscene2;
						num = 22;
					}
					break;
				}
				case 13:
					num6 = (CutsceneResourceScope.BorrowSegmentResources((ALoader)(loaderLease.Loader), (CutsceneResourceSegment)(cutsceneResourceSegment)) ? 1 : 0);
					goto IL_07ec;
				case 35:
					obj24 = null;
					goto IL_0612;
				case 38:
				{
					object obj15 = obj16;
					object obj17 = obj18;
					int num13 = num14;
					int num15 = num16;
					object obj19 = obj20;
					if (cutsceneNodeBase == null)
					{
						obj21 = obj19;
						num17 = num15;
						num18 = num13;
						obj22 = obj17;
						obj23 = obj15;
						num = 16;
					}
					else
					{
						obj21 = obj19;
						num17 = num15;
						num18 = num13;
						obj22 = obj17;
						obj23 = obj15;
						num = 30;
					}
					break;
				}
				case 15:
					if (!((CutsceneResourceSegment)(cutsceneResourceSegment)).IsEmpty)
					{
						num = 17;
						break;
					}
					goto IL_0102;
				case 6:
					Log.Error((string)("[Story] Cutscene resource scope bind failed: Cutscene component missing."));
					return;
				case 17:
					loaderLease = AssetScopeBinder.AcquireLoader((string)("cutscene_segment_0"));
					num = (((AssetScopeBinder.LoaderLease*)((nint)(&loaderLease)))->IsValid ? 13 : 8);
					break;
				case 11:
					obj6 = ((Node)(cutsceneNodeBase)).GraphAgent<Story>();
					goto IL_0620;
				case 33:
					if (((AssetScopeBinder.LoaderLease*)((nint)(&loaderLease)))->IsValid)
					{
						num = 5;
						break;
					}
					goto IL_04a7;
				case 32:
					text3 = cutsceneNodeBase.manifestCollectionStatus;
					if (text3 == null)
					{
						obj5 = text3;
						num = 0;
						break;
					}
					goto IL_063c;
				case 34:
					Log.Error((string)(ZString.Format((string)(obj), (string)(obj2), (num2), (num3), (string)(obj3), (num4), (string)(obj4), (string)(((UnityEngine.Object)(cutsceneInstance)).name), (string)(text), (string)(text2))));
					return;
				case 39:
					{
						s_streamingStates[cutscene] = new CutsceneStreamingState(cutscene, manifest, baselineReady, loaderLease, firstSegmentReady);
						return;
					}
					IL_071c:
					obj12 = obj11;
					num11 = num9;
					num12 = num7;
					obj13 = obj9;
					obj14 = obj7;
					num = 7;
					break;
					IL_07ec:
					num5 = num6;
					num = 46;
					break;
					IL_066a:
					obj27 = text4;
					num21 = num19;
					obj28 = obj25;
					num = 40;
					break;
					IL_067c:
					obj32 = text5;
					num = 10;
					break;
					IL_0612:
					obj37 = obj24;
					num = 31;
					break;
					IL_06aa:
					num40 = num27;
					obj55 = obj40;
					obj56 = obj38;
					num = 25;
					break;
					IL_07d2:
					obj4 = obj48;
					num4 = num32;
					obj3 = obj46;
					num3 = num30;
					num2 = num28;
					obj2 = obj44;
					obj = obj42;
					num = 34;
					break;
					IL_06e0:
					num44 = num26;
					num45 = num24;
					obj60 = obj35;
					obj61 = obj33;
					num = 28;
					break;
					IL_078a:
					num39 = num43;
					obj54 = obj59;
					num37 = num42;
					num35 = num41;
					obj52 = obj58;
					obj50 = obj57;
					num = 42;
					break;
					IL_03af:
					num = 39;
					break;
					IL_04a7:
					num = 6;
					break;
					IL_0102:
					num = 27;
					break;
					IL_0620:
					obj62 = obj6;
					num = 37;
					break;
					IL_0748:
					obj20 = obj31;
					num16 = num23;
					num14 = num22;
					obj18 = obj30;
					obj16 = obj29;
					num = 38;
					break;
					IL_063c:
					obj5 = text3;
					num = 20;
					break;
				}
			}
		}

		public unsafe static bool IsBound(Cutscene cutscene)
		{
			int num = 1;
			CutsceneStreamingState cutsceneStreamingState = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((CutsceneStreamingState)(cutsceneStreamingState)).IsActive;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!CutsceneResourceScope.TryGetState((Cutscene)(cutscene), out *(CutsceneStreamingState*)((UIntPtr)(&cutsceneStreamingState)))) ? 0 : 2);
			}
		}

		public unsafe static void PrefetchSegment(Cutscene cutscene, int segmentIndex)
		{
			int num = 0;
			CutsceneStreamingState cutsceneStreamingState = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CutsceneStreamingState)(cutsceneStreamingState)).PrefetchSegment((segmentIndex));
					return;
				}
				if (CutsceneResourceScope.TryGetState((Cutscene)(cutscene), out *(CutsceneStreamingState*)((UIntPtr)(&cutsceneStreamingState))))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<EnsureReadyForTimeAsync>d__4))]
		public unsafe static ETTask<bool> EnsureReadyForTimeAsync(Cutscene cutscene, float time)
		{
			<EnsureReadyForTimeAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.cutscene = cutscene;
			obj.time = time;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CutsceneResourceScope.<EnsureReadyForTimeAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public unsafe static bool IsReadyForTime(Cutscene cutscene, float time)
		{
			int num = 1;
			CutsceneStreamingState cutsceneStreamingState = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((CutsceneStreamingState)(cutsceneStreamingState)).IsRangeReady((((Cutscene)(cutscene)).currentTime), (time));
				case 2:
					return (byte)(1) != 0;
				}
				num = (CutsceneResourceScope.TryGetState((Cutscene)(cutscene), out *(CutsceneStreamingState*)((UIntPtr)(&cutsceneStreamingState))) ? 0 : 2);
			}
		}

		public unsafe static bool IsRangeReady(Cutscene cutscene, float fromTime, float toTime)
		{
			int num = 2;
			CutsceneStreamingState cutsceneStreamingState = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((CutsceneStreamingState)(cutsceneStreamingState)).IsRangeReady((fromTime), (toTime));
				case 1:
					return (byte)(1) != 0;
				}
				num = ((!CutsceneResourceScope.TryGetState((Cutscene)(cutscene), out *(CutsceneStreamingState*)((UIntPtr)(&cutsceneStreamingState)))) ? 1 : 0);
			}
		}

		public unsafe static bool TryGetBaselineReady(Cutscene cutscene, out bool baselineReady)
		{
			CutsceneStreamingState cutsceneStreamingState = default;
						goto __obf_state_917_default;
			__obf_state_917_1:
				if (CutsceneResourceScope.TryGetState((Cutscene)(cutscene), out *(CutsceneStreamingState*)((UIntPtr)(&cutsceneStreamingState))))
				{
					goto __obf_state_917_2;
				}
				goto IL_004a;
			__obf_state_917_2:
				if (((CutsceneStreamingState)(cutsceneStreamingState)).IsActive)
				{
					goto __obf_state_917_0;
				}
				goto IL_004a;
			__obf_state_917_default:
				baselineReady = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				if (Application.isPlaying)
				{
					goto __obf_state_917_1;
				}
				goto IL_004a;
			__obf_state_917_4:
				return (byte)(0) != 0;
			__obf_state_917_0:
				{
					baselineReady = ((CutsceneStreamingState)(cutsceneStreamingState)).BaselineReady;
					return (byte)(1) != 0;
				}
			IL_004a:
				goto __obf_state_917_4;


		}

		public unsafe static CutsceneSegmentLoadView GetSegmentLoadView(Cutscene cutscene, int segmentIndex)
		{
			CutsceneStreamingState cutsceneStreamingState = default;
						goto __obf_state_918_default;
			__obf_state_918_4:
				if (!((CutsceneStreamingState)(cutsceneStreamingState)).IsActive)
				{
					goto IL_0039;
				}
				goto __obf_state_918_2;
			__obf_state_918_3:
				if (CutsceneResourceScope.TryGetState((Cutscene)(cutscene), out *(CutsceneStreamingState*)((UIntPtr)(&cutsceneStreamingState))))
				{
					goto __obf_state_918_4;
				}
				goto IL_0039;
			__obf_state_918_default:
				if (Application.isPlaying)
				{
					goto __obf_state_918_3;
				}
				goto IL_0039;
			__obf_state_918_0:
				return (CutsceneSegmentLoadView)ExprUtility.Multiply((-1691519837), (0));
			__obf_state_918_2:
				{
					return ((CutsceneStreamingState)(cutsceneStreamingState)).GetLoadView((segmentIndex));
				}
			IL_0039:
				goto __obf_state_918_0;


		}

		public unsafe static void BeginPlayback(Cutscene cutscene, float time, bool backwards)
		{
			int num = 4;
			CutsceneStreamingState cutsceneStreamingState4 = default;
			float num3 = default;
			int num4 = default;
			CutsceneStreamingState cutsceneStreamingState2 = default;
			CutsceneStreamingState cutsceneStreamingState3 = default;
			float num2 = default;
			while (true)
			{
				CutsceneStreamingState cutsceneStreamingState5;
				float num5;
				int num6;
				switch (num)
				{
				case 3:
					((CutsceneStreamingState)(cutsceneStreamingState4)).BeginPlayback((num3), (num4));
					return;
				default:
					if (CutsceneResourceScope.TryGetState((Cutscene)(cutscene), out *(CutsceneStreamingState*)((UIntPtr)(&cutsceneStreamingState2))))
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					cutsceneStreamingState5 = cutsceneStreamingState3;
					num5 = num2;
					num6 = 1;
					break;
				case 1:
					cutsceneStreamingState5 = cutsceneStreamingState3;
					num5 = num2;
					num6 = -1;
					break;
				case 0:
				{
					CutsceneStreamingState cutsceneStreamingState = cutsceneStreamingState2;
					if (!backwards)
					{
						num2 = time;
						cutsceneStreamingState3 = cutsceneStreamingState;
						num = 2;
					}
					else
					{
						num2 = time;
						cutsceneStreamingState3 = cutsceneStreamingState;
						num = 1;
					}
					continue;
				}
				}
				num4 = num6;
				num3 = num5;
				cutsceneStreamingState4 = cutsceneStreamingState5;
				num = 3;
			}
		}

		public unsafe static void NotifyPlaybackProgress(Cutscene cutscene, float time, bool backwards)
		{
			int num = 0;
			CutsceneStreamingState cutsceneStreamingState4 = default;
			float num3 = default;
			CutsceneStreamingState cutsceneStreamingState2 = default;
			CutsceneStreamingState cutsceneStreamingState3 = default;
			float num5 = default;
			int num6 = default;
			while (true)
			{
				CutsceneStreamingState cutsceneStreamingState;
				float num2;
				int num4;
				switch (num)
				{
				case 1:
				{
					CutsceneStreamingState cutsceneStreamingState5 = cutsceneStreamingState4;
					if (!backwards)
					{
						num3 = time;
						cutsceneStreamingState2 = cutsceneStreamingState5;
						num = 4;
					}
					else
					{
						num3 = time;
						cutsceneStreamingState2 = cutsceneStreamingState5;
						num = 3;
					}
					continue;
				}
				default:
					if (CutsceneResourceScope.TryGetState((Cutscene)(cutscene), out *(CutsceneStreamingState*)((UIntPtr)(&cutsceneStreamingState4))))
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					((CutsceneStreamingState)(cutsceneStreamingState3)).PrefetchNext((num5), (num6));
					return;
				case 3:
					cutsceneStreamingState = cutsceneStreamingState2;
					num2 = num3;
					num4 = -1;
					break;
				case 4:
					cutsceneStreamingState = cutsceneStreamingState2;
					num2 = num3;
					num4 = 1;
					break;
				}
				num6 = num4;
				num5 = num2;
				cutsceneStreamingState3 = cutsceneStreamingState;
				num = 2;
			}
		}

		public unsafe static void NotifySampleCompleted(Cutscene cutscene, float time, bool backwards)
		{
			int num = 3;
			CutsceneStreamingState cutsceneStreamingState2 = default;
			CutsceneStreamingState cutsceneStreamingState3 = default;
			float num2 = default;
			CutsceneStreamingState cutsceneStreamingState5 = default;
			float num5 = default;
			int num6 = default;
			while (true)
			{
				CutsceneStreamingState cutsceneStreamingState4;
				float num3;
				int num4;
				switch (num)
				{
				default:
					if (CutsceneResourceScope.TryGetState((Cutscene)(cutscene), out *(CutsceneStreamingState*)((UIntPtr)(&cutsceneStreamingState2))))
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					cutsceneStreamingState4 = cutsceneStreamingState3;
					num3 = num2;
					num4 = -1;
					break;
				case 4:
					cutsceneStreamingState4 = cutsceneStreamingState3;
					num3 = num2;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 1:
					((CutsceneStreamingState)(cutsceneStreamingState5)).OnSampleCompleted((num5), (num6));
					return;
				case 0:
				{
					CutsceneStreamingState cutsceneStreamingState = cutsceneStreamingState2;
					if (!backwards)
					{
						num2 = time;
						cutsceneStreamingState3 = cutsceneStreamingState;
						num = 4;
					}
					else
					{
						num2 = time;
						cutsceneStreamingState3 = cutsceneStreamingState;
						num = 2;
					}
					continue;
				}
				}
				num6 = num4;
				num5 = num3;
				cutsceneStreamingState5 = cutsceneStreamingState4;
				num = 1;
			}
		}

		public unsafe static void WaitForPlaybackTime(Cutscene cutscene, float targetTime)
		{
			CutsceneStreamingState cutsceneStreamingState = default;
						goto __obf_state_919_default;
			__obf_state_919_default:
				if (CutsceneResourceScope.TryGetState((Cutscene)(cutscene), out *(CutsceneStreamingState*)((UIntPtr)(&cutsceneStreamingState))))
				{
					goto __obf_state_919_1;
				}
				return;
			__obf_state_919_0:
				((ETTask)(((CutsceneStreamingState)(cutsceneStreamingState)).WaitForPlaybackTimeAsync((targetTime)))).Coroutine();
				return;
			__obf_state_919_1:
				if (!((CutsceneStreamingState)(cutsceneStreamingState)).IsRangeReady((((Cutscene)(cutscene)).currentTime), (targetTime)))
				{
					goto __obf_state_919_0;
				}
				return;


		}

		public unsafe static bool DeferSeekUntilReady(Cutscene cutscene, float targetTime)
		{
			CutsceneStreamingState cutsceneStreamingState = default;
						goto __obf_state_920_default;
			__obf_state_920_1:
				if (((CutsceneStreamingState)(cutsceneStreamingState)).IsRangeReady((((Cutscene)(cutscene)).currentTime), (targetTime)))
				{
					goto IL_0077;
				}
				goto __obf_state_920_0;
			__obf_state_920_2:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_920_default:
				if (CutsceneResourceScope.TryGetState((Cutscene)(cutscene), out *(CutsceneStreamingState*)((UIntPtr)(&cutsceneStreamingState))))
				{
					goto __obf_state_920_1;
				}
				goto IL_0077;
			__obf_state_920_0:
				{
					((ETTask)(((CutsceneStreamingState)(cutsceneStreamingState)).SeekWhenReadyAsync((targetTime)))).Coroutine();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0077:
				goto __obf_state_920_2;


		}

		public unsafe static bool DeferPlayUntilReady(Cutscene cutscene, float startTime, float endTime, Cutscene.WrapMode wrapMode, Action<Cutscene.StopMode> callback, Cutscene.PlayingDirection playDirection, float sampleTime)
		{
			CutsceneStreamingState cutsceneStreamingState = default;
						goto __obf_state_921_default;
			__obf_state_921_1:
				if (!((CutsceneStreamingState)(cutsceneStreamingState)).IsRangeReady((1913848805), (sampleTime)))
				{
					goto __obf_state_921_2;
				}
				goto IL_0072;
			__obf_state_921_default:
				if (CutsceneResourceScope.TryGetState((Cutscene)(cutscene), out *(CutsceneStreamingState*)((UIntPtr)(&cutsceneStreamingState))))
				{
					goto __obf_state_921_1;
				}
				goto IL_0072;
			__obf_state_921_3:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_921_2:
				{
					((ETTask)(((CutsceneStreamingState)(cutsceneStreamingState)).PlayWhenReadyAsync((startTime), (endTime), (Cutscene.WrapMode)((int)wrapMode), (Action<Cutscene.StopMode>)(callback), (Cutscene.PlayingDirection)((int)playDirection), (sampleTime)))).Coroutine();
					return (byte)(1) != 0;
				}
			IL_0072:
				goto __obf_state_921_3;


		}

		public unsafe static bool DeferStopUntilEndReady(Cutscene cutscene, Cutscene.StopMode stopMode)
		{
			float num2 = default;
			CutsceneStreamingState cutsceneStreamingState = default;
						goto __obf_state_922_default;
			__obf_state_922_default:
				num2 = CutsceneResourceScope.GetTerminalTime((Cutscene)(cutscene), (((Cutscene)(cutscene)).playTimeMax));
				if (CutsceneResourceScope.TryGetState((Cutscene)(cutscene), out *(CutsceneStreamingState*)((UIntPtr)(&cutsceneStreamingState))))
				{
					goto __obf_state_922_3;
				}
				goto IL_007d;
			__obf_state_922_3:
				if (((CutsceneStreamingState)(cutsceneStreamingState)).IsRangeReady((((Cutscene)(cutscene)).currentTime), (num2)))
				{
					goto IL_007d;
				}
				goto __obf_state_922_0;
			__obf_state_922_1:
				return (byte)(0) != 0;
			__obf_state_922_0:
				{
					((ETTask)(((CutsceneStreamingState)(cutsceneStreamingState)).StopWhenReadyAsync((Cutscene.StopMode)((int)stopMode), (num2)))).Coroutine();
					return (byte)(1) != 0;
				}
			IL_007d:
				goto __obf_state_922_1;


		}

		public unsafe static bool DeferSkipAllUntilReady(Cutscene cutscene)
		{
			float num2 = default;
			CutsceneStreamingState cutsceneStreamingState = default;
						goto __obf_state_923_default;
			__obf_state_923_0:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_923_default:
				num2 = CutsceneResourceScope.GetTerminalTime((Cutscene)(cutscene), (((Cutscene)(cutscene)).length));
				if (CutsceneResourceScope.TryGetState((Cutscene)(cutscene), out *(CutsceneStreamingState*)((UIntPtr)(&cutsceneStreamingState))))
				{
					goto __obf_state_923_2;
				}
				goto IL_0076;
			__obf_state_923_2:
				if (((CutsceneStreamingState)(cutsceneStreamingState)).IsRangeReady((((Cutscene)(cutscene)).currentTime), (num2)))
				{
					goto IL_0076;
				}
				goto __obf_state_923_3;
			__obf_state_923_3:
				{
					((ETTask)(((CutsceneStreamingState)(cutsceneStreamingState)).SkipAllWhenReadyAsync((num2)))).Coroutine();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0076:
				goto __obf_state_923_0;


		}

		public static void Unbind(Cutscene cutscene)
		{
			CutsceneStreamingState value = default;
						goto __obf_state_924_default;
			__obf_state_924_0:
				if (!s_streamingStates.TryGetValue(cutscene, out value))
				{
					return;
				}
				goto __obf_state_924_1;
			__obf_state_924_default:
				if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_924_0;
				}
				return;
			__obf_state_924_1:
				((CutsceneStreamingState)(value)).Cancel();
				s_streamingStates.Remove(cutscene);
				return;


		}

		public unsafe static void EndPlayback(Cutscene cutscene)
		{
			int num = 0;
			CutsceneStreamingState cutsceneStreamingState = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CutsceneStreamingState)(cutsceneStreamingState)).EndPlayback();
					return;
				}
				if (CutsceneResourceScope.TryGetState((Cutscene)(cutscene), out *(CutsceneStreamingState*)((UIntPtr)(&cutsceneStreamingState))))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private static bool TryGetState(Cutscene cutscene, out CutsceneStreamingState state)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return s_streamingStates.TryGetValue(cutscene, out state);
				case 2:
					return (byte)(0) != 0;
				}
				state = null;
				num = ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null) ? 0 : 2);
			}
		}

		private static float GetTerminalTime(Cutscene cutscene, float endTime)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						break;
					}
					return 1913848805;
				case 1:
					return Mathf.Max((1913848805), (endTime - ((Cutscene)(cutscene)).cutsceneDeltaTime));
				}
				num = 1;
			}
		}

		private unsafe static bool BorrowBaselineResources(ALoader loader, CutsceneResourceManifest manifest)
		{
			switch (0)
			{
			default:
			{
				bool flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				HashSet<string>.Enumerator enumerator = ((CutsceneResourceManifest)(manifest)).BaselineResources.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num = 1;
									continue;
								}
								return flag;
							}
							break;
						}
						string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
						flag &= CutsceneResourceScope.TryBorrow((ALoader)(loader), (string)(text));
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

		private unsafe static bool BorrowSegmentResources(ALoader loader, CutsceneResourceSegment segment)
		{
			switch (0)
			{
			default:
			{
				bool flag = (byte)(1) != 0;
				HashSet<string>.Enumerator enumerator = ((CutsceneResourceSegment)(segment)).Resources.GetEnumerator();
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
								if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num = 0;
									continue;
								}
								return flag;
							}
							break;
						}
						string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
						flag &= CutsceneResourceScope.TryBorrow((ALoader)(loader), (string)(text));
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

		internal static bool TryBorrow(ALoader loader, string path)
		{
			int num;
			if (loader != null)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0066;
			IL_0066:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((AssetCache.GetCacheObject((string)(path)) == null) ? 4 : 1);
					continue;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					Log.Error((string)(ZString.Format((string)("[Story] Cutscene initial resource was not asynchronously preloaded: {0}"), (string)(path))));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return ((ALoader)(loader)).Load<object>((string)(path)) != null;
				}
				if (!string.IsNullOrEmpty(path))
				{
					num = 2;
					continue;
				}
				break;
			}
			goto IL_0066;
		}
	}
}
