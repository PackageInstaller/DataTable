namespace VGame.UniScript.Impl
{
	[Name("设置受击框", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("设置受击框", "")]
	[Attachable(new System.Type[]
	{
		typeof(ActorActionTrack),
		typeof(ActorColliderTrack)
	})]
	[Game.Base.UniScript.CanvasCore.Design.Category("碰状框")]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_HurtCollider : ActionClip, IMemoryPackable<CLIP_HurtCollider>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_HurtColliderFormatter : MemoryPackFormatter<CLIP_HurtCollider>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_HurtCollider value)
			{
				CLIP_HurtCollider.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_HurtCollider value)
			{
				CLIP_HurtCollider.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("frameColliders")]
		[MemoryPackOrder(0)]
		public List<FrameCollider> frameColliders = new List<FrameCollider>();

		public override bool isValid => frameColliders.Count > 0;

		public override FP length
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0031;
				IL_0031:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((IDirector)(((ActionClip)(this)).root)).length;
				}
				TraceRt.E0((144023953));
				goto IL_0031;
			}
		}

		public List<ColliderInfo> GetNearestCollidersByFrame(int frame)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					return null;
				case 5:
					num2 -= 1;
					goto IL_0065;
				case 0:
					num2 = frameColliders.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0065;
				case 1:
					return frameColliders[num2].colliders;
				case 4:
					num = ((frameColliders[num2].frame > frame) ? 5 : 1);
					break;
				default:
					{
						if (frameColliders == null)
						{
							return null;
						}
						num = 0;
						break;
					}
					IL_0065:
					num = 3;
					break;
				}
			}
		}

		public List<ColliderInfo> GetCollidersByFrame(int frame)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = frameColliders.Count - (1);
					goto IL_0061;
				case 2:
					return frameColliders[num2].colliders;
				default:
					if (frameColliders == null)
					{
						return null;
					}
					num = 0;
					break;
				case 1:
					num = ((frameColliders[num2].frame == frame) ? 2 : 5);
					break;
				case 5:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0061;
				case 4:
					{
						if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 1;
							break;
						}
						return null;
					}
					IL_0061:
					num = 4;
					break;
				}
			}
		}

		public FrameCollider GetFrameColliderByFrame(int frame)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (frameColliders != null)
					{
						num = 2;
						break;
					}
					return null;
				case 1:
					num = ((frameColliders[num2].frame == frame) ? 4 : 3);
					break;
				case 5:
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					return null;
				case 3:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_00a9;
				case 2:
					num2 = frameColliders.Count - (1);
					goto IL_00a9;
				case 4:
					{
						return frameColliders[num2];
					}
					IL_00a9:
					num = 5;
					break;
				}
			}
		}

		static CLIP_HurtCollider()
		{
			CLIP_HurtCollider.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2335_default;
			__obf_state_2335_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_HurtCollider>())
				{
					goto __obf_state_2335_1;
				}
				goto IL_00ae;
			__obf_state_2335_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<FrameCollider>>())
				{
					goto __obf_state_2335_2;
				}
				return;
			__obf_state_2335_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<FrameCollider>>)(new ListFormatter<FrameCollider>()));
				return;
			__obf_state_2335_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_HurtCollider>)(new CLIP_HurtColliderFormatter()));
				goto IL_00ae;
			__obf_state_2335_0:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_HurtCollider[]>())
				{
					goto __obf_state_2335_3;
				}
				goto IL_007c;
			__obf_state_2335_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_HurtCollider[]>)(new ArrayFormatter<CLIP_HurtCollider>()));
					goto IL_007c;
				}
			IL_007c:
				goto __obf_state_2335_4;
			IL_00ae:
				goto __obf_state_2335_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_HurtCollider? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid);
			ListFormatter.SerializePackable(ref writer, value.frameColliders);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_HurtCollider? value)
		{
			int num = 2;
			FP fP = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			bool enable = default;
			int id = default;
			int uid = default;
			List<FrameCollider> list = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					value._startTime = fP;
					goto IL_033d;
				case 6:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 40:
					b2 = (byte)num2;
					num = ((b == b2) ? 35 : 30);
					break;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_0198;
				case 32:
					value._enable = enable;
					goto IL_0473;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_0198;
				case 27:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_05e8;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_0198;
				case 15:
					num = ((value != null) ? 12 : 26);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 36;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
					num = 40;
					break;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int>(out id, out fP, out enable, out uid);
					list = ListFormatter.DeserializePackable<FrameCollider>(ref reader);
					goto IL_0165;
				case 36:
					value = null;
					return;
				case 23:
					ListFormatter.DeserializePackable(ref reader, ref list);
					_ = 5;
					goto IL_0198;
				case 11:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0473;
				case 7:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0467;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_0198;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0198;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_HurtCollider)), ((b2)), ((b)));
					return;
				case 5:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					list = value.frameColliders;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					ListFormatter.DeserializePackable(ref reader, ref list);
					goto IL_00c3;
				case 14:
					if (value != null)
					{
						goto IL_00c3;
					}
					goto IL_0165;
				case 18:
					value._uid = uid;
					goto IL_0467;
				case 42:
					value._uid = uid;
					goto IL_0135;
				case 4:
					value._enable = enable;
					goto IL_05e8;
				case 39:
					value._id = id;
					goto IL_059a;
				case 43:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_06ac;
				case 30:
					num = ((b <= b2) ? 15 : 17);
					break;
				case 25:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					return;
				case 13:
					value._id = id;
					goto IL_06ac;
				case 35:
					num = ((value != null) ? 5 : 38);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 23;
						break;
					}
					goto IL_0198;
				case 26:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					uid = 0;
					list = null;
					goto IL_00db;
				case 3:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_059a;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_0198;
				case 0:
					value.frameColliders = list;
					return;
				case 24:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_01f2;
				case 21:
					value.frameColliders = list;
					return;
				case 12:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					list = value.frameColliders;
					goto IL_00db;
				case 9:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 5)
					{
					}
					goto IL_0198;
				case 37:
					if (4 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0135;
				case 20:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_033d;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_0198;
				case 33:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value.frameColliders = list;
					return;
				case 29:
					value._startTime = fP;
					goto IL_01f2;
				case 8:
					{
						value = new CLIP_HurtCollider();
						num = ((!MemoryPackSerializer.release) ? 43 : 3);
						break;
					}
					IL_033d:
					num = 27;
					break;
					IL_0467:
					num = 25;
					break;
					IL_05e8:
					num = 37;
					break;
					IL_01f2:
					num = 11;
					break;
					IL_0165:
					num = 8;
					break;
					IL_00db:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 28);
						break;
					}
					goto IL_0198;
					IL_0473:
					num = 7;
					break;
					IL_0198:
					num = 14;
					break;
					IL_06ac:
					num = 20;
					break;
					IL_059a:
					num = 24;
					break;
					IL_0135:
					num = 6;
					break;
					IL_00c3:
					num = 33;
					break;
				}
			}
		}
	}
}
