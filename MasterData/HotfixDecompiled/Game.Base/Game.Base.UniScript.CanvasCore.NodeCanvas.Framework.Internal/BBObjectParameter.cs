namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Internal
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class BBObjectParameter : BBParameter, IfsSerializationCallbackReceiver, IMemoryPackable<BBObjectParameter>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BBObjectParameterFormatter : MemoryPackFormatter<BBObjectParameter>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BBObjectParameter value)
			{
				BBObjectParameter.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BBObjectParameter value)
			{
				BBObjectParameter.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(BBObjectParameter?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_type")]
		[MemoryPackOrder(-10)]
		public string _type;

		[fsSerializeAs("_value")]
		[MemoryPackOrder(-9)]
		public object _value;

		private Type type
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				Type type = default;
				BBObjectParameter bBObjectParameter = default;
				while (true)
				{
					BBObjectParameter bBObjectParameter2;
					Type type2;
					switch (num)
					{
					default:
						bBObjectParameter2 = this;
						type2 = value;
						if (TraceRt.On)
						{
							type = type2;
							bBObjectParameter = bBObjectParameter2;
							num = 0;
							break;
						}
						goto IL_005a;
					case 0:
						bBObjectParameter2 = bBObjectParameter;
						type2 = type;
						TraceRt.WO((type2), (ExprUtility.Add((-2086894731), (-2080312851))));
						goto IL_005a;
					case 1:
						{
							bBObjectParameter.<type>k__BackingField = type;
							return;
						}
						IL_005a:
						type = type2;
						bBObjectParameter = bBObjectParameter2;
						num = 1;
						break;
					}
				}
			}
		}

		public override Type varType
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return typeof(object);
					case 2:
						return ((BBObjectParameter)(this)).type;
					}
					num = ((!(((BBObjectParameter)(this)).type != null)) ? 1 : 2);
				}
			}
		}

		public new object value
		{
			get
			{
								goto __obf_state_254_default;
				__obf_state_254_1:
					if (((BBParameter)(this)).varRef == null)
					{
						goto IL_005b;
					}
					goto __obf_state_254_0;
				__obf_state_254_default:
					if (((BBParameter)(this)).useBlackboard)
					{
						goto __obf_state_254_1;
					}
					goto IL_005b;
				__obf_state_254_2:
					return _value;
				__obf_state_254_0:
					{
						return ((Variable)(((BBParameter)(this)).varRef)).value;
					}
				IL_005b:
					goto __obf_state_254_2;


			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 5;
					goto IL_0008;
				}
				goto IL_002c;
				IL_002c:
				num = 4;
				goto IL_0008;
				IL_0008:
				object obj = default;
				BBObjectParameter bBObjectParameter = default;
				while (true)
				{
					BBObjectParameter bBObjectParameter2;
					object obj2;
					switch (num)
					{
					case 0:
						bBObjectParameter2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							bBObjectParameter = bBObjectParameter2;
							num = 3;
							continue;
						}
						goto IL_00e8;
					case 1:
						if (((BBParameter)(this)).varRef != null)
						{
							num = 6;
							continue;
						}
						goto IL_0034;
					case 6:
						((Variable)(((BBParameter)(this)).varRef)).value = (value);
						return;
					case 3:
						bBObjectParameter2 = bBObjectParameter;
						obj2 = obj;
						TraceRt.WO((obj2), (ExprUtility.Add((1081113070), (-683093481))));
						goto IL_00e8;
					case 4:
						if (((BBParameter)(this)).useBlackboard)
						{
							num = 1;
							continue;
						}
						goto IL_0034;
					case 2:
						{
							bBObjectParameter._value = obj;
							return;
						}
						IL_00e8:
						obj = obj2;
						bBObjectParameter = bBObjectParameter2;
						num = 2;
						continue;
						IL_0034:
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E0((100499191));
				goto IL_002c;
			}
		}

		[MemoryPackOnSerializing]
		public void OnBeforeMemoryPackSerialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BBParameter)(this)).OnBeforeSerialize();
				return;
			}
			TraceRt.E0((168284037));
			goto IL_0020;
		}

		[MemoryPackOnDeserialized]
		public void OnAfterMemoryPackDeserialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BBParameter)(this)).OnAfterDeserialize();
				return;
			}
			TraceRt.E0((33924953));
			goto IL_002f;
		}

		void IfsSerializationCallbackReceiver.OnBeforeSerialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0041;
			IL_0041:
			num = 0;
			goto IL_000b;
			IL_000b:
			object obj = default;
			BBObjectParameter bBObjectParameter = default;
			while (true)
			{
				BBObjectParameter bBObjectParameter2;
				object obj2;
				switch (num)
				{
				case 4:
					bBObjectParameter2 = this;
					obj2 = ((BBObjectParameter)(this)).type.FullName;
					if (TraceRt.On)
					{
						obj = obj2;
						bBObjectParameter = bBObjectParameter2;
						num = 3;
						continue;
					}
					goto IL_00bc;
				case 0:
					if (((BBObjectParameter)(this)).type != null)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					bBObjectParameter2 = bBObjectParameter;
					obj2 = obj;
					TraceRt.WO((obj2), (408381415));
					goto IL_00bc;
				case 2:
					{
						bBObjectParameter._type = (string)obj;
						return;
					}
					IL_00bc:
					obj = obj2;
					bBObjectParameter = bBObjectParameter2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((335936629));
			goto IL_0041;
		}

		void IfsSerializationCallbackReceiver.OnAfterDeserialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BBObjectParameter)(this)).type = (Type)(ReflectionTools.GetType((string)(_type), (((byte)(1))) != 0, (Type)(null)));
				return;
			}
			TraceRt.E0((452847361));
			goto IL_002f;
		}

		[MemoryPackConstructor]
		public BBObjectParameter()
		{
			((BBObjectParameter)(this)).SetType((Type)(typeof(object)));
		}

		public BBObjectParameter(Type t)
		{
			((BBObjectParameter)(this)).SetType((Type)(t));
		}

		public BBObjectParameter(BBParameter source)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((BBObjectParameter)(this)).type = (Type)(((BBParameter)(source)).varType);
					_value = ((BBParameter)(source)).value;
					((BBParameter)(this)).name = (string)(((BBParameter)(source)).name);
					((BBParameter)(this)).targetVariableID = (string)(((BBParameter)(source)).targetVariableID);
					return;
				}
				base..ctor();
				if (source != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetType(Type t)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000b;
			}
			goto IL_016c;
			IL_016c:
			num = 9;
			goto IL_000b;
			IL_000b:
			BBObjectParameter bBObjectParameter2 = default;
			object obj2 = default;
			object obj3 = default;
			BBObjectParameter bBObjectParameter3 = default;
			BBObjectParameter bBObjectParameter5 = default;
			while (true)
			{
				BBObjectParameter bBObjectParameter;
				object obj;
				BBObjectParameter bBObjectParameter4;
				object obj4;
				switch (num)
				{
				case 10:
					if (_value != null)
					{
						goto IL_014b;
					}
					goto IL_0161;
				case 8:
					bBObjectParameter = bBObjectParameter2;
					obj = obj2;
					if (TraceRt.On)
					{
						obj3 = obj;
						bBObjectParameter3 = bBObjectParameter;
						num = 7;
						continue;
					}
					goto IL_01ab;
				case 9:
					if (t == null)
					{
						num = 6;
						continue;
					}
					goto IL_0156;
				case 1:
					bBObjectParameter4 = bBObjectParameter5;
					obj4 = null;
					goto IL_018f;
				case 0:
					if (!(t != ((BBObjectParameter)(this)).type))
					{
						num = 3;
						continue;
					}
					goto IL_0161;
				case 6:
					t = typeof(object);
					goto IL_0156;
				case 5:
					if (!((Type)(t)).RTIsValueType())
					{
						bBObjectParameter5 = this;
						num = 1;
					}
					else
					{
						bBObjectParameter5 = this;
						num = 11;
					}
					continue;
				case 2:
					bBObjectParameter3._value = obj3;
					goto IL_014b;
				case 7:
					bBObjectParameter = bBObjectParameter3;
					obj = obj3;
					TraceRt.WO((obj), (0x31DF628B ^ 825691427));
					goto IL_01ab;
				case 11:
					bBObjectParameter4 = bBObjectParameter5;
					obj4 = Activator.CreateInstance(t);
					goto IL_018f;
				case 3:
					if (((Type)(t)).RTIsValueType())
					{
						num = 10;
						continue;
					}
					goto IL_014b;
				case 4:
					{
						((BBObjectParameter)(this)).type = (Type)(t);
						return;
					}
					IL_014b:
					num = 4;
					continue;
					IL_01ab:
					obj3 = obj;
					bBObjectParameter3 = bBObjectParameter;
					num = 2;
					continue;
					IL_018f:
					obj2 = obj4;
					bBObjectParameter2 = bBObjectParameter4;
					num = 8;
					continue;
					IL_0161:
					num = 5;
					continue;
					IL_0156:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((156026056));
			goto IL_016c;
		}

		protected override void SetDefaultValue()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0033;
			IL_0033:
			num = 4;
			goto IL_0008;
			IL_0008:
			BBObjectParameter bBObjectParameter5 = default;
			object obj3 = default;
			object obj = default;
			BBObjectParameter bBObjectParameter = default;
			BBObjectParameter bBObjectParameter4 = default;
			while (true)
			{
				BBObjectParameter bBObjectParameter2;
				object obj2;
				BBObjectParameter bBObjectParameter6;
				object obj4;
				BBObjectParameter bBObjectParameter3;
				switch (num)
				{
				case 1:
					bBObjectParameter2 = bBObjectParameter5;
					obj2 = obj3;
					if (TraceRt.On)
					{
						obj = obj2;
						bBObjectParameter = bBObjectParameter2;
						num = 3;
						continue;
					}
					goto IL_0125;
				case 7:
					bBObjectParameter6 = bBObjectParameter4;
					obj4 = null;
					goto IL_0109;
				case 2:
					bBObjectParameter3 = bBObjectParameter4;
					if (!((BBObjectParameter)(this)).type.IsValueType)
					{
						goto IL_00f1;
					}
					bBObjectParameter4 = bBObjectParameter3;
					num = 5;
					continue;
				case 5:
					bBObjectParameter6 = bBObjectParameter4;
					obj4 = Activator.CreateInstance(((BBObjectParameter)(this)).type);
					goto IL_0109;
				case 4:
					bBObjectParameter3 = this;
					if (((BBObjectParameter)(this)).type != null)
					{
						bBObjectParameter4 = bBObjectParameter3;
						num = 2;
						continue;
					}
					goto IL_00f1;
				case 3:
					bBObjectParameter2 = bBObjectParameter;
					obj2 = obj;
					TraceRt.WO((obj2), (183120415));
					goto IL_0125;
				case 6:
					{
						bBObjectParameter._value = obj;
						return;
					}
					IL_00f1:
					bBObjectParameter4 = bBObjectParameter3;
					num = 7;
					continue;
					IL_0125:
					obj = obj2;
					bBObjectParameter = bBObjectParameter2;
					num = 6;
					continue;
					IL_0109:
					obj3 = obj4;
					bBObjectParameter5 = bBObjectParameter6;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-858717382), (-603240597))));
			goto IL_0033;
		}

		protected override void Bind(Variable data)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0082;
			IL_0082:
			num = 2;
			goto IL_000b;
			IL_000b:
			object obj = default;
			BBObjectParameter bBObjectParameter = default;
			object obj3 = default;
			BBObjectParameter bBObjectParameter3 = default;
			while (true)
			{
				BBObjectParameter bBObjectParameter4;
				object obj4;
				BBObjectParameter bBObjectParameter2;
				object obj2;
				switch (num)
				{
				case 6:
					bBObjectParameter4 = this;
					obj4 = ((Variable)(data)).value;
					if (TraceRt.On)
					{
						obj = obj4;
						bBObjectParameter = bBObjectParameter4;
						num = 1;
						continue;
					}
					goto IL_0119;
				case 5:
					bBObjectParameter2 = this;
					obj2 = null;
					if (TraceRt.On)
					{
						obj3 = obj2;
						bBObjectParameter3 = bBObjectParameter2;
						num = 7;
						continue;
					}
					goto IL_00fe;
				case 1:
					bBObjectParameter4 = bBObjectParameter;
					obj4 = obj;
					TraceRt.WO((obj4), (125769883));
					goto IL_0119;
				case 2:
					num = ((data == null) ? 5 : 6);
					continue;
				case 4:
					bBObjectParameter3._value = obj3;
					return;
				case 7:
					bBObjectParameter2 = bBObjectParameter3;
					obj2 = obj3;
					TraceRt.WO((obj2), (ExprUtility.Xor((432889352), (406259335))));
					goto IL_00fe;
				case 0:
					{
						bBObjectParameter._value = obj;
						return;
					}
					IL_00fe:
					obj3 = obj2;
					bBObjectParameter3 = bBObjectParameter2;
					num = 4;
					continue;
					IL_0119:
					obj = obj4;
					bBObjectParameter = bBObjectParameter4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((330544343));
			goto IL_0082;
		}

		public override object GetValueBoxed()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((BBObjectParameter)(this)).value;
			}
			TraceRt.E0((418782541));
			goto IL_0029;
		}

		public override void SetValueBoxed(object newValue)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BBObjectParameter)(this)).value = (newValue);
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((-1211982853), (-1434977816))));
			goto IL_0038;
		}

		public object GetValue()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((BBObjectParameter)(this)).value;
			}
			TraceRt.E0((274795505));
			goto IL_0029;
		}

		public void SetValue(object value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BBObjectParameter)(this)).value = (value);
				return;
			}
			TraceRt.E0((351655666));
			goto IL_0020;
		}

		public override int GetValueHash()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0060;
			IL_0060:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((BBObjectParameter)(this)).value != null) ? 2 : 3);
					continue;
				case 3:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return ((BBObjectParameter)(this)).value.GetHashCode();
				}
				break;
			}
			TraceRt.E0((371468724));
			goto IL_0060;
		}

		static BBObjectParameter()
		{
			BBObjectParameter.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<BBObjectParameter[]>)(new ArrayFormatter<BBObjectParameter>()));
					return;
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<BBObjectParameter[]>())
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<BBObjectParameter>)(new BBObjectParameterFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<BBObjectParameter>())
					{
						num = 0;
						continue;
					}
					break;
				}
				num = 3;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BBObjectParameter? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			BBObjectParameter? obj = value;
			if (obj != null)
			{
				((BBObjectParameter)(obj)).OnBeforeMemoryPackSerialize();
			}
			BBObjectParameter? obj2 = value;
			if (obj2 != null)
			{
				((BBParameter)(obj2)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._name);
			writer.WriteString(value._targetVariableID);
			writer.WriteString(value._type);
			writer.WriteValue(in value._value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BBObjectParameter? value)
		{
			int num = 21;
			object obj = default;
			string text3 = default;
			string text = default;
			string text2 = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			BBObjectParameter bBObjectParameter2 = default;
			BBObjectParameter bBObjectParameter = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(object?*)((UIntPtr)(&obj)));
					_ = 4;
					goto IL_0668;
				case 22:
					value._type = text3;
					goto IL_0430;
				case 17:
					text = value._name;
					text2 = value._targetVariableID;
					text3 = value._type;
					obj = value._value;
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(object?*)((UIntPtr)(&obj)));
					goto IL_0537;
				case 9:
					text = value._name;
					text2 = value._targetVariableID;
					text3 = value._type;
					obj = value._value;
					goto IL_027c;
				case 13:
					if ((1) <= b)
					{
						num = 26;
						break;
					}
					goto IL_03b8;
				case 35:
					b2 = (byte)num3;
					num = ((b == b2) ? 0 : 2);
					break;
				case 32:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_03ac;
				case 7:
					value = null;
					goto IL_040e;
				case 19:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0430;
				case 15:
					value._name = text;
					goto IL_04b3;
				case 38:
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_0668;
				case 37:
					value._value = obj;
					goto IL_040e;
				case 33:
					value._value = obj;
					goto IL_040e;
				case 25:
				{
					BBObjectParameter? obj2 = value;
					if (obj2 == null)
					{
						bBObjectParameter2 = obj2;
						num = 23;
					}
					else
					{
						bBObjectParameter2 = obj2;
						num = 31;
					}
					break;
				}
				case 1:
					return;
				case 29:
					value._name = text;
					value._targetVariableID = text2;
					value._type = text3;
					value._value = obj;
					goto IL_040e;
				case 36:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_0668;
				case 45:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_040e;
				case 30:
					if (3 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0634;
				case 31:
					((BBObjectParameter)(bBObjectParameter2)).OnAfterMemoryPackDeserialize();
					goto case 23;
				case 8:
					num2 = 4;
					goto IL_06aa;
				case 24:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_0668;
				case 41:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_0668;
				case 26:
					value._name = text;
					goto IL_03b8;
				case 12:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_0668;
				case 20:
					value._targetVariableID = text2;
					goto IL_0467;
				case 3:
					if ((1) <= b)
					{
						num = 15;
						break;
					}
					goto IL_04b3;
				case 23:
					num = 44;
					break;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(BBObjectParameter)), ((b2)), ((b)));
					goto IL_040e;
				case 43:
					num = ((value == null) ? 42 : 9);
					break;
				case 4:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_06aa;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(object?*)((UIntPtr)(&obj)));
					if (b != 4)
					{
					}
					goto IL_0668;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 8 : 4);
					}
					else
					{
						num = 7;
					}
					break;
				case 14:
					value._type = text3;
					goto IL_0634;
				case 42:
					text = null;
					text2 = null;
					text3 = null;
					obj = null;
					goto IL_027c;
				case 44:
				{
					BBObjectParameter? obj3 = value;
					if (obj3 == null)
					{
						bBObjectParameter = obj3;
						num = 1;
					}
					else
					{
						bBObjectParameter = obj3;
						num = 18;
					}
					break;
				}
				case 11:
					if (value == null)
					{
						goto IL_02d9;
					}
					goto IL_0537;
				case 39:
					value._targetVariableID = text2;
					goto IL_03ac;
				case 27:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_040e;
				case 6:
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_0668;
				case 0:
					num = ((value != null) ? 17 : 34);
					break;
				case 2:
					num = ((b <= b2) ? 43 : 10);
					break;
				case 5:
					value = new BBObjectParameter();
					num = ((!MemoryPackSerializer.release) ? 13 : 3);
					break;
				case 28:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0467;
				case 34:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					obj = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<object>();
					goto IL_02d9;
				case 18:
					{
						((BBParameter)(bBObjectParameter)).OnAfterDeserialize();
						return;
					}
					IL_03b8:
					num = 32;
					break;
					IL_027c:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 24 : 41);
						break;
					}
					goto IL_0668;
					IL_0430:
					num = 45;
					break;
					IL_02d9:
					num = 5;
					break;
					IL_04b3:
					num = 28;
					break;
					IL_040e:
					num = 25;
					break;
					IL_0668:
					num = 11;
					break;
					IL_03ac:
					num = 30;
					break;
					IL_0467:
					num = 19;
					break;
					IL_0537:
					num = 29;
					break;
					IL_06aa:
					num3 = num2;
					num = 35;
					break;
					IL_0634:
					num = 27;
					break;
				}
			}
		}
	}
}
