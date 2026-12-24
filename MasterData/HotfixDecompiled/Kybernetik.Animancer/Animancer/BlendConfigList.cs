namespace Animancer
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class BlendConfigList : IMemoryPackable<BlendConfigList>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BlendConfigListFormatter : MemoryPackFormatter<BlendConfigList>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BlendConfigList value)
			{
				BlendConfigList.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref BlendConfigList value)
			{
				BlendConfigList.Deserialize(ref reader, ref value);
			}
		}

		[SerializeField]
		[MemoryPackOrder(0)]
		public List<BlendConfig> stateConfigs = new List<BlendConfig>();

		[SerializeField]
		[MemoryPackOrder(1)]
		public List<BlendConfig> tagConfigs = new List<BlendConfig>();

		[SerializeField]
		[MemoryPackOrder(2)]
		public List<BlendConfig> poseConfigs = new List<BlendConfig>();

		[SerializeField]
		[MemoryPackOrder(3)]
		public List<BlendConfig> configs = new List<BlendConfig>();

		[SerializeField]
		[MemoryPackOrder(4)]
		public BlendConfig poseBlend = new BlendConfig();

		[SerializeField]
		[MemoryPackOrder(5)]
		public List<BlendGroupConfig> groupConfigs = new List<BlendGroupConfig>();

		static BlendConfigList()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<BlendConfigList>())
			{
				MemoryPackFormatterProvider.Register(new BlendConfigListFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<BlendConfigList[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<BlendConfigList>());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<List<BlendConfig>>())
			{
				MemoryPackFormatterProvider.Register(new ListFormatter<BlendConfig>());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<List<BlendGroupConfig>>())
			{
				MemoryPackFormatterProvider.Register(new ListFormatter<BlendGroupConfig>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BlendConfigList? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 6u : 6u);
			writer.WriteObjectHeader(memberCount);
			ListFormatter.SerializePackable(ref writer, value.stateConfigs);
			ListFormatter.SerializePackable(ref writer, value.tagConfigs);
			ListFormatter.SerializePackable(ref writer, value.poseConfigs);
			ListFormatter.SerializePackable(ref writer, value.configs);
			writer.WritePackable(in value.poseBlend);
			ListFormatter.SerializePackable(ref writer, value.groupConfigs);
		}

		[Preserve]
		public static void Deserialize(ref MemoryPackReader reader, ref BlendConfigList? value)
		{
			if (!reader.TryReadObjectHeader(out var memberCount))
			{
				value = null;
				return;
			}
			byte b = (byte)(MemoryPackSerializer.release ? 6u : 6u);
			List<BlendConfig> value2;
			List<BlendConfig> value3;
			List<BlendConfig> value4;
			List<BlendConfig> value5;
			BlendConfig value6;
			List<BlendGroupConfig> value7;
			if (memberCount == b)
			{
				if (value != null)
				{
					value2 = value.stateConfigs;
					value3 = value.tagConfigs;
					value4 = value.poseConfigs;
					value5 = value.configs;
					value6 = value.poseBlend;
					value7 = value.groupConfigs;
					ListFormatter.DeserializePackable(ref reader, ref value2);
					ListFormatter.DeserializePackable(ref reader, ref value3);
					ListFormatter.DeserializePackable(ref reader, ref value4);
					ListFormatter.DeserializePackable(ref reader, ref value5);
					reader.ReadPackable(ref value6);
					ListFormatter.DeserializePackable(ref reader, ref value7);
					goto IL_01c8;
				}
				value2 = ListFormatter.DeserializePackable<BlendConfig>(ref reader);
				value3 = ListFormatter.DeserializePackable<BlendConfig>(ref reader);
				value4 = ListFormatter.DeserializePackable<BlendConfig>(ref reader);
				value5 = ListFormatter.DeserializePackable<BlendConfig>(ref reader);
				value6 = reader.ReadPackable<BlendConfig>();
				value7 = ListFormatter.DeserializePackable<BlendGroupConfig>(ref reader);
			}
			else
			{
				if (memberCount > b)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof(BlendConfigList), b, memberCount);
					return;
				}
				if (value == null)
				{
					value2 = null;
					value3 = null;
					value4 = null;
					value5 = null;
					value6 = null;
					value7 = null;
				}
				else
				{
					value2 = value.stateConfigs;
					value3 = value.tagConfigs;
					value4 = value.poseConfigs;
					value5 = value.configs;
					value6 = value.poseBlend;
					value7 = value.groupConfigs;
				}
				if (memberCount != 0)
				{
					if (!MemoryPackSerializer.release)
					{
						ListFormatter.DeserializePackable(ref reader, ref value2);
						if (memberCount != 1)
						{
							ListFormatter.DeserializePackable(ref reader, ref value3);
							if (memberCount != 2)
							{
								ListFormatter.DeserializePackable(ref reader, ref value4);
								if (memberCount != 3)
								{
									ListFormatter.DeserializePackable(ref reader, ref value5);
									if (memberCount != 4)
									{
										reader.ReadPackable(ref value6);
										if (memberCount != 5)
										{
											ListFormatter.DeserializePackable(ref reader, ref value7);
											if (memberCount != 6)
											{
											}
										}
									}
								}
							}
						}
					}
					else
					{
						ListFormatter.DeserializePackable(ref reader, ref value2);
						if (memberCount != 1)
						{
							ListFormatter.DeserializePackable(ref reader, ref value3);
							if (memberCount != 2)
							{
								ListFormatter.DeserializePackable(ref reader, ref value4);
								if (memberCount != 3)
								{
									ListFormatter.DeserializePackable(ref reader, ref value5);
									if (memberCount != 4)
									{
										reader.ReadPackable(ref value6);
										if (memberCount != 5)
										{
											ListFormatter.DeserializePackable(ref reader, ref value7);
											_ = 6;
										}
									}
								}
							}
						}
					}
				}
				if (value != null)
				{
					goto IL_01c8;
				}
			}
			value = new BlendConfigList();
			if (!MemoryPackSerializer.release)
			{
				if (1 <= memberCount)
				{
					value.stateConfigs = value2;
				}
				if (2 <= memberCount)
				{
					value.tagConfigs = value3;
				}
				if (3 <= memberCount)
				{
					value.poseConfigs = value4;
				}
				if (4 <= memberCount)
				{
					value.configs = value5;
				}
				if (5 <= memberCount)
				{
					value.poseBlend = value6;
				}
				if (6 <= memberCount)
				{
					value.groupConfigs = value7;
				}
			}
			else
			{
				if (1 <= memberCount)
				{
					value.stateConfigs = value2;
				}
				if (2 <= memberCount)
				{
					value.tagConfigs = value3;
				}
				if (3 <= memberCount)
				{
					value.poseConfigs = value4;
				}
				if (4 <= memberCount)
				{
					value.configs = value5;
				}
				if (5 <= memberCount)
				{
					value.poseBlend = value6;
				}
				if (6 <= memberCount)
				{
					value.groupConfigs = value7;
				}
			}
			return;
			IL_01c8:
			value.stateConfigs = value2;
			value.tagConfigs = value3;
			value.poseConfigs = value4;
			value.configs = value5;
			value.poseBlend = value6;
			value.groupConfigs = value7;
		}
	}
}
