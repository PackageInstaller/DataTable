namespace Slate
{
	[Serializable]
	public class AnimationDataCollection : IAnimatableData
	{
		public delegate bool AddParameterDelegate(System.Type type, string memberPath, string transformPath);

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<AnimatedParameter, string> <>9__14_0;

			public static Func<AnimatedParameter, string> <>9__14_1;

			public static Func<float, float> <>9__31_1;

			public static Func<float, float> <>9__32_1;

			internal string <ReOrderParameters>b__14_0(AnimatedParameter p)
			{
				return p.ToString();
			}

			internal string <ReOrderParameters>b__14_1(AnimatedParameter p)
			{
				return ((Slate.AnimatedParameter)(p)).transformHierarchyPath;
			}

			internal float <GetKeyNext>b__31_1(float t)
			{
				return t;
			}

			internal float <GetKeyPrevious>b__32_1(float t)
			{
				return t;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass12_0
		{
			public AnimatedParameter newParam;

			internal bool <TryAddParameter>b__0(AnimatedParameter p)
			{
				return ((Slate.AnimatedParameter)(p)).CompareTo((Slate.AnimatedParameter)(newParam));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass15_0
		{
			public string name;

			internal bool <GetParameterOfName>b__0(AnimatedParameter d)
			{
				return ((Slate.AnimatedParameter)(d)).parameterName.ToLower() == name.ToLower();
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass31_0
		{
			public float time;

			internal float <GetKeyNext>b__0(AnimatedParameter p)
			{
				return ((Slate.AnimatedParameter)(p)).GetKeyNext((time));
			}

			internal bool <GetKeyNext>b__2(float t)
			{
				return t > time;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass32_0
		{
			public float time;

			internal float <GetKeyPrevious>b__0(AnimatedParameter p)
			{
				return ((Slate.AnimatedParameter)(p)).GetKeyPrevious((time));
			}

			internal bool <GetKeyPrevious>b__2(float t)
			{
				return t < time;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass33_0
		{
			public float time;

			internal bool <GetKeyLabel>b__0(AnimatedParameter p)
			{
				return ((Slate.AnimatedParameter)(p)).HasKey((time));
			}
		}

		[SerializeField]
		private List<AnimatedParameter> _animatedParameters;

		public List<AnimatedParameter> animatedParameters => _animatedParameters;

		public bool isValid
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((Slate.AnimationDataCollection)(this)).animatedParameters.Count > 0;
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((((Slate.AnimationDataCollection)(this)).animatedParameters != null) ? 1 : 0);
				}
			}
		}

		public AnimatedParameter this[int i]
		{
			get
			{
								goto __obf_state_344_default;
				__obf_state_344_1:
					if (i >= ((Slate.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						goto IL_003e;
					}
					goto __obf_state_344_0;
				__obf_state_344_default:
					if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
					{
						goto __obf_state_344_1;
					}
					goto IL_003e;
				__obf_state_344_0:
					{
						return ((Slate.AnimationDataCollection)(this)).animatedParameters[i];
					}
				IL_003e:
					return null;


			}
		}

		public AnimatedParameter this[string name] => ((Slate.AnimationDataCollection)(this)).GetParameterOfName((string)(name));

		public AnimationDataCollection()
		{
		}

		public AnimationDataCollection(IKeyable keyable, System.Type type, string[] memberPaths, string transformPath)
		{
			int num = 1;
			int num2 = default;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 < array.Length)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((Slate.AnimationDataCollection)(this)).TryAddParameter((Slate.IKeyable)(keyable), (System.Type)(type), (string)(array[num2]), (string)(transformPath));
					num2 += 1;
					break;
				default:
					base..ctor();
					array = memberPaths;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				num = 2;
			}
		}

		public bool TryAddParameter(IKeyable keyable, System.Type type, string memberPath, string transformPath)
		{
			int num = 9;
			<>c__DisplayClass12_0 obj = default;
			AnimatedParameter animatedParameter = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					obj.newParam = new AnimatedParameter(keyable, type, memberPath, transformPath);
					num = (((Slate.AnimatedParameter)(obj.newParam)).isValid ? 1 : 6);
					break;
				case 10:
					if (((Slate.AnimatedParameter)(animatedParameter)).parameterType != ((Slate.AnimatedParameter)(obj.newParam)).parameterType)
					{
						num = 0;
						break;
					}
					goto IL_0178;
				case 5:
					_animatedParameters.Add(obj.newParam);
					if (((Slate.AnimatedParameter)(obj.newParam)).isExternal)
					{
						num = 4;
						break;
					}
					goto IL_0122;
				case 6:
					return (byte)(0) != 0;
				case 4:
					((Slate.AnimationDataCollection)(this)).ReOrderParameters();
					goto IL_0122;
				case 2:
					_animatedParameters = new List<AnimatedParameter>();
					goto IL_01a6;
				case 7:
					return (byte)(0) != 0;
				case 0:
					((Slate.AnimatedParameter)(animatedParameter)).ChangeMemberType((Slate.AnimatedParameter.ParameterType)((int)((Slate.AnimatedParameter)(obj.newParam)).parameterType));
					goto IL_0178;
				default:
					obj = new <>c__DisplayClass12_0();
					if (((Slate.AnimationDataCollection)(this)).animatedParameters == null)
					{
						num = 2;
						break;
					}
					goto IL_01a6;
				case 1:
					animatedParameter = _animatedParameters.Find(obj.<TryAddParameter>b__0);
					num = ((animatedParameter != null) ? 10 : 5);
					break;
				case 8:
					{
						return (byte)(1) != 0;
					}
					IL_0122:
					num = 8;
					break;
					IL_01a6:
					num = 3;
					break;
					IL_0178:
					num = 7;
					break;
				}
			}
		}

		public void RemoveParameter(AnimatedParameter animParam)
		{
			_animatedParameters.Remove(animParam);
		}

		public void ReOrderParameters()
		{
			int num = 2;
			AnimationDataCollection animationDataCollection4 = default;
			List<AnimatedParameter> list2 = default;
			Func<AnimatedParameter, string> func4 = default;
			Func<AnimatedParameter, string> func = default;
			IOrderedEnumerable<AnimatedParameter> orderedEnumerable = default;
			AnimationDataCollection animationDataCollection = default;
			while (true)
			{
				AnimationDataCollection animationDataCollection3;
				List<AnimatedParameter> list;
				Func<AnimatedParameter, string> func3;
				AnimationDataCollection animationDataCollection2;
				IOrderedEnumerable<AnimatedParameter> orderedEnumerable2;
				Func<AnimatedParameter, string> func2;
				switch (num)
				{
				case 3:
					animationDataCollection3 = animationDataCollection4;
					list = list2;
					func3 = (<>c.<>9__14_0 = (AnimatedParameter p) => p.ToString());
					goto IL_00a3;
				case 0:
					animationDataCollection2 = animationDataCollection4;
					orderedEnumerable2 = ((IEnumerable<Slate.AnimatedParameter>)(list2)).OrderBy((Func<Slate.AnimatedParameter, string>)(func4));
					func2 = <>c.<>9__14_1;
					if (func2 == null)
					{
						func = func2;
						orderedEnumerable = orderedEnumerable2;
						animationDataCollection = animationDataCollection2;
						num = 1;
						break;
					}
					goto IL_00c2;
				default:
					animationDataCollection3 = this;
					list = ((Slate.AnimationDataCollection)(this)).animatedParameters;
					func3 = <>c.<>9__14_0;
					if (func3 == null)
					{
						func4 = func3;
						list2 = list;
						animationDataCollection4 = animationDataCollection3;
						num = 3;
						break;
					}
					goto IL_00a3;
				case 1:
					animationDataCollection2 = animationDataCollection;
					orderedEnumerable2 = orderedEnumerable;
					func2 = (<>c.<>9__14_1 = (AnimatedParameter p) => ((Slate.AnimatedParameter)(p)).transformHierarchyPath);
					goto IL_00c2;
				case 4:
					{
						animationDataCollection._animatedParameters = ((IEnumerable<Slate.AnimatedParameter>)(((IEnumerable<Slate.AnimatedParameter>)(orderedEnumerable)).OrderBy((Func<Slate.AnimatedParameter, string>)(func)))).ToList();
						return;
					}
					IL_00a3:
					func4 = func3;
					list2 = list;
					animationDataCollection4 = animationDataCollection3;
					num = 0;
					break;
					IL_00c2:
					func = func2;
					orderedEnumerable = orderedEnumerable2;
					animationDataCollection = animationDataCollection2;
					num = 4;
					break;
				}
			}
		}

		public AnimatedParameter GetParameterOfName(string name)
		{
			int num = 1;
			<>c__DisplayClass15_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass15_0();
					obj.name = name;
					if (((Slate.AnimationDataCollection)(this)).animatedParameters == null)
					{
						return null;
					}
					break;
				case 0:
					return _animatedParameters.Find(obj.<GetParameterOfName>b__0);
				}
				num = 0;
			}
		}

		public AnimationCurve[] GetCurves()
		{
			return ((Slate.AnimationDataCollection)(this)).Internal_GetCurves((((byte)(1))) != 0);
		}

		public AnimationCurve[] GetCurvesAll()
		{
			return ((Slate.AnimationDataCollection)(this)).Internal_GetCurves((((byte)(0))) != 0);
		}

		private AnimationCurve[] Internal_GetCurves(bool enabledParamsOnly)
		{
			int num = 0;
			AnimationCurve[] array = default;
			int num2 = default;
			List<AnimationCurve> list = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					array = ((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[num2])).GetCurves();
					if (array != null)
					{
						num = 3;
						break;
					}
					goto IL_0136;
				default:
					num = ((((Slate.AnimationDataCollection)(this)).animatedParameters == null) ? 4 : 1);
					break;
				case 1:
					list = new List<AnimationCurve>();
					num2 = 0;
					goto IL_014c;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_014c;
				case 3:
					list.AddRange(array);
					goto IL_0136;
				case 4:
					return new AnimationCurve[0];
				case 6:
					if (num2 < ((Slate.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						if (enabledParamsOnly)
						{
							num = 7;
							break;
						}
						goto IL_0141;
					}
					num = 5;
					break;
				case 7:
					if (!((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[num2])).enabled)
					{
						goto IL_0136;
					}
					goto IL_0141;
				case 5:
					{
						return list.ToArray();
					}
					IL_0136:
					num = 2;
					break;
					IL_0141:
					num = 8;
					break;
					IL_014c:
					num = 6;
					break;
				}
			}
		}

		public void Validate(IKeyable keyable)
		{
			int num2 = default;
						goto __obf_state_345_default;
			__obf_state_345_0:
				((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[num2])).Validate((Slate.IKeyable)(keyable));
				num2 += 1;
				goto IL_0094;
			__obf_state_345_default:
				if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
				{
					goto __obf_state_345_1;
				}
				return;
			__obf_state_345_1:
				num2 = 0;
				goto IL_0094;
			__obf_state_345_3:
				{
					if (num2 < ((Slate.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						goto __obf_state_345_0;
					}
					return;
				}
			IL_0094:
				goto __obf_state_345_3;


		}

		public void SetVirtualTransformParent(Transform virtualTransformParent)
		{
			int num2 = default;
						goto __obf_state_346_default;
			__obf_state_346_0:
				if (num2 >= ((Slate.AnimationDataCollection)(this)).animatedParameters.Count)
				{
					return;
				}
				goto __obf_state_346_3;
			__obf_state_346_default:
				if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
				{
					goto __obf_state_346_2;
				}
				return;
			__obf_state_346_2:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0026;
			__obf_state_346_3:
				{
					((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[num2])).SetVirtualTransformParent((Transform)(virtualTransformParent));
					num2 += 1;
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_346_0;


		}

		public void SetSnapshot()
		{
			int num2 = default;
						goto __obf_state_347_default;
			__obf_state_347_1:
				if (num2 >= ((Slate.AnimationDataCollection)(this)).animatedParameters.Count)
				{
					return;
				}
				goto __obf_state_347_2;
			__obf_state_347_2:
				((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[num2])).SetSnapshot();
				num2 = ExprUtility.Add((num2), (1));
				goto IL_008e;
			__obf_state_347_default:
				if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
				{
					goto __obf_state_347_0;
				}
				return;
			__obf_state_347_0:
				{
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008e;
				}
			IL_008e:
				goto __obf_state_347_1;


		}

		public bool TryAutoKey(float time)
		{
			int num = 3;
			int num2 = default;
			bool result = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[num2])).TryAutoKey((time)))
					{
						num = 4;
						break;
					}
					goto IL_006c;
				case 2:
					if (num2 >= ((Slate.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						return result;
					}
					num = 5;
					break;
				default:
					num = ((((Slate.AnimationDataCollection)(this)).animatedParameters == null) ? 1 : 6);
					break;
				case 6:
					result = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					goto IL_0062;
				case 0:
					num2 += 1;
					goto IL_0062;
				case 4:
					result = (byte)(1) != 0;
					goto IL_006c;
				case 1:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0062:
					num = 2;
					break;
					IL_006c:
					num = 0;
					break;
				}
			}
		}

		public void Evaluate(float time, float previousTime, float weight = 1f)
		{
			int num2 = default;
						goto __obf_state_348_default;
			__obf_state_348_3:
				if (num2 >= ((Slate.AnimationDataCollection)(this)).animatedParameters.Count)
				{
					return;
				}
				goto __obf_state_348_2;
			__obf_state_348_2:
				((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[num2])).Evaluate((time), (previousTime), (weight));
				num2 += 1;
				goto IL_009c;
			__obf_state_348_1:
				num2 = 0;
				goto IL_009c;
			__obf_state_348_default:
				{
					if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
					{
						goto __obf_state_348_1;
					}
					return;
				}
			IL_009c:
				goto __obf_state_348_3;


		}

		public void RestoreSnapshot()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					if (num2 >= ((Slate.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						return;
					}
					num = 3;
					continue;
				case 0:
					num2 = 0;
					break;
				case 3:
					((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[num2])).RestoreSnapshot();
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				num = 2;
			}
		}

		public bool TryKeyIdentity(float time)
		{
			int num = 1;
			int num2 = default;
			bool result = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[num2])).TryKeyIdentity((time)))
					{
						num = 3;
						break;
					}
					goto IL_00e3;
				case 0:
					result = (byte)(0) != 0;
					num2 = 0;
					goto IL_0099;
				case 3:
					result = (byte)(1) != 0;
					goto IL_00e3;
				case 5:
					if (num2 < ((Slate.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						num = 4;
						break;
					}
					return result;
				case 6:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0099;
				default:
					num = ((((Slate.AnimationDataCollection)(this)).animatedParameters != null) ? 0 : 2);
					break;
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0099:
					num = 5;
					break;
					IL_00e3:
					num = 6;
					break;
				}
			}
		}

		public void RemoveKey(float time)
		{
			int num2 = default;
						goto __obf_state_349_default;
			__obf_state_349_2:
				((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[num2])).RemoveKey((time));
				num2 += 1;
				goto IL_0067;
			__obf_state_349_1:
				if (num2 >= ((Slate.AnimationDataCollection)(this)).animatedParameters.Count)
				{
					return;
				}
				goto __obf_state_349_2;
			__obf_state_349_default:
				if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
				{
					goto __obf_state_349_0;
				}
				return;
			__obf_state_349_0:
				{
					num2 = 0;
					goto IL_0067;
				}
			IL_0067:
				goto __obf_state_349_1;


		}

		public bool HasChanged()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += 1;
					goto IL_0042;
				case 0:
					return (byte)(1) != 0;
				case 5:
					num = (((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[num2])).HasChanged() ? 0 : 3);
					break;
				default:
					if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
					{
						num = 6;
						break;
					}
					goto IL_0076;
				case 6:
					num2 = 0;
					goto IL_0042;
				case 2:
					if (num2 < ((Slate.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						num = 5;
						break;
					}
					goto IL_0076;
				case 1:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0042:
					num = 2;
					break;
					IL_0076:
					num = 1;
					break;
				}
			}
		}

		public bool HasKey(float time)
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = 0;
					goto IL_004f;
				default:
					if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
					{
						num = 4;
						break;
					}
					goto IL_0084;
				case 6:
					num2 += 1;
					goto IL_004f;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((!((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[num2])).HasKey((time))) ? 6 : 0);
					break;
				case 3:
					if (num2 < ((Slate.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						num = 1;
						break;
					}
					goto IL_0084;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_004f:
					num = 3;
					break;
					IL_0084:
					num = 2;
					break;
				}
			}
		}

		public bool HasAnyKey()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num2 >= ((Slate.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						goto IL_00b1;
					}
					num = 4;
					break;
				default:
					if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
					{
						num = 3;
						break;
					}
					goto IL_00b1;
				case 6:
					num2 += 1;
					goto IL_00a6;
				case 4:
					num = ((!((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[num2])).HasAnyKey()) ? 6 : 2);
					break;
				case 3:
					num2 = 0;
					goto IL_00a6;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_00b1:
					num = 0;
					break;
					IL_00a6:
					num = 5;
					break;
				}
			}
		}

		public void SetKeyCurrent(float time)
		{
			int num2 = default;
						goto __obf_state_350_default;
			__obf_state_350_2:
				if (num2 >= ((Slate.AnimationDataCollection)(this)).animatedParameters.Count)
				{
					return;
				}
				goto __obf_state_350_1;
			__obf_state_350_3:
				num2 = 0;
				goto IL_0041;
			__obf_state_350_1:
				((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[num2])).SetKeyCurrent((time));
				num2 += 1;
				goto IL_0041;
			__obf_state_350_default:
				{
					if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
					{
						goto __obf_state_350_3;
					}
					return;
				}
			IL_0041:
				goto __obf_state_350_2;


		}

		public float GetKeyNext(float time)
		{
			int num = 0;
			IEnumerable<float> enumerable2 = default;
			Func<float, float> func2 = default;
			<>c__DisplayClass31_0 obj = default;
			while (true)
			{
				IEnumerable<float> enumerable;
				Func<float, float> func;
				switch (num)
				{
				case 1:
					return ((IEnumerable<float>)(((IEnumerable<float>)(enumerable2)).OrderBy((Func<float, float>)(func2)))).FirstOrDefault((Func<float, bool>)(new Func<float, bool>(obj.<GetKeyNext>b__2)));
				default:
					obj = new <>c__DisplayClass31_0();
					obj.time = time;
					if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
					{
						num = 3;
						continue;
					}
					return 1913848805;
				case 3:
					enumerable = ((IEnumerable<Slate.AnimatedParameter>)(((Slate.AnimationDataCollection)(this)).animatedParameters)).Select((Func<Slate.AnimatedParameter, float>)(new Func<AnimatedParameter, float>(obj.<GetKeyNext>b__0)));
					func = <>c.<>9__31_1;
					if (func == null)
					{
						func2 = func;
						enumerable2 = enumerable;
						num = 2;
						continue;
					}
					break;
				case 2:
					enumerable = enumerable2;
					func = (<>c.<>9__31_1 = (float t) => t);
					break;
				}
				func2 = func;
				enumerable2 = enumerable;
				num = 1;
			}
		}

		public float GetKeyPrevious(float time)
		{
			int num = 2;
			<>c__DisplayClass32_0 obj = default;
			Func<float, float> func = default;
			IEnumerable<float> enumerable = default;
			while (true)
			{
				IEnumerable<float> enumerable2;
				Func<float, float> func2;
				switch (num)
				{
				case 3:
					enumerable2 = ((IEnumerable<Slate.AnimatedParameter>)(((Slate.AnimationDataCollection)(this)).animatedParameters)).Select((Func<Slate.AnimatedParameter, float>)(new Func<AnimatedParameter, float>(obj.<GetKeyPrevious>b__0)));
					func2 = <>c.<>9__32_1;
					if (func2 == null)
					{
						func = func2;
						enumerable = enumerable2;
						num = 0;
						break;
					}
					goto IL_00c3;
				default:
					obj = new <>c__DisplayClass32_0();
					obj.time = time;
					if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
					{
						num = 3;
						break;
					}
					return 1913848805;
				case 0:
					enumerable2 = enumerable;
					func2 = (<>c.<>9__32_1 = (float t) => t);
					goto IL_00c3;
				case 1:
					{
						return ((IEnumerable<float>)(((IEnumerable<float>)(enumerable)).OrderBy((Func<float, float>)(func)))).LastOrDefault((Func<float, bool>)(new Func<float, bool>(obj.<GetKeyPrevious>b__2)));
					}
					IL_00c3:
					func = func2;
					enumerable = enumerable2;
					num = 1;
					break;
				}
			}
		}

		public string GetKeyLabel(float time)
		{
			int num = 2;
			<>c__DisplayClass33_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[0])).GetKeyLabel((obj.time));
				case 1:
					num = ((((Slate.AnimationDataCollection)(this)).animatedParameters.Count != (1)) ? 3 : 0);
					continue;
				case 3:
					return $"[#{((IEnumerable<Slate.AnimatedParameter>)(((IEnumerable<Slate.AnimatedParameter>)(((Slate.AnimationDataCollection)(this)).animatedParameters)).Where((Func<Slate.AnimatedParameter, bool>)(new Func<AnimatedParameter, bool>(obj.<GetKeyLabel>b__0))))).ToArray().Length}]";
				}
				obj = new <>c__DisplayClass33_0();
				obj.time = time;
				if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
				{
					num = 1;
					continue;
				}
				return string.Empty;
			}
		}

		public void SetPreWrapMode(WrapMode mode)
		{
			int num2 = default;
						goto __obf_state_351_default;
			__obf_state_351_0:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_003d;
			__obf_state_351_2:
				if (num2 < ((Slate.AnimationDataCollection)(this)).animatedParameters.Count)
				{
					goto __obf_state_351_3;
				}
				return;
			__obf_state_351_3:
				((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[num2])).SetPreWrapMode((WrapMode)((int)mode));
				num2 += 1;
				goto IL_003d;
			__obf_state_351_default:
				{
					if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
					{
						goto __obf_state_351_0;
					}
					return;
				}
			IL_003d:
				goto __obf_state_351_2;


		}

		public void SetPostWrapMode(WrapMode mode)
		{
			int num2 = default;
						goto __obf_state_352_default;
			__obf_state_352_0:
				((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[num2])).SetPostWrapMode((WrapMode)((int)mode));
				num2 += 1;
				goto IL_009d;
			__obf_state_352_3:
				if (num2 >= ((Slate.AnimationDataCollection)(this)).animatedParameters.Count)
				{
					return;
				}
				goto __obf_state_352_0;
			__obf_state_352_default:
				if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
				{
					goto __obf_state_352_1;
				}
				return;
			__obf_state_352_1:
				{
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_009d;
				}
			IL_009d:
				goto __obf_state_352_3;


		}

		public void Reset()
		{
			int num2 = default;
						goto __obf_state_353_default;
			__obf_state_353_2:
				((Slate.AnimatedParameter)(((Slate.AnimationDataCollection)(this)).animatedParameters[num2])).Reset();
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0067;
			__obf_state_353_3:
				if (num2 >= ((Slate.AnimationDataCollection)(this)).animatedParameters.Count)
				{
					return;
				}
				goto __obf_state_353_2;
			__obf_state_353_1:
				num2 = 0;
				goto IL_0067;
			__obf_state_353_default:
				{
					if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
					{
						goto __obf_state_353_1;
					}
					return;
				}
			IL_0067:
				goto __obf_state_353_3;


		}

		public override string ToString()
		{
						goto __obf_state_354_default;
			__obf_state_354_3:
				if (((Slate.AnimationDataCollection)(this)).animatedParameters.Count == (1))
				{
					goto __obf_state_354_0;
				}
				return "Multiple Parameters";
			__obf_state_354_1:
				if (((Slate.AnimationDataCollection)(this)).animatedParameters.Count == 0)
				{
					goto IL_0026;
				}
				goto __obf_state_354_3;
			__obf_state_354_default:
				if (((Slate.AnimationDataCollection)(this)).animatedParameters != null)
				{
					goto __obf_state_354_1;
				}
				goto IL_0026;
			__obf_state_354_0:
				{
					return ((Slate.AnimationDataCollection)(this)).animatedParameters[ExprUtility.Multiply((-1691519837), (0))].ToString();
				}
			IL_0026:
				return "No Parameters";


		}
	}
}
