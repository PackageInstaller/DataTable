namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class CharacterBuildInfo : IMemoryPackable<CharacterBuildInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CharacterBuildInfoFormatter : MemoryPackFormatter<CharacterBuildInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterBuildInfo value)
			{
				CharacterBuildInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CharacterBuildInfo value)
			{
				CharacterBuildInfo.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("vl")]
		public Dictionary<int, CharacterVTypeInfo> vTypeList = new Dictionary<int, CharacterVTypeInfo>();

		[MemoryPackOrder(1)]
		[fsSerializeAs("vid")]
		public List<int> curVTypeID = new List<int>();

		public void CopyFrom(CharacterBuildInfo orignal)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_00ac;
			IL_00ac:
			num = 6;
			goto IL_000c;
			IL_000c:
			List<int> list2 = default;
			List<int> list5 = default;
			List<int> list3 = default;
			Dictionary<int, CharacterVTypeInfo> dictionary = default;
			CharacterVTypeInfo characterVTypeInfo2 = default;
			int num3 = default;
			Dictionary<int, CharacterVTypeInfo> dictionary3 = default;
			while (true)
			{
				List<int> list;
				List<int> list6;
				List<int> list4;
				Dictionary<int, CharacterVTypeInfo> dictionary4;
				switch (num)
				{
				case 1:
					list = list2;
					TraceRt.WS((449259796));
					goto IL_0103;
				case 5:
					list6 = list5;
					list4 = list3;
					TraceRt.WS((140185188));
					goto IL_0121;
				case 2:
					dictionary4 = dictionary;
					TraceRt.WS((320656467));
					goto IL_013f;
				case 4:
					list2.Clear();
					list6 = curVTypeID;
					list4 = orignal.curVTypeID;
					if (TraceRt.On)
					{
						list3 = list4;
						list5 = list6;
						num = 5;
						continue;
					}
					goto IL_0121;
				case 3:
					list5.AddRange(list3);
					dictionary4 = vTypeList;
					if (TraceRt.On)
					{
						dictionary = dictionary4;
						num = 2;
						continue;
					}
					goto IL_013f;
				case 6:
					list = curVTypeID;
					if (TraceRt.On)
					{
						list2 = list;
						num = 1;
						continue;
					}
					goto IL_0103;
				case 7:
					{
						dictionary.Clear();
						Dictionary<int, CharacterVTypeInfo>.Enumerator enumerator = orignal.vTypeList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									Dictionary<int, CharacterVTypeInfo> dictionary2;
									int num2;
									CharacterVTypeInfo characterVTypeInfo;
									switch (num)
									{
									default:
									{
										KeyValuePair<int, CharacterVTypeInfo> current = enumerator.Current;
										int key = current.Key;
										CharacterVTypeInfo value = current.Value;
										CharacterVTypeInfo characterVTypeInfo3 = new CharacterVTypeInfo();
										((CharacterVTypeInfo)(characterVTypeInfo3)).CopyFrom((CharacterVTypeInfo)(value));
										dictionary2 = vTypeList;
										num2 = key;
										characterVTypeInfo = characterVTypeInfo3;
										if (TraceRt.On)
										{
											characterVTypeInfo2 = characterVTypeInfo;
											num3 = num2;
											dictionary3 = dictionary2;
											num = 0;
											continue;
										}
										break;
									}
									case 1:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 3;
										continue;
									case 0:
										dictionary2 = dictionary3;
										num2 = num3;
										characterVTypeInfo = characterVTypeInfo2;
										TraceRt.WS((193200365));
										break;
									case 2:
										goto end_IL_016c;
									}
									characterVTypeInfo2 = characterVTypeInfo;
									num3 = num2;
									dictionary3 = dictionary2;
									num = 2;
									continue;
									end_IL_016c:
									break;
								}
								dictionary3.Add(num3, characterVTypeInfo2);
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
					IL_0121:
					list3 = list4;
					list5 = list6;
					num = 3;
					continue;
					IL_0103:
					list2 = list;
					num = 4;
					continue;
					IL_013f:
					dictionary = dictionary4;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((21637476));
			goto IL_00ac;
		}

		public bool HasDiff(CharacterBuildInfo other)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_00cc;
			IL_00cc:
			num = 1;
			goto IL_0009;
			IL_0009:
			int num2 = default;
			int key = default;
			CharacterVTypeInfo value = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
					return (byte)(1) != 0;
				case 6:
					num2 = 0;
					goto IL_0053;
				case 2:
					num = ((num2 >= curVTypeID.Count) ? 4 : 7);
					continue;
				case 3:
					num2 += 1;
					goto IL_0053;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((vTypeList.Count == other.vTypeList.Count) ? 10 : 5);
					continue;
				case 7:
					num = ((curVTypeID[num2] == other.curVTypeID[num2]) ? 3 : 8);
					continue;
				case 1:
					num = ((curVTypeID.Count == other.curVTypeID.Count) ? 6 : 9);
					continue;
				case 10:
					{
						Dictionary<int, CharacterVTypeInfo>.Enumerator enumerator = vTypeList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01f9:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 4:
										return (byte)(1) != 0;
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01af;
										}
										num = 2;
										continue;
									case 0:
										return (byte)(1) != 0;
									case 1:
										break;
									default:
									{
										KeyValuePair<int, CharacterVTypeInfo> current = enumerator.Current;
										key = current.Key;
										value = current.Value;
										num = (other.vTypeList.ContainsKey(key) ? 1 : 0);
										continue;
									}
									}
									CharacterVTypeInfo characterVTypeInfo = other.vTypeList[key];
									if (((CharacterVTypeInfo)(value)).HasDiff((CharacterVTypeInfo)(characterVTypeInfo)))
									{
										num = 4;
										continue;
									}
									goto IL_01f9;
									continue;
									end_IL_01af:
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
							_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
						};
					}
					IL_0053:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((487759204));
			goto IL_00cc;
		}

		static CharacterBuildInfo()
		{
			CharacterBuildInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2484_default;
			__obf_state_2484_7:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, CharacterVTypeInfo>>())
				{
					goto __obf_state_2484_6;
				}
				goto IL_0066;
			__obf_state_2484_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<int, CharacterVTypeInfo>>)(new DictionaryFormatter<int, CharacterVTypeInfo>()));
				goto IL_0066;
			__obf_state_2484_4:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterBuildInfo[]>())
				{
					goto __obf_state_2484_5;
				}
				goto IL_0031;
			__obf_state_2484_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2484_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterBuildInfo[]>)(new ArrayFormatter<CharacterBuildInfo>()));
				goto IL_0031;
			__obf_state_2484_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterBuildInfo>())
				{
					goto __obf_state_2484_0;
				}
				goto IL_0097;
			__obf_state_2484_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterBuildInfo>)(new CharacterBuildInfoFormatter()));
				goto IL_0097;
			__obf_state_2484_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
					{
						goto __obf_state_2484_2;
					}
					return;
				}
			IL_0097:
				goto __obf_state_2484_4;
			IL_0066:
				goto __obf_state_2484_1;
			IL_0031:
				goto __obf_state_2484_7;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterBuildInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteObjectHeader(memberCount);
			writer.WriteValue(in value.vTypeList);
			writer.WriteValue(in value.curVTypeID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CharacterBuildInfo? value)
		{
			int num = 24;
			byte b = default;
			Dictionary<int, CharacterVTypeInfo> dictionary = default;
			List<int> list = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					value = new CharacterBuildInfo();
					num = ((!MemoryPackSerializer.release) ? 13 : 23);
					break;
				case 9:
					if (value != null)
					{
						goto IL_010f;
					}
					goto IL_03d9;
				case 21:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					return;
				case 4:
					value.vTypeList = dictionary;
					goto IL_03a6;
				case 18:
					dictionary = value.vTypeList;
					list = value.curVTypeID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					goto IL_010f;
				case 1:
					value = null;
					return;
				case 22:
					num = ((b <= b2) ? 11 : 16);
					break;
				case 15:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 13:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0224;
				case 11:
					num = ((value != null) ? 14 : 20);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 2)
					{
					}
					goto IL_0133;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					_ = 2;
					goto IL_0133;
				case 14:
					dictionary = value.vTypeList;
					list = value.curVTypeID;
					goto IL_00a6;
				case 19:
					value.vTypeList = dictionary;
					value.curVTypeID = list;
					return;
				case 2:
					b2 = (byte)num2;
					num = ((b == b2) ? 8 : 22);
					break;
				case 12:
					dictionary = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<int, CharacterVTypeInfo>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					goto IL_03d9;
				case 17:
					value.curVTypeID = list;
					return;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_0133;
				case 8:
					num = ((value == null) ? 12 : 18);
					break;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						break;
					}
					goto IL_0133;
				case 7:
					value.vTypeList = dictionary;
					goto IL_0224;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_03a6;
				case 16:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CharacterBuildInfo)), ((b2)), ((b)));
					return;
				case 20:
					dictionary = null;
					list = null;
					goto IL_00a6;
				case 10:
					value.curVTypeID = list;
					return;
				default:
					{
						if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
						{
							num2 = (MemoryPackSerializer.release ? 2 : 2);
							num = 2;
						}
						else
						{
							num = 1;
						}
						break;
					}
					IL_0133:
					num = 9;
					break;
					IL_03a6:
					num = 21;
					break;
					IL_0224:
					num = 15;
					break;
					IL_010f:
					num = 19;
					break;
					IL_03d9:
					num = 6;
					break;
					IL_00a6:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 5 : 25);
						break;
					}
					goto IL_0133;
				}
			}
		}
	}
}
