namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("Transform")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_ScaleTo : Game.Base.UniScript.TL.ActionClip, IMemoryPackable<CLIP_ScaleTo>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_ScaleToFormatter : MemoryPackFormatter<CLIP_ScaleTo>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_ScaleTo value)
			{
				CLIP_ScaleTo.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_ScaleTo value)
			{
				CLIP_ScaleTo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal FP _length;

		private Vector3 _origin;

		[fsSerializeAs("Target")]
		[MemoryPackOrder(1)]
		public Vector3 Target;

		public override FP length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override FP blendIn => _length;

		public override bool isValid
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (UnityEngine.Object)(((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject()) != (UnityEngine.Object)(null);
					case 2:
						return (byte)(0) != 0;
					}
					num = ((((Game.Base.UniScript.TL.ActionClip)(this)).actor != null) ? 1 : 2);
				}
			}
		}

		public override void OnEnter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Transform)(((GameObject)(((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject())).transform)).localScale = (Target);
					return;
				}
				((Game.Base.UniScript.TL.ActionClip)(this)).OnEnter();
				_origin = ((Transform)(((GameObject)(((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject())).transform)).localScale;
				if ((_length) <= ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public unsafe override void OnViewUpdate(FP time)
		{
						goto __obf_state_799_default;
			__obf_state_799_1:
				if ((UnityEngine.Object)(((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject()) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_799_0;
			__obf_state_799_3:
				if (((Game.Base.UniScript.TL.ActionClip)(this)).actor == null)
				{
					return;
				}
				goto __obf_state_799_1;
			__obf_state_799_default:
				((Game.Base.UniScript.TL.ActionClip)(this)).OnViewUpdate((time));
				if ((_length) <= ((FP)(0)))
				{
					return;
				}
				goto __obf_state_799_3;
			__obf_state_799_0:
				{
					Transform transform = ((GameObject)(((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject())).transform;
					Vector3 origin = _origin;
					Vector3 target = Target;
					FP fP = ((Game.Base.UniScript.TL.ActionClip)(this)).GetClipWeight((time));
					((Transform)(transform)).localScale = (Vector3.Lerp((origin), (target), (((FP*)((nint)(&fP)))->AsFloat())));
					return;
				}


		}

		static CLIP_ScaleTo()
		{
			CLIP_ScaleTo.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_800_default;
			__obf_state_800_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_ScaleTo>)(new CLIP_ScaleToFormatter()));
				goto IL_0074;
			__obf_state_800_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_ScaleTo>())
				{
					goto __obf_state_800_3;
				}
				goto IL_0074;
			__obf_state_800_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_ScaleTo[]>())
				{
					goto __obf_state_800_2;
				}
				return;
			__obf_state_800_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_ScaleTo[]>)(new ArrayFormatter<CLIP_ScaleTo>()));
					return;
				}
			IL_0074:
				goto __obf_state_800_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_ScaleTo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value._length, in value.Target);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_ScaleTo? value)
		{
			int num = 21;
			int id = default;
			FP fP = default;
			bool enable = default;
			int uid = default;
			FP fP2 = default;
			Vector3 target = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 43:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					target = value.Target;
					goto IL_061a;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 35;
						break;
					}
					goto IL_05e0;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&target)));
					if (b != 6)
					{
					}
					goto IL_05e0;
				case 27:
					value._enable = enable;
					goto IL_0660;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_05e0;
				case 18:
					value = null;
					return;
				case 16:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_037a;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 39;
						break;
					}
					goto IL_05e0;
				case 24:
					value._id = id;
					goto IL_034c;
				case 0:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_062e;
				case 49:
					if (4 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0689;
				case 32:
					value._length = fP2;
					goto IL_02a7;
				case 22:
					num = ((value != null) ? 43 : 12);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 18;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 6 : 6);
					num = 31;
					break;
				case 3:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_034c;
				case 2:
					value._uid = uid;
					goto IL_0622;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_05e0;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 5)
					{
						num = 15;
						break;
					}
					goto IL_05e0;
				case 38:
					value._id = id;
					goto IL_037a;
				case 5:
					value._startTime = fP;
					goto IL_062e;
				case 28:
					value._enable = enable;
					goto IL_0358;
				case 19:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					return;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_05e0;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_05e0;
				case 12:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					uid = 0;
					fP2 = default;
					target = default;
					goto IL_061a;
				case 13:
					num = ((value != null) ? 37 : 29);
					break;
				case 1:
					if (4 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0622;
				case 34:
					value._uid = uid;
					goto IL_0689;
				case 6:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value._length = fP2;
					value.Target = target;
					return;
				case 23:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_ScaleTo)), ((b2)), ((b)));
					return;
				case 10:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0654;
				case 47:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 45:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_031d;
				case 17:
					value._startTime = fP;
					goto IL_0654;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&target)));
					_ = 6;
					goto IL_05e0;
				case 11:
					num = ((b <= b2) ? 22 : 23);
					break;
				case 40:
					value.Target = target;
					return;
				case 7:
					if (value == null)
					{
						goto IL_04ec;
					}
					goto IL_070d;
				case 48:
					value = new CLIP_ScaleTo();
					num = (MemoryPackSerializer.release ? 3 : 16);
					break;
				case 42:
					value.Target = target;
					return;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_05e0;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP, Vector3>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(FP*)((UIntPtr)(&fP2)), out *(Vector3*)((UIntPtr)(&target)));
					goto IL_04ec;
				case 31:
					b2 = (byte)num2;
					num = ((b == b2) ? 13 : 11);
					break;
				case 44:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0358;
				case 20:
					value._length = fP2;
					goto IL_031d;
				case 30:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_02a7;
				case 33:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0660;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_05e0;
				case 37:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					target = value.Target;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&target)));
					goto IL_070d;
				case 25:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
						if (b != 2)
						{
							num = 46;
							break;
						}
						goto IL_05e0;
					}
					IL_037a:
					num = 10;
					break;
					IL_061a:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 8 : 9);
						break;
					}
					goto IL_05e0;
					IL_070d:
					num = 6;
					break;
					IL_04ec:
					num = 48;
					break;
					IL_0660:
					num = 49;
					break;
					IL_02a7:
					num = 19;
					break;
					IL_031d:
					num = 47;
					break;
					IL_0654:
					num = 44;
					break;
					IL_0689:
					num = 30;
					break;
					IL_062e:
					num = 33;
					break;
					IL_034c:
					num = 0;
					break;
					IL_0358:
					num = 1;
					break;
					IL_05e0:
					num = 7;
					break;
					IL_0622:
					num = 45;
					break;
				}
			}
		}
	}
}
