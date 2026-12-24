namespace VGame.UniScript.Impl
{
	[Name("设置碰状框", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("设置攻击框、受击框、碰状框", "")]
	[Attachable(new System.Type[]
	{
		typeof(ActorActionTrack),
		typeof(ActorColliderTrack)
	})]
	[Game.Base.UniScript.CanvasCore.Design.Category("碰状框")]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_LogicCollider : ActionClip, IMemoryPackable<CLIP_LogicCollider>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_LogicColliderFormatter : MemoryPackFormatter<CLIP_LogicCollider>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_LogicCollider value)
			{
				CLIP_LogicCollider.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_LogicCollider value)
			{
				CLIP_LogicCollider.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("performAttackColliders")]
		[MemoryPackOrder(0)]
		public List<ColliderInfo> performAttackColliders = new List<ColliderInfo>();

		[fsSerializeAs("preParryAttackColliders")]
		[MemoryPackOrder(1)]
		public List<ColliderInfo> preParryAttackColliders = new List<ColliderInfo>();

		[fsSerializeAs("preDogeAttackColliders")]
		[MemoryPackOrder(2)]
		public List<ColliderInfo> preDodgeAttackColliders = new List<ColliderInfo>();

		[fsSerializeAs("attackColliders")]
		[MemoryPackOrder(3)]
		public List<ColliderInfo> attackColliders = new List<ColliderInfo>();

		[fsSerializeAs("hurtColliders")]
		[MemoryPackOrder(4)]
		public List<ColliderInfo> hurtColliders = new List<ColliderInfo>();

		[fsSerializeAs("fakeAttackColliders")]
		[MemoryPackOrder(5)]
		public List<ColliderInfo> fakeAttackColliders = new List<ColliderInfo>();

		public override bool isValid
		{
			get
			{
								goto __obf_state_2338_default;
				__obf_state_2338_3:
					if (attackColliders.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_2338_2;
					}
					goto IL_003d;
				__obf_state_2338_4:
					if (preDodgeAttackColliders.Count <= 0)
					{
						goto __obf_state_2338_3;
					}
					goto IL_003d;
				__obf_state_2338_2:
					if (hurtColliders.Count <= 0)
					{
						goto __obf_state_2338_1;
					}
					goto IL_003d;
				__obf_state_2338_default:
					if (preParryAttackColliders.Count <= 0)
					{
						goto __obf_state_2338_4;
					}
					goto IL_003d;
				__obf_state_2338_0:
					return fakeAttackColliders.Count > ExprUtility.Multiply((-1691519837), (0));
				__obf_state_2338_1:
					if (performAttackColliders.Count <= 0)
					{
						goto __obf_state_2338_0;
					}
					goto IL_003d;
				__obf_state_2338_6:
					{
						return (byte)(1) != 0;
					}
				IL_003d:
					goto __obf_state_2338_6;


			}
		}

		static CLIP_LogicCollider()
		{
			CLIP_LogicCollider.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2339_default;
			__obf_state_2339_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ColliderInfo>>)(new ListFormatter<ColliderInfo>()));
				return;
			__obf_state_2339_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_LogicCollider[]>)(new ArrayFormatter<CLIP_LogicCollider>()));
				goto IL_0037;
			__obf_state_2339_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_LogicCollider[]>())
				{
					goto __obf_state_2339_1;
				}
				goto IL_0037;
			__obf_state_2339_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_LogicCollider>())
				{
					goto __obf_state_2339_0;
				}
				goto IL_0076;
			__obf_state_2339_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_LogicCollider>)(new CLIP_LogicColliderFormatter()));
				goto IL_0076;
			__obf_state_2339_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<ColliderInfo>>())
					{
						goto __obf_state_2339_5;
					}
					return;
				}
			IL_0037:
				goto __obf_state_2339_4;
			IL_0076:
				goto __obf_state_2339_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_LogicCollider? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (10) : (10));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid);
			ListFormatter.SerializePackable(ref writer, value.performAttackColliders);
			ListFormatter.SerializePackable(ref writer, value.preParryAttackColliders);
			ListFormatter.SerializePackable(ref writer, value.preDodgeAttackColliders);
			ListFormatter.SerializePackable(ref writer, value.attackColliders);
			ListFormatter.SerializePackable(ref writer, value.hurtColliders);
			ListFormatter.SerializePackable(ref writer, value.fakeAttackColliders);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_LogicCollider? value)
		{
			int num = 60;
			List<ColliderInfo> list4 = default;
			List<ColliderInfo> list5 = default;
			byte b = default;
			int uid = default;
			byte b2 = default;
			int num2 = default;
			int id = default;
			FP fP = default;
			bool enable = default;
			List<ColliderInfo> list6 = default;
			List<ColliderInfo> list = default;
			List<ColliderInfo> list2 = default;
			List<ColliderInfo> list3 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 15:
					value.preParryAttackColliders = list4;
					goto IL_05ec;
				case 8:
					value.attackColliders = list5;
					goto IL_095e;
				case 14:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0412;
				case 71:
					value._uid = uid;
					goto IL_017a;
				case 73:
					if (9 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0481;
				case 35:
					b2 = (byte)num2;
					num = ((b != b2) ? 43 : 62);
					break;
				case 52:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					list6 = value.performAttackColliders;
					list4 = value.preParryAttackColliders;
					list = value.preDodgeAttackColliders;
					list5 = value.attackColliders;
					list2 = value.hurtColliders;
					list3 = value.fakeAttackColliders;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					ListFormatter.DeserializePackable(ref reader, ref list6);
					ListFormatter.DeserializePackable(ref reader, ref list4);
					ListFormatter.DeserializePackable(ref reader, ref list);
					ListFormatter.DeserializePackable(ref reader, ref list5);
					ListFormatter.DeserializePackable(ref reader, ref list2);
					ListFormatter.DeserializePackable(ref reader, ref list3);
					goto IL_0604;
				case 3:
					value._enable = enable;
					goto IL_0874;
				case 19:
					value.preDodgeAttackColliders = list;
					goto IL_09d6;
				case 2:
					if (10 <= b)
					{
						num = 75;
						break;
					}
					return;
				case 41:
					ListFormatter.DeserializePackable(ref reader, ref list6);
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_0703;
				case 34:
					ListFormatter.DeserializePackable(ref reader, ref list2);
					if (b != 9)
					{
						num = 65;
						break;
					}
					goto IL_0703;
				case 23:
					ListFormatter.DeserializePackable(ref reader, ref list4);
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_0703;
				case 4:
					value.performAttackColliders = list6;
					goto IL_0844;
				case 30:
					if (5 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0844;
				case 75:
					value.fakeAttackColliders = list3;
					return;
				case 49:
					value = new CLIP_LogicCollider();
					num = (MemoryPackSerializer.release ? 51 : 7);
					break;
				case 10:
					ListFormatter.DeserializePackable(ref reader, ref list6);
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_0703;
				case 55:
					if (4 <= b)
					{
						num = 63;
						break;
					}
					goto IL_096a;
				case 42:
					if (2 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0196;
				case 11:
					ListFormatter.DeserializePackable(ref reader, ref list5);
					if (b != 8)
					{
						num = 34;
						break;
					}
					goto IL_0703;
				case 67:
					if (8 <= b)
					{
						num = 37;
						break;
					}
					goto IL_03c7;
				case 54:
					value.hurtColliders = list2;
					goto IL_052d;
				case 32:
					value._id = id;
					goto IL_05a3;
				case 43:
					num = ((b <= b2) ? 53 : 24);
					break;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 41;
						break;
					}
					goto IL_0703;
				case 65:
					ListFormatter.DeserializePackable(ref reader, ref list3);
					ExprUtility.Add((-201418147), (201418157));
					goto IL_0703;
				case 50:
					value._startTime = fP;
					goto IL_05f8;
				case 64:
					num3 = 10;
					goto IL_0ce1;
				case 51:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0a65;
				case 6:
					if (8 <= b)
					{
						num = 8;
						break;
					}
					goto IL_095e;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_0703;
				case 61:
					value._enable = enable;
					goto IL_0377;
				case 9:
					ListFormatter.DeserializePackable(ref reader, ref list2);
					if (b != 9)
					{
						num = 39;
						break;
					}
					goto IL_0703;
				case 70:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value.performAttackColliders = list6;
					value.preParryAttackColliders = list4;
					value.preDodgeAttackColliders = list;
					value.attackColliders = list5;
					value.hurtColliders = list2;
					value.fakeAttackColliders = list3;
					return;
				case 0:
					id = 0;
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					uid = 0;
					list6 = null;
					list4 = null;
					list = null;
					list5 = null;
					list2 = null;
					list3 = null;
					goto IL_0598;
				case 56:
					value._startTime = fP;
					goto IL_0196;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 72;
						break;
					}
					goto IL_0703;
				case 44:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 71;
						break;
					}
					goto IL_017a;
				case 17:
					if (2 <= b)
					{
						num = 50;
						break;
					}
					goto IL_05f8;
				case 38:
					ListFormatter.DeserializePackable(ref reader, ref list5);
					if (b != 8)
					{
						num = 9;
						break;
					}
					goto IL_0703;
				case 58:
					value.hurtColliders = list2;
					goto IL_0481;
				case 66:
					num3 = 10;
					goto IL_0ce1;
				case 62:
					num = ((value == null) ? 25 : 52);
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 57;
						break;
					}
					goto IL_0703;
				case 69:
					if (5 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0982;
				case 26:
					ListFormatter.DeserializePackable(ref reader, ref list4);
					if (b != 6)
					{
						num = 59;
						break;
					}
					goto IL_0703;
				case 47:
					if (value != null)
					{
						goto IL_0604;
					}
					goto IL_06f7;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_0703;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int>(out id, out fP, out enable, out uid);
					list6 = ListFormatter.DeserializePackable<ColliderInfo>(ref reader);
					list4 = ListFormatter.DeserializePackable<ColliderInfo>(ref reader);
					list = ListFormatter.DeserializePackable<ColliderInfo>(ref reader);
					list5 = ListFormatter.DeserializePackable<ColliderInfo>(ref reader);
					list2 = ListFormatter.DeserializePackable<ColliderInfo>(ref reader);
					list3 = ListFormatter.DeserializePackable<ColliderInfo>(ref reader);
					goto IL_06f7;
				case 37:
					value.attackColliders = list5;
					goto IL_03c7;
				case 53:
					num = ((value != null) ? 68 : 0);
					break;
				case 63:
					value._uid = uid;
					goto IL_096a;
				case 31:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0874;
				case 39:
					ListFormatter.DeserializePackable(ref reader, ref list3);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
					}
					goto IL_0703;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 18;
						break;
					}
					goto IL_0703;
				case 7:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_05a3;
				case 29:
					value._id = id;
					goto IL_0a65;
				case 40:
					value.performAttackColliders = list6;
					goto IL_0982;
				case 68:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					list6 = value.performAttackColliders;
					list4 = value.preParryAttackColliders;
					list = value.preDodgeAttackColliders;
					list5 = value.attackColliders;
					list2 = value.hurtColliders;
					list3 = value.fakeAttackColliders;
					goto IL_0598;
				case 12:
					if (3 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0377;
				case 45:
					value = null;
					return;
				case 21:
					if (9 <= b)
					{
						num = 54;
						break;
					}
					goto IL_052d;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 64 : 66);
					}
					else
					{
						num = 45;
					}
					break;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_LogicCollider)), ((b2)), ((b)));
					return;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 10;
						break;
					}
					goto IL_0703;
				case 59:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 7)
					{
						num = 11;
						break;
					}
					goto IL_0703;
				case 36:
					value.preParryAttackColliders = list4;
					goto IL_0412;
				case 46:
					value.fakeAttackColliders = list3;
					return;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_0703;
				case 28:
					if (7 <= b)
					{
						num = 16;
						break;
					}
					goto IL_076f;
				case 16:
					value.preDodgeAttackColliders = list;
					goto IL_076f;
				case 48:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 46;
						break;
					}
					return;
				case 27:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_05ec;
				case 13:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 7)
					{
						num = 38;
						break;
					}
					goto IL_0703;
				case 1:
					{
						if (7 <= b)
						{
							num = 19;
							break;
						}
						goto IL_09d6;
					}
					IL_05a3:
					num = 17;
					break;
					IL_052d:
					num = 48;
					break;
					IL_076f:
					num = 67;
					break;
					IL_0604:
					num = 70;
					break;
					IL_03c7:
					num = 21;
					break;
					IL_0196:
					num = 31;
					break;
					IL_095e:
					num = 73;
					break;
					IL_096a:
					num = 69;
					break;
					IL_0481:
					num = 2;
					break;
					IL_06f7:
					num = 49;
					break;
					IL_0982:
					num = 27;
					break;
					IL_0844:
					num = 14;
					break;
					IL_017a:
					num = 30;
					break;
					IL_0598:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 74 : 20);
						break;
					}
					goto IL_0703;
					IL_05ec:
					num = 28;
					break;
					IL_0703:
					num = 47;
					break;
					IL_0377:
					num = 44;
					break;
					IL_0412:
					num = 1;
					break;
					IL_09d6:
					num = 6;
					break;
					IL_0a65:
					num = 42;
					break;
					IL_0ce1:
					num2 = num3;
					num = 35;
					break;
					IL_05f8:
					num = 12;
					break;
					IL_0874:
					num = 55;
					break;
				}
			}
		}
	}
}
