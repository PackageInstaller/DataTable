namespace Game.Base.UniScript.TL
{
	[Name("Nested Timeline Track", 0)]
	[Attachable(new Type[] { typeof(ActorGroup) })]
	[MemoryPackable(GenerateType.Object)]
	public class NestedTimelineTrack : ActorActionTrack, IMemoryPackable<NestedTimelineTrack>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class NestedTimelineTrackFormatter : MemoryPackFormatter<NestedTimelineTrack>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NestedTimelineTrack value)
			{
				NestedTimelineTrack.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref NestedTimelineTrack value)
			{
				NestedTimelineTrack.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(NestedTimelineTrack?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public bool IsNestedCollapsed
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				NestedTimelineTrack nestedTimelineTrack = default;
				while (true)
				{
					NestedTimelineTrack nestedTimelineTrack2;
					int num3;
					switch (num)
					{
					default:
						nestedTimelineTrack2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							nestedTimelineTrack = nestedTimelineTrack2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						nestedTimelineTrack2 = nestedTimelineTrack;
						num3 = TraceRt.WI((num2), (412186286));
						goto IL_0050;
					case 2:
						{
							nestedTimelineTrack.<IsNestedCollapsed>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						nestedTimelineTrack = nestedTimelineTrack2;
						num = 2;
						break;
					}
				}
			}
		}

		public bool IsExpandable
		{
			get
			{
				int num = 1;
				CLIP_TimelineReference cLIP_TimelineReference = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						cLIP_TimelineReference = ((TimelineTrack)(this)).clips[0] as CLIP_TimelineReference;
						num = ((cLIP_TimelineReference != null) ? 2 : 0);
						break;
					default:
						num = ((((TimelineTrack)(this)).clips.Count != ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 4);
						break;
					case 3:
						return (byte)(0) != 0;
					case 0:
						return (byte)(0) != 0;
					case 2:
						return ((ActionClip)(cLIP_TimelineReference)).isValid;
					}
				}
			}
		}

		public bool HasOverride
		{
			get
			{
				int num = 1;
				CLIP_TimelineReference cLIP_TimelineReference = default;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((((TimelineTrack)(this)).clips.Count == (1)) ? 0 : 3);
						break;
					case 4:
						return (byte)(0) != 0;
					case 3:
						return (byte)(0) != 0;
					case 0:
						cLIP_TimelineReference = ((TimelineTrack)(this)).clips[ExprUtility.Multiply((-1691519837), (0))] as CLIP_TimelineReference;
						num = ((cLIP_TimelineReference == null) ? 4 : 2);
						break;
					case 2:
						return ((CLIP_TimelineReference)(cLIP_TimelineReference)).HasOverride;
					}
				}
			}
		}

		public CLIP_TimelineReference GetFirstValidReferenceClip()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				List<IActionClip>.Enumerator enumerator = ((TimelineTrack)(this)).clips.GetEnumerator();
				try
				{
					CLIP_TimelineReference cLIP_TimelineReference = default;
					while (true)
					{
						IL_00b3:
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								return cLIP_TimelineReference;
							case 3:
								if (((ActionClip)(cLIP_TimelineReference)).isValid)
								{
									num = 1;
									continue;
								}
								break;
							default:
								cLIP_TimelineReference = enumerator.Current as CLIP_TimelineReference;
								if (cLIP_TimelineReference != null)
								{
									num = 3;
									continue;
								}
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_005c;
							}
							goto IL_00b3;
							continue;
							end_IL_005c:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return null;
			}
			}
			TraceRt.E0((13874161));
			goto IL_0029;
		}

		static NestedTimelineTrack()
		{
			NestedTimelineTrack.RegisterFormatter();
		}

		[Preserve]
		public new static void RegisterFormatter()
		{
						goto __obf_state_12_default;
			__obf_state_12_5:
				if (!MemoryPackFormatterProvider.IsRegistered<NestedTimelineTrack[]>())
				{
					goto __obf_state_12_1;
				}
				goto IL_0079;
			__obf_state_12_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<ActionClip>>())
				{
					goto __obf_state_12_4;
				}
				return;
			__obf_state_12_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ActionClip>>)(new ListFormatter<ActionClip>()));
				return;
			__obf_state_12_default:
				if (!MemoryPackFormatterProvider.IsRegistered<NestedTimelineTrack>())
				{
					goto __obf_state_12_3;
				}
				goto IL_0071;
			__obf_state_12_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<NestedTimelineTrack>)(new NestedTimelineTrackFormatter()));
				goto IL_0071;
			__obf_state_12_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<NestedTimelineTrack[]>)(new ArrayFormatter<NestedTimelineTrack>()));
					goto IL_0079;
				}
			IL_0071:
				goto __obf_state_12_5;
			IL_0079:
				goto __obf_state_12_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NestedTimelineTrack? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (11) : (11));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.bConditionTrigger, in value.bOnlyCheckOwner);
			writer.WriteString(value.evt);
			writer.WriteUnmanaged(in value.bEvtTrigger);
			writer.WritePackable(in value._condition);
			writer.WriteUnmanaged(in value._uid, in value._id);
			writer.WriteString(value._name);
			writer.WriteUnmanaged(in value._active, in value._isLocked);
			writer.WriteValue(in value._serializeActionClips);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref NestedTimelineTrack? value)
		{
			int num = 30;
			List<ActionClip> serializeActionClips = default;
			byte b = default;
			bool active = default;
			bool flag3 = default;
			bool flag2 = default;
			bool flag = default;
			string text = default;
			ConditionList condition = default;
			int uid = default;
			int id = default;
			bool flag4 = default;
			string text2 = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					_ = 11;
					goto IL_0ac2;
				case 51:
					if (5 <= b)
					{
						num = 73;
						break;
					}
					goto IL_064b;
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 9)
					{
						num = 21;
						break;
					}
					goto IL_0ac2;
				case 59:
					value._serializeActionClips = serializeActionClips;
					return;
				case 64:
					value.evt = text;
					goto IL_0443;
				case 16:
					if (9 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0742;
				case 34:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 4)
					{
						num = 56;
						break;
					}
					goto IL_0ac2;
				case 31:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0ddb;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 12 : 25);
					}
					else
					{
						num = 72;
					}
					break;
				case 74:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_0495;
				case 5:
					flag2 = value.bConditionTrigger;
					flag = value.bOnlyCheckOwner;
					text = value.evt;
					flag3 = value.bEvtTrigger;
					condition = value._condition;
					uid = value._uid;
					id = value._id;
					text2 = value._name;
					active = value._active;
					flag4 = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&condition)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					goto IL_017b;
				case 18:
					value._serializeActionClips = serializeActionClips;
					return;
				case 22:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 40;
						break;
					}
					goto IL_0ac2;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag)));
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					condition = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<ConditionList>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&uid)), out *(int*)((UIntPtr)(&id)));
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&active)), out *(bool*)((UIntPtr)(&flag4)));
					serializeActionClips = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<ActionClip>>();
					goto IL_0552;
				case 66:
					value._uid = uid;
					goto IL_063f;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 10)
					{
						num = 69;
						break;
					}
					goto IL_0ac2;
				case 71:
					flag2 = value.bConditionTrigger;
					flag = value.bOnlyCheckOwner;
					text = value.evt;
					flag3 = value.bEvtTrigger;
					condition = value._condition;
					uid = value._uid;
					id = value._id;
					text2 = value._name;
					active = value._active;
					flag4 = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					goto IL_0cd3;
				case 4:
					if (9 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0ba5;
				case 14:
					flag2 = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					text = null;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					condition = null;
					uid = 0;
					id = 0;
					text2 = null;
					active = (byte)(0) != 0;
					flag4 = (byte)(0) != 0;
					serializeActionClips = null;
					goto IL_0cd3;
				case 3:
					b2 = (byte)num2;
					num = ((b == b2) ? 54 : 46);
					break;
				case 52:
					value._isLocked = flag4;
					goto IL_0d1f;
				case 67:
					value = new NestedTimelineTrack();
					num = ((!MemoryPackSerializer.release) ? 74 : 57);
					break;
				case 0:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_01cc;
				case 42:
					value.bOnlyCheckOwner = flag;
					goto IL_0c4b;
				case 49:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 7)
					{
						num = 45;
						break;
					}
					goto IL_0ac2;
				case 56:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&condition)));
					if (b != 5)
					{
						num = 68;
						break;
					}
					goto IL_0ac2;
				case 58:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 7)
					{
						num = 22;
						break;
					}
					goto IL_0ac2;
				case 76:
					if (8 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0dcf;
				case 53:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_0ac2;
				case 60:
					value.bConditionTrigger = flag2;
					goto IL_04c5;
				case 37:
					value.bConditionTrigger = flag2;
					goto IL_0495;
				case 61:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 9)
					{
						num = 63;
						break;
					}
					goto IL_0ac2;
				case 48:
					if (5 <= b)
					{
						num = 70;
						break;
					}
					goto IL_0627;
				case 70:
					value._condition = condition;
					goto IL_0627;
				case 81:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&condition)));
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_0ac2;
				case 77:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(NestedTimelineTrack)), ((b2)), ((b)));
					return;
				case 2:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0546;
				case 47:
					if (4 <= b)
					{
						num = 10;
						break;
					}
					goto IL_082c;
				case 46:
					num = ((b <= b2) ? 32 : 77);
					break;
				case 80:
					if (11 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 12:
					num3 = 11;
					goto IL_0e10;
				case 15:
					value._uid = uid;
					goto IL_0ddb;
				case 32:
					num = ((value == null) ? 14 : 71);
					break;
				case 72:
					value = null;
					return;
				case 43:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 6)
					{
						num = 58;
						break;
					}
					goto IL_0ac2;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 4)
					{
						num = 81;
						break;
					}
					goto IL_0ac2;
				case 35:
					if (7 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0187;
				case 23:
					if (3 <= b)
					{
						num = 64;
						break;
					}
					goto IL_0443;
				case 13:
					value._id = id;
					goto IL_0187;
				case 28:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0437;
				case 20:
					if (7 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0469;
				case 27:
					if (11 <= b)
					{
						num = 59;
						break;
					}
					return;
				case 8:
					if (4 <= b)
					{
						num = 29;
						break;
					}
					goto IL_072a;
				case 17:
					if (8 <= b)
					{
						num = 39;
						break;
					}
					goto IL_071e;
				case 69:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					if (b != 11)
					{
					}
					goto IL_0ac2;
				case 7:
					value._isLocked = flag4;
					goto IL_01cc;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != (1))
					{
						num = 79;
						break;
					}
					goto IL_0ac2;
				case 25:
					num3 = ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0e10;
				case 54:
					num = ((value == null) ? 44 : 5);
					break;
				case 55:
					if (10 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0d1f;
				case 45:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 61;
						break;
					}
					goto IL_0ac2;
				case 38:
					value._name = text2;
					goto IL_0dcf;
				case 63:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 10)
					{
						num = 24;
						break;
					}
					goto IL_0ac2;
				case 29:
					value.bEvtTrigger = flag3;
					goto IL_072a;
				case 10:
					value.bEvtTrigger = flag3;
					goto IL_082c;
				case 62:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 75;
						break;
					}
					goto IL_0ac2;
				case 73:
					value._condition = condition;
					goto IL_064b;
				case 19:
					value.bOnlyCheckOwner = flag;
					goto IL_0437;
				case 9:
					value.evt = text;
					goto IL_0546;
				case 1:
					if (value != null)
					{
						goto IL_017b;
					}
					goto IL_0552;
				case 65:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_0ac2;
				case 39:
					value._name = text2;
					goto IL_071e;
				case 36:
					value._id = id;
					goto IL_0469;
				case 78:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0c4b;
				case 11:
					value._active = active;
					goto IL_0ba5;
				case 79:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 53;
						break;
					}
					goto IL_0ac2;
				case 33:
					value._active = active;
					goto IL_0742;
				case 57:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 60;
						break;
					}
					goto IL_04c5;
				case 68:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 6)
					{
						num = 49;
						break;
					}
					goto IL_0ac2;
				case 50:
					value.bConditionTrigger = flag2;
					value.bOnlyCheckOwner = flag;
					value.evt = text;
					value.bEvtTrigger = flag3;
					value._condition = condition;
					value._uid = uid;
					value._id = id;
					value._name = text2;
					value._active = active;
					value._isLocked = flag4;
					value._serializeActionClips = serializeActionClips;
					return;
				case 41:
					if (6 <= b)
					{
						num = 66;
						break;
					}
					goto IL_063f;
				case 75:
					{
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
						if (b != 2)
						{
							num = 65;
							break;
						}
						goto IL_0ac2;
					}
					IL_0c4b:
					num = 23;
					break;
					IL_01cc:
					num = 80;
					break;
					IL_0d1f:
					num = 27;
					break;
					IL_071e:
					num = 16;
					break;
					IL_0ddb:
					num = 20;
					break;
					IL_072a:
					num = 51;
					break;
					IL_0ba5:
					num = 0;
					break;
					IL_0469:
					num = 17;
					break;
					IL_0cd3:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 62 : 26);
						break;
					}
					goto IL_0ac2;
					IL_0437:
					num = 2;
					break;
					IL_0ac2:
					num = 1;
					break;
					IL_0187:
					num = 76;
					break;
					IL_064b:
					num = 41;
					break;
					IL_0e10:
					num2 = num3;
					num = 3;
					break;
					IL_063f:
					num = 35;
					break;
					IL_0552:
					num = 67;
					break;
					IL_082c:
					num = 48;
					break;
					IL_0742:
					num = 55;
					break;
					IL_0546:
					num = 8;
					break;
					IL_0627:
					num = 31;
					break;
					IL_017b:
					num = 50;
					break;
					IL_04c5:
					num = 28;
					break;
					IL_0dcf:
					num = 4;
					break;
					IL_0495:
					num = 78;
					break;
					IL_0443:
					num = 47;
					break;
				}
			}
		}

		public NestedTimelineTrack()
		{
			IsNestedCollapsed = (byte)(1) != 0;
			base..ctor();
		}
	}
}
