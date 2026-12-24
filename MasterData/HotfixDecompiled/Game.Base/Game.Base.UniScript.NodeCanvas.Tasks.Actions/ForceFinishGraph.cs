namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Force Finish the current graph this Task is assigned to.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class ForceFinishGraph : ActionTask, IMemoryPackable<ForceFinishGraph>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ForceFinishGraphFormatter : MemoryPackFormatter<ForceFinishGraph>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ForceFinishGraph value)
			{
				ForceFinishGraph.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ForceFinishGraph value)
			{
				ForceFinishGraph.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ForceFinishGraph?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("finishStatus")]
		[MemoryPackOrder(0)]
		public CompactStatus finishStatus = (CompactStatus)ExprUtility.Xor((-2097817526), (-2097817525));

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0093;
			IL_0093:
			num = 0;
			goto IL_0008;
			IL_0008:
			Graph graph = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					graph = ((Task)(this)).ownerSystem as Graph;
					if (graph != null)
					{
						num = 3;
						continue;
					}
					goto IL_0088;
				case 3:
					((Graph)(graph)).Stop((((finishStatus == (CompactStatus)ExprUtility.Xor((-2097817526), (-2097817525))) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0088;
				case 2:
					{
						((ActionTask)(this)).EndAction((((finishStatus == (CompactStatus)(1)) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0088:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((66758948));
			goto IL_0093;
		}

		static ForceFinishGraph()
		{
			ForceFinishGraph.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CompactStatus>)(new UnmanagedFormatter<CompactStatus>()));
					return;
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<CompactStatus>())
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ForceFinishGraph[]>)(new ArrayFormatter<ForceFinishGraph>()));
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ForceFinishGraph>)(new ForceFinishGraphFormatter()));
					goto IL_003f;
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<ForceFinishGraph[]>())
					{
						num = 3;
						continue;
					}
					break;
				default:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<ForceFinishGraph>())
						{
							num = 1;
							continue;
						}
						goto IL_003f;
					}
					IL_003f:
					num = 2;
					continue;
				}
				num = 4;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ForceFinishGraph? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.finishStatus);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ForceFinishGraph? value)
		{
			int num = 6;
			byte b2 = default;
			int num2 = default;
			bool isUserDisabled = default;
			CompactStatus compactStatus = default;
			byte b = default;
			ForceFinishGraph forceFinishGraph = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = 1;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 13;
					break;
				case 19:
					value._isUserDisabled = isUserDisabled;
					value.finishStatus = compactStatus;
					goto IL_0286;
				case 17:
					value = new ForceFinishGraph();
					num = ((!MemoryPackSerializer.release) ? 24 : 15);
					break;
				case 15:
					if ((1) <= b2)
					{
						num = 7;
						break;
					}
					goto IL_022a;
				case 3:
					num = ((value != null) ? 21 : 8);
					break;
				case 18:
					if (2 <= b2)
					{
						num = 20;
						break;
					}
					goto IL_0286;
				case 22:
					num = ((b2 > b) ? 25 : 3);
					break;
				case 1:
					value = null;
					goto IL_0286;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ForceFinishGraph)), ((b)), ((b2)));
					goto IL_0286;
				case 12:
					return;
				case 10:
					num = ((value != null) ? 4 : 11);
					break;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 16;
						break;
					}
					goto IL_0084;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_033f;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 14;
						break;
					}
					goto IL_0084;
				case 21:
					isUserDisabled = value._isUserDisabled;
					compactStatus = value.finishStatus;
					goto IL_027b;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, CompactStatus>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					goto IL_0170;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompactStatus>(out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					_ = 2;
					goto IL_0084;
				case 24:
					if ((1) <= b2)
					{
						num = 0;
						break;
					}
					goto IL_033f;
				case 8:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					compactStatus = (CompactStatus)(0);
					goto IL_027b;
				case 28:
					if (value == null)
					{
						goto IL_0170;
					}
					goto IL_026f;
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_022a;
				case 23:
				{
					ForceFinishGraph? obj = value;
					if (obj == null)
					{
						forceFinishGraph = obj;
						num = 12;
					}
					else
					{
						forceFinishGraph = obj;
						num = 9;
					}
					break;
				}
				case 4:
					isUserDisabled = value._isUserDisabled;
					compactStatus = value.finishStatus;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompactStatus>(out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					goto IL_026f;
				case 5:
					if (2 <= b2)
					{
						num = 27;
						break;
					}
					goto IL_0286;
				case 27:
					value.finishStatus = compactStatus;
					goto IL_0286;
				case 20:
					value.finishStatus = compactStatus;
					goto IL_0286;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompactStatus>(out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					if (b2 != 2)
					{
					}
					goto IL_0084;
				case 13:
					b = (byte)num2;
					num = ((b2 == b) ? 10 : 22);
					break;
				case 9:
					{
						((Task)(forceFinishGraph)).OnAfterDeserialize();
						return;
					}
					IL_026f:
					num = 19;
					break;
					IL_0170:
					num = 17;
					break;
					IL_027b:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 26 : 2);
						break;
					}
					goto IL_0084;
					IL_022a:
					num = 5;
					break;
					IL_033f:
					num = 18;
					break;
					IL_0286:
					num = 23;
					break;
					IL_0084:
					num = 28;
					break;
				}
			}
		}
	}
}
