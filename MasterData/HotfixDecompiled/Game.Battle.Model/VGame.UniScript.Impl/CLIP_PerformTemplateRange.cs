namespace VGame.UniScript.Impl
{
	[Name("表演触发模板", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class CLIP_PerformTemplateRange : DurationActionClip, IMemoryPackable<CLIP_PerformTemplateRange>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_PerformTemplateRangeFormatter : MemoryPackFormatter<CLIP_PerformTemplateRange>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PerformTemplateRange value)
			{
				CLIP_PerformTemplateRange.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_PerformTemplateRange value)
			{
				CLIP_PerformTemplateRange.Deserialize(ref reader, ref value);
			}
		}

		[fsHideInInspector]
		public bool bInit;

		[fsSerializeAs("ConditionTemplateList")]
		[MemoryPackOrder(0)]
		public List<int> TemplateList = new List<int>();

		[fsHideInInspector]
		public List<cfg.Perform.EPerformType> PerformList = new List<cfg.Perform.EPerformType>();

		[fsHideInInspector]
		[MemoryPackIgnore]
		public int regID;

		public override bool isValid => (byte)(1) != 0;

		public override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0009;
				}
				goto IL_001a;
				IL_001a:
				num = 0;
				goto IL_0009;
				IL_0009:
				switch (num)
				{
				case 0:
				{
					string text = "";
					List<int>.Enumerator enumerator = TemplateList.GetEnumerator();
					try
					{
						cfg.Perform.EPerformType ePerformType = default;
						int num2 = default;
						cfg.Perform.EPerformType[] array = default;
						CPerformsTemplate cPerformsTemplate = default;
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									return text;
								case 1:
									text += ePerformType;
									num2 = ExprUtility.Add((num2), (1));
									goto IL_00db;
								case 5:
									array = ((CPerformsTemplate)(cPerformsTemplate)).Elements;
									num2 = 0;
									goto IL_00db;
								case 6:
									ePerformType = array[num2];
									if (text != "")
									{
										num = 3;
										continue;
									}
									goto IL_0152;
								default:
								{
									int current = enumerator.Current;
									cPerformsTemplate = ((TbPerformsTemplate)(((Tables)(CfgManager.tables)).TbPerformsTemplate)).GetOrDefault((current));
									if (cPerformsTemplate != null)
									{
										num = 5;
										continue;
									}
									break;
								}
								case 2:
									if (num2 >= array.Length)
									{
										break;
									}
									num = 6;
									continue;
								case 3:
									{
										text += "|";
										goto IL_0152;
									}
									IL_00db:
									num = 2;
									continue;
									IL_0152:
									num = 1;
									continue;
								}
								break;
							}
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
				}
				}
				TraceRt.E0((336093195));
				goto IL_001a;
			}
		}

		static CLIP_PerformTemplateRange()
		{
			CLIP_PerformTemplateRange.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
					{
						num = 2;
						continue;
					}
					return;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PerformTemplateRange>)(new CLIP_PerformTemplateRangeFormatter()));
					break;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
					return;
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PerformTemplateRange[]>())
					{
						num = 0;
						continue;
					}
					goto IL_002e;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PerformTemplateRange>())
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PerformTemplateRange[]>)(new ArrayFormatter<CLIP_PerformTemplateRange>()));
						goto IL_002e;
					}
					IL_002e:
					num = 3;
					continue;
				}
				num = 4;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PerformTemplateRange? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._length, in value._uid);
			writer.WriteValue(in value.TemplateList);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_PerformTemplateRange? value)
		{
			int num = 4;
			List<int> templateList = default;
			byte b = default;
			byte b2 = default;
			FP fP2 = default;
			int id = default;
			bool enable = default;
			FP fP = default;
			int uid = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 48:
					value.TemplateList = templateList;
					return;
				case 20:
					if ((1) <= b)
					{
						num = 49;
						break;
					}
					goto IL_02d0;
				case 42:
					num = ((b > b2) ? 47 : 7);
					break;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_02a9;
				case 5:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					fP = value._length;
					uid = value._uid;
					templateList = value.TemplateList;
					goto IL_072a;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_02a9;
				case 7:
					num = ((value != null) ? 5 : 6);
					break;
				case 49:
					value._id = id;
					goto IL_02d0;
				case 8:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0137;
				case 29:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_07de;
				case 33:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_01ae;
				case 47:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_PerformTemplateRange)), ((b2)), ((b)));
					return;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_02a9;
				case 46:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_016d;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_02a9;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_02a9;
				case 6:
					id = 0;
					fP2 = default;
					enable = (byte)(0) != 0;
					fP = default;
					uid = 0;
					templateList = null;
					goto IL_072a;
				case 21:
					if (4 <= b)
					{
						num = 11;
						break;
					}
					goto IL_04d8;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 43;
						break;
					}
					goto IL_02a9;
				case 16:
					value._enable = enable;
					goto IL_02c4;
				case 30:
					value._length = fP;
					goto IL_01ae;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_02a9;
				case 39:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, FP, int>(out id, out fP2, out enable, out fP, out uid);
					templateList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					goto IL_07d2;
				case 35:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_02c4;
				case 10:
					value._startTime = fP2;
					goto IL_0137;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 6 : 6);
						num = 13;
					}
					else
					{
						num = 31;
					}
					break;
				case 41:
					value.TemplateList = templateList;
					return;
				case 18:
					if (value != null)
					{
						goto IL_065e;
					}
					goto IL_07d2;
				case 37:
					value._id = id;
					value._startTime = fP2;
					value._enable = enable;
					value._length = fP;
					value._uid = uid;
					value.TemplateList = templateList;
					return;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref templateList);
					if (b != 6)
					{
					}
					goto IL_02a9;
				case 19:
					value._uid = uid;
					goto IL_047c;
				case 0:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					fP = value._length;
					uid = value._uid;
					templateList = value.TemplateList;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref templateList);
					goto IL_065e;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_02a9;
				case 40:
					value._startTime = fP2;
					goto IL_0338;
				case 45:
					num = ((value != null) ? 0 : 12);
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_02a9;
				case 22:
					value._id = id;
					goto IL_016d;
				case 13:
					b2 = (byte)num2;
					num = ((b != b2) ? 42 : 45);
					break;
				case 31:
					value = null;
					return;
				case 36:
					if (5 <= b)
					{
						num = 19;
						break;
					}
					goto IL_047c;
				case 27:
					value = new CLIP_PerformTemplateRange();
					num = ((!MemoryPackSerializer.release) ? 20 : 46);
					break;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref templateList);
					_ = 6;
					goto IL_02a9;
				case 3:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0338;
				case 11:
					value._length = fP;
					goto IL_04d8;
				case 9:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_07f7;
				case 44:
					value._enable = enable;
					goto IL_07de;
				case 1:
					value._uid = uid;
					goto IL_07f7;
				case 28:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 43:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
						if (b != 5)
						{
							num = 26;
							break;
						}
						goto IL_02a9;
					}
					IL_07f7:
					num = 39;
					break;
					IL_02a9:
					num = 18;
					break;
					IL_016d:
					num = 3;
					break;
					IL_072a:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 32 : 25);
						break;
					}
					goto IL_02a9;
					IL_0338:
					num = 35;
					break;
					IL_01ae:
					num = 36;
					break;
					IL_047c:
					num = 28;
					break;
					IL_065e:
					num = 37;
					break;
					IL_02d0:
					num = 8;
					break;
					IL_07de:
					num = 21;
					break;
					IL_0137:
					num = 29;
					break;
					IL_07d2:
					num = 27;
					break;
					IL_02c4:
					num = 33;
					break;
					IL_04d8:
					num = 9;
					break;
				}
			}
		}
	}
}
