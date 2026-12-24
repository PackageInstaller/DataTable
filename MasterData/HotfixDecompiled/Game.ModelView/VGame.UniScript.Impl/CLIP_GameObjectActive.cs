namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("GameObject")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_GameObjectActive : Game.Base.UniScript.TL.ActionClip, IMemoryPackable<CLIP_GameObjectActive>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_GameObjectActiveFormatter : MemoryPackFormatter<CLIP_GameObjectActive>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_GameObjectActive value)
			{
				CLIP_GameObjectActive.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_GameObjectActive value)
			{
				CLIP_GameObjectActive.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("Active")]
		[MemoryPackOrder(0)]
		public bool Active;

		private bool _oldActive;

		[fsSerializeAs("_length")]
		[MemoryPackOrder(1)]
		[MemoryPackInclude]
		internal FP _length;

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

		public override void OnEnter()
		{
			((Game.Base.UniScript.TL.ActionClip)(this)).OnEnter();
			_oldActive = ((GameObject)(((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject())).activeSelf;
			((GameObject)(((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject())).Active(((Active ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnExit()
		{
						goto __obf_state_775_default;
			__obf_state_775_1:
				((GameObject)(((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject())).Active(((_oldActive ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0049;
			__obf_state_775_default:
				{
					TraceRt.ViewEnter((105690142));
					FP fP = ((Game.Base.UniScript.TL.ActionClip)(this)).length;
					TraceRt.ViewExit();
					if ((fP) > ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
					{
						goto __obf_state_775_1;
					}
					goto IL_0049;
				}
			__obf_state_775_0:
				{
					((Game.Base.UniScript.TL.ActionClip)(this)).OnExit();
					return;
				}
			IL_0049:
				goto __obf_state_775_0;


		}

		static CLIP_GameObjectActive()
		{
			CLIP_GameObjectActive.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_776_default;
			__obf_state_776_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_GameObjectActive[]>)(new ArrayFormatter<CLIP_GameObjectActive>()));
				return;
			__obf_state_776_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_GameObjectActive>())
				{
					goto __obf_state_776_1;
				}
				goto IL_0056;
			__obf_state_776_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_GameObjectActive>)(new CLIP_GameObjectActiveFormatter()));
				goto IL_0056;
			__obf_state_776_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_GameObjectActive[]>())
					{
						goto __obf_state_776_3;
					}
					return;
				}
			IL_0056:
				goto __obf_state_776_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_GameObjectActive? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value.Active, in value._length);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_GameObjectActive? value)
		{
			int num = 38;
			int id = default;
			byte b2 = default;
			bool active = default;
			FP fP = default;
			byte b = default;
			bool enable = default;
			int uid = default;
			FP fP2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b2 != (1))
					{
						num = 27;
						break;
					}
					goto IL_05c7;
				case 45:
					value.Active = active;
					goto IL_01d3;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b2 != 5)
					{
						num = 5;
						break;
					}
					goto IL_05c7;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b2 != 5)
					{
						num = 36;
						break;
					}
					goto IL_05c7;
				case 43:
					if (3 <= b2)
					{
						num = 12;
						break;
					}
					goto IL_03ed;
				case 21:
					if (6 <= b2)
					{
						num = 7;
						break;
					}
					return;
				case 31:
					if ((1) <= b2)
					{
						num = 22;
						break;
					}
					goto IL_043e;
				case 46:
					value._startTime = fP;
					goto IL_0723;
				case 13:
					if (6 <= b2)
					{
						num = 4;
						break;
					}
					return;
				case 37:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_GameObjectActive)), ((b)), ((b2)));
					return;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, bool, FP>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(bool*)((UIntPtr)(&active)), out *(FP*)((UIntPtr)(&fP2)));
					goto IL_01ef;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b2 != 2)
					{
						num = 42;
						break;
					}
					goto IL_05c7;
				case 48:
					value.Active = active;
					goto IL_0464;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = 24;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
					num = 26;
					break;
				case 35:
					value._uid = uid;
					goto IL_07e8;
				case 26:
					b = (byte)num2;
					num = ((b2 != b) ? 17 : 16);
					break;
				case 40:
					value._startTime = fP;
					goto IL_04d5;
				case 20:
					if (2 <= b2)
					{
						num = 40;
						break;
					}
					goto IL_04d5;
				case 25:
					num = ((value != null) ? 41 : 8);
					break;
				case 22:
					value._id = id;
					goto IL_043e;
				case 29:
					if (5 <= b2)
					{
						num = 45;
						break;
					}
					goto IL_01d3;
				case 32:
					if (4 <= b2)
					{
						num = 44;
						break;
					}
					goto IL_02a7;
				case 49:
					if (3 <= b2)
					{
						num = 1;
						break;
					}
					goto IL_081c;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					_ = 6;
					goto IL_05c7;
				case 24:
					value = null;
					return;
				case 41:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					active = value.Active;
					fP2 = value._length;
					goto IL_0783;
				case 1:
					value._enable = enable;
					goto IL_081c;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 28;
						break;
					}
					goto IL_05c7;
				case 44:
					value._uid = uid;
					goto IL_02a7;
				case 8:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)(0) != 0;
					uid = ExprUtility.Multiply((-1691519837), (0));
					active = (byte)(0) != 0;
					fP2 = default;
					goto IL_0783;
				case 17:
					num = ((b2 > b) ? 37 : 25);
					break;
				case 4:
					value._length = fP2;
					return;
				case 39:
					value._id = id;
					goto IL_014f;
				case 11:
					if (2 <= b2)
					{
						num = 46;
						break;
					}
					goto IL_0723;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b2 != 2)
					{
						num = 6;
						break;
					}
					goto IL_05c7;
				case 19:
					value = new CLIP_GameObjectActive();
					num = ((!MemoryPackSerializer.release) ? 31 : 9);
					break;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b2 != 6)
					{
					}
					goto IL_05c7;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b2 != 3)
					{
						num = 2;
						break;
					}
					goto IL_05c7;
				case 23:
					if (value == null)
					{
						goto IL_01ef;
					}
					goto IL_03a5;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b2 != 3)
					{
						num = 33;
						break;
					}
					goto IL_05c7;
				case 34:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					active = value.Active;
					fP2 = value._length;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					goto IL_03a5;
				case 7:
					value._length = fP2;
					return;
				case 47:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 35;
						break;
					}
					goto IL_07e8;
				case 30:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value.Active = active;
					value._length = fP2;
					return;
				case 14:
					if (5 <= b2)
					{
						num = 48;
						break;
					}
					goto IL_0464;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 18;
						break;
					}
					goto IL_05c7;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_05c7;
				case 12:
					value._enable = enable;
					goto IL_03ed;
				case 9:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 39;
						break;
					}
					goto IL_014f;
				case 16:
					{
						num = ((value == null) ? 15 : 34);
						break;
					}
					IL_04d5:
					num = 43;
					break;
					IL_043e:
					num = 20;
					break;
					IL_07e8:
					num = 29;
					break;
					IL_03a5:
					num = 30;
					break;
					IL_03ed:
					num = 32;
					break;
					IL_01d3:
					num = 13;
					break;
					IL_014f:
					num = 11;
					break;
					IL_0464:
					num = 21;
					break;
					IL_0783:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 10 : 0);
						break;
					}
					goto IL_05c7;
					IL_01ef:
					num = 19;
					break;
					IL_081c:
					num = 47;
					break;
					IL_02a7:
					num = 14;
					break;
					IL_0723:
					num = 49;
					break;
					IL_05c7:
					num = 23;
					break;
				}
			}
		}
	}
}
