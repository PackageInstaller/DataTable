namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Name("移动相机", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("动画")]
	[ViewScript]
	[ExecuteInEdit]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_CameraMove : Game.Base.UniScript.TL.ActionClip, IMemoryPackable<CLIP_CameraMove>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_CameraMoveFormatter : MemoryPackFormatter<CLIP_CameraMove>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_CameraMove value)
			{
				CLIP_CameraMove.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_CameraMove value)
			{
				CLIP_CameraMove.Deserialize(ref reader, ref value);
			}
		}

		public GameObject cameraActor;

		public Vector3 targetPosition;

		public Vector3 targetRotation;

		public int startCutFrame { get; set; }

		public int endCutFrame { get; set; }

		public override FP length
		{
			get
			{
				int num = 0;
				FP fP2;
				while (true)
				{
					switch (num)
					{
					case 1:
						fP2 = (FP)(0);
						break;
					default:
					{
						FP fP = ((FP)(((CLIP_CameraMove)(this)).startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal);
						fP2 = (((FP)(((CLIP_CameraMove)(this)).endCutFrame)) * (EngineTime.fixedDeltaTime_Orignal)) - (fP);
						if ((fP2) < ((FP)(0)))
						{
							goto IL_0016;
						}
						break;
					}
					}
					break;
					IL_0016:
					num = 1;
				}
				return fP2;
			}
		}

		public void UpdateTransform()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Transform)(((GameObject)(cameraActor)).transform)).localPosition = (targetPosition);
					((Transform)(((GameObject)(cameraActor)).transform)).localRotation = (Quaternion.Euler((targetRotation)));
					return;
				}
				if ((UnityEngine.Object)(cameraActor) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void ResetTransform()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Transform)(((GameObject)(cameraActor)).transform)).localPosition = (Vector3.zero);
					((Transform)(((GameObject)(cameraActor)).transform)).localRotation = (Quaternion.identity);
					return;
				}
				if ((UnityEngine.Object)(cameraActor) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		static CLIP_CameraMove()
		{
			CLIP_CameraMove.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_773_default;
			__obf_state_773_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_CameraMove[]>)(new ArrayFormatter<CLIP_CameraMove>()));
				return;
			__obf_state_773_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_CameraMove>())
				{
					goto __obf_state_773_0;
				}
				goto IL_0037;
			__obf_state_773_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_CameraMove>)(new CLIP_CameraMoveFormatter()));
				goto IL_0037;
			__obf_state_773_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_CameraMove[]>())
					{
						goto __obf_state_773_1;
					}
					return;
				}
			IL_0037:
				goto __obf_state_773_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_CameraMove? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_CameraMove? value)
		{
			int num = 5;
			byte b = default;
			byte b2 = default;
			FP fP = default;
			int id = default;
			int uid = default;
			bool enable = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					num = ((b > b2) ? 29 : 12);
					break;
				case 26:
					value._startTime = fP;
					goto IL_03ea;
				case 12:
					num = ((value == null) ? 39 : 21);
					break;
				case 10:
					value = new CLIP_CameraMove();
					num = (MemoryPackSerializer.release ? 3 : 20);
					break;
				case 24:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_03ea;
				case 9:
					value._id = id;
					goto IL_00cc;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					_ = 4;
					goto IL_02df;
				case 30:
					if (3 <= b)
					{
						num = 15;
						break;
					}
					goto IL_059b;
				case 19:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					return;
				case 14:
					num = ((value == null) ? 6 : 28);
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
					}
					goto IL_02df;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_02df;
				case 16:
					num3 = 4;
					goto IL_0639;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 31;
						break;
					}
					goto IL_02df;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_02df;
				case 35:
					value = null;
					return;
				case 34:
					value._id = id;
					goto IL_02f8;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 32;
						break;
					}
					goto IL_02df;
				case 15:
					value._enable = enable;
					goto IL_059b;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)));
					goto IL_038c;
				case 25:
					value._enable = enable;
					goto IL_0331;
				case 27:
					value._uid = uid;
					return;
				case 18:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0331;
				case 3:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_00cc;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_CameraMove)), ((b2)), ((b)));
					return;
				case 36:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					return;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_02df;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 13 : 16);
					}
					else
					{
						num = 35;
					}
					break;
				case 4:
					value._uid = uid;
					return;
				case 21:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					goto IL_05b3;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_02df;
				case 13:
					num3 = 4;
					goto IL_0639;
				case 22:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0579;
				case 37:
					b2 = (byte)num2;
					num = ((b == b2) ? 14 : 1);
					break;
				case 20:
					if ((1) <= b)
					{
						num = 34;
						break;
					}
					goto IL_02f8;
				case 28:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					goto IL_014d;
				case 17:
					if (4 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 33:
					if (value != null)
					{
						goto IL_014d;
					}
					goto IL_038c;
				case 38:
					value._startTime = fP;
					goto IL_0579;
				case 39:
					{
						id = 0;
						fP = default;
						enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						uid = ExprUtility.Multiply((-1691519837), (0));
						goto IL_05b3;
					}
					IL_014d:
					num = 19;
					break;
					IL_03ea:
					num = 18;
					break;
					IL_0639:
					num2 = num3;
					num = 37;
					break;
					IL_0579:
					num = 30;
					break;
					IL_05b3:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 8 : 2);
						break;
					}
					goto IL_02df;
					IL_059b:
					num = 36;
					break;
					IL_02df:
					num = 33;
					break;
					IL_0331:
					num = 17;
					break;
					IL_038c:
					num = 10;
					break;
					IL_00cc:
					num = 24;
					break;
					IL_02f8:
					num = 22;
					break;
				}
			}
		}
	}
}
