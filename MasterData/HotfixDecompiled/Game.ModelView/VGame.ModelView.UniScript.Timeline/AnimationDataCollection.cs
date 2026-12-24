namespace VGame.ModelView.UniScript.Timeline
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class AnimationDataCollection : IAnimatableData, IMemoryPackable<AnimationDataCollection>, IMemoryPackFormatterRegister
	{
		public delegate bool AddParameterDelegate(System.Type type, string memberPath, string transformPath);

		[MemoryPack.Internal.Preserve]
		private sealed class AnimationDataCollectionFormatter : MemoryPackFormatter<AnimationDataCollection>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimationDataCollection value)
			{
				AnimationDataCollection.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AnimationDataCollection value)
			{
				VGame.ModelView.UniScript.Timeline.AnimationDataCollection.Deserialize(ref reader, ref value);
			}
		}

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
				return ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(p)).transformHierarchyPath;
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
				return ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(p)).CompareTo((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(newParam));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass15_0
		{
			public string name;

			internal bool <GetParameterOfName>b__0(AnimatedParameter d)
			{
				return ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(d)).parameterName.ToLower() == name.ToLower();
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass31_0
		{
			public float time;

			internal float <GetKeyNext>b__0(AnimatedParameter p)
			{
				return ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(p)).GetKeyNext((time));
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
				return ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(p)).GetKeyPrevious((time));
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
				return ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(p)).HasKey((time));
			}
		}

		[SerializeField]
		[fsSerializeAs("_animatedParameters")]
		[MemoryPackOrder(0)]
		private List<AnimatedParameter> _animatedParameters;

		public List<AnimatedParameter> animatedParameters => _animatedParameters;

		public bool isValid
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count > ExprUtility.Multiply((-1691519837), (0));
					case 2:
						return (byte)(0) != 0;
					}
					num = ((((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null) ? 0 : 2);
				}
			}
		}

		public AnimatedParameter this[int i]
		{
			get
			{
								goto __obf_state_1113_default;
				__obf_state_1113_1:
					if (i >= ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						goto IL_002f;
					}
					goto __obf_state_1113_0;
				__obf_state_1113_default:
					if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
					{
						goto __obf_state_1113_1;
					}
					goto IL_002f;
				__obf_state_1113_0:
					{
						return ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[i];
					}
				IL_002f:
					return null;


			}
		}

		public AnimatedParameter this[string name] => ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).GetParameterOfName((string)(name));

		[MemoryPackConstructor]
		public AnimationDataCollection()
		{
		}

		public AnimationDataCollection(IKeyable keyable, System.Type type, string[] memberPaths, string transformPath)
		{
			string[] array = default;
			int num2 = default;
						goto __obf_state_1114_default;
			__obf_state_1114_1:
				((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).TryAddParameter((VGame.ModelView.UniScript.Timeline.IKeyable)(keyable), (System.Type)(type), (string)(array[num2]), (string)(transformPath));
				num2 += 1;
				goto IL_0065;
			__obf_state_1114_default:
				base..ctor();
				array = memberPaths;
				num2 = 0;
				goto IL_0065;
			__obf_state_1114_0:
				{
					if (num2 >= array.Length)
					{
						return;
					}
					goto __obf_state_1114_1;
				}
			IL_0065:
				goto __obf_state_1114_0;


		}

		public bool TryAddParameter(IKeyable keyable, System.Type type, string memberPath, string transformPath)
		{
			int num = 7;
			AnimatedParameter animatedParameter = default;
			<>c__DisplayClass12_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(animatedParameter)).ChangeMemberType((VGame.ModelView.UniScript.Timeline.AnimatedParameter.ParameterType)((int)((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(obj.newParam)).parameterType));
					goto IL_008e;
				case 5:
					_animatedParameters.Add(obj.newParam);
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(obj.newParam)).isExternal)
					{
						num = 9;
						break;
					}
					goto IL_0149;
				case 8:
					return (byte)(0) != 0;
				case 10:
					obj.newParam = new AnimatedParameter(keyable, type, memberPath, transformPath);
					num = ((!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(obj.newParam)).isValid) ? 1 : 2);
					break;
				case 9:
					((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).ReOrderParameters();
					goto IL_0149;
				default:
					obj = new <>c__DisplayClass12_0();
					if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters == null)
					{
						num = 3;
						break;
					}
					goto IL_0154;
				case 2:
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(obj.newParam)).SetSnapshot();
					animatedParameter = _animatedParameters.Find(obj.<TryAddParameter>b__0);
					num = ((animatedParameter != null) ? 4 : 5);
					break;
				case 4:
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(animatedParameter)).parameterType != ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(obj.newParam)).parameterType)
					{
						num = 0;
						break;
					}
					goto IL_008e;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_animatedParameters = new List<AnimatedParameter>();
					goto IL_0154;
				case 6:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_008e:
					num = 8;
					break;
					IL_0154:
					num = 10;
					break;
					IL_0149:
					num = 6;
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
			int num = 1;
			AnimationDataCollection animationDataCollection = default;
			IOrderedEnumerable<AnimatedParameter> orderedEnumerable = default;
			Func<AnimatedParameter, string> func2 = default;
			List<AnimatedParameter> list = default;
			AnimationDataCollection animationDataCollection3 = default;
			Func<AnimatedParameter, string> func = default;
			while (true)
			{
				AnimationDataCollection animationDataCollection2;
				IOrderedEnumerable<AnimatedParameter> orderedEnumerable2;
				Func<AnimatedParameter, string> func3;
				AnimationDataCollection animationDataCollection4;
				List<AnimatedParameter> list2;
				Func<AnimatedParameter, string> func4;
				switch (num)
				{
				case 0:
					animationDataCollection2 = animationDataCollection;
					orderedEnumerable2 = orderedEnumerable;
					func3 = (<>c.<>9__14_1 = (AnimatedParameter p) => ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(p)).transformHierarchyPath);
					goto IL_00c5;
				default:
					animationDataCollection4 = this;
					list2 = ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters;
					func4 = <>c.<>9__14_0;
					if (func4 == null)
					{
						func2 = func4;
						list = list2;
						animationDataCollection3 = animationDataCollection4;
						num = 4;
						break;
					}
					goto IL_00a6;
				case 4:
					animationDataCollection4 = animationDataCollection3;
					list2 = list;
					func4 = (<>c.<>9__14_0 = (AnimatedParameter p) => p.ToString());
					goto IL_00a6;
				case 3:
					animationDataCollection2 = animationDataCollection3;
					orderedEnumerable2 = ((IEnumerable<VGame.ModelView.UniScript.Timeline.AnimatedParameter>)(list)).OrderBy((Func<VGame.ModelView.UniScript.Timeline.AnimatedParameter, string>)(func2));
					func3 = <>c.<>9__14_1;
					if (func3 == null)
					{
						func = func3;
						orderedEnumerable = orderedEnumerable2;
						animationDataCollection = animationDataCollection2;
						num = 0;
						break;
					}
					goto IL_00c5;
				case 2:
					{
						animationDataCollection._animatedParameters = ((IEnumerable<VGame.ModelView.UniScript.Timeline.AnimatedParameter>)(((IEnumerable<VGame.ModelView.UniScript.Timeline.AnimatedParameter>)(orderedEnumerable)).OrderBy((Func<VGame.ModelView.UniScript.Timeline.AnimatedParameter, string>)(func)))).ToList();
						return;
					}
					IL_00c5:
					func = func3;
					orderedEnumerable = orderedEnumerable2;
					animationDataCollection = animationDataCollection2;
					num = 2;
					break;
					IL_00a6:
					func2 = func4;
					list = list2;
					animationDataCollection3 = animationDataCollection4;
					num = 3;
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
					if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters == null)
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
			return ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).Internal_GetCurves((((byte)(1))) != 0);
		}

		public AnimationCurve[] GetCurvesAll()
		{
			return ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).Internal_GetCurves((((byte)(0))) != 0);
		}

		private AnimationCurve[] Internal_GetCurves(bool enabledParamsOnly)
		{
			int num = 7;
			int num2 = default;
			List<AnimationCurve> list = default;
			AnimationCurve[] array = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (num2 >= ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						num = 4;
						break;
					}
					if (enabledParamsOnly)
					{
						num = 2;
						break;
					}
					goto IL_003a;
				case 3:
					list = new List<AnimationCurve>();
					num2 = 0;
					goto IL_007e;
				case 6:
					return new AnimationCurve[0];
				default:
					num = ((((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters == null) ? 6 : 3);
					break;
				case 0:
					list.AddRange(array);
					goto IL_00ec;
				case 5:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_007e;
				case 2:
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[num2])).enabled)
					{
						goto IL_003a;
					}
					goto IL_00ec;
				case 1:
					array = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[num2])).GetCurves();
					if (array != null)
					{
						num = 0;
						break;
					}
					goto IL_00ec;
				case 4:
					{
						return list.ToArray();
					}
					IL_007e:
					num = 8;
					break;
					IL_00ec:
					num = 5;
					break;
					IL_003a:
					num = 1;
					break;
				}
			}
		}

		public void Validate(IKeyable keyable)
		{
			int num2 = default;
						goto __obf_state_1115_default;
			__obf_state_1115_0:
				if (num2 >= ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count)
				{
					return;
				}
				goto __obf_state_1115_3;
			__obf_state_1115_2:
				num2 = 0;
				goto IL_003b;
			__obf_state_1115_default:
				if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
				{
					goto __obf_state_1115_2;
				}
				return;
			__obf_state_1115_3:
				{
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[num2])).Validate((VGame.ModelView.UniScript.Timeline.IKeyable)(keyable));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_003b;
				}
			IL_003b:
				goto __obf_state_1115_0;


		}

		public void SetVirtualTransformParent(Transform virtualTransformParent)
		{
			int num2 = default;
						goto __obf_state_1116_default;
			__obf_state_1116_default:
				if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
				{
					goto __obf_state_1116_1;
				}
				return;
			__obf_state_1116_2:
				((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[num2])).SetVirtualTransformParent((Transform)(virtualTransformParent));
				num2 += 1;
				goto IL_0026;
			__obf_state_1116_1:
				num2 = 0;
				goto IL_0026;
			__obf_state_1116_3:
				{
					if (num2 < ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						goto __obf_state_1116_2;
					}
					return;
				}
			IL_0026:
				goto __obf_state_1116_3;


		}

		public void SetSnapshot()
		{
			int num2 = default;
						goto __obf_state_1117_default;
			__obf_state_1117_2:
				((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[num2])).SetSnapshot();
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0069;
			__obf_state_1117_3:
				num2 = 0;
				goto IL_0069;
			__obf_state_1117_default:
				if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
				{
					goto __obf_state_1117_3;
				}
				return;
			__obf_state_1117_1:
				{
					if (num2 >= ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						return;
					}
					goto __obf_state_1117_2;
				}
			IL_0069:
				goto __obf_state_1117_1;


		}

		public bool TryAutoKey(float time)
		{
			int num = 1;
			bool result = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					result = (byte)(1) != 0;
					goto IL_0058;
				default:
					num = ((((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters == null) ? 4 : 2);
					break;
				case 5:
					if (num2 < ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						num = 6;
						break;
					}
					return result;
				case 6:
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[num2])).TryAutoKey((time)))
					{
						num = 3;
						break;
					}
					goto IL_0058;
				case 0:
					num2 += 1;
					goto IL_0050;
				case 2:
					result = (byte)(0) != 0;
					num2 = 0;
					goto IL_0050;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_0050:
					num = 5;
					break;
					IL_0058:
					num = 0;
					break;
				}
			}
		}

		public void Evaluate(float time, float previousTime, float weight = 1f)
		{
			int num2 = default;
						goto __obf_state_1118_default;
			__obf_state_1118_1:
				((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[num2])).Evaluate((time), (previousTime), (weight));
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_008a;
			__obf_state_1118_0:
				num2 = 0;
				goto IL_008a;
			__obf_state_1118_default:
				if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
				{
					goto __obf_state_1118_0;
				}
				return;
			__obf_state_1118_2:
				{
					if (num2 < ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						goto __obf_state_1118_1;
					}
					return;
				}
			IL_008a:
				goto __obf_state_1118_2;


		}

		public void RestoreSnapshot()
		{
			int num2 = default;
						goto __obf_state_1119_default;
			__obf_state_1119_default:
				if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
				{
					goto __obf_state_1119_1;
				}
				return;
			__obf_state_1119_1:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0057;
			__obf_state_1119_3:
				if (num2 < ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count)
				{
					goto __obf_state_1119_0;
				}
				return;
			__obf_state_1119_0:
				{
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[num2])).RestoreSnapshot();
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0057;
				}
			IL_0057:
				goto __obf_state_1119_3;


		}

		public bool TryKeyIdentity(float time)
		{
			int num = 0;
			bool result = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					result = (byte)(0) != 0;
					num2 = 0;
					goto IL_003a;
				default:
					num = ((((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null) ? 2 : 6);
					break;
				case 3:
					if (num2 < ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						num = 4;
						break;
					}
					return result;
				case 4:
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[num2])).TryKeyIdentity((time)))
					{
						num = 1;
						break;
					}
					goto IL_0085;
				case 1:
					result = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0085;
				case 5:
					num2 += 1;
					goto IL_003a;
				case 6:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0085:
					num = 5;
					break;
					IL_003a:
					num = 3;
					break;
				}
			}
		}

		public void RemoveKey(float time)
		{
			int num2 = default;
						goto __obf_state_1120_default;
			__obf_state_1120_1:
				if (num2 >= ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count)
				{
					return;
				}
				goto __obf_state_1120_0;
			__obf_state_1120_3:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0061;
			__obf_state_1120_default:
				if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
				{
					goto __obf_state_1120_3;
				}
				return;
			__obf_state_1120_0:
				{
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[num2])).RemoveKey((time));
					num2 += 1;
					goto IL_0061;
				}
			IL_0061:
				goto __obf_state_1120_1;


		}

		public bool HasChanged()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += 1;
					goto IL_0083;
				case 5:
					num2 = 0;
					goto IL_0083;
				default:
					if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
					{
						num = 5;
						break;
					}
					goto IL_006f;
				case 0:
					return (byte)(1) != 0;
				case 4:
					num = ((!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[num2])).HasChanged()) ? 6 : 0);
					break;
				case 3:
					if (num2 < ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						num = 4;
						break;
					}
					goto IL_006f;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_006f:
					num = 2;
					break;
					IL_0083:
					num = 3;
					break;
				}
			}
		}

		public bool HasKey(float time)
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e0;
				case 1:
					num2 += 1;
					goto IL_00e0;
				default:
					if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
					{
						num = 3;
						break;
					}
					goto IL_00d5;
				case 0:
					num = ((!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[num2])).HasKey((time))) ? 1 : 5);
					break;
				case 5:
					return (byte)(1) != 0;
				case 6:
					if (num2 >= ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						goto IL_00d5;
					}
					num = 0;
					break;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_00d5:
					num = 2;
					break;
					IL_00e0:
					num = 6;
					break;
				}
			}
		}

		public bool HasAnyKey()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[num2])).HasAnyKey()) ? 6 : 4);
					break;
				default:
					if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
					{
						num = 1;
						break;
					}
					goto IL_00c9;
				case 1:
					num2 = 0;
					goto IL_0066;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					if (num2 >= ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						goto IL_00c9;
					}
					num = 5;
					break;
				case 6:
					num2 += 1;
					goto IL_0066;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_00c9:
					num = 2;
					break;
					IL_0066:
					num = 3;
					break;
				}
			}
		}

		public void SetKeyCurrent(float time)
		{
			int num2 = default;
						goto __obf_state_1121_default;
			__obf_state_1121_0:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0040;
			__obf_state_1121_3:
				((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[num2])).SetKeyCurrent((time));
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0040;
			__obf_state_1121_2:
				if (num2 < ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count)
				{
					goto __obf_state_1121_3;
				}
				return;
			__obf_state_1121_default:
				{
					if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
					{
						goto __obf_state_1121_0;
					}
					return;
				}
			IL_0040:
				goto __obf_state_1121_2;


		}

		public float GetKeyNext(float time)
		{
			int num = 1;
			<>c__DisplayClass31_0 obj = default;
			Func<float, float> func = default;
			IEnumerable<float> enumerable = default;
			while (true)
			{
				IEnumerable<float> enumerable2;
				Func<float, float> func2;
				switch (num)
				{
				case 2:
					enumerable2 = ((IEnumerable<VGame.ModelView.UniScript.Timeline.AnimatedParameter>)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters)).Select((Func<VGame.ModelView.UniScript.Timeline.AnimatedParameter, float>)(new Func<AnimatedParameter, float>(obj.<GetKeyNext>b__0)));
					func2 = <>c.<>9__31_1;
					if (func2 == null)
					{
						func = func2;
						enumerable = enumerable2;
						num = 3;
						break;
					}
					goto IL_00c0;
				case 3:
					enumerable2 = enumerable;
					func2 = (<>c.<>9__31_1 = (float t) => t);
					goto IL_00c0;
				default:
					obj = new <>c__DisplayClass31_0();
					obj.time = time;
					if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
					{
						num = 2;
						break;
					}
					return 1913848805;
				case 0:
					{
						return ((IEnumerable<float>)(((IEnumerable<float>)(enumerable)).OrderBy((Func<float, float>)(func)))).FirstOrDefault((Func<float, bool>)(new Func<float, bool>(obj.<GetKeyNext>b__2)));
					}
					IL_00c0:
					func = func2;
					enumerable = enumerable2;
					num = 0;
					break;
				}
			}
		}

		public float GetKeyPrevious(float time)
		{
			int num = 2;
			IEnumerable<float> enumerable2 = default;
			Func<float, float> func2 = default;
			<>c__DisplayClass32_0 obj = default;
			while (true)
			{
				IEnumerable<float> enumerable;
				Func<float, float> func;
				switch (num)
				{
				case 1:
					return ((IEnumerable<float>)(((IEnumerable<float>)(enumerable2)).OrderBy((Func<float, float>)(func2)))).LastOrDefault((Func<float, bool>)(new Func<float, bool>(obj.<GetKeyPrevious>b__2)));
				case 3:
					enumerable = enumerable2;
					func = (<>c.<>9__32_1 = (float t) => t);
					goto IL_00c3;
				default:
					obj = new <>c__DisplayClass32_0();
					obj.time = time;
					if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
					{
						num = 0;
						break;
					}
					return 1913848805;
				case 0:
					{
						enumerable = ((IEnumerable<VGame.ModelView.UniScript.Timeline.AnimatedParameter>)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters)).Select((Func<VGame.ModelView.UniScript.Timeline.AnimatedParameter, float>)(new Func<AnimatedParameter, float>(obj.<GetKeyPrevious>b__0)));
						func = <>c.<>9__32_1;
						if (func == null)
						{
							func2 = func;
							enumerable2 = enumerable;
							num = 3;
							break;
						}
						goto IL_00c3;
					}
					IL_00c3:
					func2 = func;
					enumerable2 = enumerable;
					num = 1;
					break;
				}
			}
		}

		public string GetKeyLabel(float time)
		{
			int num = 3;
			<>c__DisplayClass33_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[0])).GetKeyLabel((obj.time));
				case 1:
					return ZString.Format((string)("[#{0}]"), (((IEnumerable<VGame.ModelView.UniScript.Timeline.AnimatedParameter>)(((IEnumerable<VGame.ModelView.UniScript.Timeline.AnimatedParameter>)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters)).Where((Func<VGame.ModelView.UniScript.Timeline.AnimatedParameter, bool>)(new Func<AnimatedParameter, bool>(obj.<GetKeyLabel>b__0))))).ToArray().Length));
				case 0:
					num = ((((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count != (1)) ? 1 : 2);
					continue;
				}
				obj = new <>c__DisplayClass33_0();
				obj.time = time;
				if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
				{
					num = 0;
					continue;
				}
				return string.Empty;
			}
		}

		public void SetPreWrapMode(WrapMode mode)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 >= ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						return;
					}
					num = 2;
					continue;
				default:
					if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					num2 = 0;
					break;
				case 2:
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[num2])).SetPreWrapMode((WrapMode)((int)mode));
					num2 += 1;
					break;
				}
				num = 3;
			}
		}

		public void SetPostWrapMode(WrapMode mode)
		{
			int num2 = default;
						goto __obf_state_1122_default;
			__obf_state_1122_default:
				if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
				{
					goto __obf_state_1122_0;
				}
				return;
			__obf_state_1122_0:
				num2 = 0;
				goto IL_007f;
			__obf_state_1122_1:
				((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[num2])).SetPostWrapMode((WrapMode)((int)mode));
				num2 += 1;
				goto IL_007f;
			__obf_state_1122_2:
				{
					if (num2 < ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count)
					{
						goto __obf_state_1122_1;
					}
					return;
				}
			IL_007f:
				goto __obf_state_1122_2;


		}

		public void Reset()
		{
			int num2 = default;
						goto __obf_state_1123_default;
			__obf_state_1123_0:
				((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[num2])).Reset();
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0026;
			__obf_state_1123_default:
				if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
				{
					goto __obf_state_1123_2;
				}
				return;
			__obf_state_1123_1:
				if (num2 < ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count)
				{
					goto __obf_state_1123_0;
				}
				return;
			__obf_state_1123_2:
				{
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_1123_1;


		}

		public override string ToString()
		{
						goto __obf_state_1124_default;
			__obf_state_1124_default:
				if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters != null)
				{
					goto __obf_state_1124_2;
				}
				goto IL_0035;
			__obf_state_1124_2:
				if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count == 0)
				{
					goto IL_0035;
				}
				goto __obf_state_1124_0;
			__obf_state_1124_0:
				if (((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters.Count == ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_1124_3;
				}
				return "Multiple Parameters";
			__obf_state_1124_3:
				{
					return ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(this)).animatedParameters[0].ToString();
				}
			IL_0035:
				return "No Parameters";


		}

		static AnimationDataCollection()
		{
			VGame.ModelView.UniScript.Timeline.AnimationDataCollection.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1125_default;
			__obf_state_1125_3:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.ModelView.UniScript.Timeline.AnimationDataCollection[]>())
				{
					goto __obf_state_1125_5;
				}
				goto IL_006b;
			__obf_state_1125_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.ModelView.UniScript.Timeline.AnimationDataCollection>)(new AnimationDataCollectionFormatter()));
				goto IL_0026;
			__obf_state_1125_default:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.ModelView.UniScript.Timeline.AnimationDataCollection>())
				{
					goto __obf_state_1125_0;
				}
				goto IL_0026;
			__obf_state_1125_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<VGame.ModelView.UniScript.Timeline.AnimatedParameter>>)(new ListFormatter<AnimatedParameter>()));
				return;
			__obf_state_1125_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<VGame.ModelView.UniScript.Timeline.AnimatedParameter>>())
				{
					goto __obf_state_1125_1;
				}
				return;
			__obf_state_1125_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.ModelView.UniScript.Timeline.AnimationDataCollection[]>)(new ArrayFormatter<AnimationDataCollection>()));
					goto IL_006b;
				}
			IL_006b:
				goto __obf_state_1125_2;
			IL_0026:
				goto __obf_state_1125_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimationDataCollection? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteObjectHeader(memberCount);
			ListFormatter.SerializePackable(ref writer, value._animatedParameters);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AnimationDataCollection? value)
		{
			int num = 1;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			List<AnimatedParameter> list = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 12:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					return;
				case 13:
					num = ((value != null) ? 21 : 19);
					break;
				case 8:
					b2 = (byte)num2;
					num = ((b != b2) ? 16 : 4);
					break;
				case 0:
					value._animatedParameters = list;
					return;
				case 2:
					ListFormatter.DeserializePackable(ref reader, ref *(List<VGame.ModelView.UniScript.Timeline.AnimatedParameter?>?*)((UIntPtr)(&list)));
					if (b != (1))
					{
					}
					goto IL_009d;
				case 10:
					if (value == null)
					{
						goto IL_00fd;
					}
					goto IL_0296;
				case 18:
					list = ListFormatter.DeserializePackable<VGame.ModelView.UniScript.Timeline.AnimatedParameter>(ref reader);
					goto IL_00fd;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 17 : 5);
					}
					else
					{
						num = 7;
					}
					break;
				case 11:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					return;
				case 7:
					value = null;
					return;
				case 15:
					ListFormatter.DeserializePackable(ref reader, ref *(List<VGame.ModelView.UniScript.Timeline.AnimatedParameter?>?*)((UIntPtr)(&list)));
					_ = 1;
					goto IL_009d;
				case 6:
					value._animatedParameters = list;
					return;
				case 17:
					num3 = 1;
					goto IL_02cc;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AnimationDataCollection)), ((b2)), ((b)));
					return;
				case 4:
					num = ((value != null) ? 14 : 18);
					break;
				case 3:
					value._animatedParameters = list;
					return;
				case 21:
					list = value._animatedParameters;
					goto IL_0207;
				case 19:
					list = null;
					goto IL_0207;
				case 20:
					value = new AnimationDataCollection();
					num = (MemoryPackSerializer.release ? 12 : 11);
					break;
				case 5:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02cc;
				case 16:
					num = ((b <= b2) ? 13 : 9);
					break;
				case 14:
					{
						list = value._animatedParameters;
						ListFormatter.DeserializePackable(ref reader, ref *(List<VGame.ModelView.UniScript.Timeline.AnimatedParameter?>?*)((UIntPtr)(&list)));
						goto IL_0296;
					}
					IL_0207:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 2);
						break;
					}
					goto IL_009d;
					IL_0296:
					num = 3;
					break;
					IL_00fd:
					num = 20;
					break;
					IL_02cc:
					num2 = num3;
					num = 8;
					break;
					IL_009d:
					num = 10;
					break;
				}
			}
		}
	}
}
