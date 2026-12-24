namespace Animancer
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class BlendConfig : IMemoryPackable<BlendConfig>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BlendConfigFormatter : MemoryPackFormatter<BlendConfig>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BlendConfig value)
			{
				BlendConfig.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref BlendConfig value)
			{
				BlendConfig.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		public int fromID = -1;

		[MemoryPackOrder(1)]
		public int toID = -1;

		[MemoryPackAllowSerialize]
		[MemoryPackOrder(2)]
		public AnimationCurve blendCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		[MemoryPackOrder(3)]
		public float blendTime = 0.25f;

		[MemoryPackOrder(4)]
		public int priority;

		public BlendConfig(int fromID, int toID, AnimationCurve blendCurve, float blendTime, int priority)
		{
			this.fromID = fromID;
			this.toID = toID;
			this.blendCurve = blendCurve;
			this.blendTime = blendTime;
			this.priority = priority;
		}

		[MemoryPackConstructor]
		public BlendConfig()
		{
		}

		static BlendConfig()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<BlendConfig>())
			{
				MemoryPackFormatterProvider.Register(new BlendConfigFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<BlendConfig[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<BlendConfig>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BlendConfig? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5u : 5u);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.fromID, in value.toID);
			writer.WriteValue(in value.blendCurve);
			writer.WriteUnmanaged(in value.blendTime, in value.priority);
		}

		[Preserve]
		public static void Deserialize(ref MemoryPackReader reader, ref BlendConfig? value)
		{
			if (!reader.TryReadObjectHeader(out var memberCount))
			{
				value = null;
				return;
			}
			byte b = (byte)(MemoryPackSerializer.release ? 5u : 5u);
			int value2;
			int value3;
			AnimationCurve value4;
			float value5;
			int value6;
			if (memberCount == b)
			{
				if (value != null)
				{
					value2 = value.fromID;
					value3 = value.toID;
					value4 = value.blendCurve;
					value5 = value.blendTime;
					value6 = value.priority;
					reader.ReadUnmanaged<int>(out value2);
					reader.ReadUnmanaged<int>(out value3);
					reader.ReadValue(ref value4);
					reader.ReadUnmanaged<float>(out value5);
					reader.ReadUnmanaged<int>(out value6);
					goto IL_017f;
				}
				reader.ReadUnmanaged<int, int>(out value2, out value3);
				value4 = reader.ReadValue<AnimationCurve>();
				reader.ReadUnmanaged<float, int>(out value5, out value6);
			}
			else
			{
				if (memberCount > b)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof(BlendConfig), b, memberCount);
					return;
				}
				if (value == null)
				{
					value2 = 0;
					value3 = 0;
					value4 = null;
					value5 = 0f;
					value6 = 0;
				}
				else
				{
					value2 = value.fromID;
					value3 = value.toID;
					value4 = value.blendCurve;
					value5 = value.blendTime;
					value6 = value.priority;
				}
				if (memberCount != 0)
				{
					if (!MemoryPackSerializer.release)
					{
						reader.ReadUnmanaged<int>(out value2);
						if (memberCount != 1)
						{
							reader.ReadUnmanaged<int>(out value3);
							if (memberCount != 2)
							{
								reader.ReadValue(ref value4);
								if (memberCount != 3)
								{
									reader.ReadUnmanaged<float>(out value5);
									if (memberCount != 4)
									{
										reader.ReadUnmanaged<int>(out value6);
										if (memberCount != 5)
										{
										}
									}
								}
							}
						}
					}
					else
					{
						reader.ReadUnmanaged<int>(out value2);
						if (memberCount != 1)
						{
							reader.ReadUnmanaged<int>(out value3);
							if (memberCount != 2)
							{
								reader.ReadValue(ref value4);
								if (memberCount != 3)
								{
									reader.ReadUnmanaged<float>(out value5);
									if (memberCount != 4)
									{
										reader.ReadUnmanaged<int>(out value6);
										_ = 5;
									}
								}
							}
						}
					}
				}
				if (value != null)
				{
					goto IL_017f;
				}
			}
			value = new BlendConfig();
			if (!MemoryPackSerializer.release)
			{
				if (1 <= memberCount)
				{
					value.fromID = value2;
				}
				if (2 <= memberCount)
				{
					value.toID = value3;
				}
				if (3 <= memberCount)
				{
					value.blendCurve = value4;
				}
				if (4 <= memberCount)
				{
					value.blendTime = value5;
				}
				if (5 <= memberCount)
				{
					value.priority = value6;
				}
			}
			else
			{
				if (1 <= memberCount)
				{
					value.fromID = value2;
				}
				if (2 <= memberCount)
				{
					value.toID = value3;
				}
				if (3 <= memberCount)
				{
					value.blendCurve = value4;
				}
				if (4 <= memberCount)
				{
					value.blendTime = value5;
				}
				if (5 <= memberCount)
				{
					value.priority = value6;
				}
			}
			return;
			IL_017f:
			value.fromID = value2;
			value.toID = value3;
			value.blendCurve = value4;
			value.blendTime = value5;
			value.priority = value6;
		}
	}
}
