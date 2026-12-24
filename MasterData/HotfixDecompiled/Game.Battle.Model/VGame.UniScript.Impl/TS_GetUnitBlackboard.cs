namespace VGame.UniScript.Impl
{
	[Name("读角色黑板值", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("按变量名获取Owner黑板中的指定值。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetUnitBlackboard<T> : ATargetScriptBase, IBlackboardGenericScript, IMemoryPackable<TS_GetUnitBlackboard<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetUnitBlackboardFormatter : MemoryPackFormatter<TS_GetUnitBlackboard<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetUnitBlackboard<T> value)
			{
				TS_GetUnitBlackboard<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref TS_GetUnitBlackboard<T> value)
			{
				TS_GetUnitBlackboard<T>.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<string> bbName;

		static TS_GetUnitBlackboard()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<TS_GetUnitBlackboard<T>>())
			{
				MemoryPackFormatterProvider.Register(new TS_GetUnitBlackboardFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<TS_GetUnitBlackboard<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<TS_GetUnitBlackboard<T>>());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
			{
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetUnitBlackboard<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetUnitBlackboard<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? 7 : 7);
			int iD = default;
			Dictionary<string, object> inputPortValues;
			int num = default;
			string uID;
			string text;
			string grouptag;
			string text2;
			if (b == b2)
			{
				if (value != null)
				{
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num);
					goto IL_0322;
				}
				uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
				text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
				grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
				text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
				((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
				inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
				((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num);
			}
			else
			{
				if (b > b2)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetUnitBlackboard<T>)), ((b2)), ((b)));
					return;
				}
				if (value == null)
				{
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num = 0;
				}
				else
				{
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num = value.nodeIndex;
				}
				if (b != 0)
				{
					if (!MemoryPackSerializer.release)
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
							if (b != 2)
							{
								grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
								if (b != 3)
								{
									text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
									if (b != 4)
									{
										((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
										if (b != 5)
										{
											((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
											if (b != 6)
											{
												((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num);
												if (b != 7)
												{
												}
											}
										}
									}
								}
							}
						}
					}
					else
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
							if (b != 2)
							{
								grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
								if (b != 3)
								{
									text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
									if (b != 4)
									{
										((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
										if (b != 5)
										{
											((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
											if (b != 6)
											{
												((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num);
												_ = 7;
											}
										}
									}
								}
							}
						}
					}
				}
				if (value != null)
				{
					goto IL_0322;
				}
			}
			value = new TS_GetUnitBlackboard<T>();
			if (!MemoryPackSerializer.release)
			{
				if ((1) <= b)
				{
					value._UID = uID;
				}
				if (2 <= b)
				{
					value._name = text;
				}
				if (3 <= b)
				{
					value._grouptag = grouptag;
				}
				if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
				{
					value._tag = text2;
				}
				if (5 <= b)
				{
					value._ID = iD;
				}
				if (6 <= b)
				{
					value._inputPortValues = inputPortValues;
				}
				if (7 <= b)
				{
					value.nodeIndex = num;
				}
			}
			else
			{
				if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
				{
					value._UID = uID;
				}
				if (2 <= b)
				{
					value._name = text;
				}
				if (3 <= b)
				{
					value._grouptag = grouptag;
				}
				if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
				{
					value._tag = text2;
				}
				if (5 <= b)
				{
					value._ID = iD;
				}
				if (6 <= b)
				{
					value._inputPortValues = inputPortValues;
				}
				if (7 <= b)
				{
					value.nodeIndex = num;
				}
			}
			return;
			IL_0322:
			value._UID = uID;
			value._name = text;
			value._grouptag = grouptag;
			value._tag = text2;
			value._ID = iD;
			value._inputPortValues = inputPortValues;
			value.nodeIndex = num;
		}
	}
}
