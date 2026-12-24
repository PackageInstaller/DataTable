namespace VGame.FunctionView
{
	internal struct StageAnimatorSnapshot
	{
		private bool _valid;

		private int[] _stateHashes;

		private int[] _shortHashes;

		private float[] _normalizedTimes;

		private AnimatorControllerParameter[] _parameters;

		private object[] _values;

		public unsafe static StageAnimatorSnapshot Capture(Animator animator)
		{
			int num = 18;
			AnimatorControllerParameter animatorControllerParameter = default;
			AnimatorControllerParameter[] array4 = default;
			int num9 = default;
			object[] values = default;
			StageAnimatorSnapshot result = default;
			int num10 = default;
			object obj = default;
			int num3 = default;
			float[] array2 = default;
			int num5 = default;
			float[] array3 = default;
			int num8 = default;
			float num7 = default;
			AnimatorStateInfo animatorStateInfo = default;
			AnimatorStateInfo animatorStateInfo2 = default;
			int num2 = default;
			while (true)
			{
				AnimatorStateInfo animatorStateInfo3;
				float[] array;
				int num4;
				float num6;
				switch (num)
				{
				case 8:
				{
					animatorControllerParameter = array4[num9];
					values = result._values;
					num10 = num9;
					AnimatorControllerParameterType animatorControllerParameterType = ((AnimatorControllerParameter)(animatorControllerParameter)).type;
					switch (ExprUtility.Subtract(((int)animatorControllerParameterType), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
					case 3:
						num = 14;
						goto end_IL_0009;
					case 0:
						num = 10;
						goto end_IL_0009;
					case 2:
						num = 0;
						goto end_IL_0009;
					}
					obj = null;
					goto IL_015c;
				}
				case 15:
					values[num10] = obj;
					num9 += 1;
					goto IL_01a9;
				case 12:
					animatorStateInfo3 = ((Animator)(animator)).GetCurrentAnimatorStateInfo((num3));
					goto IL_03c8;
				case 1:
					if (num9 < array4.Length)
					{
						num = 8;
						break;
					}
					return result;
				case 3:
					array = array2;
					num4 = num5;
					num6 = 1913848805;
					goto IL_03f6;
				case 6:
					if (!((Behaviour)(animator)).isActiveAndEnabled)
					{
						goto IL_02b0;
					}
					num = 7;
					break;
				case 4:
					array3[num8] = num7;
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_034b;
				case 17:
					array = array2;
					num4 = num5;
					num6 = Mathf.Clamp01((((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->normalizedTime));
					goto IL_03f6;
				case 9:
					num = ((!((Animator)(animator)).IsInTransition((num3))) ? 12 : 5);
					break;
				case 2:
					array4 = (result._parameters = ((Animator)(animator)).parameters);
					result._values = new object[array4.Length];
					num9 = 0;
					goto IL_01a9;
				case 5:
					animatorStateInfo3 = ((Animator)(animator)).GetNextAnimatorStateInfo((num3));
					goto IL_03c8;
				case 16:
				{
					animatorStateInfo = animatorStateInfo2;
					result._stateHashes[num3] = ((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->fullPathHash;
					result._shortHashes[num3] = ((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash;
					float[] normalizedTimes = result._normalizedTimes;
					int num11 = num3;
					if (!((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->loop)
					{
						num5 = num11;
						array2 = normalizedTimes;
						num = 17;
					}
					else
					{
						num5 = num11;
						array2 = normalizedTimes;
						num = 3;
					}
					break;
				}
				case 13:
					if (!(UnityEngine.Object)(((Animator)(animator)).runtimeAnimatorController) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_02b0;
				case 14:
					obj = ((Animator)(animator)).GetBool((((AnimatorControllerParameter)(animatorControllerParameter)).nameHash));
					goto IL_015c;
				case 11:
					num = ((num3 >= num2) ? 2 : 9);
					break;
				default:
					result = default;
					if (!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_02b0;
				case 0:
					obj = ((Animator)(animator)).GetInteger((((AnimatorControllerParameter)(animatorControllerParameter)).nameHash));
					goto IL_015c;
				case 10:
					obj = ((Animator)(animator)).GetFloat((((AnimatorControllerParameter)(animatorControllerParameter)).nameHash));
					goto IL_015c;
				case 7:
					{
						num2 = ((Animator)(animator)).layerCount;
						result._valid = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						result._stateHashes = new int[num2];
						result._shortHashes = new int[num2];
						result._normalizedTimes = new float[num2];
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_034b;
					}
					IL_03f6:
					num7 = num6;
					num8 = num4;
					array3 = array;
					num = 4;
					break;
					IL_015c:
					num = 15;
					break;
					IL_03c8:
					animatorStateInfo2 = animatorStateInfo3;
					num = 16;
					break;
					IL_034b:
					num = 11;
					break;
					IL_02b0:
					return result;
					IL_01a9:
					num = 1;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		public unsafe void Restore(Animator animator, Dictionary<string, string> redirects = null)
		{
			int num = 6;
			int num2 = default;
			AnimatorControllerParameter animatorControllerParameter = default;
			object obj = default;
			int num4 = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_valid)
					{
						num = 9;
						break;
					}
					return;
				case 15:
					((Animator)(animator)).Play((_stateHashes[num2]), (num2), (_normalizedTimes[num2]));
					goto IL_0177;
				case 17:
					((Animator)(animator)).SetBool((((AnimatorControllerParameter)(animatorControllerParameter)).nameHash), ((((bool)obj) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0204;
				case 0:
					num4 = 0;
					goto IL_00c3;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_016b;
				case 3:
					((Animator)(animator)).SetInteger((((AnimatorControllerParameter)(animatorControllerParameter)).nameHash), ((int)obj));
					goto IL_0204;
				case 11:
					num = ((num4 < _parameters.Length) ? 7 : 2);
					break;
				case 2:
					num5 = Mathf.Min((_stateHashes.Length), (((Animator)(animator)).layerCount));
					num2 = 0;
					goto IL_016b;
				case 16:
					((Animator)(animator)).SetFloat((((AnimatorControllerParameter)(animatorControllerParameter)).nameHash), ((float)obj));
					goto IL_0204;
				case 14:
					((Animator)(animator)).Play((num3), (num2), (1913848805));
					goto IL_0177;
				case 7:
					animatorControllerParameter = _parameters[num4];
					obj = _values[num4];
					if (obj != null)
					{
						num = 4;
						break;
					}
					goto IL_0204;
				case 5:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c3;
				case 18:
					if ((UnityEngine.Object)(((Animator)(animator)).runtimeAnimatorController) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 10:
					num = ((num2 < num5) ? 12 : 8);
					break;
				case 9:
					if (!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					return;
				case 12:
					num = ((!StageAnimatorSnapshot.TryResolveRedirect((Animator)(animator), (num2), (_shortHashes[num2]), (Dictionary<string, string>)(redirects), out *(int*)((UIntPtr)(&num3)))) ? 1 : 14);
					break;
				case 1:
					if (((Animator)(animator)).HasState((num2), (_stateHashes[num2])))
					{
						num = 15;
						break;
					}
					goto IL_0177;
				case 4:
				{
					AnimatorControllerParameterType animatorControllerParameterType = ((AnimatorControllerParameter)(animatorControllerParameter)).type;
					switch (ExprUtility.Subtract(((int)animatorControllerParameterType), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
					case 3:
						num = 17;
						goto end_IL_0009;
					case 2:
						num = 3;
						goto end_IL_0009;
					case 0:
						num = 16;
						goto end_IL_0009;
					}
					goto IL_0204;
				}
				case 8:
					{
						((Animator)(animator)).Update((1913848805));
						return;
					}
					IL_016b:
					num = 10;
					break;
					IL_00c3:
					num = 11;
					break;
					IL_0204:
					num = 5;
					break;
					IL_0177:
					num = 13;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		public unsafe static bool ApplyRedirects(Animator animator, Dictionary<string, string> redirects)
		{
			int num;
			if (redirects != null)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_017f;
			IL_017f:
			num = 3;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			int num3 = default;
			bool flag = default;
			AnimatorStateInfo animatorStateInfo2 = default;
			while (true)
			{
				AnimatorStateInfo animatorStateInfo;
				switch (num)
				{
				case 0:
					num2 += 1;
					goto IL_0115;
				case 13:
					((Animator)(animator)).Play((num3), (num2), (1913848805));
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0160;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					if (redirects.Count != 0)
					{
						num = 9;
						continue;
					}
					break;
				case 4:
					flag = (byte)(0) != 0;
					num2 = 0;
					goto IL_0115;
				case 5:
				{
					AnimatorStateInfo animatorStateInfo3 = animatorStateInfo2;
					if (StageAnimatorSnapshot.TryResolveRedirect((Animator)(animator), (num2), (((AnimatorStateInfo*)((nint)(&animatorStateInfo3)))->shortNameHash), (Dictionary<string, string>)(redirects), out *(int*)((UIntPtr)(&num3))))
					{
						num = 13;
						continue;
					}
					goto IL_0160;
				}
				case 1:
					if (!(UnityEngine.Object)(((Animator)(animator)).runtimeAnimatorController) == (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					break;
				case 9:
					if (!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				case 6:
					if (!((Behaviour)(animator)).isActiveAndEnabled)
					{
						break;
					}
					num = 4;
					continue;
				case 8:
					num = (((Animator)(animator)).IsInTransition((num2)) ? 12 : 10);
					continue;
				case 7:
					((Animator)(animator)).Update((1913848805));
					goto IL_0249;
				case 11:
					if (num2 < ((Animator)(animator)).layerCount)
					{
						num = 8;
						continue;
					}
					if (flag)
					{
						num = 7;
						continue;
					}
					goto IL_0249;
				case 12:
					animatorStateInfo = ((Animator)(animator)).GetNextAnimatorStateInfo((num2));
					goto IL_023b;
				case 10:
					{
						animatorStateInfo = ((Animator)(animator)).GetCurrentAnimatorStateInfo((num2));
						goto IL_023b;
					}
					IL_023b:
					animatorStateInfo2 = animatorStateInfo;
					num = 5;
					continue;
					IL_0249:
					return flag;
					IL_0115:
					num = 11;
					continue;
					IL_0160:
					num = 0;
					continue;
				}
				break;
			}
			goto IL_017f;
		}

		private static bool TryResolveRedirect(Animator animator, int layer, int shortHash, Dictionary<string, string> redirects, out int targetHash)
		{
			int num = 3;
			KeyValuePair<string, string> current = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (redirects.Count == 0)
					{
						goto IL_006d;
					}
					num = 0;
					break;
				default:
					targetHash = ExprUtility.Multiply((-1691519837), (0));
					if (redirects != null)
					{
						num = 1;
						break;
					}
					goto IL_006d;
				case 2:
					return (byte)(0) != 0;
				case 0:
					{
						Dictionary<string, string>.Enumerator enumerator = redirects.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00d2:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										goto end_IL_0086;
									default:
										current = enumerator.Current;
										if (Animator.StringToHash((string)(current.Key)) == shortHash)
										{
											num = 3;
											continue;
										}
										break;
									case 3:
										num3 = Animator.StringToHash((string)(ZString.Concat((string)(((Animator)(animator)).GetLayerName((layer))), (string)("."), (string)(current.Value))));
										num = ((!((Animator)(animator)).HasState((layer), (num3))) ? 1 : 5);
										continue;
									case 5:
										targetHash = num3;
										return (byte)(1) != 0;
									case 1:
										num2 = Animator.StringToHash((string)(current.Value));
										if (((Animator)(animator)).HasState((layer), (num2)))
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										targetHash = num2;
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									}
									goto IL_00d2;
									continue;
									end_IL_0086:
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
					IL_006d:
					num = 2;
					break;
				}
			}
		}
	}
}
