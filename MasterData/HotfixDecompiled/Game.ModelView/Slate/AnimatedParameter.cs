namespace Slate
{
	[Serializable]
	public class AnimatedParameter : IAnimatableData, ISerializationCallbackReceiver
	{
		[Serializable]
		private class SerializationMetaData
		{
			public string parameterName;

			public string declaringTypeName;

			public string transformHierarchyPath;

			public ParameterType parameterType;

			public System.Type declaringType { get; private set; }

			public PropertyInfo property { get; private set; }

			public FieldInfo field { get; private set; }

			public System.Type animatedType { get; private set; }

			public void Deserialize()
			{
				int num = 6;
				SerializationMetaData serializationMetaData3 = default;
				SerializationMetaData serializationMetaData4 = default;
				SerializationMetaData serializationMetaData = default;
				object obj = default;
				while (true)
				{
					SerializationMetaData serializationMetaData2;
					object obj2;
					switch (num)
					{
					case 3:
					{
						SerializationMetaData serializationMetaData5 = serializationMetaData3;
						if (!(((Slate.AnimatedParameter.SerializationMetaData)(this)).field != null))
						{
							serializationMetaData4 = serializationMetaData5;
							num = 4;
						}
						else
						{
							serializationMetaData4 = serializationMetaData5;
							num = 0;
						}
						break;
					}
					case 4:
						serializationMetaData2 = serializationMetaData4;
						obj2 = null;
						goto IL_016a;
					default:
						((Slate.AnimatedParameter.SerializationMetaData)(this)).declaringType = (System.Type)(Slate.ReflectionTools.GetType((string)(declaringTypeName)));
						if (((Slate.AnimatedParameter.SerializationMetaData)(this)).declaringType != null)
						{
							num = 5;
							break;
						}
						return;
					case 5:
						((Slate.AnimatedParameter.SerializationMetaData)(this)).property = (PropertyInfo)(Slate.ReflectionTools.GetRelativeMember((System.Type)(((Slate.AnimatedParameter.SerializationMetaData)(this)).declaringType), (string)(parameterName)) as PropertyInfo);
						((Slate.AnimatedParameter.SerializationMetaData)(this)).field = (FieldInfo)(Slate.ReflectionTools.GetRelativeMember((System.Type)(((Slate.AnimatedParameter.SerializationMetaData)(this)).declaringType), (string)(parameterName)) as FieldInfo);
						if (!(((Slate.AnimatedParameter.SerializationMetaData)(this)).property != null))
						{
							serializationMetaData3 = this;
							num = 3;
						}
						else
						{
							serializationMetaData3 = this;
							num = 1;
						}
						break;
					case 0:
						serializationMetaData2 = serializationMetaData4;
						obj2 = ((Slate.AnimatedParameter.SerializationMetaData)(this)).field.FieldType;
						goto IL_016a;
					case 1:
						serializationMetaData2 = serializationMetaData3;
						obj2 = ((Slate.AnimatedParameter.SerializationMetaData)(this)).property.PropertyType;
						goto IL_016a;
					case 2:
						{
							((Slate.AnimatedParameter.SerializationMetaData)(serializationMetaData)).animatedType = (System.Type)(obj);
							return;
						}
						IL_016a:
						obj = obj2;
						serializationMetaData = serializationMetaData2;
						num = 2;
						break;
					}
				}
			}
		}

		public enum ParameterType
		{
			NotSet,
			Property,
			Field
		}

		[CompilerGenerated]
		private static Action<IAnimatableData> m_onParameterChanged;

		[SerializeField]
		private string _serializedData;

		[SerializeField]
		private bool _isDisabled;

		[SerializeField]
		private AnimationCurve[] _curves;

		[SerializeField]
		private string _scriptExpression;

		[NonSerialized]
		private SerializationMetaData _data;

		[NonSerialized]
		private IAnimatedParameterModel _parameterModel;

		private static Dictionary<System.Type, System.Type> parameterModelsMap;

		public static readonly System.Type[] supportedTypes;

		[NonSerialized]
		private object _animatableAttribute;

		[NonSerialized]
		private object _resolvedMemberObject;

		public bool enabled => (_isDisabled ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));

		private string serializedData
		{
			get
			{
				return _serializedData;
			}
			set
			{
				_serializedData = value;
			}
		}

		private SerializationMetaData data
		{
			get
			{
								goto __obf_state_325_default;
				__obf_state_325_1:
					_data = JsonUtility.FromJson<Slate.AnimatedParameter.SerializationMetaData>((string)(((Slate.AnimatedParameter)(this)).serializedData));
					((Slate.AnimatedParameter.SerializationMetaData)(_data)).Deserialize();
					goto IL_001a;
				__obf_state_325_default:
					if (_data == null)
					{
						goto __obf_state_325_1;
					}
					goto IL_001a;
				__obf_state_325_0:
					{
						return _data;
					}
				IL_001a:
					goto __obf_state_325_0;


			}
		}

		public IAnimatedParameterModel parameterModel
		{
			get
			{
				System.Type value = default;
								goto __obf_state_326_default;
				__obf_state_326_default:
					if (_parameterModel == null)
					{
						goto __obf_state_326_3;
					}
					goto IL_001e;
				__obf_state_326_2:
					_parameterModel = Activator.CreateInstance(value) as IAnimatedParameterModel;
					goto IL_001e;
				__obf_state_326_3:
					value = null;
					if (parameterModelsMap.TryGetValue(((Slate.AnimatedParameter)(this)).animatedType, out value))
					{
						goto __obf_state_326_2;
					}
					goto IL_001e;
				__obf_state_326_0:
					{
						return _parameterModel;
					}
				IL_001e:
					goto __obf_state_326_0;


			}
		}

		public AnimationCurve[] curves
		{
			get
			{
				return _curves;
			}
			private set
			{
				_curves = value;
			}
		}

		public string scriptExpression
		{
			get
			{
				return _scriptExpression;
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (_scriptExpression != value)
						{
							break;
						}
						return;
					case 1:
						((Slate.AnimatedParameter)(this)).RecordUndo();
						_scriptExpression = value;
						return;
					}
					num = 1;
				}
			}
		}

		public bool hasActiveExpression => (string.IsNullOrEmpty(((Slate.AnimatedParameter)(this)).scriptExpression) ? 1 : 0) == 0;

		public string parameterName => ((Slate.AnimatedParameter)(this)).data.parameterName;

		public System.Type animatedType => ((Slate.AnimatedParameter.SerializationMetaData)(((Slate.AnimatedParameter)(this)).data)).animatedType;

		public ParameterType parameterType => ((Slate.AnimatedParameter)(this)).data.parameterType;

		public string transformHierarchyPath => ((Slate.AnimatedParameter)(this)).data.transformHierarchyPath;

		public System.Type declaringType => ((Slate.AnimatedParameter.SerializationMetaData)(((Slate.AnimatedParameter)(this)).data)).declaringType;

		public PropertyInfo property => ((Slate.AnimatedParameter.SerializationMetaData)(((Slate.AnimatedParameter)(this)).data)).property;

		public FieldInfo field => ((Slate.AnimatedParameter.SerializationMetaData)(((Slate.AnimatedParameter)(this)).data)).field;

		public bool isProperty => ((Slate.AnimatedParameter)(this)).parameterType == (ParameterType)ExprUtility.Xor((-2097817526), (-2097817525));

		public IKeyable keyable { get; private set; }

		private float[] snapshot { get; set; }

		private float[] lastEval { get; set; }

		private Transform virtualTransformParent { get; set; }

		public object targetObject
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (((Slate.AnimatedParameter)(this)).keyable == null)
						{
							return null;
						}
						break;
					case 1:
						return ((Slate.IKeyable)(((Slate.AnimatedParameter)(this)).keyable)).animatedParametersTarget;
					}
					num = 1;
				}
			}
		}

		public AnimatableParameterAttribute animatableAttribute
		{
			get
			{
				object obj = default;
				MemberInfo memberInfo = default;
								goto __obf_state_327_default;
				__obf_state_327_1:
					obj = Slate.ReflectionTools.RTGetAttribute<Slate.AnimatableParameterAttribute>((MemberInfo)(memberInfo), (((byte)(1))) != 0);
					if (obj == null)
					{
						obj = new object();
					}
					goto __obf_state_327_4;
				__obf_state_327_default:
					if (_animatableAttribute == null)
					{
						goto __obf_state_327_3;
					}
					goto IL_0050;
				__obf_state_327_4:
					_animatableAttribute = obj;
					goto IL_0050;
				__obf_state_327_3:
					memberInfo = ((Slate.AnimatedParameter)(this)).GetMemberInfo();
					if (memberInfo == null)
					{
						return null;
					}
					goto __obf_state_327_1;
				__obf_state_327_0:
					{
						return _animatableAttribute as AnimatableParameterAttribute;
					}
				IL_0050:
					goto __obf_state_327_0;


			}
		}

		public bool isExternal => ((Slate.AnimatedParameter)(this)).animatableAttribute == null;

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
						return ((Slate.AnimatedParameter)(this)).field != null;
					case 3:
						if (((Slate.AnimatedParameter)(this)).data != null)
						{
							num = 5;
							break;
						}
						goto IL_007f;
					default:
						if (!string.IsNullOrEmpty(((Slate.AnimatedParameter)(this)).serializedData))
						{
							num = 3;
							break;
						}
						goto IL_007f;
					case 0:
						return (byte)(0) != 0;
					case 5:
						num = (((Slate.AnimatedParameter)(this)).isProperty ? 4 : 1);
						break;
					case 4:
						{
							return ((Slate.AnimatedParameter)(this)).property != null;
						}
						IL_007f:
						num = 0;
						break;
					}
				}
			}
		}

		public static event Action<IAnimatableData> onParameterChanged
		{
			[CompilerGenerated]
			add
			{
				Action<IAnimatableData> action = AnimatedParameter.m_onParameterChanged;
				while (true)
				{
					switch (0)
					{
					}
					Action<IAnimatableData> action2 = action;
					Action<IAnimatableData> value2 = (Action<IAnimatableData>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref AnimatedParameter.m_onParameterChanged, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				Action<IAnimatableData> action = AnimatedParameter.m_onParameterChanged;
				while (true)
				{
					switch (0)
					{
					}
					Action<IAnimatableData> action2 = action;
					Action<IAnimatableData> value2 = (Action<IAnimatableData>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref AnimatedParameter.m_onParameterChanged, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			((Slate.AnimatedParameter)(this)).serializedData = (string)(JsonUtility.ToJson((((Slate.AnimatedParameter)(this)).data)));
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			_data = ((Slate.AnimatedParameter)(this)).data;
			_parameterModel = ((Slate.AnimatedParameter)(this)).parameterModel;
		}

		public void SetEnabled(bool value, float time)
		{
						goto __obf_state_328_default;
			__obf_state_328_3:
				((Slate.AnimatedParameter)(this)).SetCurrentValue((((Slate.AnimatedParameter)(this)).snapshot));
				goto IL_0026;
			__obf_state_328_5:
				((Slate.AnimatedParameter)(this)).RecordUndo();
				_isDisabled = (value ? 1 : 0) == 0;
				if (time > 1913848805)
				{
					goto __obf_state_328_2;
				}
				goto IL_007f;
			__obf_state_328_4:
				((Slate.AnimatedParameter)(this)).Evaluate((time), (1913848805), (1908845755));
				goto IL_007f;
			__obf_state_328_default:
				if (((Slate.AnimatedParameter)(this)).enabled != value)
				{
					goto __obf_state_328_5;
				}
				return;
			__obf_state_328_2:
				if (((Slate.AnimatedParameter)(this)).snapshot != null)
				{
					if (!value)
					{
						goto __obf_state_328_3;
					}
					goto IL_0026;
				}
				goto IL_007f;
			__obf_state_328_0:
				{
					((Slate.AnimatedParameter)(this)).NotifyChange();
					return;
				}
			IL_007f:
				goto __obf_state_328_0;
			IL_0026:
				if (value)
				{
					goto __obf_state_328_4;
				}
				goto IL_007f;


		}

		static AnimatedParameter()
		{
			int num = 4;
			int num2 = default;
			DecoratorAttribute decoratorAttribute = default;
			System.Type type2 = default;
			System.Type[] array = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += 1;
					goto IL_00e8;
				case 6:
					parameterModelsMap[decoratorAttribute.targetType] = type2;
					goto IL_00af;
				case 0:
					UnityEngine.Debug.LogError(($"{type2.Name} is missing the Decorator attribute"));
					goto IL_00af;
				case 5:
					num = ((num2 < array.Length) ? 3 : 1);
					break;
				default:
					parameterModelsMap = new Dictionary<System.Type, System.Type>();
					array = Slate.ReflectionTools.GetImplementationsOf((System.Type)(typeof(IAnimatedParameterModel)));
					num2 = 0;
					goto IL_00e8;
				case 3:
					type2 = array[num2];
					decoratorAttribute = Slate.ReflectionTools.RTGetAttribute<Slate.DecoratorAttribute>((System.Type)(type2), (((byte)(0))) != 0);
					num = ((decoratorAttribute != null) ? 6 : 0);
					break;
				case 1:
					{
						supportedTypes = ((IEnumerable<System.Type>)(parameterModelsMap.Keys)).ToArray();
						return;
					}
					IL_00af:
					num = 2;
					break;
					IL_00e8:
					num = 5;
					break;
				}
			}
		}

		public AnimatedParameter(IKeyable keyable, System.Type type, string memberPath, string transformPath)
		{
			int num = 1;
			MemberInfo memberInfo = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Slate.AnimatedParameter)(this)).ConstructWithField((FieldInfo)((FieldInfo)memberInfo), (System.Type)(type), (string)(memberPath), (string)(transformPath));
					return;
				case 4:
					((Slate.AnimatedParameter)(this)).ConstructWithProperty((PropertyInfo)((PropertyInfo)memberInfo), (System.Type)(type), (string)(memberPath), (string)(transformPath));
					return;
				case 0:
					num = ((!(memberInfo is FieldInfo)) ? 3 : 2);
					continue;
				case 3:
					UnityEngine.Debug.LogError(("MemberInfo provided is neither Property, nor Field, or can't be found."));
					return;
				}
				base..ctor();
				((Slate.AnimatedParameter)(this)).keyable = (Slate.IKeyable)(keyable);
				memberInfo = Slate.ReflectionTools.GetRelativeMember((System.Type)(type), (string)(memberPath));
				num = ((memberInfo is PropertyInfo) ? 4 : 0);
			}
		}

		private void ConstructWithField(FieldInfo targetField, System.Type type, string memberPath, string transformPath)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					UnityEngine.Debug.LogError(("Static Fields are not supported"));
					return;
				case 3:
					num = ((!targetField.IsStatic) ? 2 : 0);
					break;
				default:
					num = ((!((IEnumerable<System.Type>)(supportedTypes)).Contains((System.Type)(targetField.FieldType))) ? 1 : 3);
					break;
				case 1:
					UnityEngine.Debug.LogError(($"Type '{targetField.FieldType}' is not supported for animation"));
					return;
				case 2:
				{
					SerializationMetaData serializationMetaData = new SerializationMetaData();
					serializationMetaData.parameterType = (ParameterType)2;
					serializationMetaData.parameterName = memberPath;
					serializationMetaData.declaringTypeName = type.FullName;
					serializationMetaData.transformHierarchyPath = transformPath;
					((Slate.AnimatedParameter)(this)).serializedData = (string)(JsonUtility.ToJson((serializationMetaData)));
					((Slate.AnimatedParameter)(this)).InitializeCurves();
					return;
				}
				}
			}
		}

		private void ConstructWithProperty(PropertyInfo targetProperty, System.Type type, string memberPath, string transformPath)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = (((IEnumerable<System.Type>)(supportedTypes)).Contains((System.Type)(targetProperty.PropertyType)) ? 7 : 6);
					break;
				case 2:
					UnityEngine.Debug.LogError(("Static Properties are not supported"));
					return;
				case 7:
					if (targetProperty.CanRead)
					{
						num = 3;
						break;
					}
					goto IL_009a;
				case 6:
					UnityEngine.Debug.LogError(($"Type '{targetProperty.PropertyType}' is not supported for animation"));
					return;
				case 4:
					num = ((!Slate.ReflectionTools.RTGetGetMethod((PropertyInfo)(targetProperty)).IsStatic) ? 0 : 2);
					break;
				case 5:
					UnityEngine.Debug.LogError(("Animated Property must be able to both read and write"));
					return;
				case 3:
					if (targetProperty.CanWrite)
					{
						num = 4;
						break;
					}
					goto IL_009a;
				case 0:
					{
						SerializationMetaData serializationMetaData = new SerializationMetaData();
						serializationMetaData.parameterType = (ParameterType)(1);
						serializationMetaData.parameterName = memberPath;
						serializationMetaData.declaringTypeName = type.FullName;
						serializationMetaData.transformHierarchyPath = transformPath;
						((Slate.AnimatedParameter)(this)).serializedData = (string)(JsonUtility.ToJson((serializationMetaData)));
						((Slate.AnimatedParameter)(this)).InitializeCurves();
						return;
					}
					IL_009a:
					num = 5;
					break;
				}
			}
		}

		public MemberInfo GetMemberInfo()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((Slate.AnimatedParameter)(this)).field;
				case 3:
					num = (((Slate.AnimatedParameter)(this)).isProperty ? 1 : 0);
					continue;
				case 1:
					return ((Slate.AnimatedParameter)(this)).property;
				}
				if (((Slate.AnimatedParameter)(this)).isValid)
				{
					num = 3;
					continue;
				}
				return null;
			}
		}

		public AnimationCurve[] GetCurves()
		{
			return ((Slate.AnimatedParameter)(this)).curves;
		}

		public bool CompareTo(AnimatedParameter other)
		{
						goto __obf_state_329_default;
			__obf_state_329_default:
				if (((Slate.AnimatedParameter)(this)).parameterName == ((Slate.AnimatedParameter)(other)).parameterName)
				{
					goto __obf_state_329_1;
				}
				goto IL_004d;
			__obf_state_329_1:
				if (((Slate.AnimatedParameter)(this)).declaringType == ((Slate.AnimatedParameter)(other)).declaringType)
				{
					goto __obf_state_329_3;
				}
				goto IL_004d;
			__obf_state_329_3:
				return ((Slate.AnimatedParameter)(this)).transformHierarchyPath == ((Slate.AnimatedParameter)(other)).transformHierarchyPath;
			__obf_state_329_2:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_004d:
				goto __obf_state_329_2;


		}

		private void InitializeCurves()
		{
			int num2 = default;
						goto __obf_state_330_default;
			__obf_state_330_default:
				((Slate.AnimatedParameter)(this)).curves = (new AnimationCurve[((Slate.IAnimatedParameterModel)(((Slate.AnimatedParameter)(this)).parameterModel)).RequiredCurvesCount()]);
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0056;
			__obf_state_330_0:
				((Slate.AnimatedParameter)(this)).curves[num2] = new AnimationCurve();
				num2 += 1;
				goto IL_0056;
			__obf_state_330_2:
				{
					if (num2 < ((Slate.AnimatedParameter)(this)).curves.Length)
					{
						goto __obf_state_330_0;
					}
					return;
				}
			IL_0056:
				goto __obf_state_330_2;


		}

		public void Validate(IKeyable keyable)
		{
			((Slate.AnimatedParameter)(this)).keyable = (Slate.IKeyable)(keyable);
		}

		public void SetVirtualTransformParent(Transform virtualTransformParent)
		{
			((Slate.AnimatedParameter)(this)).virtualTransformParent = (Transform)(virtualTransformParent);
		}

		public void SetSnapshot()
		{
			int num = 1;
			AnimatedParameter animatedParameter2 = default;
			float[] array2 = default;
			AnimatedParameter animatedParameter = default;
			object obj = default;
			while (true)
			{
				AnimatedParameter animatedParameter3;
				object obj2;
				switch (num)
				{
				case 0:
					animatedParameter3 = animatedParameter2;
					obj2 = ((IEnumerable<float>)(array2)).ToArray();
					goto IL_0097;
				default:
					if (((Slate.AnimatedParameter)(this)).isValid)
					{
						num = 2;
						break;
					}
					return;
				case 4:
					animatedParameter3 = animatedParameter2;
					obj2 = null;
					goto IL_0097;
				case 2:
				{
					((Slate.AnimatedParameter)(this)).snapshot = (((Slate.AnimatedParameter)(this)).GetCurrentValueAsFloats());
					float[] array = ((Slate.AnimatedParameter)(this)).snapshot;
					if (array == null)
					{
						array2 = array;
						animatedParameter2 = this;
						num = 4;
					}
					else
					{
						array2 = array;
						animatedParameter2 = this;
						num = 0;
					}
					break;
				}
				case 3:
					{
						((Slate.AnimatedParameter)(animatedParameter)).lastEval = ((float[])obj);
						return;
					}
					IL_0097:
					obj = obj2;
					animatedParameter = animatedParameter3;
					num = 3;
					break;
				}
			}
		}

		public bool TryAutoKey(float time)
		{
			int num = 10;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((Slate.AnimatedParameter)(this)).isExternal)
					{
						num = 5;
						break;
					}
					goto IL_00c5;
				case 9:
					if (((Slate.AnimatedParameter)(this)).isValid)
					{
						num = 4;
						break;
					}
					goto IL_008e;
				case 6:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 8:
					if (!((Slate.AnimatedParameter)(this)).HasAnyKey())
					{
						num = 1;
						break;
					}
					goto IL_00c5;
				case 4:
					if (((Slate.AnimatedParameter)(this)).enabled)
					{
						num = 8;
						break;
					}
					goto IL_008e;
				default:
					num = ((!((Slate.AnimatedParameter)(this)).hasActiveExpression) ? 9 : 0);
					break;
				case 2:
					((Slate.AnimatedParameter)(this)).SetKeyCurrent((time));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 7:
					num = (((Slate.AnimatedParameter)(this)).HasChanged() ? 2 : 3);
					break;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00c5:
					num = 7;
					break;
					IL_008e:
					num = 6;
					break;
				}
			}
		}

		public void Evaluate(float time, float previousTime, float weight = 1f)
		{
						goto __obf_state_331_default;
			__obf_state_331_1:
				if (!((Slate.AnimatedParameter)(this)).targetObject.Equals(null))
				{
					goto __obf_state_331_0;
				}
				return;
			__obf_state_331_3:
				((Slate.AnimatedParameter)(this)).Evaluate_1_Curves((time), (previousTime), (weight));
				return;
			__obf_state_331_2:
				if (((Slate.AnimatedParameter)(this)).targetObject != null)
				{
					goto __obf_state_331_1;
				}
				return;
			__obf_state_331_0:
				if (!((Slate.AnimatedParameter)(this)).Evaluate_2_Expression((time), (previousTime), (weight)))
				{
					goto __obf_state_331_3;
				}
				return;
			__obf_state_331_default:
				if (!((Slate.AnimatedParameter)(this)).enabled)
				{
					return;
				}
				goto __obf_state_331_2;


		}

		private void Evaluate_1_Curves(float time, float previousTime, float weight = 1f)
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((Slate.AnimatedParameter)(this)).snapshot.Length != ((Slate.AnimatedParameter)(this)).curves.Length)
					{
						return;
					}
					num = 3;
					break;
				case 3:
					num2 = 0;
					goto IL_004e;
				case 6:
					if (((Slate.AnimatedParameter)(this)).curves.Length != 0)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					num = ((num2 >= ((Slate.AnimatedParameter)(this)).curves.Length) ? 2 : 10);
					break;
				case 9:
					if (((Slate.AnimatedParameter)(this)).lastEval != null)
					{
						num = 5;
						break;
					}
					return;
				case 5:
					if (((Slate.AnimatedParameter)(this)).lastEval.Length != ((Slate.AnimatedParameter)(this)).curves.Length)
					{
						return;
					}
					num = 8;
					break;
				case 8:
					if (((Slate.AnimatedParameter)(this)).snapshot != null)
					{
						num = 7;
						break;
					}
					return;
				case 1:
					if (!((Slate.AnimatedParameter)(this)).HasAnyKey())
					{
						return;
					}
					num = 9;
					break;
				default:
					if (((Slate.AnimatedParameter)(this)).curves != null)
					{
						num = 6;
						break;
					}
					return;
				case 10:
					((Slate.AnimatedParameter)(this)).lastEval[num2] = Mathf.LerpUnclamped((((Slate.AnimatedParameter)(this)).snapshot[num2]), (((AnimationCurve)(((Slate.AnimatedParameter)(this)).curves[num2])).Evaluate((time))), (weight));
					num2 += 1;
					goto IL_004e;
				case 2:
					{
						((Slate.AnimatedParameter)(this)).SetCurrentValue((((Slate.AnimatedParameter)(this)).lastEval));
						return;
					}
					IL_004e:
					num = 0;
					break;
				}
			}
		}

		private bool Evaluate_2_Expression(float time, float previousTime, float weight = 1f)
		{
			return (byte)(0) != 0;
		}

		public void RestoreSnapshot()
		{
						goto __obf_state_332_default;
			__obf_state_332_0:
				if (!((Slate.AnimatedParameter)(this)).enabled)
				{
					return;
				}
				goto __obf_state_332_3;
			__obf_state_332_3:
				if (((Slate.AnimatedParameter)(this)).snapshot != null)
				{
					goto __obf_state_332_2;
				}
				goto IL_0026;
			__obf_state_332_default:
				if (!((Slate.AnimatedParameter)(this)).isValid)
				{
					return;
				}
				goto __obf_state_332_0;
			__obf_state_332_2:
				if (((Slate.AnimatedParameter)(this)).isExternal)
				{
					goto __obf_state_332_4;
				}
				goto IL_0026;
			__obf_state_332_4:
				((Slate.AnimatedParameter)(this)).SetCurrentValue((((Slate.AnimatedParameter)(this)).snapshot));
				goto IL_0026;
			__obf_state_332_5:
				{
					((Slate.AnimatedParameter)(this)).lastEval = (null);
					((Slate.AnimatedParameter)(this)).snapshot = (null);
					return;
				}
			IL_0026:
				goto __obf_state_332_5;


		}

		public object GetEvalValue(float time)
		{
			int num = 1;
			float[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					array[num2] = ((AnimationCurve)(((Slate.AnimatedParameter)(this)).curves[num2])).Evaluate((time));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0026;
				case 0:
					num = ((num2 < ((Slate.AnimatedParameter)(this)).curves.Length) ? 3 : 2);
					break;
				default:
					array = new float[((Slate.AnimatedParameter)(this)).curves.Length];
					num2 = 0;
					goto IL_0026;
				case 2:
					{
						return ((Slate.IAnimatedParameterModel)(((Slate.AnimatedParameter)(this)).parameterModel)).ConvertToObject((array));
					}
					IL_0026:
					num = 0;
					break;
				}
			}
		}

		public object ResolvedMemberObject()
		{
			int num = 6;
			GameObject gameObject = default;
			Transform transform = default;
			object obj4 = default;
			object obj = default;
			object resolvedMemberObject = default;
			while (true)
			{
				object obj3;
				object obj2;
				switch (num)
				{
				case 9:
					obj3 = ((GameObject)(gameObject)).GetComponent((System.Type)(((Slate.AnimatedParameter)(this)).declaringType));
					goto IL_0234;
				case 1:
					obj2 = ((UnityEngine.Component)(transform)).gameObject;
					goto IL_0226;
				case 3:
					if (((Slate.AnimatedParameter)(this)).snapshot != null)
					{
						num = 5;
						break;
					}
					goto IL_01dc;
				case 7:
					gameObject = (GameObject)((Slate.AnimatedParameter)(this)).targetObject;
					if (!string.IsNullOrEmpty(((Slate.AnimatedParameter)(this)).transformHierarchyPath))
					{
						num = 13;
						break;
					}
					goto IL_0152;
				case 14:
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					obj3 = null;
					goto IL_0234;
				case 8:
					resolvedMemberObject = obj4;
					goto IL_00ff;
				case 2:
					if (_resolvedMemberObject != null)
					{
						num = 11;
						break;
					}
					goto IL_01dc;
				case 5:
					return _resolvedMemberObject;
				case 11:
					if (!_resolvedMemberObject.Equals(null))
					{
						num = 3;
						break;
					}
					goto IL_01dc;
				default:
					if (((Slate.AnimatedParameter)(this)).targetObject != null)
					{
						num = 10;
						break;
					}
					goto IL_01cf;
				case 13:
					transform = Slate.UnityObjectUtility.ResolveTransformPath((Transform)(((GameObject)(gameObject)).transform), (string)(((Slate.AnimatedParameter)(this)).transformHierarchyPath));
					if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_0226;
					}
					num = 1;
					break;
				case 0:
					gameObject = (GameObject)obj;
					goto IL_0152;
				case 4:
					resolvedMemberObject = ((Slate.AnimatedParameter)(this)).targetObject;
					if (((Slate.AnimatedParameter)(this)).targetObject is GameObject)
					{
						num = 7;
						break;
					}
					goto IL_00ff;
				case 10:
					if (!((Slate.AnimatedParameter)(this)).targetObject.Equals(null))
					{
						num = 2;
						break;
					}
					goto IL_01cf;
				case 12:
					{
						resolvedMemberObject = Slate.ReflectionTools.GetRelativeMemberParent((resolvedMemberObject), (string)(((Slate.AnimatedParameter)(this)).parameterName));
						return _resolvedMemberObject = resolvedMemberObject;
					}
					IL_0226:
					obj = obj2;
					num = 0;
					break;
					IL_0152:
					num = 14;
					break;
					IL_01cf:
					return null;
					IL_0234:
					obj4 = obj3;
					num = 8;
					break;
					IL_01dc:
					num = 4;
					break;
					IL_00ff:
					num = 12;
					break;
				}
			}
		}

		public object GetCurrentValueAsObject()
		{
			return ((Slate.IAnimatedParameterModel)(((Slate.AnimatedParameter)(this)).parameterModel)).ConvertToObject((((Slate.AnimatedParameter)(this)).GetCurrentValueAsFloats()));
		}

		private float[] GetCurrentValueAsFloats()
		{
			object obj = default;
			Vector3 vector = default;
			Transform transform = default;
						goto __obf_state_333_default;
			__obf_state_333_11:
				if (obj is Transform)
				{
					goto __obf_state_333_12;
				}
				goto IL_02ba;
			__obf_state_333_0:
				vector = ((Transform)(transform)).localScale;
				goto IL_026d;
			__obf_state_333_3:
				vector = Slate.UnityObjectUtility.GetLocalEulerAngles((Transform)(transform));
				if ((UnityEngine.Object)(((Slate.AnimatedParameter)(this)).virtualTransformParent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_333_2;
				}
				goto IL_028e;
			__obf_state_333_6:
				if (((Slate.AnimatedParameter)(this)).parameterName == "localEulerAngles")
				{
					goto __obf_state_333_3;
				}
				goto IL_028e;
			__obf_state_333_10:
				vector = ((Transform)(transform)).localPosition;
				if ((UnityEngine.Object)(((Slate.AnimatedParameter)(this)).virtualTransformParent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_333_14;
				}
				goto IL_01e4;
			__obf_state_333_7:
				vector = (vector) - (Slate.UnityObjectUtility.GetLocalEulerAngles((Transform)(((Slate.AnimatedParameter)(this)).virtualTransformParent)));
				goto IL_028e;
			__obf_state_333_4:
				{
					float[] array = new float[3];
					array[ExprUtility.Multiply((-1691519837), (0))] = vector.x;
					array[1] = vector.y;
					array[2] = vector.z;
					return array;
				}
			__obf_state_333_1:
				if (((Slate.AnimatedParameter)(this)).parameterName == "localScale")
				{
					goto __obf_state_333_0;
				}
				goto IL_026d;
			__obf_state_333_default:
				if (!((Slate.AnimatedParameter)(this)).isValid)
				{
					return null;
				}
				goto __obf_state_333_13;
			__obf_state_333_5:
				transform = obj as Transform;
				vector = default;
				if (((Slate.AnimatedParameter)(this)).parameterName == "localPosition")
				{
					goto __obf_state_333_10;
				}
				goto IL_01e4;
			__obf_state_333_15:
				if (obj.Equals(null))
				{
					goto IL_02e3;
				}
				goto __obf_state_333_11;
			__obf_state_333_13:
				obj = ((Slate.AnimatedParameter)(this)).ResolvedMemberObject();
				if (obj != null)
				{
					goto __obf_state_333_15;
				}
				goto IL_02e3;
			__obf_state_333_2:
				if ((UnityEngine.Object)(((Transform)(transform)).parent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_333_7;
				}
				goto IL_028e;
			__obf_state_333_9:
				vector = ((Transform)(((Slate.AnimatedParameter)(this)).virtualTransformParent)).InverseTransformPoint((vector));
				goto IL_01e4;
			__obf_state_333_12:
				if (((Slate.AnimatedParameter)(this)).animatedType == typeof(Vector3))
				{
					goto __obf_state_333_5;
				}
				goto IL_02ba;
			__obf_state_333_14:
				if ((UnityEngine.Object)(((Transform)(transform)).parent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_333_9;
				}
				goto IL_01e4;
			__obf_state_333_8:
				{
					return ((Slate.IAnimatedParameterModel)(((Slate.AnimatedParameter)(this)).parameterModel)).GetDirect((obj), (MemberInfo)(((Slate.AnimatedParameter)(this)).GetMemberInfo()));
				}
			IL_026d:
				goto __obf_state_333_4;
			IL_01e4:
				goto __obf_state_333_6;
			IL_02e3:
				return null;
			IL_02ba:
				goto __obf_state_333_8;
			IL_028e:
				goto __obf_state_333_1;


		}

		public void SetCurrentValue(object value)
		{
			((Slate.AnimatedParameter)(this)).SetCurrentValue((((Slate.IAnimatedParameterModel)(((Slate.AnimatedParameter)(this)).parameterModel)).ConvertToFloats((value))));
		}

		private void SetCurrentValue(float[] floats)
		{
			int num = 7;
			object obj = default;
			Transform transform = default;
			Vector3 vector = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					obj = ((Slate.AnimatedParameter)(this)).ResolvedMemberObject();
					if (obj != null)
					{
						num = 6;
						break;
					}
					return;
				case 5:
					((Transform)(transform)).localScale = (vector);
					return;
				case 13:
					num = ((!(((Slate.AnimatedParameter)(this)).parameterName == "localEulerAngles")) ? 8 : 15);
					break;
				case 2:
					((Transform)(transform)).localPosition = (vector);
					return;
				case 4:
					if (obj is Transform)
					{
						num = 0;
						break;
					}
					goto IL_01ef;
				case 14:
					transform = obj as Transform;
					vector = new Vector3(floats[0], floats[1], floats[2]);
					num = ((((Slate.AnimatedParameter)(this)).parameterName == "localPosition") ? 11 : 13);
					break;
				case 16:
					if ((UnityEngine.Object)(((Transform)(transform)).parent) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0227;
				default:
					if (!((Slate.AnimatedParameter)(this)).isValid)
					{
						return;
					}
					num = 17;
					break;
				case 1:
					if ((UnityEngine.Object)(((Transform)(transform)).parent) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_01b2;
				case 9:
					vector = (vector) + (Slate.UnityObjectUtility.GetLocalEulerAngles((Transform)(((Slate.AnimatedParameter)(this)).virtualTransformParent)));
					goto IL_0227;
				case 6:
					if (obj.Equals(null))
					{
						return;
					}
					num = 4;
					break;
				case 3:
					vector = ((Transform)(((Slate.AnimatedParameter)(this)).virtualTransformParent)).TransformPoint((vector));
					goto IL_01b2;
				case 0:
					if (((Slate.AnimatedParameter)(this)).animatedType == typeof(Vector3))
					{
						num = 14;
						break;
					}
					goto IL_01ef;
				case 11:
					if ((UnityEngine.Object)(((Slate.AnimatedParameter)(this)).virtualTransformParent) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_01b2;
				case 10:
					Slate.UnityObjectUtility.SetLocalEulerAngles((Transform)(transform), (vector));
					return;
				case 15:
					if ((UnityEngine.Object)(((Slate.AnimatedParameter)(this)).virtualTransformParent) != (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_0227;
				case 8:
					if (((Slate.AnimatedParameter)(this)).parameterName == "localScale")
					{
						num = 5;
						break;
					}
					goto IL_01ef;
				case 12:
					{
						((Slate.IAnimatedParameterModel)(((Slate.AnimatedParameter)(this)).parameterModel)).SetDirect((obj), (MemberInfo)(((Slate.AnimatedParameter)(this)).GetMemberInfo()), (floats));
						return;
					}
					IL_0227:
					num = 10;
					break;
					IL_01b2:
					num = 2;
					break;
					IL_01ef:
					num = 12;
					break;
				}
			}
		}

		public bool HasChanged()
		{
			int num = 1;
			int num2 = default;
			float[] array = default;
			float[] array2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_003d;
				case 8:
					if (array.Length == array2.Length)
					{
						num = 5;
						break;
					}
					goto IL_00a4;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_003d;
				case 4:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 10:
					if (num2 < array.Length)
					{
						num = 9;
						break;
					}
					goto IL_00a4;
				default:
					array = ((Slate.AnimatedParameter)(this)).lastEval;
					num = ((array == null) ? 2 : 6);
					break;
				case 6:
					array2 = ((Slate.AnimatedParameter)(this)).GetCurrentValueAsFloats();
					num = ((array2 != null) ? 8 : 4);
					break;
				case 9:
					num = ((Mathf.Abs((ExprUtility.Subtract((array[num2]), (array2[num2])))) > 269102542) ? 7 : 0);
					break;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_00a4:
					num = 3;
					break;
					IL_003d:
					num = 10;
					break;
				}
			}
		}

		public bool HasAnyKey()
		{
			return Slate.CurveUtility.HasAnyKey((((Slate.AnimatedParameter)(this)).curves));
		}

		public bool HasKey(float time)
		{
			return Slate.CurveUtility.HasKey((time), (((Slate.AnimatedParameter)(this)).curves));
		}

		public float GetKeyNext(float time)
		{
			return Slate.CurveUtility.GetKeyNext((time), (((Slate.AnimatedParameter)(this)).curves));
		}

		public float GetKeyPrevious(float time)
		{
			return Slate.CurveUtility.GetKeyPrevious((time), (((Slate.AnimatedParameter)(this)).curves));
		}

		public bool TryKeyIdentity(float time)
		{
			return (byte)(0) != 0;
		}

		public void SetKeyCurrent(float time)
		{
		}

		public void RemoveKey(float time)
		{
		}

		public void SetPreWrapMode(WrapMode mode)
		{
			int num = 0;
			int num2 = default;
			AnimationCurve[] array = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 >= array.Length) ? 1 : 2);
					break;
				default:
					((Slate.AnimatedParameter)(this)).RecordUndo();
					array = ((Slate.AnimatedParameter)(this)).curves;
					num2 = 0;
					goto IL_002e;
				case 2:
					((AnimationCurve)(array[num2])).preWrapMode = (WrapMode)((int)mode);
					num2 += 1;
					goto IL_002e;
				case 1:
					{
						((Slate.AnimatedParameter)(this)).NotifyChange();
						return;
					}
					IL_002e:
					num = 3;
					break;
				}
			}
		}

		public void SetPostWrapMode(WrapMode mode)
		{
			int num = 1;
			AnimationCurve[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((Slate.AnimatedParameter)(this)).RecordUndo();
					array = ((Slate.AnimatedParameter)(this)).curves;
					num2 = 0;
					goto IL_0079;
				case 3:
					((AnimationCurve)(array[num2])).postWrapMode = (WrapMode)((int)mode);
					num2 += 1;
					goto IL_0079;
				case 2:
					num = ((num2 < array.Length) ? 3 : 0);
					break;
				case 0:
					{
						((Slate.AnimatedParameter)(this)).NotifyChange();
						return;
					}
					IL_0079:
					num = 2;
					break;
				}
			}
		}

		public void OffsetValue(object deltaValue)
		{
			int num = 1;
			int num2 = default;
			float[] array = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 < ((Slate.AnimatedParameter)(this)).curves.Length) ? 3 : 2);
					break;
				default:
					((Slate.AnimatedParameter)(this)).RecordUndo();
					array = ((Slate.IAnimatedParameterModel)(((Slate.AnimatedParameter)(this)).parameterModel)).ConvertToFloats((deltaValue));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0026;
				case 3:
					Slate.CurveUtility.OffsetCurveValue((AnimationCurve)(((Slate.AnimatedParameter)(this)).curves[num2]), (array[num2]));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0026;
				case 2:
					{
						((Slate.AnimatedParameter)(this)).NotifyChange();
						return;
					}
					IL_0026:
					num = 0;
					break;
				}
			}
		}

		public void Reset()
		{
			int num = 1;
			AnimationCurve[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					AnimationCurve obj = array[num2];
					((AnimationCurve)(obj)).keys = (new Keyframe[0]);
					((AnimationCurve)(obj)).preWrapMode = (WrapMode)(8);
					((AnimationCurve)(obj)).postWrapMode = (WrapMode)(8);
					num2 += 1;
					goto IL_007b;
				}
				case 2:
					num = ((num2 < array.Length) ? 3 : 0);
					break;
				default:
					((Slate.AnimatedParameter)(this)).RecordUndo();
					((Slate.AnimatedParameter)(this)).scriptExpression = (string)(null);
					array = ((Slate.AnimatedParameter)(this)).curves;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_007b;
				case 0:
					{
						((Slate.AnimatedParameter)(this)).NotifyChange();
						return;
					}
					IL_007b:
					num = 2;
					break;
				}
			}
		}

		public void ChangeMemberType(ParameterType newType)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Slate.AnimatedParameter)(this)).data.parameterType = newType;
					((Slate.AnimatedParameter)(this)).serializedData = (string)(JsonUtility.ToJson((((Slate.AnimatedParameter)(this)).data)));
					return;
				}
				if (newType != ((Slate.AnimatedParameter)(this)).parameterType)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public override string ToString()
		{
			return ((Slate.AnimatedParameter)(this)).FriendlyName();
		}

		public string FriendlyName()
		{
			int num = 6;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					if (text == "localEulerAngles")
					{
						text = "Rotation";
					}
					num = 7;
					break;
				case 8:
					num = ((!((Slate.AnimatedParameter)(this)).isValid) ? 13 : 9);
					break;
				case 2:
					return ((Slate.AnimatedParameter)(this)).transformHierarchyPath + "/" + text;
				case 5:
					text = $"{text} <i>({((Slate.AnimatedParameter)(this)).declaringType.Name})</i>";
					goto IL_0124;
				default:
					if (string.IsNullOrEmpty(((Slate.AnimatedParameter)(this)).serializedData))
					{
						return "NOT SET!";
					}
					num = 10;
					break;
				case 9:
					if (!((Slate.AnimatedParameter)(this)).isExternal)
					{
						num = 4;
						break;
					}
					goto IL_01a6;
				case 3:
					text = ((Slate.AnimatedParameter)(this)).animatableAttribute.customName;
					goto IL_026c;
				case 10:
					text = ((Slate.AnimatedParameter)(this)).parameterName;
					if (((Slate.AnimatedParameter)(this)).animatableAttribute != null)
					{
						num = 15;
						break;
					}
					goto IL_026c;
				case 13:
					return $"*{text}*";
				case 1:
					if (text == "localPosition")
					{
						text = "Position";
					}
					num = 14;
					break;
				case 12:
					text = StringUtility.SplitCamelCase((string)(text));
					if (!string.IsNullOrEmpty(((Slate.AnimatedParameter)(this)).transformHierarchyPath))
					{
						num = 2;
						break;
					}
					return text;
				case 0:
					if (!((Slate.AnimatedParameter)(this)).enabled)
					{
						num = 16;
						break;
					}
					goto IL_00d2;
				case 15:
					if (!string.IsNullOrEmpty(((Slate.AnimatedParameter)(this)).animatableAttribute.customName))
					{
						num = 3;
						break;
					}
					goto IL_026c;
				case 11:
					if (((Slate.AnimatedParameter)(this)).isExternal)
					{
						num = 5;
						break;
					}
					goto IL_0124;
				case 16:
					text += " <i>(Disabled)</i>";
					goto IL_00d2;
				case 4:
					text = text.Substring(ExprUtility.Add((text.LastIndexOf((char)(46))), (1)));
					goto IL_01a6;
				case 7:
					{
						if (text == "localScale")
						{
							text = "Scale";
						}
						num = 11;
						break;
					}
					IL_026c:
					num = 8;
					break;
					IL_01a6:
					num = 1;
					break;
					IL_00d2:
					num = 12;
					break;
					IL_0124:
					num = 0;
					break;
				}
			}
		}

		public string GetKeyLabel(float time)
		{
			return ((Slate.IAnimatedParameterModel)(((Slate.AnimatedParameter)(this)).parameterModel)).GetKeyLabel((((IEnumerable<float>)(((IEnumerable<AnimationCurve>)(((Slate.AnimatedParameter)(this)).curves)).Select((Func<AnimationCurve, float>)((Func<AnimationCurve, float>)((AnimationCurve c) => ((AnimationCurve)(c)).Evaluate((time))))))).ToArray()));
		}

		private void RecordUndo()
		{
		}

		private void NotifyChange()
		{
			if (AnimatedParameter.m_onParameterChanged != null)
			{
				switch (0)
				{
				}
				AnimatedParameter.m_onParameterChanged(this);
			}
		}
	}
}
