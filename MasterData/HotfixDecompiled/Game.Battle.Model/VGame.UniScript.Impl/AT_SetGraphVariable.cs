namespace VGame.UniScript.Impl
{
	[Name("设置Graph黑板值", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetGraphVariable<T> : SimpleTask, IGenericScript, IMemoryPackable<AT_SetGraphVariable<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetGraphVariableFormatter : MemoryPackFormatter<AT_SetGraphVariable<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetGraphVariable<T> value)
			{
				AT_SetGraphVariable<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref AT_SetGraphVariable<T> value)
			{
				AT_SetGraphVariable<T>.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("vn")]
		[MemoryPackOrder(0)]
		public string variableName;

		[fsSerializeAs("v")]
		[MemoryPackOrder(1)]
		public T variableValue;

		[fsHideInInspector]
		public OperationMethod operation;

		static AT_SetGraphVariable()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<AT_SetGraphVariable<T>>())
			{
				MemoryPackFormatterProvider.Register(new AT_SetGraphVariableFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<AT_SetGraphVariable<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<AT_SetGraphVariable<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetGraphVariable<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.variableName);
			writer.WriteValue(in value.variableValue);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetGraphVariable<T>? value)
		{
			byte b = default;
			bool isUserDisabled = default;
			T value2;
			string text;
			if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
			{
				value = null;
			}
			else
			{
				byte b2 = (byte)(MemoryPackSerializer.release ? 3 : 3);
				if (b == b2)
				{
					if (value != null)
					{
						isUserDisabled = value._isUserDisabled;
						text = value.variableName;
						value2 = value.variableValue;
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						reader.ReadValue(ref value2);
						goto IL_0191;
					}
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					value2 = reader.ReadValue<T>();
				}
				else
				{
					if (b > b2)
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetGraphVariable<T>)), ((b2)), ((b)));
						goto IL_0233;
					}
					if (value == null)
					{
						isUserDisabled = (byte)(0) != 0;
						text = null;
						value2 = default;
					}
					else
					{
						isUserDisabled = value._isUserDisabled;
						text = value.variableName;
						value2 = value.variableValue;
					}
					if (b != 0)
					{
						if (!MemoryPackSerializer.release)
						{
							((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
							if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
								if (b != 2)
								{
									reader.ReadValue(ref value2);
									if (b != 3)
									{
									}
								}
							}
						}
						else
						{
							((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
							if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
								if (b != 2)
								{
									reader.ReadValue(ref value2);
									_ = 3;
								}
							}
						}
					}
					if (value != null)
					{
						goto IL_0191;
					}
				}
				value = new AT_SetGraphVariable<T>();
				if (!MemoryPackSerializer.release)
				{
					if ((1) <= b)
					{
						value._isUserDisabled = isUserDisabled;
					}
					if (2 <= b)
					{
						value.variableName = text;
					}
					if (3 <= b)
					{
						value.variableValue = value2;
					}
				}
				else
				{
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						value._isUserDisabled = isUserDisabled;
					}
					if (2 <= b)
					{
						value.variableName = text;
					}
					if (3 <= b)
					{
						value.variableValue = value2;
					}
				}
			}
			goto IL_0233;
			IL_0191:
			value._isUserDisabled = isUserDisabled;
			value.variableName = text;
			value.variableValue = value2;
			goto IL_0233;
			IL_0233:
			AT_SetGraphVariable<T>? obj = value;
			if (obj != null)
			{
				((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(obj)).OnAfterDeserialize();
			}
		}
	}
}
