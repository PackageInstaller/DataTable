namespace Animancer
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class BlendGroupConfig : IMemoryPackable<BlendGroupConfig>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BlendGroupConfigFormatter : MemoryPackFormatter<BlendGroupConfig>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BlendGroupConfig value)
			{
				BlendGroupConfig.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref BlendGroupConfig value)
			{
				BlendGroupConfig.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		public List<int> fromIDs = new List<int>();

		[MemoryPackOrder(1)]
		public List<int> toIDs = new List<int>();

		[MemoryPackOrder(2)]
		[MemoryPackAllowSerialize]
		public AnimationCurve blendCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		[MemoryPackOrder(3)]
		public float blendTime = 0.25f;

		[MemoryPackOrder(4)]
		public string name;

		[MemoryPackOrder(5)]
		public int fromBeginID;

		[MemoryPackOrder(6)]
		public int fromEndID;

		[MemoryPackOrder(7)]
		public int toBeginID;

		[MemoryPackOrder(8)]
		public int toEndID;

		static BlendGroupConfig()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<BlendGroupConfig>())
			{
				MemoryPackFormatterProvider.Register(new BlendGroupConfigFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<BlendGroupConfig[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<BlendGroupConfig>());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
			{
				MemoryPackFormatterProvider.Register(new ListFormatter<int>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BlendGroupConfig? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 9u : 9u);
			writer.WriteObjectHeader(memberCount);
			writer.WriteValue(in value.fromIDs);
			writer.WriteValue(in value.toIDs);
			writer.WriteValue(in value.blendCurve);
			writer.WriteUnmanaged(in value.blendTime);
			writer.WriteString(value.name);
			writer.WriteUnmanaged(in value.fromBeginID, in value.fromEndID, in value.toBeginID, in value.toEndID);
		}

		[Preserve]
		public static void Deserialize(ref MemoryPackReader reader, ref BlendGroupConfig? value)
		{
			if (!reader.TryReadObjectHeader(out var memberCount))
			{
				value = null;
				return;
			}
			byte b = (byte)(MemoryPackSerializer.release ? 9u : 9u);
			List<int> value2;
			List<int> value3;
			AnimationCurve value4;
			float value5;
			int value6;
			int value7;
			int value8;
			int value9;
			string text;
			if (memberCount == b)
			{
				if (value != null)
				{
					value2 = value.fromIDs;
					value3 = value.toIDs;
					value4 = value.blendCurve;
					value5 = value.blendTime;
					text = value.name;
					value6 = value.fromBeginID;
					value7 = value.fromEndID;
					value8 = value.toBeginID;
					value9 = value.toEndID;
					reader.ReadValue(ref value2);
					reader.ReadValue(ref value3);
					reader.ReadValue(ref value4);
					reader.ReadUnmanaged<float>(out value5);
					text = reader.ReadString();
					reader.ReadUnmanaged<int>(out value6);
					reader.ReadUnmanaged<int>(out value7);
					reader.ReadUnmanaged<int>(out value8);
					reader.ReadUnmanaged<int>(out value9);
					goto IL_028a;
				}
				value2 = reader.ReadValue<List<int>>();
				value3 = reader.ReadValue<List<int>>();
				value4 = reader.ReadValue<AnimationCurve>();
				reader.ReadUnmanaged<float>(out value5);
				text = reader.ReadString();
				reader.ReadUnmanaged<int, int, int, int>(out value6, out value7, out value8, out value9);
			}
			else
			{
				if (memberCount > b)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof(BlendGroupConfig), b, memberCount);
					return;
				}
				if (value == null)
				{
					value2 = null;
					value3 = null;
					value4 = null;
					value5 = 0f;
					text = null;
					value6 = 0;
					value7 = 0;
					value8 = 0;
					value9 = 0;
				}
				else
				{
					value2 = value.fromIDs;
					value3 = value.toIDs;
					value4 = value.blendCurve;
					value5 = value.blendTime;
					text = value.name;
					value6 = value.fromBeginID;
					value7 = value.fromEndID;
					value8 = value.toBeginID;
					value9 = value.toEndID;
				}
				if (memberCount != 0)
				{
					if (!MemoryPackSerializer.release)
					{
						reader.ReadValue(ref value2);
						if (memberCount != 1)
						{
							reader.ReadValue(ref value3);
							if (memberCount != 2)
							{
								reader.ReadValue(ref value4);
								if (memberCount != 3)
								{
									reader.ReadUnmanaged<float>(out value5);
									if (memberCount != 4)
									{
										text = reader.ReadString();
										if (memberCount != 5)
										{
											reader.ReadUnmanaged<int>(out value6);
											if (memberCount != 6)
											{
												reader.ReadUnmanaged<int>(out value7);
												if (memberCount != 7)
												{
													reader.ReadUnmanaged<int>(out value8);
													if (memberCount != 8)
													{
														reader.ReadUnmanaged<int>(out value9);
														if (memberCount != 9)
														{
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
					else
					{
						reader.ReadValue(ref value2);
						if (memberCount != 1)
						{
							reader.ReadValue(ref value3);
							if (memberCount != 2)
							{
								reader.ReadValue(ref value4);
								if (memberCount != 3)
								{
									reader.ReadUnmanaged<float>(out value5);
									if (memberCount != 4)
									{
										text = reader.ReadString();
										if (memberCount != 5)
										{
											reader.ReadUnmanaged<int>(out value6);
											if (memberCount != 6)
											{
												reader.ReadUnmanaged<int>(out value7);
												if (memberCount != 7)
												{
													reader.ReadUnmanaged<int>(out value8);
													if (memberCount != 8)
													{
														reader.ReadUnmanaged<int>(out value9);
														_ = 9;
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
				if (value != null)
				{
					goto IL_028a;
				}
			}
			value = new BlendGroupConfig();
			if (!MemoryPackSerializer.release)
			{
				if (1 <= memberCount)
				{
					value.fromIDs = value2;
				}
				if (2 <= memberCount)
				{
					value.toIDs = value3;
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
					value.name = text;
				}
				if (6 <= memberCount)
				{
					value.fromBeginID = value6;
				}
				if (7 <= memberCount)
				{
					value.fromEndID = value7;
				}
				if (8 <= memberCount)
				{
					value.toBeginID = value8;
				}
				if (9 <= memberCount)
				{
					value.toEndID = value9;
				}
			}
			else
			{
				if (1 <= memberCount)
				{
					value.fromIDs = value2;
				}
				if (2 <= memberCount)
				{
					value.toIDs = value3;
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
					value.name = text;
				}
				if (6 <= memberCount)
				{
					value.fromBeginID = value6;
				}
				if (7 <= memberCount)
				{
					value.fromEndID = value7;
				}
				if (8 <= memberCount)
				{
					value.toBeginID = value8;
				}
				if (9 <= memberCount)
				{
					value.toEndID = value9;
				}
			}
			return;
			IL_028a:
			value.fromIDs = value2;
			value.toIDs = value3;
			value.blendCurve = value4;
			value.blendTime = value5;
			value.name = text;
			value.fromBeginID = value6;
			value.fromEndID = value7;
			value.toBeginID = value8;
			value.toEndID = value9;
		}
	}
}
