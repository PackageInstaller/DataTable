namespace VGame.ModelView.UniScript.Timeline
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class AnimatedParameter : IAnimatableData, ISerializationCallbackReceiver, IMemoryPackable<AnimatedParameter>, IMemoryPackFormatterRegister
	{
		[Serializable]
		private class SerializationMetaData
		{
			public string parameterName;

			public string declaringTypeName;

			public string transformHierarchyPath;

			public ParameterType parameterType;

			public string displayName;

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
					case 5:
					{
						MemberInfo memberInfo = VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData.ResolveMember((System.Type)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData)(this)).declaringType), (string)(parameterName), (VGame.ModelView.UniScript.Timeline.AnimatedParameter.ParameterType)((int)parameterType));
						((VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData)(this)).property = (PropertyInfo)(memberInfo as PropertyInfo);
						((VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData)(this)).field = (FieldInfo)(memberInfo as FieldInfo);
						if (!(((VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData)(this)).property != null))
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
					}
					case 3:
					{
						SerializationMetaData serializationMetaData5 = serializationMetaData3;
						if (!(((VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData)(this)).field != null))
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
					default:
						((VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData)(this)).declaringType = (System.Type)(Game.Base.UniScript.CanvasCore.ReflectionTools.GetType((string)(declaringTypeName)));
						if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData)(this)).declaringType == null)
						{
							return;
						}
						num = 5;
						break;
					case 4:
						serializationMetaData2 = serializationMetaData4;
						obj2 = null;
						goto IL_0144;
					case 0:
						serializationMetaData2 = serializationMetaData4;
						obj2 = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData)(this)).field.FieldType;
						goto IL_0144;
					case 1:
						serializationMetaData2 = serializationMetaData3;
						obj2 = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData)(this)).property.PropertyType;
						goto IL_0144;
					case 2:
						{
							((VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData)(serializationMetaData)).animatedType = (System.Type)(obj);
							return;
						}
						IL_0144:
						obj = obj2;
						serializationMetaData = serializationMetaData2;
						num = 2;
						break;
					}
				}
			}

			private static MemberInfo ResolveMember(System.Type type, string name, ParameterType parameterType)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 3:
						return Game.Base.UniScript.CanvasCore.ReflectionTools.GetRelativeMember((System.Type)(type), (string)(name));
					case 7:
						if (string.IsNullOrEmpty(name))
						{
							goto IL_003f;
						}
						num = 4;
						break;
					case 2:
						return Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetProperty((System.Type)(type), (string)(name));
					case 8:
						return ((System.Type)(type)).RTGetField((string)(name), (((byte)(0))) != 0);
					default:
						if (!(type == null))
						{
							num = 7;
							break;
						}
						goto IL_003f;
					case 4:
						num = ((name.IndexOf((char)(46)) >= 0) ? 3 : 5);
						break;
					case 5:
						num = ((parameterType == (ParameterType)(1)) ? 2 : 1);
						break;
					case 1:
						num = ((parameterType != (ParameterType)2) ? 6 : 8);
						break;
					case 6:
						{
							return Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetFieldOrProp((System.Type)(type), (string)(name));
						}
						IL_003f:
						return null;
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

		[MemoryPack.Internal.Preserve]
		private sealed class AnimatedParameterFormatter : MemoryPackFormatter<AnimatedParameter>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimatedParameter value)
			{
				AnimatedParameter.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AnimatedParameter value)
			{
				VGame.ModelView.UniScript.Timeline.AnimatedParameter.Deserialize(ref reader, ref value);
			}
		}

		[CompilerGenerated]
		private static Action<IAnimatableData> m_onParameterChanged;

		[SerializeField]
		[fsSerializeAs("_serializedData")]
		[MemoryPackOrder(0)]
		private string _serializedData;

		[SerializeField]
		[fsSerializeAs("_isDisabled")]
		[MemoryPackOrder(1)]
		private bool _isDisabled;

		[SerializeField]
		[fsSerializeAs("_curves")]
		[MemoryPackOrder(2)]
		private AnimationCurve[] _curves;

		[SerializeField]
		[fsSerializeAs("_scriptExpression")]
		[MemoryPackOrder(3)]
		private string _scriptExpression;

		[NonSerialized]
		private SerializationMetaData _data;

		[NonSerialized]
		private IAnimatedParameterModel _parameterModel;

		[NonSerialized]
		private bool _snapshotNullLogged;

		[NonSerialized]
		private bool _evalSnapshotNullLogged;

		private static Dictionary<System.Type, System.Type> parameterModelsMap;

		public static System.Type[] supportedTypes;

		[NonSerialized]
		private object _animatableAttribute;

		[NonSerialized]
		private object _resolvedMemberObject;

		[NonSerialized]
		private object _resolvedMemberRoot;

		public bool enabled => (_isDisabled ? 1 : 0) == 0;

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
								goto __obf_state_1086_default;
				__obf_state_1086_default:
					if (_data == null)
					{
						goto __obf_state_1086_0;
					}
					goto IL_0061;
				__obf_state_1086_0:
					_data = JsonUtility.FromJson<VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData>((string)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).serializedData));
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData)(_data)).Deserialize();
					goto IL_0061;
				__obf_state_1086_2:
					{
						return _data;
					}
				IL_0061:
					goto __obf_state_1086_2;


			}
		}

		public IAnimatedParameterModel parameterModel
		{
			get
			{
				System.Type value = default;
								goto __obf_state_1087_default;
				__obf_state_1087_0:
					value = null;
					if (parameterModelsMap.TryGetValue(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).animatedType, out value))
					{
						goto __obf_state_1087_2;
					}
					goto IL_0026;
				__obf_state_1087_2:
					_parameterModel = Activator.CreateInstance(value) as IAnimatedParameterModel;
					goto IL_0026;
				__obf_state_1087_default:
					if (_parameterModel == null)
					{
						goto __obf_state_1087_0;
					}
					goto IL_0026;
				__obf_state_1087_3:
					{
						return _parameterModel;
					}
				IL_0026:
					goto __obf_state_1087_3;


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
				int num = 1;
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
					case 0:
						((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).RecordUndo();
						_scriptExpression = value;
						return;
					}
					num = 0;
				}
			}
		}

		public bool hasActiveExpression => (string.IsNullOrEmpty(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).scriptExpression) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));

		public string parameterName => ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data.parameterName;

		public System.Type animatedType => ((VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data)).animatedType;

		public ParameterType parameterType => ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data.parameterType;

		public string transformHierarchyPath => ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data.transformHierarchyPath;

		public System.Type declaringType => ((VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data)).declaringType;

		public PropertyInfo property => ((VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data)).property;

		public FieldInfo field => ((VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data)).field;

		public bool isProperty => ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterType == (ParameterType)(1);

		public IKeyable keyable { get; private set; }

		private float[] snapshot { get; set; }

		private float[] lastEval { get; set; }

		private Transform virtualTransformParent { get; set; }

		public object targetObject
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).keyable == null)
						{
							return null;
						}
						break;
					case 0:
						return ((VGame.ModelView.UniScript.Timeline.IKeyable)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).keyable)).animatedParametersTarget;
					}
					num = 0;
				}
			}
		}

		public AnimatableParameterAttribute animatableAttribute
		{
			get
			{
				MemberInfo memberInfo = default;
				object obj = default;
								goto __obf_state_1088_default;
				__obf_state_1088_0:
					memberInfo = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).GetMemberInfo();
					if (!(memberInfo == null))
					{
						goto __obf_state_1088_2;
					}
					return null;
				__obf_state_1088_2:
					obj = Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetAttribute<VGame.ModelView.UniScript.Timeline.AnimatableParameterAttribute>((MemberInfo)(memberInfo), (((byte)(1))) != 0);
					if (obj == null)
					{
						obj = new object();
					}
					goto __obf_state_1088_4;
				__obf_state_1088_4:
					_animatableAttribute = obj;
					goto IL_0055;
				__obf_state_1088_default:
					if (_animatableAttribute == null)
					{
						goto __obf_state_1088_0;
					}
					goto IL_0055;
				__obf_state_1088_3:
					{
						return _animatableAttribute as AnimatableParameterAttribute;
					}
				IL_0055:
					goto __obf_state_1088_3;


			}
		}

		public bool isExternal => ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).animatableAttribute == null;

		public bool isValid
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).field != null;
					case 5:
						return (byte)(0) != 0;
					case 0:
						if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data != null)
						{
							num = 4;
							break;
						}
						goto IL_0044;
					case 4:
						num = (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).isProperty ? 2 : 1);
						break;
					default:
						if (!string.IsNullOrEmpty(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).serializedData))
						{
							num = 0;
							break;
						}
						goto IL_0044;
					case 2:
						{
							return ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).property != null;
						}
						IL_0044:
						num = 5;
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
			((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).serializedData = (string)(JsonUtility.ToJson((((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data)));
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			_data = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data;
			_parameterModel = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterModel;
		}

		public void SetEnabled(bool value, float time)
		{
						goto __obf_state_1089_default;
			__obf_state_1089_4:
				((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).RecordUndo();
				_isDisabled = (value ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				if (time > 1913848805)
				{
					goto __obf_state_1089_0;
				}
				goto IL_00e1;
			__obf_state_1089_5:
				((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).Evaluate((time), (1913848805), (1908845755));
				goto IL_00e1;
			__obf_state_1089_1:
				((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).NotifyChange();
				return;
			__obf_state_1089_2:
				((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).SetCurrentValue((((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).snapshot));
				goto IL_0029;
			__obf_state_1089_0:
				if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).snapshot != null)
				{
					if (!value)
					{
						goto __obf_state_1089_2;
					}
					goto IL_0029;
				}
				goto IL_00e1;
			__obf_state_1089_default:
				{
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).enabled != value)
					{
						goto __obf_state_1089_4;
					}
					return;
				}
			IL_0029:
				if (value)
				{
					goto __obf_state_1089_5;
				}
				goto IL_00e1;
			IL_00e1:
				goto __obf_state_1089_1;


		}

		[MemoryPackConstructor]
		public AnimatedParameter()
		{
		}

		public AnimatedParameter(IKeyable keyable, System.Type type, string memberPath, string transformPath)
		{
			int num = 3;
			MemberInfo memberInfo = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!(memberInfo is FieldInfo)) ? 1 : 0);
					continue;
				case 4:
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).ConstructWithProperty((PropertyInfo)((PropertyInfo)memberInfo), (System.Type)(type), (string)(memberPath), (string)(transformPath));
					return;
				case 0:
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).ConstructWithField((FieldInfo)((FieldInfo)memberInfo), (System.Type)(type), (string)(memberPath), (string)(transformPath));
					return;
				case 1:
					UnityEngine.Debug.LogError(("MemberInfo provided is neither Property, nor Field, or can't be found."));
					return;
				}
				base..ctor();
				((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).keyable = (VGame.ModelView.UniScript.Timeline.IKeyable)(keyable);
				memberInfo = Game.Base.UniScript.CanvasCore.ReflectionTools.GetRelativeMember((System.Type)(type), (string)(memberPath));
				num = ((!(memberInfo is PropertyInfo)) ? 2 : 4);
			}
		}

		private void ConstructWithField(FieldInfo targetField, System.Type type, string memberPath, string transformPath)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					UnityEngine.Debug.LogError((ZString.Format((string)("Type '{0}' is not supported for animation"), (System.Type)(targetField.FieldType))));
					return;
				case 4:
					num = ((!targetField.IsStatic) ? 2 : 3);
					break;
				default:
					num = (((IEnumerable<System.Type>)(supportedTypes)).Contains((System.Type)(targetField.FieldType)) ? 4 : 0);
					break;
				case 3:
					UnityEngine.Debug.LogError(("Static Fields are not supported"));
					return;
				case 2:
				{
					SerializationMetaData serializationMetaData = new SerializationMetaData();
					serializationMetaData.parameterType = (ParameterType)2;
					serializationMetaData.parameterName = memberPath;
					serializationMetaData.declaringTypeName = type.FullName;
					serializationMetaData.transformHierarchyPath = transformPath;
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).serializedData = (string)(JsonUtility.ToJson((serializationMetaData)));
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).InitializeCurves();
					return;
				}
				}
			}
		}

		private void ConstructWithProperty(PropertyInfo targetProperty, System.Type type, string memberPath, string transformPath)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!targetProperty.CanWrite)
					{
						goto IL_0055;
					}
					num = 5;
					break;
				case 6:
					if (targetProperty.CanRead)
					{
						num = 2;
						break;
					}
					goto IL_0055;
				default:
					num = (((IEnumerable<System.Type>)(supportedTypes)).Contains((System.Type)(targetProperty.PropertyType)) ? 6 : 7);
					break;
				case 5:
					num = ((!Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetGetMethod((PropertyInfo)(targetProperty)).IsStatic) ? 1 : 0);
					break;
				case 7:
					UnityEngine.Debug.LogError((ZString.Format((string)("Type '{0}' is not supported for animation"), (System.Type)(targetProperty.PropertyType))));
					return;
				case 0:
					UnityEngine.Debug.LogError(("Static Properties are not supported"));
					return;
				case 3:
					UnityEngine.Debug.LogError(("Animated Property must be able to both read and write"));
					return;
				case 1:
					{
						SerializationMetaData serializationMetaData = new SerializationMetaData();
						serializationMetaData.parameterType = (ParameterType)(1);
						serializationMetaData.parameterName = memberPath;
						serializationMetaData.declaringTypeName = type.FullName;
						serializationMetaData.transformHierarchyPath = transformPath;
						((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).serializedData = (string)(JsonUtility.ToJson((serializationMetaData)));
						((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).InitializeCurves();
						return;
					}
					IL_0055:
					num = 3;
					break;
				}
			}
		}

		public void PeekMemberName(out string declaringTypeName, out string memberName)
		{
			int num = 9;
			ref string reference6 = default;
			SerializationMetaData serializationMetaData = default;
			ref string reference5 = default;
			ref string reference2 = default;
			object obj2 = default;
			ref string reference = default;
			object obj = default;
			while (true)
			{
				ref string reference3;
				object obj3;
				ref string reference4;
				object obj4;
				switch (num)
				{
				case 2:
					reference3 = ref reference6;
					obj3 = serializationMetaData.declaringTypeName;
					goto IL_00e4;
				case 5:
					reference3 = ref reference6;
					obj3 = null;
					goto IL_00e4;
				case 1:
					reference4 = ref reference5;
					obj4 = null;
					goto IL_010c;
				case 7:
					reference2 = (string)obj2;
					if (serializationMetaData == null)
					{
						reference5 = ref memberName;
						num = 1;
					}
					else
					{
						reference5 = ref memberName;
						num = 6;
					}
					break;
				case 3:
					if (serializationMetaData == null)
					{
						reference6 = ref declaringTypeName;
						num = 5;
					}
					else
					{
						reference6 = ref declaringTypeName;
						num = 2;
					}
					break;
				default:
					serializationMetaData = _data;
					if (serializationMetaData == null)
					{
						num = 4;
						break;
					}
					goto IL_006f;
				case 0:
					serializationMetaData = JsonUtility.FromJson<VGame.ModelView.UniScript.Timeline.AnimatedParameter.SerializationMetaData>((string)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).serializedData));
					goto IL_006f;
				case 6:
					reference4 = ref reference5;
					obj4 = serializationMetaData.parameterName;
					goto IL_010c;
				case 4:
					if (!string.IsNullOrEmpty(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).serializedData))
					{
						num = 0;
						break;
					}
					goto IL_006f;
				case 8:
					{
						reference = (string)obj;
						return;
					}
					IL_00e4:
					obj2 = obj3;
					reference2 = ref reference3;
					num = 7;
					break;
					IL_006f:
					num = 3;
					break;
					IL_010c:
					obj = obj4;
					reference = ref reference4;
					num = 8;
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
					num = ((!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).isProperty) ? 3 : 1);
					continue;
				case 1:
					return ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).property;
				case 3:
					return ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).field;
				}
				if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).isValid)
				{
					num = 0;
					continue;
				}
				return null;
			}
		}

		public AnimationCurve[] GetCurves()
		{
			return ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves;
		}

		public bool CompareTo(AnimatedParameter other)
		{
						goto __obf_state_1090_default;
			__obf_state_1090_2:
				return ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).transformHierarchyPath == ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(other)).transformHierarchyPath;
			__obf_state_1090_1:
				if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).declaringType == ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(other)).declaringType)
				{
					goto __obf_state_1090_2;
				}
				goto IL_0026;
			__obf_state_1090_default:
				if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterName == ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(other)).parameterName)
				{
					goto __obf_state_1090_1;
				}
				goto IL_0026;
			__obf_state_1090_0:
				{
					return (byte)(0) != 0;
				}
			IL_0026:
				goto __obf_state_1090_0;


		}

		private void InitializeCurves()
		{
			int num2 = default;
						goto __obf_state_1091_default;
			__obf_state_1091_1:
				((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves[num2] = new AnimationCurve();
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0080;
			__obf_state_1091_default:
				((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves = (new AnimationCurve[((VGame.ModelView.UniScript.Timeline.IAnimatedParameterModel)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterModel)).RequiredCurvesCount()]);
				num2 = 0;
				goto IL_0080;
			__obf_state_1091_0:
				{
					if (num2 < ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves.Length)
					{
						goto __obf_state_1091_1;
					}
					return;
				}
			IL_0080:
				goto __obf_state_1091_0;


		}

		public void Validate(IKeyable keyable)
		{
			((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).keyable = (VGame.ModelView.UniScript.Timeline.IKeyable)(keyable);
		}

		public void SetVirtualTransformParent(Transform virtualTransformParent)
		{
			((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).virtualTransformParent = (Transform)(virtualTransformParent);
		}

		public void SetSnapshot()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					_snapshotNullLogged = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					Log.LogInfo((string)("SetSnapshot: GetCurrentValueAsFloats() returned null, param: {0}"), (string)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterName));
					return;
				case 3:
					if (_snapshotNullLogged)
					{
						return;
					}
					num = 1;
					break;
				default:
					if (!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).isValid)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).snapshot = (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).GetCurrentValueAsFloats());
					num = ((((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).snapshot == null) ? 3 : 2);
					break;
				case 2:
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).lastEval = (((IEnumerable<float>)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).snapshot)).ToArray());
					return;
				}
			}
		}

		public bool TryAutoKey(float time)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).isExternal)
					{
						num = 6;
						break;
					}
					goto IL_00ec;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).HasChanged() ? 4 : 8);
					break;
				case 5:
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).isValid)
					{
						num = 1;
						break;
					}
					goto IL_0081;
				case 6:
					return (byte)(0) != 0;
				default:
					num = ((!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).hasActiveExpression) ? 5 : 10);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					if (!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).HasAnyKey())
					{
						num = 0;
						break;
					}
					goto IL_00ec;
				case 4:
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).SetKeyCurrent((time));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).enabled)
					{
						num = 9;
						break;
					}
					goto IL_0081;
				case 8:
					{
						return (byte)(0) != 0;
					}
					IL_0081:
					num = 2;
					break;
					IL_00ec:
					num = 3;
					break;
				}
			}
		}

		public void Evaluate(float time, float previousTime, float weight = 1f)
		{
						goto __obf_state_1092_default;
			__obf_state_1092_0:
				if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).targetObject != null)
				{
					goto __obf_state_1092_1;
				}
				return;
			__obf_state_1092_default:
				if (!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).enabled)
				{
					return;
				}
				goto __obf_state_1092_0;
			__obf_state_1092_4:
				((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).Evaluate_1_Curves((time), (previousTime), (weight));
				return;
			__obf_state_1092_3:
				if (!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).Evaluate_2_Expression((time), (previousTime), (weight)))
				{
					goto __obf_state_1092_4;
				}
				return;
			__obf_state_1092_1:
				if (!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).targetObject.Equals(null))
				{
					goto __obf_state_1092_3;
				}
				return;


		}

		private void Evaluate_1_Curves(float time, float previousTime, float weight = 1f)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).snapshot != null) ? 5 : 6);
					break;
				case 4:
					_evalSnapshotNullLogged = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					Log.LogInfo((string)("Evaluate_1_Curves: snapshot is null, param: {0}"), (string)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterName));
					return;
				case 0:
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).lastEval[num2] = Mathf.LerpUnclamped((((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).snapshot[num2]), (((AnimationCurve)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves[num2])).Evaluate((time))), (weight));
					num2 += 1;
					goto IL_004e;
				case 6:
					if (!_evalSnapshotNullLogged)
					{
						num = 4;
						break;
					}
					return;
				case 5:
					num2 = 0;
					goto IL_004e;
				default:
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).HasAnyKey())
					{
						num = 3;
						break;
					}
					return;
				case 1:
					num = ((num2 < ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves.Length) ? 0 : 7);
					break;
				case 7:
					{
						((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).SetCurrentValue((((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).lastEval));
						return;
					}
					IL_004e:
					num = 1;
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
						goto __obf_state_1093_default;
			__obf_state_1093_5:
				((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).SetCurrentValue((((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).snapshot));
				goto IL_009e;
			__obf_state_1093_1:
				if (!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).enabled)
				{
					return;
				}
				goto __obf_state_1093_2;
			__obf_state_1093_2:
				if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).snapshot != null)
				{
					goto __obf_state_1093_3;
				}
				goto IL_009e;
			__obf_state_1093_default:
				if (!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).isValid)
				{
					return;
				}
				goto __obf_state_1093_1;
			__obf_state_1093_3:
				if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).isExternal)
				{
					goto __obf_state_1093_5;
				}
				goto IL_009e;
			__obf_state_1093_4:
				{
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).lastEval = (null);
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).snapshot = (null);
					return;
				}
			IL_009e:
				goto __obf_state_1093_4;


		}

		public object GetEvalValue(float time)
		{
			int num = 3;
			float[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					array[num2] = ((AnimationCurve)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves[num2])).Evaluate((time));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0062;
				case 2:
					num = ((num2 >= ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves.Length) ? 0 : 1);
					break;
				default:
					array = new float[((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves.Length];
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0062;
				case 0:
					{
						return ((VGame.ModelView.UniScript.Timeline.IAnimatedParameterModel)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterModel)).ConvertToObject((array));
					}
					IL_0062:
					num = 2;
					break;
				}
			}
		}

		public object ResolvedMemberObject()
		{
			int num = 0;
			UnityEngine.Object obj = default;
			GameObject gameObject = default;
			Transform transform = default;
			object obj2 = default;
			object obj6 = default;
			object obj3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).targetObject != null)
					{
						break;
					}
					goto IL_0045;
				case 1:
					{
						if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).targetObject.Equals(null))
						{
							goto IL_0045;
						}
						try
						{
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 7:
									return _resolvedMemberObject;
								case 2:
									_resolvedMemberObject = null;
									goto end_IL_0058;
								case 1:
									return _resolvedMemberObject;
								case 5:
									if (!_resolvedMemberObject.GetType().IsValueType)
									{
										num = 4;
										break;
									}
									goto end_IL_0058;
								default:
									if (_resolvedMemberObject != null)
									{
										num = 0;
										break;
									}
									goto end_IL_0058;
								case 0:
									if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).snapshot != null)
									{
										num = 5;
										break;
									}
									goto end_IL_0058;
								case 6:
									num = ((!(UnityEngine.Object)(obj) != (UnityEngine.Object)(null)) ? 2 : 1);
									break;
								case 4:
									obj = _resolvedMemberObject as UnityEngine.Object;
									num = (((object)obj != null) ? 6 : 7);
									break;
								}
								continue;
								end_IL_0058:
								break;
							}
						}
						catch (Exception)
						{
							switch (0)
							{
							default:
								_resolvedMemberObject = null;
								break;
							}
						}
						num = 3;
						while (true)
						{
							object obj5;
							object obj4;
							switch (num)
							{
							case 5:
								obj5 = ((GameObject)(gameObject)).GetComponent((System.Type)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).declaringType));
								break;
							case 7:
								transform = Game.Base.UniScript.CanvasCore.UnityObjectUtility.ResolveTransformPath((Transform)(((GameObject)(gameObject)).transform), (string)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).transformHierarchyPath));
								if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
								{
									obj4 = null;
									goto IL_0308;
								}
								num = 2;
								continue;
							case 6:
								_resolvedMemberRoot = obj2;
								obj2 = Game.Base.UniScript.CanvasCore.ReflectionTools.GetRelativeMemberParent((obj2), (string)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterName));
								return _resolvedMemberObject = obj2;
							default:
								obj2 = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).targetObject;
								if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).targetObject is GameObject)
								{
									num = 8;
									continue;
								}
								goto IL_02c3;
							case 4:
								gameObject = (GameObject)obj6;
								goto IL_02b7;
							case 1:
								if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
								{
									obj5 = null;
									break;
								}
								num = 5;
								continue;
							case 2:
								obj4 = ((UnityEngine.Component)(transform)).gameObject;
								goto IL_0308;
							case 0:
								obj2 = obj3;
								goto IL_02c3;
							case 8:
								{
									gameObject = (GameObject)((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).targetObject;
									if (!string.IsNullOrEmpty(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).transformHierarchyPath))
									{
										num = 7;
										continue;
									}
									goto IL_02b7;
								}
								IL_02b7:
								num = 1;
								continue;
								IL_0308:
								obj6 = obj4;
								num = 4;
								continue;
								IL_02c3:
								num = 6;
								continue;
							}
							obj3 = obj5;
							num = 0;
						}
					}
					IL_0045:
					return null;
				}
				num = 1;
			}
		}

		public object GetCurrentValueAsObject()
		{
			return ((VGame.ModelView.UniScript.Timeline.IAnimatedParameterModel)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterModel)).ConvertToObject((((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).GetCurrentValueAsFloats()));
		}

		private float[] GetCurrentValueAsFloats()
		{
			Transform transform = default;
			Vector3 vector = default;
			object obj = default;
						goto __obf_state_1094_default;
			__obf_state_1094_3:
				if ((UnityEngine.Object)(((Transform)(transform)).parent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1094_6;
				}
				goto IL_0150;
			__obf_state_1094_1:
				vector = ((Transform)(transform)).localPosition;
				if ((UnityEngine.Object)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).virtualTransformParent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1094_3;
				}
				goto IL_0150;
			__obf_state_1094_default:
				if (!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).isValid)
				{
					return null;
				}
				goto __obf_state_1094_7;
			__obf_state_1094_13:
				vector = ((Transform)(transform)).localScale;
				goto IL_015b;
			__obf_state_1094_9:
				if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterName == "localEulerAngles")
				{
					goto __obf_state_1094_8;
				}
				goto IL_012a;
			__obf_state_1094_7:
				obj = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).ResolvedMemberObject();
				if (obj != null)
				{
					goto __obf_state_1094_16;
				}
				goto IL_0072;
			__obf_state_1094_6:
				vector = ((Transform)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).virtualTransformParent)).InverseTransformPoint((vector));
				goto IL_0150;
			__obf_state_1094_2:
				if (obj is Transform)
				{
					goto __obf_state_1094_5;
				}
				goto IL_0279;
			__obf_state_1094_14:
				vector = (vector) - (Game.Base.UniScript.CanvasCore.UnityObjectUtility.GetLocalEulerAngles((Transform)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).virtualTransformParent)));
				goto IL_012a;
			__obf_state_1094_0:
				if ((UnityEngine.Object)(((Transform)(transform)).parent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1094_14;
				}
				goto IL_012a;
			__obf_state_1094_15:
				{
					float[] array = new float[3];
					array[0] = vector.x;
					array[ExprUtility.Xor((-2097817526), (-2097817525))] = vector.y;
					array[2] = vector.z;
					return array;
				}
			__obf_state_1094_12:
				if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterName == "localScale")
				{
					goto __obf_state_1094_13;
				}
				goto IL_015b;
			__obf_state_1094_10:
				transform = obj as Transform;
				vector = default;
				if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterName == "localPosition")
				{
					goto __obf_state_1094_1;
				}
				goto IL_0150;
			__obf_state_1094_16:
				if (!obj.Equals(null))
				{
					goto __obf_state_1094_2;
				}
				goto IL_0072;
			__obf_state_1094_8:
				vector = Game.Base.UniScript.CanvasCore.UnityObjectUtility.GetLocalEulerAngles((Transform)(transform));
				if ((UnityEngine.Object)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).virtualTransformParent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1094_0;
				}
				goto IL_012a;
			__obf_state_1094_5:
				if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).animatedType == typeof(Vector3))
				{
					goto __obf_state_1094_10;
				}
				goto IL_0279;
			__obf_state_1094_11:
				{
					return ((VGame.ModelView.UniScript.Timeline.IAnimatedParameterModel)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterModel)).GetDirect((obj), (MemberInfo)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).GetMemberInfo()));
				}
			IL_012a:
				goto __obf_state_1094_12;
			IL_015b:
				goto __obf_state_1094_15;
			IL_0150:
				goto __obf_state_1094_9;
			IL_0279:
				goto __obf_state_1094_11;
			IL_0072:
				return null;


		}

		public void SetCurrentValue(object value)
		{
			((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).SetCurrentValue((((VGame.ModelView.UniScript.Timeline.IAnimatedParameterModel)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterModel)).ConvertToFloats((value))));
		}

		private void SetCurrentValue(float[] floats)
		{
			int num = 13;
			Transform transform = default;
			object obj = default;
			Vector3 vector = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					if ((UnityEngine.Object)(((Transform)(transform)).parent) == (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_019d;
				case 3:
					if ((UnityEngine.Object)(((Transform)(transform)).parent) == (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_030c;
				case 15:
					((VGame.ModelView.UniScript.Timeline.IAnimatedParameterModel)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterModel)).SetDirect((obj), (MemberInfo)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).GetMemberInfo()), (floats));
					if (obj.GetType().IsValueType)
					{
						num = 9;
						break;
					}
					return;
				case 6:
					transform = obj as Transform;
					vector = new Vector3(floats[ExprUtility.Multiply((-1691519837), (0))], floats[1], floats[2]);
					num = ((!(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterName == "localPosition")) ? 0 : 4);
					break;
				case 12:
					if ((UnityEngine.Object)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).virtualTransformParent) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_030c;
				case 1:
					if (!obj.Equals(null))
					{
						num = 11;
						break;
					}
					return;
				case 18:
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterName == "localScale")
					{
						num = 5;
						break;
					}
					goto IL_0317;
				case 10:
					((Transform)(transform)).localPosition = (vector);
					return;
				case 8:
					Game.Base.UniScript.CanvasCore.UnityObjectUtility.SetLocalEulerAngles((Transform)(transform), (vector));
					return;
				default:
					if (!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).isValid)
					{
						return;
					}
					num = 7;
					break;
				case 2:
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).animatedType == typeof(Vector3))
					{
						num = 6;
						break;
					}
					goto IL_0317;
				case 5:
					((Transform)(transform)).localScale = (vector);
					return;
				case 16:
					vector = ((Transform)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).virtualTransformParent)).TransformPoint((vector));
					goto IL_019d;
				case 11:
					if (obj is Transform)
					{
						num = 2;
						break;
					}
					goto IL_0317;
				case 0:
					num = ((!(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterName == "localEulerAngles")) ? 18 : 12);
					break;
				case 9:
					Game.Base.UniScript.CanvasCore.ReflectionTools.SetRelativeMemberParent((_resolvedMemberRoot), (string)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterName), (obj));
					return;
				case 17:
					vector = (vector) + (Game.Base.UniScript.CanvasCore.UnityObjectUtility.GetLocalEulerAngles((Transform)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).virtualTransformParent)));
					goto IL_030c;
				case 4:
					if ((UnityEngine.Object)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).virtualTransformParent) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_019d;
				case 7:
					{
						obj = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).ResolvedMemberObject();
						if (obj != null)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_019d:
					num = 10;
					break;
					IL_030c:
					num = 8;
					break;
					IL_0317:
					num = 15;
					break;
				}
			}
		}

		public bool HasChanged()
		{
			int num = 10;
			int num2 = default;
			float[] array = default;
			float[] array2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= array.Length)
					{
						goto IL_004a;
					}
					num = 1;
					break;
				case 6:
					return (byte)(0) != 0;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0162;
				default:
					array = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).lastEval;
					num = ((array != null) ? 7 : 6);
					break;
				case 9:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0162;
				case 7:
					array2 = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).GetCurrentValueAsFloats();
					num = ((array2 != null) ? 4 : 3);
					break;
				case 2:
					return (byte)(1) != 0;
				case 4:
					if (array.Length == array2.Length)
					{
						num = 9;
						break;
					}
					goto IL_004a;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((Mathf.Abs((ExprUtility.Subtract((array[num2]), (array2[num2])))) > 269102542) ? 2 : 8);
					break;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_004a:
					num = 5;
					break;
					IL_0162:
					num = 0;
					break;
				}
			}
		}

		public bool HasAnyKey()
		{
			return VGame.ModelView.UniScript.Timeline.CurveUtility.HasAnyKey((((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves));
		}

		public bool HasKey(float time)
		{
			return VGame.ModelView.UniScript.Timeline.CurveUtility.HasKey((time), (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves));
		}

		public float GetKeyNext(float time)
		{
			return VGame.ModelView.UniScript.Timeline.CurveUtility.GetKeyNext((time), (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves));
		}

		public float GetKeyPrevious(float time)
		{
			return VGame.ModelView.UniScript.Timeline.CurveUtility.GetKeyPrevious((time), (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves));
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
			int num = 1;
			AnimationCurve[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((AnimationCurve)(array[num2])).preWrapMode = (WrapMode)((int)mode);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0026;
				default:
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).RecordUndo();
					array = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0026;
				case 2:
					num = ((num2 < array.Length) ? 3 : 0);
					break;
				case 0:
					{
						((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).NotifyChange();
						return;
					}
					IL_0026:
					num = 2;
					break;
				}
			}
		}

		public void SetPostWrapMode(WrapMode mode)
		{
			int num = 3;
			int num2 = default;
			AnimationCurve[] array = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 >= array.Length) ? 0 : 1);
					break;
				default:
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).RecordUndo();
					array = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0093;
				case 1:
					((AnimationCurve)(array[num2])).postWrapMode = (WrapMode)((int)mode);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0093;
				case 0:
					{
						((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).NotifyChange();
						return;
					}
					IL_0093:
					num = 2;
					break;
				}
			}
		}

		public void OffsetValue(object deltaValue)
		{
			int num = 3;
			float[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).RecordUndo();
					array = ((VGame.ModelView.UniScript.Timeline.IAnimatedParameterModel)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterModel)).ConvertToFloats((deltaValue));
					num2 = 0;
					goto IL_002e;
				case 2:
					num = ((num2 >= ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves.Length) ? 0 : 1);
					break;
				case 1:
					VGame.ModelView.UniScript.Timeline.CurveUtility.OffsetCurveValue((AnimationCurve)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves[num2]), (array[num2]));
					num2 += 1;
					goto IL_002e;
				case 0:
					{
						((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).NotifyChange();
						return;
					}
					IL_002e:
					num = 2;
					break;
				}
			}
		}

		public void Reset()
		{
			int num = 3;
			AnimationCurve[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					AnimationCurve obj = array[num2];
					((AnimationCurve)(obj)).keys = (new Keyframe[0]);
					((AnimationCurve)(obj)).preWrapMode = (WrapMode)(8);
					((AnimationCurve)(obj)).postWrapMode = (WrapMode)(8);
					num2 += 1;
					goto IL_00ac;
				}
				default:
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).RecordUndo();
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).scriptExpression = (string)(null);
					array = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves;
					num2 = 0;
					goto IL_00ac;
				case 1:
					num = ((num2 >= array.Length) ? 0 : 2);
					break;
				case 0:
					{
						((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).NotifyChange();
						return;
					}
					IL_00ac:
					num = 1;
					break;
				}
			}
		}

		public void ChangeMemberType(ParameterType newType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data.parameterType = newType;
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).serializedData = (string)(JsonUtility.ToJson((((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data)));
					return;
				}
				if (newType != ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterType)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public override string ToString()
		{
			return ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).FriendlyName();
		}

		public void SetDisplayName(string label)
		{
			int num = 5;
			SerializationMetaData serializationMetaData = default;
			object displayName = default;
			while (true)
			{
				SerializationMetaData serializationMetaData2;
				string text;
				switch (num)
				{
				case 4:
					serializationMetaData2 = serializationMetaData;
					text = string.Empty;
					goto IL_00c4;
				case 0:
					((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).RecordUndo();
					serializationMetaData2 = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data;
					text = label;
					if (text == null)
					{
						displayName = text;
						serializationMetaData = serializationMetaData2;
						num = 4;
						break;
					}
					goto IL_00c4;
				default:
					if (string.IsNullOrEmpty(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).serializedData))
					{
						return;
					}
					num = 2;
					break;
				case 3:
					if (!(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data.displayName == label))
					{
						num = 0;
						break;
					}
					return;
				case 2:
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data == null)
					{
						return;
					}
					num = 3;
					break;
				case 1:
					{
						serializationMetaData.displayName = (string)displayName;
						((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).serializedData = (string)(JsonUtility.ToJson((((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data)));
						((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).NotifyChange();
						return;
					}
					IL_00c4:
					displayName = text;
					serializationMetaData = serializationMetaData2;
					num = 1;
					break;
				}
			}
		}

		public string FriendlyName()
		{
			int num = 3;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					if (!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).enabled)
					{
						num = 10;
						break;
					}
					goto IL_024b;
				case 13:
					text2 = text2.Substring(text2.LastIndexOf((char)ExprUtility.Xor((-1358065151), (-1358065105))) + (1));
					goto IL_022a;
				default:
					if (!string.IsNullOrEmpty(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).serializedData))
					{
						num = 9;
						break;
					}
					return "NOT SET!";
				case 17:
					text = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data.displayName;
					num = (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).isValid ? 14 : 11);
					break;
				case 7:
					return ZString.Format((string)("*{0}*"), (string)(text2));
				case 2:
					text2 += " <i>(Disabled)</i>";
					goto IL_0362;
				case 18:
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).isExternal)
					{
						num = 21;
						break;
					}
					goto IL_0396;
				case 4:
					return ZString.Concat((string)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).transformHierarchyPath), (string)("/"), (string)(text2));
				case 1:
				{
					string text3 = text2;
					TraceRt.ViewEnter((58358047));
					string text4 = StringUtils.SplitCamelCase((string)(text3));
					TraceRt.ViewExit();
					text2 = text4;
					if (!string.IsNullOrEmpty(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).transformHierarchyPath))
					{
						num = 4;
						break;
					}
					return text2;
				}
				case 10:
					text += " <i>(Disabled)</i>";
					goto IL_024b;
				case 11:
					return ZString.Format((string)("*{0}*"), (string)(text));
				case 21:
					text2 = ZString.Format((string)("{0} <i>({1})</i>"), (string)(text2), (string)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).declaringType.Name));
					goto IL_0396;
				case 9:
					num = (string.IsNullOrEmpty(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).data.displayName) ? 19 : 17);
					break;
				case 5:
					if (!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).isExternal)
					{
						num = 13;
						break;
					}
					goto IL_022a;
				case 16:
					text2 = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).animatableAttribute.customName;
					goto IL_038b;
				case 15:
					if (!((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).enabled)
					{
						num = 2;
						break;
					}
					goto IL_0362;
				case 12:
					if (text2 == "localScale")
					{
						text2 = "Scale";
					}
					num = 18;
					break;
				case 8:
					if (text2 == "localPosition")
					{
						text2 = "Position";
					}
					num = 6;
					break;
				case 0:
					num = (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).isValid ? 5 : 7);
					break;
				case 6:
					if (text2 == "localEulerAngles")
					{
						text2 = "Rotation";
					}
					num = 12;
					break;
				case 19:
					text2 = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterName;
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).animatableAttribute != null)
					{
						num = 20;
						break;
					}
					goto IL_038b;
				case 20:
					{
						if (!string.IsNullOrEmpty(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).animatableAttribute.customName))
						{
							num = 16;
							break;
						}
						goto IL_038b;
					}
					IL_0396:
					num = 15;
					break;
					IL_024b:
					return text;
					IL_0362:
					num = 1;
					break;
					IL_038b:
					num = 0;
					break;
					IL_022a:
					num = 8;
					break;
				}
			}
		}

		public string GetKeyLabel(float time)
		{
			return ((VGame.ModelView.UniScript.Timeline.IAnimatedParameterModel)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).parameterModel)).GetKeyLabel((((IEnumerable<float>)(((IEnumerable<AnimationCurve>)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(this)).curves)).Select((Func<AnimationCurve, float>)((Func<AnimationCurve, float>)((AnimationCurve c) => ((AnimationCurve)(c)).Evaluate((time))))))).ToArray()));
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

		private static void StaticConstructor()
		{
			int num = 4;
			System.Type type2 = default;
			int num2 = default;
			System.Type[] array = default;
			DecoratorAttribute decoratorAttribute = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					UnityEngine.Debug.LogError((ZString.Format((string)("{0} is missing the Decorator attribute"), (string)(type2.Name))));
					goto IL_00db;
				case 0:
					num = ((num2 < array.Length) ? 6 : 5);
					break;
				case 2:
					num2 += 1;
					goto IL_0050;
				case 1:
					parameterModelsMap[decoratorAttribute.targetType] = type2;
					goto IL_00db;
				default:
					parameterModelsMap = new Dictionary<System.Type, System.Type>();
					array = Game.Base.UniScript.CanvasCore.ReflectionTools.GetImplementationsOf((System.Type)(typeof(IAnimatedParameterModel)));
					num2 = 0;
					goto IL_0050;
				case 6:
					type2 = array[num2];
					decoratorAttribute = Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetAttribute<VGame.ModelView.UniScript.Timeline.DecoratorAttribute>((System.Type)(type2), (((byte)(0))) != 0);
					num = ((decoratorAttribute == null) ? 3 : 1);
					break;
				case 5:
					{
						supportedTypes = ((IEnumerable<System.Type>)(parameterModelsMap.Keys)).ToArray();
						return;
					}
					IL_00db:
					num = 2;
					break;
					IL_0050:
					num = 0;
					break;
				}
			}
		}

		static AnimatedParameter()
		{
			VGame.ModelView.UniScript.Timeline.AnimatedParameter.RegisterFormatter();
			VGame.ModelView.UniScript.Timeline.AnimatedParameter.StaticConstructor();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1095_default;
			__obf_state_1095_default:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.ModelView.UniScript.Timeline.AnimatedParameter>())
				{
					goto __obf_state_1095_4;
				}
				goto IL_004a;
			__obf_state_1095_0:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.ModelView.UniScript.Timeline.AnimatedParameter[]>())
				{
					goto __obf_state_1095_5;
				}
				goto IL_0073;
			__obf_state_1095_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.ModelView.UniScript.Timeline.AnimatedParameter>)(new AnimatedParameterFormatter()));
				goto IL_004a;
			__obf_state_1095_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.ModelView.UniScript.Timeline.AnimatedParameter[]>)(new ArrayFormatter<AnimatedParameter>()));
				goto IL_0073;
			__obf_state_1095_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnimationCurve[]>)(new ArrayFormatter<AnimationCurve>()));
				return;
			__obf_state_1095_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AnimationCurve[]>())
					{
						goto __obf_state_1095_1;
					}
					return;
				}
			IL_004a:
				goto __obf_state_1095_0;
			IL_0073:
				goto __obf_state_1095_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimatedParameter? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : (4));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._serializedData);
			writer.WriteUnmanaged(in value._isDisabled);
			writer.WriteArray(value._curves);
			writer.WriteString(value._scriptExpression);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AnimatedParameter? value)
		{
			int num = 38;
			bool isDisabled = default;
			byte b = default;
			AnimationCurve[] array = default;
			byte b2 = default;
			int num2 = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isDisabled)));
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_0598;
				case 7:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isDisabled)));
					array = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadArray<AnimationCurve>();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_025e;
				case 10:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_02b7;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadArray(ref *(AnimationCurve?[]?*)((UIntPtr)(&array)));
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_0598;
				case 20:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						break;
					}
					goto IL_0598;
				case 36:
					num = ((b > b2) ? 35 : 6);
					break;
				case 29:
					if (4 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 18:
					value._serializedData = text;
					goto IL_026a;
				case 25:
					b2 = (byte)num2;
					num = ((b == b2) ? 16 : 36);
					break;
				case 1:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_040c;
				case 23:
					value._scriptExpression = text2;
					return;
				case 33:
					value = new AnimatedParameter();
					num = ((!MemoryPackSerializer.release) ? 17 : 27);
					break;
				case 37:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_0598;
				case 3:
					value._isDisabled = isDisabled;
					goto IL_012f;
				case 2:
					num3 = 4;
					goto IL_0653;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isDisabled)));
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_0598;
				case 16:
					num = ((value == null) ? 7 : 39);
					break;
				case 31:
					num3 = 4;
					goto IL_0653;
				case 34:
					value._curves = array;
					goto IL_0207;
				case 17:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_026a;
				case 21:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_012f;
				case 14:
					value = null;
					return;
				case 11:
					value._serializedData = text;
					goto IL_01b2;
				case 27:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_01b2;
				case 26:
					value._isDisabled = isDisabled;
					goto IL_02b7;
				case 24:
					value._serializedData = text;
					value._isDisabled = isDisabled;
					value._curves = array;
					value._scriptExpression = text2;
					return;
				case 19:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 4;
					goto IL_0598;
				case 5:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0207;
				case 30:
					text = null;
					isDisabled = (byte)(0) != 0;
					array = null;
					text2 = null;
					goto IL_03c9;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 31 : 2);
					}
					else
					{
						num = 14;
					}
					break;
				case 28:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_0598;
				case 6:
					num = ((value != null) ? 12 : 30);
					break;
				case 4:
					value._scriptExpression = text2;
					return;
				case 35:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AnimatedParameter)), ((b2)), ((b)));
					return;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadArray(ref *(AnimationCurve?[]?*)((UIntPtr)(&array)));
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_0598;
				case 8:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 23;
						break;
					}
					return;
				case 32:
					value._curves = array;
					goto IL_040c;
				case 15:
					if (value == null)
					{
						goto IL_025e;
					}
					goto IL_02fd;
				case 12:
					text = value._serializedData;
					isDisabled = value._isDisabled;
					array = value._curves;
					text2 = value._scriptExpression;
					goto IL_03c9;
				case 39:
					{
						text = value._serializedData;
						isDisabled = value._isDisabled;
						array = value._curves;
						text2 = value._scriptExpression;
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isDisabled)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadArray(ref *(AnimationCurve?[]?*)((UIntPtr)(&array)));
						text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						goto IL_02fd;
					}
					IL_02fd:
					num = 24;
					break;
					IL_012f:
					num = 5;
					break;
					IL_025e:
					num = 33;
					break;
					IL_040c:
					num = 29;
					break;
					IL_03c9:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 28 : 20);
						break;
					}
					goto IL_0598;
					IL_026a:
					num = 10;
					break;
					IL_01b2:
					num = 21;
					break;
					IL_0598:
					num = 15;
					break;
					IL_0207:
					num = 8;
					break;
					IL_02b7:
					num = 1;
					break;
					IL_0653:
					num2 = num3;
					num = 25;
					break;
				}
			}
		}
	}
}
