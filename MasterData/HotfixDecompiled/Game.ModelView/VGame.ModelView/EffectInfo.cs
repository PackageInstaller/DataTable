namespace VGame.ModelView
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class EffectInfo : IfsSerializationCallbackReceiver, IMemoryPackable<EffectInfo>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class EffectInfoFormatter : MemoryPackFormatter<EffectInfo>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EffectInfo value)
			{
				EffectInfo.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref EffectInfo value)
			{
				EffectInfo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("groups")]
		[MemoryPackOrder(0)]
		public List<EffectGroup> groups = new List<EffectGroup>();

		[NonSerialized]
		public Dictionary<string, List<EffectGroup>> effectCache;

		public void OnBeforeSerialize()
		{
		}

		[MemoryPackOnDeserialized]
		public void OnAfterDeserialize()
		{
			switch (0)
			{
			default:
			{
				effectCache = new Dictionary<string, List<EffectGroup>>();
				List<EffectGroup>.Enumerator enumerator = groups.GetEnumerator();
				try
				{
					List<EffectGroup> value = default;
					string clipName = default;
					EffectGroup current = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								value = new List<EffectGroup>();
								effectCache[clipName] = value;
								goto IL_0093;
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 1:
								break;
							default:
								{
									current = enumerator.Current;
									clipName = current.animationClipData.clipName;
									if (!effectCache.TryGetValue(clipName, out value))
									{
										num = 0;
										continue;
									}
									goto IL_0093;
								}
								IL_0093:
								num = 1;
								continue;
							}
							break;
						}
						value.Add(current);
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
		}

		static EffectInfo()
		{
			EffectInfo.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<List<EffectGroup>>())
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<EffectInfo[]>)(new ArrayFormatter<EffectInfo>()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<EffectInfo>())
					{
						num = 2;
						continue;
					}
					goto IL_006b;
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<EffectInfo[]>())
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<EffectGroup>>)(new ListFormatter<EffectGroup>()));
					return;
				case 2:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<EffectInfo>)(new EffectInfoFormatter()));
						goto IL_006b;
					}
					IL_006b:
					num = 1;
					continue;
				}
				num = 3;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EffectInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (1) : ExprUtility.Xor((-2097817526), (-2097817525)));
			writer.WriteObjectHeader(memberCount);
			ListFormatter.SerializePackable(ref writer, value.groups);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref EffectInfo? value)
		{
			int num = 23;
			List<EffectGroup> list = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			EffectInfo effectInfo = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 5:
					ListFormatter.DeserializePackable(ref reader, ref *(List<EffectGroup?>?*)((UIntPtr)(&list)));
					_ = 1;
					goto IL_02ff;
				case 7:
					num2 = 1;
					goto IL_030a;
				case 12:
					ListFormatter.DeserializePackable(ref reader, ref *(List<EffectGroup?>?*)((UIntPtr)(&list)));
					if (b != (1))
					{
					}
					goto IL_02ff;
				case 6:
					num = ((value != null) ? 17 : 2);
					break;
				case 20:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_00cb;
				case 19:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_00cb;
				case 22:
					if (value == null)
					{
						goto IL_0105;
					}
					goto IL_01ee;
				case 24:
					value.groups = list;
					goto IL_00cb;
				case 10:
					value = null;
					goto IL_00cb;
				case 18:
					value.groups = list;
					goto IL_00cb;
				case 8:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_030a;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(EffectInfo)), ((b2)), ((b)));
					goto IL_00cb;
				case 9:
					value = new EffectInfo();
					num = (MemoryPackSerializer.release ? 20 : 19);
					break;
				case 2:
					list = null;
					goto IL_0136;
				case 14:
					b2 = (byte)num3;
					num = ((b == b2) ? 16 : 21);
					break;
				case 11:
					list = value.groups;
					ListFormatter.DeserializePackable(ref reader, ref *(List<EffectGroup?>?*)((UIntPtr)(&list)));
					goto IL_01ee;
				case 16:
					num = ((value != null) ? 11 : 0);
					break;
				case 0:
					list = ListFormatter.DeserializePackable<EffectGroup>(ref reader);
					goto IL_0105;
				case 4:
					return;
				case 3:
					value.groups = list;
					goto IL_00cb;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 8);
					}
					else
					{
						num = 10;
					}
					break;
				case 17:
					list = value.groups;
					goto IL_0136;
				case 13:
				{
					EffectInfo? obj = value;
					if (obj == null)
					{
						effectInfo = obj;
						num = 4;
					}
					else
					{
						effectInfo = obj;
						num = 15;
					}
					break;
				}
				case 21:
					num = ((b > b2) ? 1 : 6);
					break;
				case 15:
					{
						((EffectInfo)(effectInfo)).OnAfterDeserialize();
						return;
					}
					IL_01ee:
					num = 18;
					break;
					IL_0105:
					num = 9;
					break;
					IL_030a:
					num3 = num2;
					num = 14;
					break;
					IL_0136:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 12 : 5);
						break;
					}
					goto IL_02ff;
					IL_00cb:
					num = 13;
					break;
					IL_02ff:
					num = 22;
					break;
				}
			}
		}
	}
}
