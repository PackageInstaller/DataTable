namespace StoryFlowSequencer
{
	internal sealed class StoryFlowManagedVirtualCameraRegistry
	{
		private const string ManagedVirtualCameraNamePrefix = "StoryFlow VCam - ";

		private const string ManagedTargetGroupNamePrefix = "StoryFlow TargetGroup - ";

		private const string ManagedFixedPointNamePrefix = "StoryFlow SceneFixedPoint - ";

		private readonly Dictionary<StoryFlowClipIdentity, StoryFlowManagedCameraEntry> _entriesByKey = new Dictionary<StoryFlowClipIdentity, StoryFlowManagedCameraEntry>();

		private readonly List<StoryFlowClipIdentity> _scratchKeys = new List<StoryFlowClipIdentity>();

		private readonly List<GameObject> _scratchGameObjects = new List<GameObject>();

		private Transform _root;

		public int managedCameraCount => _entriesByKey.Count;

		public int activeCameraCount
		{
			get
			{
				switch (0)
				{
				default:
				{
					int num = 0;
					Dictionary<StoryFlowClipIdentity, StoryFlowManagedCameraEntry>.Enumerator enumerator = _entriesByKey.GetEnumerator();
					try
					{
						StoryFlowManagedCameraEntry value = default;
						while (true)
						{
							int num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 4:
									if ((UnityEngine.Object)(value.virtualCamera) != (UnityEngine.Object)(null))
									{
										num2 = 2;
										continue;
									}
									break;
								case 0:
									num += 1;
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num2 = 3;
										continue;
									}
									return num;
								default:
									value = enumerator.Current.Value;
									if (value != null)
									{
										num2 = 4;
										continue;
									}
									break;
								case 2:
									if (((CinemachineVirtualCameraBase)(value.virtualCamera)).Priority > 0)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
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
		}

		public void SetRoot(Transform root)
		{
			_root = root;
		}

		public bool TryGetEntry(StoryFlowClipIdentity key, out StoryFlowManagedCameraEntry entry)
		{
						goto __obf_state_158_default;
			__obf_state_158_default:
				if (_entriesByKey.TryGetValue(key, out entry))
				{
					goto __obf_state_158_4;
				}
				goto IL_0033;
			__obf_state_158_2:
				return (byte)(1) != 0;
			__obf_state_158_4:
				if (entry != null)
				{
					goto __obf_state_158_0;
				}
				goto IL_0033;
			__obf_state_158_0:
				if ((UnityEngine.Object)(entry.virtualCamera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_158_2;
				}
				goto IL_0033;
			__obf_state_158_1:
				{
					entry = null;
					return (byte)(0) != 0;
				}
			IL_0033:
				goto __obf_state_158_1;


		}

		public void CreateDebugEntrySnapshots(List<StoryFlowManagedCameraDebugSnapshot> results)
		{
			switch (0)
			{
			default:
			{
				Dictionary<StoryFlowClipIdentity, StoryFlowManagedCameraEntry>.Enumerator enumerator = _entriesByKey.GetEnumerator();
				try
				{
					List<StoryFlowManagedCameraDebugSnapshot> list5 = default;
					object obj10 = default;
					object obj12 = default;
					int num12 = default;
					int num14 = default;
					int num16 = default;
					object obj14 = default;
					float num18 = default;
					int num20 = default;
					StoryFlowManagedCameraEntry value = default;
					List<StoryFlowManagedCameraDebugSnapshot> list7 = default;
					object obj16 = default;
					object obj18 = default;
					int num23 = default;
					int num25 = default;
					List<StoryFlowManagedCameraDebugSnapshot> list22 = default;
					object obj50 = default;
					object obj52 = default;
					int num65 = default;
					int num67 = default;
					int num69 = default;
					object obj54 = default;
					float num71 = default;
					int num73 = default;
					int num75 = default;
					int num56 = default;
					int num54 = default;
					int num52 = default;
					float num50 = default;
					object obj39 = default;
					int num48 = default;
					int num46 = default;
					int num44 = default;
					object obj37 = default;
					object obj35 = default;
					List<StoryFlowManagedCameraDebugSnapshot> list17 = default;
					List<StoryFlowManagedCameraDebugSnapshot> list10 = default;
					object obj21 = default;
					object obj23 = default;
					int num28 = default;
					int num30 = default;
					int num32 = default;
					List<StoryFlowManagedCameraDebugSnapshot> list12 = default;
					object obj26 = default;
					object obj28 = default;
					int num34 = default;
					int num36 = default;
					int num38 = default;
					StoryFlowCameraPlayableGraphRuntime graphRuntime = default;
					List<StoryFlowManagedCameraDebugSnapshot> list15 = default;
					object obj33 = default;
					object obj32 = default;
					int num42 = default;
					int num41 = default;
					int num40 = default;
					object obj31 = default;
					float num39 = default;
					bool flag = default;
					List<StoryFlowManagedCameraDebugSnapshot> list14 = default;
					object obj30 = default;
					object obj29 = default;
					List<StoryFlowManagedCameraDebugSnapshot> list19 = default;
					object obj42 = default;
					object obj44 = default;
					int num58 = default;
					int num60 = default;
					int num62 = default;
					object obj46 = default;
					object obj6 = default;
					int num8 = default;
					int num6 = default;
					int num4 = default;
					object obj4 = default;
					object obj2 = default;
					List<StoryFlowManagedCameraDebugSnapshot> list2 = default;
					List<StoryFlowManagedCameraDebugSnapshot> list3 = default;
					object obj8 = default;
					List<StoryFlowManagedCameraDebugSnapshot> list13 = default;
					object cameraName = default;
					object ownerName = default;
					int priority = default;
					int isActive = default;
					int hasAnimation = default;
					object animationClip = default;
					float sampleTime = default;
					int isGroupMode = default;
					int groupMemberCount = default;
					int groupFailedMemberCount = default;
					object fixedPointSceneAnchorName = default;
					UnityEngine.Object obj7 = default;
					int num10 = default;
					while (true)
					{
						int num = 15;
						while (true)
						{
							List<StoryFlowManagedCameraDebugSnapshot> list4;
							object obj9;
							object obj11;
							int num11;
							int num13;
							int num15;
							object obj13;
							float num17;
							int num19;
							int num21;
							List<StoryFlowManagedCameraDebugSnapshot> list6;
							object obj15;
							object obj17;
							int num22;
							int num24;
							int num26;
							List<StoryFlowManagedCameraDebugSnapshot> list9;
							object obj20;
							object obj22;
							int num27;
							int num29;
							int num31;
							object obj24;
							List<StoryFlowManagedCameraDebugSnapshot> list16;
							object obj34;
							object obj36;
							int num43;
							int num45;
							int num47;
							object obj38;
							float num49;
							int num51;
							int num53;
							int num55;
							object obj40;
							int num2;
							List<StoryFlowManagedCameraDebugSnapshot> list;
							object obj;
							object obj3;
							int num3;
							int num5;
							int num7;
							object obj5;
							float num9;
							List<StoryFlowManagedCameraDebugSnapshot> list8;
							object obj19;
							string text2;
							switch (num)
							{
							case 0:
								list4 = list5;
								obj9 = obj10;
								obj11 = obj12;
								num11 = num12;
								num13 = num14;
								num15 = num16;
								obj13 = obj14;
								num17 = num18;
								num19 = num20;
								num21 = value.targetGroup.m_Targets.Length;
								goto IL_0551;
							case 9:
								if (!(UnityEngine.Object)(value.virtualCamera) == (UnityEngine.Object)(null))
								{
									num = 21;
									continue;
								}
								break;
							case 20:
								list6 = list7;
								obj15 = obj16;
								obj17 = obj18;
								num22 = num23;
								num24 = num25;
								num26 = 0;
								goto IL_0463;
							case 11:
							{
								List<StoryFlowManagedCameraDebugSnapshot> list21 = list22;
								object obj49 = obj50;
								object obj51 = obj52;
								int num64 = num65;
								int num66 = num67;
								int num68 = num69;
								object obj53 = obj54;
								float num70 = num71;
								int num72 = num73;
								int num74 = num75;
								int lastGroupFailedMemberCount = value.lastGroupFailedMemberCount;
								if (!value.fixedPointSceneAnchorApplied)
								{
									num56 = lastGroupFailedMemberCount;
									num54 = num74;
									num52 = num72;
									num50 = num70;
									obj39 = obj53;
									num48 = num68;
									num46 = num66;
									num44 = num64;
									obj37 = obj51;
									obj35 = obj49;
									list17 = list21;
									num = 4;
								}
								else
								{
									num56 = lastGroupFailedMemberCount;
									num54 = num74;
									num52 = num72;
									num50 = num70;
									obj39 = obj53;
									num48 = num68;
									num46 = num66;
									num44 = num64;
									obj37 = obj51;
									obj35 = obj49;
									list17 = list21;
									num = 23;
								}
								continue;
							}
							case 8:
								list9 = list10;
								obj20 = obj21;
								obj22 = obj23;
								num27 = num28;
								num29 = num30;
								num31 = num32;
								obj24 = null;
								goto IL_04ab;
							case 6:
							{
								List<StoryFlowManagedCameraDebugSnapshot> list11 = list12;
								object obj25 = obj26;
								object obj27 = obj28;
								int num33 = num34;
								int num35 = num36;
								int num37 = num38;
								if (!(UnityEngine.Object)(graphRuntime) != (UnityEngine.Object)(null))
								{
									num32 = num37;
									num30 = num35;
									num28 = num33;
									obj23 = obj27;
									obj21 = obj25;
									list10 = list11;
									num = 8;
								}
								else
								{
									num32 = num37;
									num30 = num35;
									num28 = num33;
									obj23 = obj27;
									obj21 = obj25;
									list10 = list11;
									num = 16;
								}
								continue;
							}
							case 19:
								list4 = list5;
								obj9 = obj10;
								obj11 = obj12;
								num11 = num12;
								num13 = num14;
								num15 = num16;
								obj13 = obj14;
								num17 = num18;
								num19 = num20;
								num21 = 0;
								goto IL_0551;
							case 5:
							{
								List<StoryFlowManagedCameraDebugSnapshot> list23 = list15;
								object obj55 = obj33;
								object obj56 = obj32;
								int num76 = num42;
								int num77 = num41;
								int num78 = num40;
								object obj57 = obj31;
								float num79 = num39;
								bool flag3 = flag;
								if (!(UnityEngine.Object)(value.targetGroup) != (UnityEngine.Object)(null))
								{
									num20 = (flag3 ? 1 : 0);
									num18 = num79;
									obj14 = obj57;
									num16 = num78;
									num14 = num77;
									num12 = num76;
									obj12 = obj56;
									obj10 = obj55;
									list5 = list23;
									num = 19;
								}
								else
								{
									num20 = (flag3 ? 1 : 0);
									num18 = num79;
									obj14 = obj57;
									num16 = num78;
									num14 = num77;
									num12 = num76;
									obj12 = obj56;
									obj10 = obj55;
									list5 = list23;
									num = 0;
								}
								continue;
							}
							case 15:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 12;
								continue;
							case 18:
							{
								List<StoryFlowManagedCameraDebugSnapshot> list20 = list14;
								object obj47 = obj30;
								object obj48 = obj29;
								int num63 = ((CinemachineVirtualCameraBase)(value.virtualCamera)).Priority;
								bool flag2 = ((CinemachineVirtualCameraBase)(value.virtualCamera)).Priority > 0;
								if ((UnityEngine.Object)(graphRuntime) != (UnityEngine.Object)(null))
								{
									num25 = (flag2 ? 1 : 0);
									num23 = num63;
									obj18 = obj48;
									obj16 = obj47;
									list7 = list20;
									num = 13;
								}
								else
								{
									num25 = (flag2 ? 1 : 0);
									num23 = num63;
									obj18 = obj48;
									obj16 = obj47;
									list7 = list20;
									num = 20;
								}
								continue;
							}
							default:
								value = enumerator.Current.Value;
								if (value != null)
								{
									num = 9;
									continue;
								}
								break;
							case 23:
								list16 = list17;
								obj34 = obj35;
								obj36 = obj37;
								num43 = num44;
								num45 = num46;
								num47 = num48;
								obj38 = obj39;
								num49 = num50;
								num51 = num52;
								num53 = num54;
								num55 = num56;
								obj40 = value.lastFixedPointSceneAnchorName;
								goto IL_05b5;
							case 13:
								list6 = list7;
								obj15 = obj16;
								obj17 = obj18;
								num22 = num23;
								num24 = num25;
								num26 = (((StoryFlowCameraPlayableGraphRuntime)(graphRuntime)).hasAnimation ? 1 : 0);
								goto IL_0463;
							case 3:
							{
								List<StoryFlowManagedCameraDebugSnapshot> list18 = list19;
								object obj41 = obj42;
								object obj43 = obj44;
								int num57 = num58;
								int num59 = num60;
								int num61 = num62;
								object obj45 = obj46;
								if (!(UnityEngine.Object)(graphRuntime) != (UnityEngine.Object)(null))
								{
									obj6 = obj45;
									num8 = num61;
									num6 = num59;
									num4 = num57;
									obj4 = obj43;
									obj2 = obj41;
									list2 = list18;
									num = 22;
								}
								else
								{
									obj6 = obj45;
									num8 = num61;
									num6 = num59;
									num4 = num57;
									obj4 = obj43;
									obj2 = obj41;
									list2 = list18;
									num = 14;
								}
								continue;
							}
							case 7:
								num2 = 1;
								goto IL_03f7;
							case 4:
								list16 = list17;
								obj34 = obj35;
								obj36 = obj37;
								num43 = num44;
								num45 = num46;
								num47 = num48;
								obj38 = obj39;
								num49 = num50;
								num51 = num52;
								num53 = num54;
								num55 = num56;
								obj40 = null;
								goto IL_05b5;
							case 22:
								list = list2;
								obj = obj2;
								obj3 = obj4;
								num3 = num4;
								num5 = num6;
								num7 = num8;
								obj5 = obj6;
								num9 = 1913848805;
								goto IL_04f9;
							case 17:
								list8 = list3;
								obj19 = obj8;
								text2 = "<非 Object owner>";
								goto IL_0425;
							case 10:
								list13.Add(new StoryFlowManagedCameraDebugSnapshot((string)cameraName, (string)ownerName, priority, (byte)isActive != 0, (byte)hasAnimation != 0, (AnimationClip)animationClip, sampleTime, (byte)isGroupMode != 0, groupMemberCount, groupFailedMemberCount, (string)fixedPointSceneAnchorName, value.fixedPointSceneAnchorApplied));
								break;
							case 21:
								obj7 = value.owner as UnityEngine.Object;
								graphRuntime = value.graphRuntime;
								num = ((UnityEngine.Object)(value.targetGroup) != (UnityEngine.Object)(null) ? 7 : 2);
								continue;
							case 16:
								list9 = list10;
								obj20 = obj21;
								obj22 = obj23;
								num27 = num28;
								num29 = num30;
								num31 = num32;
								obj24 = ((StoryFlowCameraPlayableGraphRuntime)(graphRuntime)).currentAnimationClip;
								goto IL_04ab;
							case 1:
								list8 = list3;
								obj19 = obj8;
								text2 = ((UnityEngine.Object)(obj7)).name;
								goto IL_0425;
							case 24:
							{
								flag = (byte)num10 != 0;
								string text = ((CinemachineVirtualCameraBase)(value.virtualCamera)).Name;
								if (!(UnityEngine.Object)(obj7) != (UnityEngine.Object)(null))
								{
									obj8 = text;
									list3 = results;
									num = 17;
								}
								else
								{
									obj8 = text;
									list3 = results;
									num = 1;
								}
								continue;
							}
							case 14:
								list = list2;
								obj = obj2;
								obj3 = obj4;
								num3 = num4;
								num5 = num6;
								num7 = num8;
								obj5 = obj6;
								num9 = ((StoryFlowCameraPlayableGraphRuntime)(graphRuntime)).currentSampleTime;
								goto IL_04f9;
							case 2:
								{
									num2 = ((UnityEngine.Object)(value.fixedPointTransform) != (UnityEngine.Object)(null) ? 1 : 0);
									goto IL_03f7;
								}
								IL_0425:
								obj29 = text2;
								obj30 = obj19;
								list14 = list8;
								num = 18;
								continue;
								IL_04f9:
								num39 = num9;
								obj31 = obj5;
								num40 = num7;
								num41 = num5;
								num42 = num3;
								obj32 = obj3;
								obj33 = obj;
								list15 = list;
								num = 5;
								continue;
								IL_03f7:
								num10 = num2;
								num = 24;
								continue;
								IL_0463:
								num38 = num26;
								num36 = num24;
								num34 = num22;
								obj28 = obj17;
								obj26 = obj15;
								list12 = list6;
								num = 6;
								continue;
								IL_05b5:
								fixedPointSceneAnchorName = obj40;
								groupFailedMemberCount = num55;
								groupMemberCount = num53;
								isGroupMode = num51;
								sampleTime = num49;
								animationClip = obj38;
								hasAnimation = num47;
								isActive = num45;
								priority = num43;
								ownerName = obj36;
								cameraName = obj34;
								list13 = list16;
								num = 10;
								continue;
								IL_04ab:
								obj46 = obj24;
								num62 = num31;
								num60 = num29;
								num58 = num27;
								obj44 = obj22;
								obj42 = obj20;
								list19 = list9;
								num = 3;
								continue;
								IL_0551:
								num75 = num21;
								num73 = num19;
								num71 = num17;
								obj54 = obj13;
								num69 = num15;
								num67 = num13;
								num65 = num11;
								obj52 = obj11;
								obj50 = obj9;
								list22 = list4;
								num = 11;
								continue;
							}
							break;
						}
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

		public unsafe void ApplyStates(object owner, IList<StoryFlowCameraClipState> states)
		{
			if (states == null)
			{
				return;
			}
			StoryFlowCameraClipState storyFlowCameraClipState = default;
			int num2 = default;
						goto __obf_state_159_default;
			__obf_state_159_4:
				storyFlowCameraClipState = states[num2];
				if (((StoryFlowClipIdentity*)((nint)(&storyFlowCameraClipState.key)))->isValid)
				{
					goto __obf_state_159_3;
				}
				goto IL_0088;
			__obf_state_159_0:
				if (num2 >= states.Count)
				{
					return;
				}
				goto __obf_state_159_4;
			__obf_state_159_3:
				if (!(storyFlowCameraClipState.weight <= 1913848805))
				{
					goto __obf_state_159_1;
				}
				goto IL_0088;
			__obf_state_159_2:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0049;
			__obf_state_159_1:
				{
					StoryFlowManagedCameraEntry storyFlowManagedCameraEntry = ((StoryFlowManagedVirtualCameraRegistry)(this)).GetOrCreateEntry((owner), (storyFlowCameraClipState));
					((StoryFlowManagedVirtualCameraRegistry)(this)).ApplyState((owner), (StoryFlowManagedCameraEntry)(storyFlowManagedCameraEntry), (storyFlowCameraClipState));
					goto IL_0088;
				}
			__obf_state_159_default:
				{
					num2 = 0;
					goto IL_0049;
				}
			IL_0049:
				goto __obf_state_159_0;
			IL_0088:
				goto __obf_state_159_2;


		}

		public void DisableOwnerEntries(object owner)
		{
			switch (0)
			{
			default:
			{
				Dictionary<StoryFlowClipIdentity, StoryFlowManagedCameraEntry>.Enumerator enumerator = _entriesByKey.GetEnumerator();
				try
				{
					StoryFlowManagedCameraEntry value = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								value = enumerator.Current.Value;
								if (value != null)
								{
									num = 4;
									continue;
								}
								break;
							case 4:
								if (object.Equals(value.owner, owner))
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								if (!(UnityEngine.Object)(value.virtualCamera) == (UnityEngine.Object)(null))
								{
									num = 3;
									continue;
								}
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 3:
								((CinemachineVirtualCameraBase)(value.virtualCamera)).Priority = (0);
								break;
							}
							break;
						}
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

		public void ReleaseOwner(object owner)
		{
			switch (0)
			{
			default:
			{
				_scratchKeys.Clear();
				Dictionary<StoryFlowClipIdentity, StoryFlowManagedCameraEntry>.Enumerator enumerator = _entriesByKey.GetEnumerator();
				int num;
				try
				{
					KeyValuePair<StoryFlowClipIdentity, StoryFlowManagedCameraEntry> current = default;
					StoryFlowManagedCameraEntry value = default;
					while (true)
					{
						IL_0089:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_003d;
								}
								num = 0;
								continue;
							case 3:
								_scratchKeys.Add(current.Key);
								break;
							default:
								current = enumerator.Current;
								value = current.Value;
								if (value != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								if (object.Equals(value.owner, owner))
								{
									num = 3;
									continue;
								}
								break;
							}
							goto IL_0089;
							continue;
							end_IL_003d:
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
				num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						num = ((num2 < _scratchKeys.Count) ? 1 : 2);
						break;
					case 1:
						((StoryFlowManagedVirtualCameraRegistry)(this)).DestroyEntry((_scratchKeys[num2]));
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_0132;
					default:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0132;
					case 2:
						{
							_scratchKeys.Clear();
							return;
						}
						IL_0132:
						num = 3;
						break;
					}
				}
			}
			}
		}

		public bool HasActiveCameraEntries()
		{
			switch (0)
			{
			default:
			{
				Dictionary<StoryFlowClipIdentity, StoryFlowManagedCameraEntry>.Enumerator enumerator = _entriesByKey.GetEnumerator();
				try
				{
					StoryFlowManagedCameraEntry value = default;
					while (true)
					{
						IL_00ab:
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 4:
								if (((CinemachineVirtualCameraBase)(value.virtualCamera)).Priority > 0)
								{
									num = 1;
									continue;
								}
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0032;
								}
								num = 0;
								continue;
							default:
								value = enumerator.Current.Value;
								if (value != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								if ((UnityEngine.Object)(value.virtualCamera) != (UnityEngine.Object)(null))
								{
									num = 4;
									continue;
								}
								break;
							case 1:
								return (byte)(1) != 0;
							}
							goto IL_00ab;
							continue;
							end_IL_0032:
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

		public void PurgeUntrackedCameraChildren()
		{
			int num = 5;
			Transform transform = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					_scratchGameObjects.Add(((UnityEngine.Component)(transform)).gameObject);
					goto IL_0061;
				case 1:
					if (StoryFlowManagedVirtualCameraRegistry.IsManagedVirtualCameraObject((GameObject)(((UnityEngine.Component)(transform)).gameObject)))
					{
						num = 7;
						break;
					}
					goto IL_0061;
				case 9:
					num = ((num2 < _scratchGameObjects.Count) ? 8 : 6);
					break;
				case 3:
					_scratchGameObjects.Clear();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0059;
				case 4:
					transform = ((Transform)(_root)).GetChild((num3));
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0061;
				case 10:
					_entriesByKey.Clear();
					return;
				case 11:
					num = ((num3 >= ((Transform)(_root)).childCount) ? 2 : 4);
					break;
				case 8:
					StoryFlowManagedVirtualCameraRegistry.ClearCharacterAnchorRuntime((GameObject)(_scratchGameObjects[num2]));
					StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(_scratchGameObjects[num2]));
					num2 += 1;
					goto IL_0134;
				case 2:
					num2 = 0;
					goto IL_0134;
				case 0:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0059;
				default:
					num = ((UnityEngine.Object)(_root) == (UnityEngine.Object)(null) ? 10 : 3);
					break;
				case 6:
					{
						_scratchGameObjects.Clear();
						_entriesByKey.Clear();
						((StoryFlowManagedVirtualCameraRegistry)(this)).PurgeGroupRuntimeNodes();
						return;
					}
					IL_0059:
					num = 11;
					break;
					IL_0134:
					num = 9;
					break;
					IL_0061:
					num = 0;
					break;
				}
			}
		}

		private void PurgeGroupRuntimeNodes()
		{
			int num = 4;
			int num3 = default;
			Transform transform = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00b3;
				case 10:
					_scratchGameObjects.Clear();
					num3 = 0;
					goto IL_00b3;
				case 7:
					if (!((UnityEngine.Object)(transform)).name.StartsWith("StoryFlow TargetGroup - ", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
					{
						num = 9;
						break;
					}
					goto IL_0115;
				case 11:
					num = ((num2 >= _scratchGameObjects.Count) ? 2 : 3);
					break;
				default:
					if ((UnityEngine.Object)(_root) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 10;
					break;
				case 0:
					num2 = 0;
					goto IL_00a8;
				case 9:
					if (((UnityEngine.Object)(transform)).name.StartsWith("StoryFlow SceneFixedPoint - ", (StringComparison)(4)))
					{
						goto IL_0115;
					}
					goto IL_019f;
				case 5:
					_scratchGameObjects.Add(((UnityEngine.Component)(transform)).gameObject);
					goto IL_019f;
				case 1:
					transform = ((Transform)(_root)).GetChild((num3));
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_019f;
				case 8:
					num = ((num3 < ((Transform)(_root)).childCount) ? 1 : 0);
					break;
				case 3:
					StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(_scratchGameObjects[num2]));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00a8;
				case 2:
					{
						_scratchGameObjects.Clear();
						return;
					}
					IL_00b3:
					num = 8;
					break;
					IL_019f:
					num = 6;
					break;
					IL_00a8:
					num = 11;
					break;
					IL_0115:
					num = 5;
					break;
				}
			}
		}

		public void DestroyAll()
		{
			switch (0)
			{
			default:
			{
				_scratchKeys.Clear();
				Dictionary<StoryFlowClipIdentity, StoryFlowManagedCameraEntry>.KeyCollection.Enumerator enumerator = _entriesByKey.Keys.GetEnumerator();
				int num;
				try
				{
					while (true)
					{
						IL_005b:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_003e;
								}
								num = 0;
								continue;
							}
							StoryFlowClipIdentity current = enumerator.Current;
							_scratchKeys.Add(current);
							goto IL_005b;
							continue;
							end_IL_003e:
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
				num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						((StoryFlowManagedVirtualCameraRegistry)(this)).DestroyEntry((_scratchKeys[num2]));
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_00d9;
					default:
						num2 = 0;
						goto IL_00d9;
					case 3:
						num = ((num2 >= _scratchKeys.Count) ? 1 : 2);
						break;
					case 1:
						{
							_scratchKeys.Clear();
							_entriesByKey.Clear();
							return;
						}
						IL_00d9:
						num = 3;
						break;
					}
				}
			}
			}
		}

		private StoryFlowManagedCameraEntry GetOrCreateEntry(object owner, StoryFlowCameraClipState state)
		{
			int num = 0;
			GameObject gameObject = default;
			StoryFlowManagedCameraEntry storyFlowManagedCameraEntry = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!_entriesByKey.TryGetValue(state.key, out storyFlowManagedCameraEntry) || storyFlowManagedCameraEntry == null) ? 2 : 1);
					break;
				case 1:
					storyFlowManagedCameraEntry.owner = owner;
					return storyFlowManagedCameraEntry;
				case 3:
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(_root), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0024;
				case 2:
					gameObject = new GameObject(StoryFlowManagedVirtualCameraRegistry.CreateCameraName((state)));
					if ((UnityEngine.Object)(_root) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0024;
				case 4:
					{
						CinemachineVirtualCamera virtualCamera = ((GameObject)(gameObject)).AddComponent<CinemachineVirtualCamera>();
						StoryFlowCameraPlayableGraphRuntime graphRuntime = ((GameObject)(gameObject)).AddComponent<StoryFlowCameraPlayableGraphRuntime>();
						StoryFlowCharacterAnchorCameraRuntime characterAnchorRuntime = ((GameObject)(gameObject)).AddComponent<StoryFlowCharacterAnchorCameraRuntime>();
						storyFlowManagedCameraEntry = new StoryFlowManagedCameraEntry
						{
							owner = owner,
							key = state.key,
							gameObject = gameObject,
							virtualCamera = virtualCamera,
							graphRuntime = graphRuntime,
							characterAnchorRuntime = characterAnchorRuntime
						};
						_entriesByKey[state.key] = storyFlowManagedCameraEntry;
						return storyFlowManagedCameraEntry;
					}
					IL_0024:
					num = 4;
					break;
				}
			}
		}

		private unsafe void ApplyState(object owner, StoryFlowManagedCameraEntry entry, StoryFlowCameraClipState state)
		{
			if (entry == null)
			{
				return;
			}
			int num = 10;
			StoryFlowCharacterAnchorCameraData storyFlowCharacterAnchorCameraData2 = default;
			StoryFlowCharacterAnchorCameraData storyFlowCharacterAnchorCameraData = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					if (state.kind == (StoryFlowCameraClipKind)3)
					{
						num = 4;
						break;
					}
					return;
				case 20:
					StoryFlowManagedVirtualCameraRegistry.ApplyPoseState((StoryFlowManagedCameraEntry)(entry), (state));
					return;
				case 7:
					((StoryFlowManagedVirtualCameraRegistry)(this)).EnsureMoveBaseCamera((StoryFlowManagedCameraEntry)(entry));
					storyFlowCharacterAnchorCameraData2 = storyFlowCharacterAnchorCameraData;
					StoryFlowManagedVirtualCameraRegistry.ApplyOffsetSet(ref *(StoryFlowCharacterAnchorCameraData*)((UIntPtr)(&storyFlowCharacterAnchorCameraData2)), in *(StoryFlowCameraOffsetSet*)((UIntPtr)(&storyFlowCharacterAnchorCameraData.move.baseOffsets)));
					StoryFlowManagedVirtualCameraRegistry.ApplyOffsetSet(ref *(StoryFlowCharacterAnchorCameraData*)((UIntPtr)(&storyFlowCharacterAnchorCameraData)), in *(StoryFlowCameraOffsetSet*)((UIntPtr)(&storyFlowCharacterAnchorCameraData.move.toOffsets)));
					if ((UnityEngine.Object)(entry.moveBaseAnchorRuntime) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_01be;
				case 3:
					((StoryFlowCharacterAnchorCameraRuntime)(entry.characterAnchorRuntime)).SetCharacterAnchorCamera((CinemachineVirtualCamera)(entry.virtualCamera), (state.characterAnchorData));
					return;
				case 6:
					((StoryFlowCameraPlayableGraphRuntime)(entry.graphRuntime)).SetAnimation((AnimationClip)(state.animationClip), (state.sampleTime));
					return;
				case 1:
					if ((UnityEngine.Object)(entry.characterAnchorRuntime) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_0200;
				case 0:
					StoryFlowManagedVirtualCameraRegistry.ClearMoveBaseCamera((StoryFlowManagedCameraEntry)(entry));
					goto IL_01be;
				case 5:
					((StoryFlowCharacterAnchorCameraRuntime)(entry.characterAnchorRuntime)).SetCharacterAnchorCamera((CinemachineVirtualCamera)(entry.virtualCamera), (storyFlowCharacterAnchorCameraData));
					return;
				case 11:
					if (!(UnityEngine.Object)(entry.graphRuntime) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 12:
					StoryFlowManagedVirtualCameraRegistry.ApplyPoseState((StoryFlowManagedCameraEntry)(entry), (state));
					if (!(UnityEngine.Object)(entry.characterAnchorRuntime) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 14:
					((StoryFlowCharacterAnchorCameraRuntime)(entry.characterAnchorRuntime)).ClearCharacterAnchorCamera();
					goto IL_0200;
				case 13:
					((StoryFlowCameraPlayableGraphRuntime)(entry.graphRuntime)).ClearAnimation();
					goto IL_03b8;
				case 4:
					if ((UnityEngine.Object)(entry.graphRuntime) != (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_03b8;
				default:
					if ((UnityEngine.Object)(entry.virtualCamera) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 17;
					break;
				case 19:
					num = ((state.kind == (StoryFlowCameraClipKind)2) ? 1 : 18);
					break;
				case 2:
					((StoryFlowCharacterAnchorCameraRuntime)(entry.moveBaseAnchorRuntime)).SetCharacterAnchorCamera((CinemachineVirtualCamera)(entry.moveBaseVirtualCamera), (storyFlowCharacterAnchorCameraData2));
					goto IL_01be;
				case 17:
				{
					((Behaviour)(entry.virtualCamera)).enabled = (((byte)(1))) != 0;
					((CinemachineVirtualCameraBase)(entry.virtualCamera)).Priority = (StoryFlowCameraPriorityUtility.CalculatePriority((state)));
					LensSettings lens = entry.virtualCamera.m_Lens;
					lens.NearClipPlane = Mathf.Max((755033775), (state.nearClipPlane));
					lens.FarClipPlane = state.farClipPlane;
					entry.virtualCamera.m_Lens = lens;
					num = ((state.kind == StoryFlowCameraClipKind.Fixed) ? 12 : 15);
					break;
				}
				case 16:
					if ((UnityEngine.Object)(state.animationClip) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					return;
				case 15:
					num = ((state.kind != (StoryFlowCameraClipKind)ExprUtility.Xor((-2097817526), (-2097817525))) ? 19 : 20);
					break;
				case 8:
					storyFlowCharacterAnchorCameraData = ((StoryFlowManagedVirtualCameraRegistry)(this)).ResolveCharacterAnchorData((owner), (StoryFlowManagedCameraEntry)(entry), (state.characterAnchorData));
					num = ((!storyFlowCharacterAnchorCameraData.move.enabled) ? 0 : 7);
					break;
				case 9:
					{
						if ((UnityEngine.Object)(entry.characterAnchorRuntime) != (UnityEngine.Object)(null))
						{
							num = 8;
							break;
						}
						return;
					}
					IL_01be:
					num = 5;
					break;
					IL_0200:
					num = 16;
					break;
					IL_03b8:
					num = 9;
					break;
				}
			}
		}

		private void EnsureMoveBaseCamera(StoryFlowManagedCameraEntry entry)
		{
			GameObject gameObject = default;
						goto __obf_state_160_default;
			__obf_state_160_default:
				if ((UnityEngine.Object)(entry.moveBaseVirtualCamera) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_160_3;
			__obf_state_160_3:
				gameObject = new GameObject(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow MoveBase - "), (string)(((CinemachineVirtualCameraBase)(entry.virtualCamera)).Name)));
				if ((UnityEngine.Object)(_root) != (UnityEngine.Object)(null))
				{
					goto __obf_state_160_0;
				}
				goto IL_0027;
			__obf_state_160_0:
				((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(_root), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_0027;
			__obf_state_160_1:
				{
					entry.moveBaseVirtualCamera = ((GameObject)(gameObject)).AddComponent<CinemachineVirtualCamera>();
					entry.moveBaseAnchorRuntime = ((GameObject)(gameObject)).AddComponent<StoryFlowCharacterAnchorCameraRuntime>();
					((CinemachineVirtualCameraBase)(entry.moveBaseVirtualCamera)).Priority = (0);
					return;
				}
			IL_0027:
				goto __obf_state_160_1;


		}

		private static void ClearMoveBaseCamera(StoryFlowManagedCameraEntry entry)
		{
						goto __obf_state_161_default;
			__obf_state_161_default:
				if ((UnityEngine.Object)(entry.moveBaseVirtualCamera) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_161_2;
			__obf_state_161_3:
				((StoryFlowCharacterAnchorCameraRuntime)(entry.moveBaseAnchorRuntime)).ClearCharacterAnchorCamera();
				goto IL_0056;
			__obf_state_161_2:
				if ((UnityEngine.Object)(entry.moveBaseAnchorRuntime) != (UnityEngine.Object)(null))
				{
					goto __obf_state_161_3;
				}
				goto IL_0056;
			__obf_state_161_0:
				{
					StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(((UnityEngine.Component)(entry.moveBaseVirtualCamera)).gameObject));
					entry.moveBaseVirtualCamera = null;
					entry.moveBaseAnchorRuntime = null;
					return;
				}
			IL_0056:
				goto __obf_state_161_0;


		}

		private static void ApplyOffsetSet(ref StoryFlowCharacterAnchorCameraData data, in StoryFlowCameraOffsetSet offsets)
		{
			data.fovOffset = offsets.fovOffset;
			data.dutchOffset = offsets.dutchOffset;
			data.screenXOffset = offsets.screenXOffset;
			data.screenYOffset = offsets.screenYOffset;
			data.circleAngleOffset = offsets.circleAngleOffset;
			data.pitchOffset = offsets.pitchOffset;
			data.distanceOffset = offsets.distanceOffset;
			data.cameraPositionOffset = offsets.cameraPositionOffset;
			data.blendHint = offsets.blendHint;
		}

		public bool TryGetMoveBaseVirtualCamera(StoryFlowClipIdentity key, out CinemachineVirtualCamera virtualCamera)
		{
			int num = 4;
			StoryFlowManagedCameraEntry value = default;
			while (true)
			{
				switch (num)
				{
				default:
					virtualCamera = null;
					num = ((_entriesByKey.TryGetValue(key, out value) && value != null) ? 0 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					num = ((!(UnityEngine.Object)(value.moveBaseVirtualCamera) == (UnityEngine.Object)(null)) ? 3 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					virtualCamera = value.moveBaseVirtualCamera;
					return (byte)(1) != 0;
				}
			}
		}

		private StoryFlowCharacterAnchorCameraData ResolveCharacterAnchorData(object owner, StoryFlowManagedCameraEntry entry, StoryFlowCharacterAnchorCameraData data)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					data.follow = ((StoryFlowManagedVirtualCameraRegistry)(this)).ResolveSceneFixedPointTarget((StoryFlowManagedCameraEntry)(entry), (data.followFixedPoint));
					break;
				default:
					num = ((data.lookAtTargetMode != (StoryFlowCameraTargetMode)(1)) ? 4 : 2);
					continue;
				case 2:
					data.lookAt = ((StoryFlowManagedVirtualCameraRegistry)(this)).ResolveAnchorGroupTarget((owner), (StoryFlowManagedCameraEntry)(entry), (data.lookAtGroupMembers));
					goto IL_0090;
				case 5:
					num = ((data.followTargetMode != (StoryFlowCameraTargetMode)2) ? 1 : 0);
					continue;
				case 1:
					StoryFlowManagedVirtualCameraRegistry.DestroyGroupFixedPointNode((StoryFlowManagedCameraEntry)(entry));
					data.follow = StoryFlowManagedVirtualCameraRegistry.ResolveAnchor((owner), (data.followAnchor));
					break;
				case 4:
					{
						StoryFlowManagedVirtualCameraRegistry.DestroyGroupTargetNode((StoryFlowManagedCameraEntry)(entry));
						data.lookAt = StoryFlowManagedVirtualCameraRegistry.ResolveAnchor((owner), (data.lookAtAnchor));
						goto IL_0090;
					}
					IL_0090:
					num = 5;
					continue;
				}
				break;
			}
			return data;
		}

		private unsafe Transform ResolveAnchorGroupTarget(object owner, StoryFlowManagedCameraEntry entry, StoryFlowCameraAnchorData[] members)
		{
			int num = 5;
			GameObject gameObject2 = default;
			Transform transform = default;
			GameObject gameObject = default;
			object obj4 = default;
			object obj3 = default;
			int num2 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				string text;
				switch (num)
				{
				case 3:
					entry.lastGroupFailedMemberCount += 1;
					goto IL_0347;
				case 16:
					if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_018c;
				case 19:
					num = ((!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null)) ? 17 : 3);
					break;
				case 13:
					if (entry.targetGroup.m_Targets.Length != 0)
					{
						num = 9;
						break;
					}
					return null;
				case 4:
					gameObject = new GameObject(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(obj4), (string)(obj3)));
					if ((UnityEngine.Object)(_root) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_021e;
				case 17:
					((CinemachineTargetGroup)(entry.targetGroup)).AddMember((Transform)(transform), (1908845755), (1913848805));
					goto IL_0347;
				case 14:
					if (num2 < members.Length)
					{
						num = 6;
						break;
					}
					goto IL_030b;
				case 2:
					if (StoryFlowCharacterManager.TryResolveActorBySlotIdSafe((members[num2].slotId), out *(GameObject*)((UIntPtr)(&gameObject2))))
					{
						num = 16;
						break;
					}
					goto IL_018c;
				case 11:
					if (!(UnityEngine.Object)(entry.virtualCamera) != (UnityEngine.Object)(null))
					{
						obj2 = "StoryFlow TargetGroup - ";
						num = 15;
					}
					else
					{
						obj2 = "StoryFlow TargetGroup - ";
						num = 7;
					}
					break;
				case 18:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a4;
				case 10:
					entry.targetGroup.m_Targets = new CinemachineTargetGroup.Target[0];
					entry.lastGroupFailedMemberCount = 0;
					if (members != null)
					{
						num = 18;
						break;
					}
					goto IL_030b;
				case 1:
					entry.targetGroup = ((GameObject)(gameObject)).AddComponent<CinemachineTargetGroup>();
					goto IL_0161;
				case 0:
					transform = ((GameObject)(gameObject2)).transform;
					goto IL_018c;
				default:
					if ((UnityEngine.Object)(entry.targetGroup) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0161;
				case 6:
					transform = StoryFlowManagedVirtualCameraRegistry.ResolveAnchor((owner), (members[num2]));
					if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_018c;
				case 9:
					((CinemachineTargetGroup)(entry.targetGroup)).DoUpdate();
					return ((UnityEngine.Component)(entry.targetGroup)).transform;
				case 8:
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(_root), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_021e;
				case 7:
					obj = obj2;
					text = ((CinemachineVirtualCameraBase)(entry.virtualCamera)).Name;
					goto IL_0378;
				case 12:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01a4;
				case 15:
					{
						obj = obj2;
						text = "VCam";
						goto IL_0378;
					}
					IL_0378:
					obj3 = text;
					obj4 = obj;
					num = 4;
					break;
					IL_021e:
					num = 1;
					break;
					IL_0161:
					num = 10;
					break;
					IL_01a4:
					num = 14;
					break;
					IL_0347:
					num = 12;
					break;
					IL_030b:
					num = 13;
					break;
					IL_018c:
					num = 19;
					break;
				}
			}
		}

		private unsafe Transform ResolveSceneFixedPointTarget(StoryFlowManagedCameraEntry entry, StoryFlowCameraFixedPointData fixedPoint)
		{
			int num = 5;
			StoryFlowManagedCameraEntry storyFlowManagedCameraEntry2 = default;
			GameObject gameObject = default;
			object obj2 = default;
			StoryFlowSceneManager storyFlowSceneManager = default;
			Vector3 vector = default;
			Quaternion quaternion = default;
			object obj3 = default;
			object obj4 = default;
			StoryFlowManagedCameraEntry storyFlowManagedCameraEntry = default;
			object lastFixedPointSceneAnchorName = default;
			while (true)
			{
				StoryFlowManagedCameraEntry storyFlowManagedCameraEntry3;
				object obj5;
				object obj;
				string text;
				switch (num)
				{
				case 3:
					storyFlowManagedCameraEntry3 = storyFlowManagedCameraEntry2;
					obj5 = null;
					goto IL_01e8;
				case 9:
					entry.fixedPointTransform = ((GameObject)(gameObject)).transform;
					goto IL_003f;
				case 6:
					obj = obj2;
					text = "VCam";
					goto IL_01bc;
				case 4:
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(_root), (((byte)(0))) != 0);
					goto IL_0048;
				case 7:
					if (!(UnityEngine.Object)(entry.virtualCamera) != (UnityEngine.Object)(null))
					{
						obj2 = "StoryFlow SceneFixedPoint - ";
						num = 6;
					}
					else
					{
						obj2 = "StoryFlow SceneFixedPoint - ";
						num = 10;
					}
					break;
				case 8:
					storyFlowManagedCameraEntry3 = storyFlowManagedCameraEntry2;
					obj5 = ((StoryFlowSceneManager)(storyFlowSceneManager)).currentSceneAnchorName;
					goto IL_01e8;
				case 2:
					entry.fixedPointSceneAnchorApplied = StoryFlowSceneManager.TryTransformByCurrentSceneAnchor((fixedPoint.localPosition), (Quaternion.Euler((fixedPoint.localRotationEuler))), out *(Vector3*)((UIntPtr)(&vector)), out *(Quaternion*)((UIntPtr)(&quaternion)));
					storyFlowSceneManager = StoryFlowSingletonManagerBase<StoryFlowSceneManager>.current;
					if (!(UnityEngine.Object)(storyFlowSceneManager) != (UnityEngine.Object)(null))
					{
						storyFlowManagedCameraEntry2 = entry;
						num = 3;
					}
					else
					{
						storyFlowManagedCameraEntry2 = entry;
						num = 8;
					}
					break;
				default:
					if ((UnityEngine.Object)(entry.fixedPointTransform) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_003f;
				case 0:
					gameObject = new GameObject(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(obj3), (string)(obj4)));
					if ((UnityEngine.Object)(_root) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0048;
				case 10:
					obj = obj2;
					text = ((CinemachineVirtualCameraBase)(entry.virtualCamera)).Name;
					goto IL_01bc;
				case 1:
					{
						storyFlowManagedCameraEntry.lastFixedPointSceneAnchorName = (string)lastFixedPointSceneAnchorName;
						((Transform)(entry.fixedPointTransform)).SetPositionAndRotation((vector), (quaternion));
						return entry.fixedPointTransform;
					}
					IL_01bc:
					obj4 = text;
					obj3 = obj;
					num = 0;
					break;
					IL_003f:
					num = 2;
					break;
					IL_01e8:
					lastFixedPointSceneAnchorName = obj5;
					storyFlowManagedCameraEntry = storyFlowManagedCameraEntry3;
					num = 1;
					break;
					IL_0048:
					num = 9;
					break;
				}
			}
		}

		private static Transform ResolveAnchor(object owner, StoryFlowCameraAnchorData anchor)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return anchor.target;
				default:
					num = ((anchor.source == (StoryFlowCameraAnchorSource)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 2);
					break;
				case 2:
					if (anchor.source == (StoryFlowCameraAnchorSource)2)
					{
						num = 3;
						break;
					}
					goto IL_0026;
				case 4:
					if (anchor.slotId == 0)
					{
						return null;
					}
					num = 5;
					break;
				case 3:
					if (!string.IsNullOrEmpty(anchor.anchorName))
					{
						num = 4;
						break;
					}
					goto IL_0026;
				case 5:
					{
						return ((StoryFlowCharacterManager)(StoryFlowCharacterManager.EnsureInstance())).ResolveAnchorBySlotId((anchor.slotId), (string)(anchor.anchorName), (anchor.localOffset), (owner), (StoryFlowCameraAnchorResolveMode)((int)anchor.resolveMode));
					}
					IL_0026:
					return null;
				}
			}
		}

		private void DestroyEntry(StoryFlowClipIdentity key)
		{
			int num = 3;
			StoryFlowManagedCameraEntry value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					StoryFlowManagedVirtualCameraRegistry.DestroyGroupRuntimeNodes((StoryFlowManagedCameraEntry)(value));
					return;
				default:
					if (!_entriesByKey.TryGetValue(key, out value))
					{
						return;
					}
					num = 5;
					continue;
				case 0:
					if ((UnityEngine.Object)(value.gameObject) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					goto IL_0067;
				case 5:
					_entriesByKey.Remove(key);
					if (value != null)
					{
						num = 0;
						continue;
					}
					goto IL_0067;
				case 1:
					((StoryFlowCharacterAnchorCameraRuntime)(value.characterAnchorRuntime)).ClearCharacterAnchorCamera();
					break;
				case 4:
					StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(value.gameObject));
					goto IL_0067;
				case 6:
					{
						if ((UnityEngine.Object)(value.characterAnchorRuntime) != (UnityEngine.Object)(null))
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0067:
					if (value != null)
					{
						num = 2;
						continue;
					}
					return;
				}
				num = 4;
			}
		}

		private static void DestroyGroupRuntimeNodes(StoryFlowManagedCameraEntry entry)
		{
			StoryFlowManagedVirtualCameraRegistry.DestroyGroupTargetNode((StoryFlowManagedCameraEntry)(entry));
			StoryFlowManagedVirtualCameraRegistry.DestroyGroupFixedPointNode((StoryFlowManagedCameraEntry)(entry));
		}

		private static void DestroyGroupTargetNode(StoryFlowManagedCameraEntry entry)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(entry.targetGroup) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(((UnityEngine.Component)(entry.targetGroup)).gameObject));
					entry.targetGroup = null;
					return;
				}
				num = 1;
			}
		}

		private static void DestroyGroupFixedPointNode(StoryFlowManagedCameraEntry entry)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(entry.fixedPointTransform) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(((UnityEngine.Component)(entry.fixedPointTransform)).gameObject));
					entry.fixedPointTransform = null;
					entry.fixedPointSceneAnchorApplied = (byte)(0) != 0;
					return;
				}
				num = 0;
			}
		}

		private static void ClearCharacterAnchorRuntime(GameObject gameObject)
		{
			int num = 0;
			StoryFlowCharacterAnchorCameraRuntime storyFlowCharacterAnchorCameraRuntime = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = ((GameObject)(gameObject)).GetComponent<StoryFlowCharacterAnchorCameraRuntime>();
					goto IL_0075;
				default:
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					obj2 = null;
					goto IL_0075;
				case 1:
					storyFlowCharacterAnchorCameraRuntime = (StoryFlowCharacterAnchorCameraRuntime)obj;
					if ((UnityEngine.Object)(storyFlowCharacterAnchorCameraRuntime) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 3:
					{
						((StoryFlowCharacterAnchorCameraRuntime)(storyFlowCharacterAnchorCameraRuntime)).ClearCharacterAnchorCamera();
						return;
					}
					IL_0075:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}

		private static bool IsManagedVirtualCameraObject(GameObject gameObject)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_008e;
				case 5:
					return (UnityEngine.Object)(((GameObject)(gameObject)).GetComponent<StoryFlowCharacterAnchorCameraRuntime>()) != (UnityEngine.Object)(null);
				case 0:
					num = ((!(UnityEngine.Object)(((GameObject)(gameObject)).GetComponent<StoryFlowCameraPlayableGraphRuntime>()) != (UnityEngine.Object)(null)) ? 5 : 1);
					break;
				case 4:
					if ((UnityEngine.Object)(((GameObject)(gameObject)).GetComponent<CinemachineVirtualCamera>()) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_008e;
				case 1:
					return (byte)(1) != 0;
				case 6:
					if (((UnityEngine.Object)(gameObject)).name.StartsWith("StoryFlow VCam - ", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
					{
						num = 4;
						break;
					}
					goto IL_008e;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_008e:
					num = 2;
					break;
				}
			}
		}

		private static void ApplyPoseState(StoryFlowManagedCameraEntry entry, StoryFlowCameraClipState state)
		{
						goto __obf_state_162_default;
			__obf_state_162_1:
				((StoryFlowCameraPlayableGraphRuntime)(entry.graphRuntime)).ClearAnimation();
				goto IL_0022;
			__obf_state_162_default:
				if ((UnityEngine.Object)(entry.graphRuntime) != (UnityEngine.Object)(null))
				{
					goto __obf_state_162_1;
				}
				goto IL_0022;
			__obf_state_162_2:
				if ((UnityEngine.Object)(entry.characterAnchorRuntime) != (UnityEngine.Object)(null))
				{
					goto __obf_state_162_0;
				}
				goto IL_004c;
			__obf_state_162_0:
				((StoryFlowCharacterAnchorCameraRuntime)(entry.characterAnchorRuntime)).ClearCharacterAnchorCamera();
				goto IL_004c;
			__obf_state_162_4:
				{
					((CinemachineVirtualCameraBase)(entry.virtualCamera)).Follow = (Transform)(null);
					((CinemachineVirtualCameraBase)(entry.virtualCamera)).LookAt = (Transform)(null);
					(state.fixedPose).ApplyTo((CinemachineVirtualCamera)(entry.virtualCamera));
					return;
				}
			IL_004c:
				goto __obf_state_162_4;
			IL_0022:
				goto __obf_state_162_2;


		}

		private static string CreateCameraName(StoryFlowCameraClipState state)
		{
			return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow VCam - "), (StoryFlowCameraClipKind)((int)state.kind));
		}
	}
}
