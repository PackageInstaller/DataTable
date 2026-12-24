namespace Game.Base.UniScript.TL
{
	[Game.Base.UniScript.CanvasCore.Design.Description("The DirectorGroup is the master group of the Cutscene. There is always one and can't be removed. The target actor of this group is always the 'Director Camera', thus it's possible to add a PropertiesTrack to animate any of the components attached on the DirectorCamera game object. Usualy Image Effects.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class DirectorGroup : TimelineGroup, IMemoryPackable<DirectorGroup>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DirectorGroupFormatter : MemoryPackFormatter<DirectorGroup>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DirectorGroup value)
			{
				DirectorGroup.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DirectorGroup value)
			{
				DirectorGroup.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(DirectorGroup?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override string name
		{
			get
			{
				return "★ DIRECTOR";
			}
			set
			{
			}
		}

		public override IActor actor
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override ActorReferenceMode referenceMode
		{
			get
			{
				return (ActorReferenceMode)(0);
			}
			set
			{
			}
		}

		public override ActorInitialTransformation initialTransformation
		{
			get
			{
				return (ActorInitialTransformation)(0);
			}
			set
			{
			}
		}

		public override TSVector initialLocalPosition
		{
			get
			{
				return TSVector.zero;
			}
			set
			{
			}
		}

		public override TSVector initialLocalRotation
		{
			get
			{
				return TSVector.zero;
			}
			set
			{
			}
		}

		public override bool displayVirtualMeshGizmo
		{
			get
			{
				return (byte)(0) != 0;
			}
			set
			{
			}
		}

		static DirectorGroup()
		{
			DirectorGroup.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_10_default;
			__obf_state_10_1:
				if (!MemoryPackFormatterProvider.IsRegistered<DirectorGroup[]>())
				{
					goto __obf_state_10_3;
				}
				goto IL_00ae;
			__obf_state_10_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DirectorGroup>)(new DirectorGroupFormatter()));
				goto IL_0034;
			__obf_state_10_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DirectorGroup[]>)(new ArrayFormatter<DirectorGroup>()));
				goto IL_00ae;
			__obf_state_10_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DirectorGroup>())
				{
					goto __obf_state_10_2;
				}
				goto IL_0034;
			__obf_state_10_0:
				if (!MemoryPackFormatterProvider.IsRegistered<List<TimelineTrack>>())
				{
					goto __obf_state_10_4;
				}
				return;
			__obf_state_10_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<TimelineTrack>>)(new ListFormatter<TimelineTrack>()));
					return;
				}
			IL_00ae:
				goto __obf_state_10_0;
			IL_0034:
				goto __obf_state_10_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DirectorGroup? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteObjectHeader(memberCount);
			writer.WriteValue(in value._tracks);
			writer.WriteUnmanaged(in value._isCollapsed, in value._active, in value._isLocked, in value._uid);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DirectorGroup? value)
		{
			int num = 31;
			bool flag2 = default;
			byte b = default;
			int uid = default;
			byte b2 = default;
			bool active = default;
			List<TimelineTrack> list = default;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 4)
					{
						num = 13;
						break;
					}
					goto IL_028f;
				case 25:
					value._uid = uid;
					return;
				case 7:
					num = ((b <= b2) ? 29 : 4);
					break;
				case 35:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 4)
					{
						num = 24;
						break;
					}
					goto IL_028f;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_028f;
				case 5:
					value._active = active;
					goto IL_0187;
				case 30:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0187;
				case 12:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_05f3;
				case 33:
					value._tracks = list;
					value._isCollapsed = flag;
					value._active = active;
					value._isLocked = flag2;
					value._uid = uid;
					return;
				case 36:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_028f;
				case 34:
					value._isCollapsed = flag;
					goto IL_01c2;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 21;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
					num = 10;
					break;
				case 43:
					list = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<TimelineTrack>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool, int>(out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&active)), out *(bool*)((UIntPtr)(&flag2)), out *(int*)((UIntPtr)(&uid)));
					goto IL_02cd;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<TimelineTrack>?*)((UIntPtr)(&list)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 14;
						break;
					}
					goto IL_028f;
				case 23:
					value._isLocked = flag2;
					goto IL_00f2;
				case 32:
					value._tracks = list;
					goto IL_0227;
				case 42:
					value = new DirectorGroup();
					num = (MemoryPackSerializer.release ? 8 : 27);
					break;
				case 27:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 15;
						break;
					}
					goto IL_032e;
				case 8:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0227;
				case 6:
					num = ((value == null) ? 43 : 18);
					break;
				case 9:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0650;
				case 17:
					value._isCollapsed = flag;
					goto IL_0650;
				case 29:
					num = ((value == null) ? 28 : 3);
					break;
				case 10:
					b2 = (byte)num2;
					num = ((b != b2) ? 7 : 6);
					break;
				case 11:
					value._active = active;
					goto IL_06a6;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(DirectorGroup)), ((b2)), ((b)));
					return;
				case 26:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_06a6;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					_ = 5;
					goto IL_028f;
				case 19:
					value._isLocked = flag2;
					goto IL_05f3;
				case 28:
					list = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					active = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					uid = 0;
					goto IL_052b;
				case 15:
					value._tracks = list;
					goto IL_032e;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 5)
					{
					}
					goto IL_028f;
				case 38:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_028f;
				case 41:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_01c2;
				case 18:
					list = value._tracks;
					flag = value._isCollapsed;
					active = value._active;
					flag2 = value._isLocked;
					uid = value._uid;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<TimelineTrack>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					goto IL_0322;
				case 22:
					value._uid = uid;
					return;
				case 16:
					if (value == null)
					{
						goto IL_02cd;
					}
					goto IL_0322;
				case 3:
					list = value._tracks;
					flag = value._isCollapsed;
					active = value._active;
					flag2 = value._isLocked;
					uid = value._uid;
					goto IL_052b;
				case 1:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_00f2;
				case 21:
					value = null;
					return;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<TimelineTrack>?*)((UIntPtr)(&list)));
					if (b != (1))
					{
						num = 38;
						break;
					}
					goto IL_028f;
				case 0:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_028f;
				case 39:
					{
						if (5 <= b)
						{
							num = 25;
							break;
						}
						return;
					}
					IL_0227:
					num = 41;
					break;
					IL_00f2:
					num = 0;
					break;
					IL_0322:
					num = 33;
					break;
					IL_02cd:
					num = 42;
					break;
					IL_052b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 20 : 37);
						break;
					}
					goto IL_028f;
					IL_0187:
					num = 1;
					break;
					IL_028f:
					num = 16;
					break;
					IL_06a6:
					num = 12;
					break;
					IL_01c2:
					num = 26;
					break;
					IL_0650:
					num = 30;
					break;
					IL_032e:
					num = 9;
					break;
					IL_05f3:
					num = 39;
					break;
				}
			}
		}
	}
}
