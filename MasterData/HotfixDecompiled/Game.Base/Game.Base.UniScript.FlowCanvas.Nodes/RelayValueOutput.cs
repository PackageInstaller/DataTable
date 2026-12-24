namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[MemoryPackable(GenerateType.Object)]
	public class RelayValueOutput<T> : RelayValueOutputBase, IMemoryPackable<RelayValueOutput<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class RelayValueOutputFormatter : MemoryPackFormatter<RelayValueOutput<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RelayValueOutput<T> value)
			{
				RelayValueOutput<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref RelayValueOutput<T> value)
			{
				RelayValueOutput<T>.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_sourceInputUID")]
		[MemoryPackOrder(0)]
		private string _sourceInputUID;

		private WeakReference<RelayValueInputBase> _sourceInputRef;

		private string sourceInputUID
		{
			get
			{
				return _sourceInputUID;
			}
			set
			{
				if (TraceRt.On)
				{
					TraceRt.E0((ExprUtility.Multiply((1920118823), (-1787501444))));
				}
				if (TraceRt.On)
				{
					TraceRt.WO((value), (63224946));
				}
				_sourceInputUID = value;
			}
		}

		private RelayValueInput<T> sourceInput
		{
			get
			{
				RelayValueInputBase target;
				if (_sourceInputRef == null)
				{
					target = ((Node)(this)).graph.GetAllNodesOfType<RelayValueInput<T>>().FirstOrDefault((RelayValueInput<T> i) =>
					{
						if (TraceRt.On)
						{
							TraceRt.E0((421259301));
						}
						return ((Node)(i)).UID == sourceInputUID;
					});
					WeakReference<RelayValueInputBase> weakReference = new WeakReference<RelayValueInputBase>(target);
					if (TraceRt.On)
					{
						TraceRt.WO((weakReference), (ExprUtility.Xor((-1313899812), (-1319837185))));
					}
					_sourceInputRef = weakReference;
				}
				_sourceInputRef.TryGetTarget(out target);
				return target as RelayValueInput<T>;
			}
		}

		public override string name => ZString.Format((string)("{0}"), (string)((sourceInput != null) ? sourceInput.ToString() : "@ NONE"));

		public override void SetSource(RelayValueInputBase source)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((67321693));
			}
			string obj = ((source != null) ? ((Node)(source)).UID : null);
			if (TraceRt.On)
			{
				TraceRt.WO((obj), (475958157));
			}
			_sourceInputUID = obj;
			WeakReference<RelayValueInputBase> weakReference = new WeakReference<RelayValueInputBase>(source);
			if (TraceRt.On)
			{
				TraceRt.WO((weakReference), (423246303));
			}
			_sourceInputRef = weakReference;
			((FlowNode)(this)).GatherPorts();
		}

		protected override void RegisterPorts()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((272689981));
			}
			AddValueOutput("Value", () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((382531054));
				}
				if (sourceInput == null)
				{
					return default;
				}
				return (!sourceInput.cached) ? sourceInput.port.value : sourceInput.cachedValue;
			});
		}

		static RelayValueOutput()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<RelayValueOutput<T>>())
			{
				MemoryPackFormatterProvider.Register(new RelayValueOutputFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<RelayValueOutput<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<RelayValueOutput<T>>());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
			{
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RelayValueOutput<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteString(value._sourceInputUID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref RelayValueOutput<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? 7 : 7);
			int iD = default;
			Dictionary<string, object> inputPortValues;
			string uID;
			string text;
			string grouptag;
			string text2;
			string text3;
			if (b == b2)
			{
				if (value != null)
				{
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value._sourceInputUID;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_030f;
				}
				uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
				inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
				text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
			}
			else
			{
				if (b > b2)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(RelayValueOutput<T>)), ((b2)), ((b)));
					return;
				}
				if (value == null)
				{
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					text3 = null;
				}
				else
				{
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value._sourceInputUID;
				}
				if (b != 0)
				{
					if (!MemoryPackSerializer.release)
					{
						uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
							if (b != 2)
							{
								grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
								if (b != 3)
								{
									text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
									if (b != 4)
									{
										((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
										if (b != 5)
										{
											((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
											if (b != 6)
											{
												text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
												if (b != 7)
												{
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
						uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
							if (b != 2)
							{
								grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
								if (b != 3)
								{
									text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
									if (b != 4)
									{
										((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
										if (b != 5)
										{
											((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
											if (b != 6)
											{
												text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
												_ = 7;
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
					goto IL_030f;
				}
			}
			value = new RelayValueOutput<T>();
			if (!MemoryPackSerializer.release)
			{
				if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
				{
					value._UID = uID;
				}
				if (2 <= b)
				{
					value._name = text;
				}
				if (3 <= b)
				{
					value._grouptag = grouptag;
				}
				if (4 <= b)
				{
					value._tag = text2;
				}
				if (5 <= b)
				{
					value._ID = iD;
				}
				if (6 <= b)
				{
					value._inputPortValues = inputPortValues;
				}
				if (7 <= b)
				{
					value._sourceInputUID = text3;
				}
			}
			else
			{
				if ((1) <= b)
				{
					value._UID = uID;
				}
				if (2 <= b)
				{
					value._name = text;
				}
				if (3 <= b)
				{
					value._grouptag = grouptag;
				}
				if (4 <= b)
				{
					value._tag = text2;
				}
				if (5 <= b)
				{
					value._ID = iD;
				}
				if (6 <= b)
				{
					value._inputPortValues = inputPortValues;
				}
				if (7 <= b)
				{
					value._sourceInputUID = text3;
				}
			}
			return;
			IL_030f:
			value._UID = uID;
			value._name = text;
			value._grouptag = grouptag;
			value._tag = text2;
			value._ID = iD;
			value._inputPortValues = inputPortValues;
			value._sourceInputUID = text3;
		}
	}
}
