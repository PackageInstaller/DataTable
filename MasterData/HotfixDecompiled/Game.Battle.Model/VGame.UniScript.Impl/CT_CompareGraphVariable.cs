namespace VGame.UniScript.Impl
{
	[Name("比较Graph变量", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/条件")]
	[MemoryPackable(GenerateType.Object)]
	public class CT_CompareGraphVariable<T> : ConditionTask, IGenericScript, IMemoryPackable<CT_CompareGraphVariable<T>>, IMemoryPackFormatterRegister where T : IEquatable<T>, IComparable<T>
	{
		[Preserve]
		private sealed class CT_CompareGraphVariableFormatter : MemoryPackFormatter<CT_CompareGraphVariable<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CompareGraphVariable<T> value)
			{
				CT_CompareGraphVariable<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref CT_CompareGraphVariable<T> value)
			{
				CT_CompareGraphVariable<T>.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("vn")]
		[MemoryPackOrder(0)]
		public string variableName;

		[fsSerializeAs("cmpType")]
		[MemoryPackOrder(1)]
		public cfg.script.ENumericCmpType cmpType;

		[fsSerializeAs("v")]
		[MemoryPackOrder(2)]
		public T value;

		static CT_CompareGraphVariable()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<CT_CompareGraphVariable<T>>())
			{
				MemoryPackFormatterProvider.Register(new CT_CompareGraphVariableFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<CT_CompareGraphVariable<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<CT_CompareGraphVariable<T>>());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
			{
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<cfg.script.ENumericCmpType>()));
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CompareGraphVariable<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WriteString(value.variableName);
			writer.WriteUnmanaged(in value.cmpType);
			writer.WriteValue(in value.value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CompareGraphVariable<T>? value)
		{
			byte b = default;
			bool isUserDisabled = default;
			bool invert = default;
			cfg.script.ENumericCmpType eNumericCmpType = default;
			T val;
			string text;
			if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
			{
				value = null;
			}
			else
			{
				byte b2 = (byte)(MemoryPackSerializer.release ? 5 : 5);
				if (b == b2)
				{
					if (value != null)
					{
						isUserDisabled = value._isUserDisabled;
						invert = value.Invert;
						text = value.variableName;
						eNumericCmpType = value.cmpType;
						val = value.value;
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out eNumericCmpType);
						reader.ReadValue(ref val);
						goto IL_0267;
					}
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out eNumericCmpType);
					val = reader.ReadValue<T>();
				}
				else
				{
					if (b > b2)
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CompareGraphVariable<T>)), ((b2)), ((b)));
						goto IL_036b;
					}
					if (value == null)
					{
						isUserDisabled = (byte)(0) != 0;
						invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						text = null;
						eNumericCmpType = (cfg.script.ENumericCmpType)(0);
						val = default;
					}
					else
					{
						isUserDisabled = value._isUserDisabled;
						invert = value.Invert;
						text = value.variableName;
						eNumericCmpType = value.cmpType;
						val = value.value;
					}
					if (b != 0)
					{
						if (!MemoryPackSerializer.release)
						{
							((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
							if (b != (1))
							{
								((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
								if (b != 2)
								{
									text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
									if (b != 3)
									{
										((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out eNumericCmpType);
										if (b != 4)
										{
											reader.ReadValue(ref val);
											if (b != 5)
											{
											}
										}
									}
								}
							}
						}
						else
						{
							((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
							if (b != (1))
							{
								((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
								if (b != 2)
								{
									text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
									if (b != 3)
									{
										((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out eNumericCmpType);
										if (b != ExprUtility.Add((2018297415), (-2018297411)))
										{
											reader.ReadValue(ref val);
											_ = 5;
										}
									}
								}
							}
						}
					}
					if (value != null)
					{
						goto IL_0267;
					}
				}
				value = new CT_CompareGraphVariable<T>();
				if (!MemoryPackSerializer.release)
				{
					if ((1) <= b)
					{
						value._isUserDisabled = isUserDisabled;
					}
					if (2 <= b)
					{
						value.Invert = invert;
					}
					if (3 <= b)
					{
						value.variableName = text;
					}
					if (4 <= b)
					{
						value.cmpType = eNumericCmpType;
					}
					if (5 <= b)
					{
						value.value = val;
					}
				}
				else
				{
					if ((1) <= b)
					{
						value._isUserDisabled = isUserDisabled;
					}
					if (2 <= b)
					{
						value.Invert = invert;
					}
					if (3 <= b)
					{
						value.variableName = text;
					}
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						value.cmpType = eNumericCmpType;
					}
					if (5 <= b)
					{
						value.value = val;
					}
				}
			}
			goto IL_036b;
			IL_036b:
			CT_CompareGraphVariable<T>? obj = value;
			if (obj != null)
			{
				((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(obj)).OnAfterDeserialize();
			}
			return;
			IL_0267:
			value._isUserDisabled = isUserDisabled;
			value.Invert = invert;
			value.variableName = text;
			value.cmpType = eNumericCmpType;
			value.value = val;
			goto IL_036b;
		}
	}
}
