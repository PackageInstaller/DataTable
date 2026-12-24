namespace cfg.animation
{
	[Serializable]
	[fsSerializeAsReference]
	[fsDeserializeOverwrite]
	[MemoryPackable(GenerateType.Object)]
	public class AnimationMeta : IMemoryPackable<AnimationMeta>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AnimationMetaFormatter : MemoryPackFormatter<AnimationMeta>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimationMeta value)
			{
				AnimationMeta.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AnimationMeta value)
			{
				AnimationMeta.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("Tags")]
		[MemoryPackOrder(0)]
		public List<AnimTag> Tags = new List<AnimTag>();

		[fsSerializeAs("skillPoseRanges")]
		[MemoryPackOrder(1)]
		public List<AnimSkillPoseRange> skillPoseRangeClips = new List<AnimSkillPoseRange>();

		[fsSerializeAs("motionWarpOffset")]
		[MemoryPackOrder(2)]
		public List<AnimSetWarpTargetOffset> motionWarpOffsetClips = new List<AnimSetWarpTargetOffset>();

		[fsSerializeAs("againstOffset")]
		[MemoryPackOrder(3)]
		public List<AnimSetAgainstOffset> againstOffsetClips = new List<AnimSetAgainstOffset>();

		[fsSerializeAs("blendShapes")]
		[MemoryPackOrder(4)]
		public List<AnimBlendShapeClip> blendShapeClips = new List<AnimBlendShapeClip>();

		public void GetActiveList(FP time, ref List<EAnimTag> result)
		{
			switch (0)
			{
			default:
			{
				result.Clear();
				List<AnimTag>.Enumerator enumerator = Tags.GetEnumerator();
				try
				{
					AnimTag current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 0:
								result.Add(current.Tag);
								break;
							default:
								current = enumerator.Current;
								if (((AnimTag)(current)).IsActive((time)))
								{
									num = 0;
									continue;
								}
								break;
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
		}

		public AnimTag HasTagAtTime(FP time, EAnimTag tag)
		{
			switch (0)
			{
			default:
			{
				List<AnimTag>.Enumerator enumerator = Tags.GetEnumerator();
				try
				{
					AnimTag current = default;
					while (true)
					{
						IL_0077:
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (((AnimTag)(current)).IsActive((time)))
								{
									num = 2;
									continue;
								}
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_002e;
							case 2:
								return current;
							default:
								current = enumerator.Current;
								if (current.Tag == tag)
								{
									num = 0;
									continue;
								}
								break;
							}
							goto IL_0077;
							continue;
							end_IL_002e:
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
		}

		public void GetAllTag(ref List<EAnimTag> result)
		{
			switch (0)
			{
			default:
			{
				List<AnimTag>.Enumerator enumerator = Tags.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						AnimTag current = enumerator.Current;
						result.Add(current.Tag);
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

		public FP GetHeight()
		{
			return (FP)((ExprUtility.Add((Tags.Count + skillPoseRangeClips.Count + motionWarpOffsetClips.Count), (againstOffsetClips.Count)) + blendShapeClips.Count) * ExprUtility.Multiply((-875938825), (1760768908)) + (40));
		}

		private AnimTag CreateNewTag()
		{
			return new AnimTag();
		}

		private AnimSkillPoseRange CreateNewSkillPoseRange()
		{
			return new AnimSkillPoseRange();
		}

		private AnimSetWarpTargetOffset CreateNewMotionWarpOffset()
		{
			return new AnimSetWarpTargetOffset();
		}

		private AnimSetAgainstOffset CreateNewagainstOffset()
		{
			return new AnimSetAgainstOffset();
		}

		private AnimBlendShapeClip CreateNewBlendShapeClip()
		{
			return new AnimBlendShapeClip();
		}

		static AnimationMeta()
		{
			AnimationMeta.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1940_default;
			__obf_state_1940_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<AnimSetWarpTargetOffset>>())
				{
					goto __obf_state_1940_4;
				}
				goto IL_009b;
			__obf_state_1940_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnimationMeta>)(new AnimationMetaFormatter()));
				goto IL_01c4;
			__obf_state_1940_6:
				if (!MemoryPackFormatterProvider.IsRegistered<List<AnimTag>>())
				{
					goto __obf_state_1940_0;
				}
				goto IL_006e;
			__obf_state_1940_13:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<AnimBlendShapeClip>>)(new ListFormatter<AnimBlendShapeClip>()));
				return;
			__obf_state_1940_12:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<AnimSetAgainstOffset>>)(new ListFormatter<AnimSetAgainstOffset>()));
				goto IL_01b9;
			__obf_state_1940_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<AnimSetWarpTargetOffset>>)(new ListFormatter<AnimSetWarpTargetOffset>()));
				goto IL_009b;
			__obf_state_1940_10:
				if (!MemoryPackFormatterProvider.IsRegistered<List<AnimSkillPoseRange>>())
				{
					goto __obf_state_1940_11;
				}
				goto IL_015f;
			__obf_state_1940_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<AnimSetAgainstOffset>>())
				{
					goto __obf_state_1940_12;
				}
				goto IL_01b9;
			__obf_state_1940_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<AnimTag>>)(new ListFormatter<AnimTag>()));
				goto IL_006e;
			__obf_state_1940_11:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<AnimSkillPoseRange>>)(new ListFormatter<AnimSkillPoseRange>()));
				goto IL_015f;
			__obf_state_1940_7:
				if (!MemoryPackFormatterProvider.IsRegistered<List<AnimBlendShapeClip>>())
				{
					goto __obf_state_1940_13;
				}
				return;
			__obf_state_1940_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AnimationMeta>())
				{
					goto __obf_state_1940_5;
				}
				goto IL_01c4;
			__obf_state_1940_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnimationMeta[]>)(new ArrayFormatter<AnimationMeta>()));
				goto IL_00a6;
			__obf_state_1940_9:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AnimationMeta[]>())
					{
						goto __obf_state_1940_2;
					}
					goto IL_00a6;
				}
			IL_009b:
				goto __obf_state_1940_1;
			IL_00a6:
				goto __obf_state_1940_6;
			IL_006e:
				goto __obf_state_1940_10;
			IL_01c4:
				goto __obf_state_1940_9;
			IL_015f:
				goto __obf_state_1940_3;
			IL_01b9:
				goto __obf_state_1940_7;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimationMeta? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteObjectHeader(memberCount);
			ListFormatter.SerializePackable(ref writer, value.Tags);
			ListFormatter.SerializePackable(ref writer, value.skillPoseRangeClips);
			ListFormatter.SerializePackable(ref writer, value.motionWarpOffsetClips);
			ListFormatter.SerializePackable(ref writer, value.againstOffsetClips);
			ListFormatter.SerializePackable(ref writer, value.blendShapeClips);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AnimationMeta? value)
		{
			int num = 18;
			List<AnimSetWarpTargetOffset> list = default;
			byte b = default;
			List<AnimTag> tags = default;
			List<AnimSkillPoseRange> list2 = default;
			List<AnimSetAgainstOffset> list3 = default;
			List<AnimBlendShapeClip> list4 = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_051d;
				case 14:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_051d;
				case 20:
					value.Tags = tags;
					goto IL_0694;
				case 6:
					num = ((value != null) ? 23 : 38);
					break;
				case 34:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0311;
				case 7:
					value.Tags = tags;
					value.skillPoseRangeClips = list2;
					value.motionWarpOffsetClips = list;
					value.againstOffsetClips = list3;
					value.blendShapeClips = list4;
					return;
				case 10:
					ListFormatter.DeserializePackable(ref reader, ref tags);
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_051d;
				case 33:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0287;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AnimationMeta)), ((b2)), ((b)));
					return;
				case 27:
					value.againstOffsetClips = list3;
					goto IL_01f9;
				case 9:
					value.skillPoseRangeClips = list2;
					goto IL_062d;
				case 13:
					value = new AnimationMeta();
					num = ((!MemoryPackSerializer.release) ? 42 : 26);
					break;
				case 31:
					b2 = (byte)num2;
					num = ((b == b2) ? 17 : 40);
					break;
				case 22:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_012c;
				case 23:
					tags = value.Tags;
					list2 = value.skillPoseRangeClips;
					list = value.motionWarpOffsetClips;
					list3 = value.againstOffsetClips;
					list4 = value.blendShapeClips;
					goto IL_01cf;
				case 12:
					value.blendShapeClips = list4;
					return;
				case 17:
					num = ((value != null) ? 39 : 41);
					break;
				case 11:
					ListFormatter.DeserializePackable(ref reader, ref list4);
					_ = 5;
					goto IL_051d;
				case 30:
					ListFormatter.DeserializePackable(ref reader, ref list2);
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_051d;
				case 26:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_0395;
				case 36:
					value.Tags = tags;
					goto IL_0395;
				case 1:
					ListFormatter.DeserializePackable(ref reader, ref tags);
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_051d;
				case 39:
					tags = value.Tags;
					list2 = value.skillPoseRangeClips;
					list = value.motionWarpOffsetClips;
					list3 = value.againstOffsetClips;
					list4 = value.blendShapeClips;
					ListFormatter.DeserializePackable(ref reader, ref tags);
					ListFormatter.DeserializePackable(ref reader, ref list2);
					ListFormatter.DeserializePackable(ref reader, ref list);
					ListFormatter.DeserializePackable(ref reader, ref list3);
					ListFormatter.DeserializePackable(ref reader, ref list4);
					goto IL_0542;
				case 3:
					ListFormatter.DeserializePackable(ref reader, ref list4);
					if (b != 5)
					{
					}
					goto IL_051d;
				case 5:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_062d;
				case 40:
					num = ((b <= b2) ? 6 : 19);
					break;
				case 43:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0621;
				case 24:
					value.skillPoseRangeClips = list2;
					goto IL_0621;
				case 38:
					tags = null;
					list2 = null;
					list = null;
					list3 = null;
					list4 = null;
					goto IL_01cf;
				case 28:
					ListFormatter.DeserializePackable(ref reader, ref list2);
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_051d;
				case 42:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0694;
				case 0:
					value.motionWarpOffsetClips = list;
					goto IL_012c;
				case 2:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 41:
					tags = ListFormatter.DeserializePackable<AnimTag>(ref reader);
					list2 = ListFormatter.DeserializePackable<AnimSkillPoseRange>(ref reader);
					list = ListFormatter.DeserializePackable<AnimSetWarpTargetOffset>(ref reader);
					list3 = ListFormatter.DeserializePackable<AnimSetAgainstOffset>(ref reader);
					list4 = ListFormatter.DeserializePackable<AnimBlendShapeClip>(ref reader);
					goto IL_0478;
				case 37:
					value.againstOffsetClips = list3;
					goto IL_0287;
				case 25:
					ListFormatter.DeserializePackable(ref reader, ref list3);
					if (b != 4)
					{
						num = 3;
						break;
					}
					goto IL_051d;
				case 15:
					value.blendShapeClips = list4;
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 21;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 5 : 5);
					num = 31;
					break;
				case 35:
					if (value == null)
					{
						goto IL_0478;
					}
					goto IL_0542;
				case 8:
					ListFormatter.DeserializePackable(ref reader, ref list3);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 11;
						break;
					}
					goto IL_051d;
				case 32:
					if (5 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 21:
					value = null;
					return;
				case 4:
					value.motionWarpOffsetClips = list;
					goto IL_0311;
				case 16:
					{
						if (4 <= b)
						{
							num = 27;
							break;
						}
						goto IL_01f9;
					}
					IL_0694:
					num = 43;
					break;
					IL_0311:
					num = 16;
					break;
					IL_012c:
					num = 33;
					break;
					IL_0478:
					num = 13;
					break;
					IL_051d:
					num = 35;
					break;
					IL_0621:
					num = 34;
					break;
					IL_062d:
					num = 22;
					break;
					IL_01f9:
					num = 32;
					break;
					IL_0542:
					num = 7;
					break;
					IL_0395:
					num = 5;
					break;
					IL_0287:
					num = 2;
					break;
					IL_01cf:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 1);
						break;
					}
					goto IL_051d;
				}
			}
		}
	}
}
