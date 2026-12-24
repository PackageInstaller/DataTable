namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	[MemoryPackable(GenerateType.Object)]
	public class Wait : ActionTask, IMemoryPackable<Wait>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class WaitFormatter : MemoryPackFormatter<Wait>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Wait value)
			{
				Wait.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Wait value)
			{
				Game.Base.UniScript.NodeCanvas.Tasks.Actions.Wait.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.NodeCanvas.Tasks.Actions.Wait?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("waitTime")]
		[MemoryPackOrder(0)]
		public BBParameter<FP> waitTime = (BBParameter<FP>)((FP)(1908845755));

		[fsSerializeAs("finishStatus")]
		[MemoryPackOrder(1)]
		public CompactStatus finishStatus = (CompactStatus)(1);

		protected override string info => ZString.Format((string)("Wait {0} sec."), (BBParameter<FP>)(waitTime));

		protected override void OnUpdate()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0099;
			IL_0099:
			num = 5;
			goto IL_000b;
			IL_000b:
			Wait wait2 = default;
			Wait wait3 = default;
			int num3 = default;
			while (true)
			{
				Wait wait;
				int num2;
				switch (num)
				{
				case 3:
					if (finishStatus != (CompactStatus)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						wait2 = this;
						num = 1;
					}
					else
					{
						wait2 = this;
						num = 0;
					}
					continue;
				case 1:
					wait = wait2;
					num2 = 0;
					goto IL_010c;
				case 5:
					if ((((ActionTask)(this)).elapsedTime) >= (((BBParameter<FP>)(waitTime)).value))
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					((ActionTask)(wait3)).EndAction((((byte)num3)) != 0);
					return;
				case 0:
					{
						wait = wait2;
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_010c;
					}
					IL_010c:
					num3 = num2;
					wait3 = wait;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((54299531));
			goto IL_0099;
		}

		static Wait()
		{
			Game.Base.UniScript.NodeCanvas.Tasks.Actions.Wait.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_46_default;
			__obf_state_46_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Actions.Wait>)(new WaitFormatter()));
				goto IL_009d;
			__obf_state_46_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Actions.Wait[]>)(new ArrayFormatter<Wait>()));
				goto IL_0036;
			__obf_state_46_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CompactStatus>)(new UnmanagedFormatter<CompactStatus>()));
				return;
			__obf_state_46_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Actions.Wait>())
				{
					goto __obf_state_46_5;
				}
				goto IL_009d;
			__obf_state_46_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Actions.Wait[]>())
				{
					goto __obf_state_46_1;
				}
				goto IL_0036;
			__obf_state_46_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CompactStatus>())
					{
						goto __obf_state_46_0;
					}
					return;
				}
			IL_0036:
				goto __obf_state_46_2;
			IL_009d:
				goto __obf_state_46_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Wait? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WritePackable(in value.waitTime);
			writer.WriteUnmanaged(in value.finishStatus);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Wait? value)
		{
			int num = 3;
			Wait wait = default;
			CompactStatus compactStatus = default;
			byte b = default;
			bool isUserDisabled = default;
			BBParameter<FP> bBParameter = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					return;
				case 11:
				{
					Wait? obj = value;
					if (obj == null)
					{
						wait = obj;
						num = 29;
					}
					else
					{
						wait = obj;
						num = 8;
					}
					break;
				}
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompactStatus>(out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					_ = 3;
					goto IL_0200;
				case 13:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0485;
				case 16:
					value = null;
					goto IL_0485;
				case 32:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_04a8;
				case 6:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.waitTime;
					compactStatus = value.finishStatus;
					goto IL_052b;
				case 31:
					if (value != null)
					{
						goto IL_0165;
					}
					goto IL_0225;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_0200;
				case 4:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_01d8;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_0200;
				case 27:
					value._isUserDisabled = isUserDisabled;
					goto IL_04a8;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Wait)), ((b2)), ((b)));
					goto IL_0485;
				case 10:
					value.finishStatus = compactStatus;
					goto IL_0485;
				case 17:
					value = new Wait();
					num = ((!MemoryPackSerializer.release) ? 32 : 34);
					break;
				case 23:
					b2 = (byte)num2;
					num = ((b != b2) ? 15 : 21);
					break;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompactStatus>(out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					if (b != 3)
					{
					}
					goto IL_0200;
				case 2:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0171;
				case 18:
					value._isUserDisabled = isUserDisabled;
					goto IL_044a;
				case 5:
					value.finishStatus = compactStatus;
					goto IL_0485;
				case 12:
					value.waitTime = bBParameter;
					goto IL_0171;
				case 19:
					num = ((value != null) ? 6 : 33);
					break;
				case 34:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_044a;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 16;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 23;
					break;
				case 21:
					num = ((value == null) ? 30 : 9);
					break;
				case 7:
					value.waitTime = bBParameter;
					goto IL_01d8;
				case 9:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.waitTime;
					compactStatus = value.finishStatus;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompactStatus>(out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					goto IL_0165;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 20;
						break;
					}
					goto IL_0200;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompactStatus>(out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					goto IL_0225;
				case 15:
					num = ((b <= b2) ? 19 : 1);
					break;
				case 28:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0485;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0200;
				case 33:
					isUserDisabled = (byte)(0) != 0;
					bBParameter = null;
					compactStatus = (CompactStatus)ExprUtility.Multiply((-1691519837), (0));
					goto IL_052b;
				case 26:
					value._isUserDisabled = isUserDisabled;
					value.waitTime = bBParameter;
					value.finishStatus = compactStatus;
					goto IL_0485;
				case 8:
					{
						((Task)(wait)).OnAfterDeserialize();
						return;
					}
					IL_04a8:
					num = 4;
					break;
					IL_01d8:
					num = 28;
					break;
					IL_0165:
					num = 26;
					break;
					IL_0225:
					num = 17;
					break;
					IL_052b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 22 : 25);
						break;
					}
					goto IL_0200;
					IL_044a:
					num = 2;
					break;
					IL_0171:
					num = 13;
					break;
					IL_0485:
					num = 11;
					break;
					IL_0200:
					num = 31;
					break;
				}
			}
		}
	}
}
