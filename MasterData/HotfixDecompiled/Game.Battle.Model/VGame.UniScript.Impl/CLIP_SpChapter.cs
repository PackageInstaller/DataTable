namespace VGame.UniScript.Impl
{
	[Name("特殊大回合区间", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class CLIP_SpChapter : DurationActionClip, IMemoryPackable<CLIP_SpChapter>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_SpChapterFormatter : MemoryPackFormatter<CLIP_SpChapter>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_SpChapter value)
			{
				CLIP_SpChapter.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_SpChapter value)
			{
				CLIP_SpChapter.Deserialize(ref reader, ref value);
			}
		}

		[fsHideInInspector]
		public bool bInit;

		[fsSerializeAs("ConditionList")]
		[MemoryPackOrder(0)]
		public List<int> spIDs = new List<int>();

		[fsHideInInspector]
		public int regID;

		public override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
				{
					string text = "";
					List<int>.Enumerator enumerator = spIDs.GetEnumerator();
					try
					{
						int current = default;
						while (true)
						{
							IL_00a6:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 3:
									text += "|";
									break;
								case 0:
									goto IL_008b;
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0063;
									}
									num = 2;
									continue;
								default:
									current = enumerator.Current;
									if (text != "")
									{
										num = 3;
										continue;
									}
									break;
								}
								num = 0;
								continue;
								IL_008b:
								text += current;
								goto IL_00a6;
								continue;
								end_IL_0063:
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
					return 0 switch
					{
						_ => ZString.Concat((string)("特殊大回合 :"), (string)(text)), 
					};
				}
				}
				TraceRt.E0((141438093));
				goto IL_0020;
			}
		}

		public override bool isValid => (byte)(1) != 0;

		static CLIP_SpChapter()
		{
			CLIP_SpChapter.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2364_default;
			__obf_state_2364_0:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2364_2;
				}
				return;
			__obf_state_2364_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_SpChapter[]>())
				{
					goto __obf_state_2364_4;
				}
				goto IL_004d;
			__obf_state_2364_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_SpChapter[]>)(new ArrayFormatter<CLIP_SpChapter>()));
				goto IL_004d;
			__obf_state_2364_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_SpChapter>())
				{
					goto __obf_state_2364_5;
				}
				goto IL_009d;
			__obf_state_2364_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_SpChapter>)(new CLIP_SpChapterFormatter()));
				goto IL_009d;
			__obf_state_2364_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
					return;
				}
			IL_004d:
				goto __obf_state_2364_0;
			IL_009d:
				goto __obf_state_2364_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_SpChapter? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._length, in value._uid);
			writer.WriteValue(in value.spIDs);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_SpChapter? value)
		{
			int num = 2;
			byte b = default;
			int id = default;
			FP fP = default;
			bool enable = default;
			FP fP2 = default;
			int uid = default;
			List<int> list = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 46:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_05ef;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, FP, int>(out id, out fP, out enable, out fP2, out uid);
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					goto IL_0806;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_072c;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 20;
						break;
					}
					goto IL_072c;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 4)
					{
						num = 4;
						break;
					}
					goto IL_072c;
				case 17:
					value._startTime = fP;
					goto IL_05ef;
				case 31:
					if (value != null)
					{
						goto IL_03f4;
					}
					goto IL_0806;
				case 39:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					fP2 = value._length;
					uid = value._uid;
					list = value.spIDs;
					goto IL_0738;
				case 34:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					return;
				case 43:
					value._id = id;
					goto IL_0263;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 6)
					{
					}
					goto IL_072c;
				case 12:
					num = ((b <= b2) ? 22 : 26);
					break;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_072c;
				case 24:
					b2 = (byte)num2;
					num = ((b != b2) ? 12 : 41);
					break;
				case 30:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					fP2 = value._length;
					uid = value._uid;
					list = value.spIDs;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					goto IL_03f4;
				case 6:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_074d;
				case 9:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_05af;
				case 13:
					if (5 <= b)
					{
						num = 7;
						break;
					}
					goto IL_07fa;
				case 29:
					value._uid = uid;
					goto IL_065d;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_072c;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					_ = 6;
					goto IL_072c;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_072c;
				case 11:
					value = new CLIP_SpChapter();
					num = (MemoryPackSerializer.release ? 32 : 8);
					break;
				case 21:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					fP2 = default;
					uid = 0;
					list = null;
					goto IL_0738;
				case 22:
					num = ((value == null) ? 21 : 39);
					break;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 38;
						break;
					}
					goto IL_072c;
				case 15:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0787;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_072c;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_072c;
				case 41:
					num = ((value == null) ? 44 : 30);
					break;
				case 8:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0771;
				case 28:
					value._enable = enable;
					goto IL_06cd;
				case 27:
					value._enable = enable;
					goto IL_044b;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_SpChapter)), ((b2)), ((b)));
					return;
				case 14:
					value._length = fP2;
					goto IL_074d;
				case 1:
					value._id = id;
					goto IL_0771;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 6 : 6);
						num = 24;
					}
					else
					{
						num = 47;
					}
					break;
				case 5:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_06cd;
				case 48:
					value.spIDs = list;
					return;
				case 47:
					value = null;
					return;
				case 32:
					if ((1) <= b)
					{
						num = 43;
						break;
					}
					goto IL_0263;
				case 7:
					value._uid = uid;
					goto IL_07fa;
				case 37:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_044b;
				case 33:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 25:
					value._startTime = fP;
					goto IL_05af;
				case 42:
					value.spIDs = list;
					return;
				case 0:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_065d;
				case 19:
					value._length = fP2;
					goto IL_0787;
				case 16:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._length = fP2;
					value._uid = uid;
					value.spIDs = list;
					return;
				case 23:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
						if (b != 2)
						{
							num = 45;
							break;
						}
						goto IL_072c;
					}
					IL_05af:
					num = 5;
					break;
					IL_03f4:
					num = 16;
					break;
					IL_074d:
					num = 0;
					break;
					IL_044b:
					num = 15;
					break;
					IL_06cd:
					num = 6;
					break;
					IL_0806:
					num = 11;
					break;
					IL_0771:
					num = 46;
					break;
					IL_0787:
					num = 13;
					break;
					IL_0263:
					num = 9;
					break;
					IL_0738:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 40 : 49);
						break;
					}
					goto IL_072c;
					IL_05ef:
					num = 37;
					break;
					IL_072c:
					num = 31;
					break;
					IL_065d:
					num = 33;
					break;
					IL_07fa:
					num = 34;
					break;
				}
			}
		}
	}
}
