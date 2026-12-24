namespace VGame.UniScript.Impl
{
	[Name("事件触发", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("脚本")]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_OnTriggerEvent<T> : ActionClip, IGenericEvtScript, IMemoryPackable<CLIP_OnTriggerEvent<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_OnTriggerEventFormatter : MemoryPackFormatter<CLIP_OnTriggerEvent<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_OnTriggerEvent<T> value)
			{
				CLIP_OnTriggerEvent<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref CLIP_OnTriggerEvent<T> value)
			{
				CLIP_OnTriggerEvent<T>.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		private FP _length;

		[fsSerializeAs("al")]
		[MemoryPackOrder(1)]
		public List<SimpleTask> actionList = new List<SimpleTask>();

		[fsSerializeAs("oo")]
		[MemoryPackOrder(2)]
		[MemoryPackInclude]
		public bool bOnlyCheckOwner;

		[fsSerializeAs("bc")]
		[MemoryPackOrder(3)]
		[MemoryPackInclude]
		public bool bNeedCheckEvent;

		[fsSerializeAs("celist")]
		[MemoryPackOrder(4)]
		[MemoryPackInclude]
		public List<T> CheckExamples = new List<T>();

		public T example;

		public override FP length
		{
			get
			{
				return _length;
			}
			set
			{
				if (TraceRt.On)
				{
					int num = 420356929;
					long serializedValue = value._serializedValue;
					TraceRt.E1((num), ((int)(serializedValue ^ (serializedValue >> 32))));
				}
				FP fP = value;
				if (TraceRt.On)
				{
					fP = __TraceHelpers.W_FP((fP), (240320892));
				}
				_length = fP;
			}
		}

		static CLIP_OnTriggerEvent()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<CLIP_OnTriggerEvent<T>>())
			{
				MemoryPackFormatterProvider.Register(new CLIP_OnTriggerEventFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<CLIP_OnTriggerEvent<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<CLIP_OnTriggerEvent<T>>());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<List<SimpleTask>>())
			{
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<SimpleTask>>)(new ListFormatter<SimpleTask>()));
			}
			if (!MemoryPackFormatterProvider.IsRegistered<List<T>>())
			{
				MemoryPackFormatterProvider.Register(new ListFormatter<T>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_OnTriggerEvent<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value._length);
			writer.WriteValue(in value.actionList);
			writer.WriteUnmanaged(in value.bOnlyCheckOwner, in value.bNeedCheckEvent);
			writer.WriteValue(in value.CheckExamples);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_OnTriggerEvent<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? 9 : 9);
			int id = default;
			FP fP = default;
			bool enable = default;
			int uid = default;
			FP fP2 = default;
			List<SimpleTask> list;
			bool flag = default;
			bool flag2 = default;
			List<T> value2;
			if (b == b2)
			{
				if (value != null)
				{
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					list = value.actionList;
					flag = value.bOnlyCheckOwner;
					flag2 = value.bNeedCheckEvent;
					value2 = value.CheckExamples;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					reader.ReadValue(ref value2);
					goto IL_03d9;
				}
				((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP>(out id, out fP, out enable, out uid, out fP2);
				list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<SimpleTask>>();
				((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out flag, out flag2);
				value2 = reader.ReadValue<List<T>>();
			}
			else
			{
				if (b > b2)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_OnTriggerEvent<T>)), ((b2)), ((b)));
					return;
				}
				if (value == null)
				{
					id = 0;
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					uid = ExprUtility.Multiply((-1691519837), (0));
					fP2 = default;
					list = null;
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					value2 = null;
				}
				else
				{
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					list = value.actionList;
					flag = value.bOnlyCheckOwner;
					flag2 = value.bNeedCheckEvent;
					value2 = value.CheckExamples;
				}
				if (b != 0)
				{
					if (!MemoryPackSerializer.release)
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
						if (b != (1))
						{
							((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
							if (b != 2)
							{
								((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
								if (b != 3)
								{
									((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
									if (b != 4)
									{
										((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
										if (b != 5)
										{
											((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
											if (b != 6)
											{
												((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
												if (b != 7)
												{
													((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
													if (b != 8)
													{
														reader.ReadValue(ref value2);
														if (b != 9)
														{
														}
													}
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
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
						if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
							if (b != 2)
							{
								((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
								if (b != 3)
								{
									((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
									if (b != 4)
									{
										((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
										if (b != 5)
										{
											((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
											if (b != 6)
											{
												((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
												if (b != 7)
												{
													((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
													if (b != 8)
													{
														reader.ReadValue(ref value2);
														_ = 9;
													}
												}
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
					goto IL_03d9;
				}
			}
			value = new CLIP_OnTriggerEvent<T>();
			if (!MemoryPackSerializer.release)
			{
				if ((1) <= b)
				{
					value._id = id;
				}
				if (2 <= b)
				{
					value._startTime = fP;
				}
				if (3 <= b)
				{
					value._enable = enable;
				}
				if (4 <= b)
				{
					value._uid = uid;
				}
				if (5 <= b)
				{
					value._length = fP2;
				}
				if (6 <= b)
				{
					value.actionList = list;
				}
				if (7 <= b)
				{
					value.bOnlyCheckOwner = flag;
				}
				if (8 <= b)
				{
					value.bNeedCheckEvent = flag2;
				}
				if (9 <= b)
				{
					value.CheckExamples = value2;
				}
			}
			else
			{
				if ((1) <= b)
				{
					value._id = id;
				}
				if (2 <= b)
				{
					value._startTime = fP;
				}
				if (3 <= b)
				{
					value._enable = enable;
				}
				if (4 <= b)
				{
					value._uid = uid;
				}
				if (5 <= b)
				{
					value._length = fP2;
				}
				if (6 <= b)
				{
					value.actionList = list;
				}
				if (7 <= b)
				{
					value.bOnlyCheckOwner = flag;
				}
				if (8 <= b)
				{
					value.bNeedCheckEvent = flag2;
				}
				if (9 <= b)
				{
					value.CheckExamples = value2;
				}
			}
			return;
			IL_03d9:
			value._id = id;
			value._startTime = fP;
			value._enable = enable;
			value._uid = uid;
			value._length = fP2;
			value.actionList = list;
			value.bOnlyCheckOwner = flag;
			value.bNeedCheckEvent = flag2;
			value.CheckExamples = value2;
		}
	}
}
