namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("展示后处理效果", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ShowPostProcess : SimpleTask, IMemoryPackable<AT_ShowPostProcess>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_ShowPostProcessFormatter : MemoryPackFormatter<AT_ShowPostProcess>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowPostProcess value)
			{
				AT_ShowPostProcess.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ShowPostProcess value)
			{
				AT_ShowPostProcess.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("pathType")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public VolumeAssetPathType PathType;

		[fsSerializeAs("customPath")]
		[MemoryPackOrder(1)]
		[ArgIndex(1)]
		public string CustomPath;

		[fsSerializeAs("duration")]
		[MemoryPackOrder(2)]
		[ArgIndex(2)]
		public FP Duration;

		[fsSerializeAs("params")]
		[MemoryPackOrder(3)]
		[ArgIndex(3)]
		public VolumeParams Params;

		static AT_ShowPostProcess()
		{
			AT_ShowPostProcess.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_754_default;
			__obf_state_754_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowPostProcess[]>)(new ArrayFormatter<AT_ShowPostProcess>()));
				goto IL_00a6;
			__obf_state_754_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VolumeAssetPathType>)(new UnmanagedFormatter<VolumeAssetPathType>()));
				return;
			__obf_state_754_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowPostProcess>)(new AT_ShowPostProcessFormatter()));
				goto IL_00b1;
			__obf_state_754_5:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowPostProcess[]>())
				{
					goto __obf_state_754_3;
				}
				goto IL_00a6;
			__obf_state_754_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowPostProcess>())
				{
					goto __obf_state_754_2;
				}
				goto IL_00b1;
			__obf_state_754_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<VolumeAssetPathType>())
					{
						goto __obf_state_754_1;
					}
					return;
				}
			IL_00a6:
				goto __obf_state_754_0;
			IL_00b1:
				goto __obf_state_754_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowPostProcess? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.PathType);
			writer.WriteString(value.CustomPath);
			writer.WriteUnmanaged(in value.Duration);
			writer.WritePackable(in value.Params);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ShowPostProcess? value)
		{
			int num = 38;
			byte b2 = default;
			byte b = default;
			bool isUserDisabled = default;
			VolumeAssetPathType pathType = default;
			FP duration = default;
			VolumeParams volumeParams = default;
			int num2 = default;
			AT_ShowPostProcess aT_ShowPostProcess = default;
			string customPath = default;
			while (true)
			{
				switch (num)
				{
				case 32:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ShowPostProcess)), ((b2)), ((b)));
					goto IL_03d4;
				case 45:
					value._isUserDisabled = isUserDisabled;
					value.PathType = pathType;
					value.CustomPath = customPath;
					value.Duration = duration;
					value.Params = volumeParams;
					goto IL_03d4;
				case 36:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_05c7;
				case 22:
					value.CustomPath = customPath;
					goto IL_05df;
				case 42:
					isUserDisabled = (byte)(0) != 0;
					pathType = (VolumeAssetPathType)(0);
					customPath = null;
					duration = default;
					volumeParams = default;
					goto IL_057b;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, VolumeAssetPathType>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(VolumeAssetPathType*)((UIntPtr)(&pathType)));
					customPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&duration)));
					volumeParams = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<VolumeParams>();
					goto IL_01e3;
				case 43:
					value = new AT_ShowPostProcess();
					num = (MemoryPackSerializer.release ? 3 : 30);
					break;
				case 15:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_05df;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 21;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
					num = 11;
					break;
				case 37:
					value.PathType = pathType;
					goto IL_03f8;
				case 5:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_03d4;
				case 33:
					value._isUserDisabled = isUserDisabled;
					goto IL_013c;
				case 4:
					customPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_0302;
				case 2:
				{
					AT_ShowPostProcess? obj = value;
					if (obj == null)
					{
						aT_ShowPostProcess = obj;
						num = 34;
					}
					else
					{
						aT_ShowPostProcess = obj;
						num = 39;
					}
					break;
				}
				case 46:
					value._isUserDisabled = isUserDisabled;
					goto IL_02ba;
				case 26:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_01cb;
				case 41:
					num = ((b > b2) ? 32 : 40);
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(VolumeParams*)((UIntPtr)(&volumeParams)));
					_ = 5;
					goto IL_0302;
				case 14:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_03f8;
				case 9:
					value.Duration = duration;
					goto IL_0328;
				case 18:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_052d;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VolumeAssetPathType>(out *(VolumeAssetPathType*)((UIntPtr)(&pathType)));
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_0302;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_0302;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&duration)));
					if (b != 4)
					{
						num = 24;
						break;
					}
					goto IL_0302;
				case 6:
					isUserDisabled = value._isUserDisabled;
					pathType = value.PathType;
					customPath = value.CustomPath;
					duration = value.Duration;
					volumeParams = value.Params;
					goto IL_057b;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&duration)));
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_0302;
				case 17:
					isUserDisabled = value._isUserDisabled;
					pathType = value.PathType;
					customPath = value.CustomPath;
					duration = value.Duration;
					volumeParams = value.Params;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VolumeAssetPathType>(out *(VolumeAssetPathType*)((UIntPtr)(&pathType)));
					customPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&duration)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(VolumeParams*)((UIntPtr)(&volumeParams)));
					goto IL_01fb;
				case 1:
					value.PathType = pathType;
					goto IL_01cb;
				case 13:
					value.Params = volumeParams;
					goto IL_03d4;
				case 35:
					customPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_0302;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VolumeAssetPathType>(out *(VolumeAssetPathType*)((UIntPtr)(&pathType)));
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_0302;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(VolumeParams*)((UIntPtr)(&volumeParams)));
					if (b != 5)
					{
					}
					goto IL_0302;
				case 29:
					if (value == null)
					{
						goto IL_01e3;
					}
					goto IL_01fb;
				case 11:
					b2 = (byte)num2;
					num = ((b != b2) ? 41 : 0);
					break;
				case 31:
					value.Params = volumeParams;
					goto IL_03d4;
				case 3:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_013c;
				case 21:
					value = null;
					goto IL_03d4;
				case 12:
					if (5 <= b)
					{
						num = 13;
						break;
					}
					goto IL_03d4;
				case 0:
					num = ((value != null) ? 17 : 25);
					break;
				case 30:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 46;
						break;
					}
					goto IL_02ba;
				case 20:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0328;
				case 27:
					value.Duration = duration;
					goto IL_052d;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_0302;
				case 44:
					value.CustomPath = customPath;
					goto IL_05c7;
				case 40:
					num = ((value != null) ? 6 : 42);
					break;
				case 34:
					return;
				case 39:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ShowPostProcess)).OnAfterDeserialize();
						return;
					}
					IL_01e3:
					num = 43;
					break;
					IL_013c:
					num = 26;
					break;
					IL_057b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 28 : 7);
						break;
					}
					goto IL_0302;
					IL_03f8:
					num = 15;
					break;
					IL_05c7:
					num = 18;
					break;
					IL_01fb:
					num = 45;
					break;
					IL_0302:
					num = 29;
					break;
					IL_052d:
					num = 5;
					break;
					IL_0328:
					num = 12;
					break;
					IL_05df:
					num = 20;
					break;
					IL_03d4:
					num = 2;
					break;
					IL_01cb:
					num = 36;
					break;
					IL_02ba:
					num = 14;
					break;
				}
			}
		}
	}
}
