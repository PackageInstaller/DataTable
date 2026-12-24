namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Serializable]
	[fsForward("_targetNodeUID")]
	[fsAutoInstance(true)]
	[MemoryPackable(GenerateType.Object)]
	public class NodeReference<T> : INodeReference, IMemoryPackable<NodeReference<T>>, IMemoryPackFormatterRegister where T : Node
	{
		[Preserve]
		private sealed class NodeReferenceFormatter : MemoryPackFormatter<NodeReference<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NodeReference<T> value)
			{
				NodeReference<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref NodeReference<T> value)
			{
				NodeReference<T>.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_targetNodeUID")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal string _targetNodeUID;

		[NonSerialized]
		private WeakReference<T> _targetNodeRef;

		Type INodeReference.type => typeof(T);

		Node INodeReference.Get(Graph graph)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((115189960));
			}
			return Get(graph);
		}

		void INodeReference.Set(Node target)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Xor((-459767703), (-251464641))));
			}
			Set(target as T);
		}

		[MemoryPackConstructor]
		public NodeReference()
		{
		}

		public NodeReference(T target)
		{
			Set(target);
		}

		public T Get(Graph graph)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((335396616));
			}
			T target;
			if (_targetNodeRef == null)
			{
				target = graph.GetAllNodesOfType<T>().FirstOrDefault((T x) =>
				{
					if (TraceRt.On)
					{
						TraceRt.E0((448643506));
					}
					return ((Node)(x)).UID == _targetNodeUID;
				});
				WeakReference<T> weakReference = new WeakReference<T>(target);
				if (TraceRt.On)
				{
					TraceRt.WO((weakReference), (450947534));
				}
				_targetNodeRef = weakReference;
			}
			_targetNodeRef.TryGetTarget(out target);
			return target;
		}

		public void Set(T target)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((319803362));
			}
			if (_targetNodeRef == null)
			{
				WeakReference<T> weakReference = new WeakReference<T>(target);
				if (TraceRt.On)
				{
					TraceRt.WO((weakReference), (71501931));
				}
				_targetNodeRef = weakReference;
			}
			_targetNodeRef.SetTarget(target);
			string obj = ((target != null) ? ((Node)(target)).UID : null);
			if (TraceRt.On)
			{
				TraceRt.WO((obj), (246128446));
			}
			_targetNodeUID = obj;
		}

		static NodeReference()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<NodeReference<T>>())
			{
				MemoryPackFormatterProvider.Register(new NodeReferenceFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<NodeReference<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<NodeReference<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NodeReference<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._targetNodeUID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref NodeReference<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2097817526), (-2097817525)) : ExprUtility.Xor((-2097817526), (-2097817525)));
			string targetNodeUID;
			if (b == b2)
			{
				if (value != null)
				{
					targetNodeUID = value._targetNodeUID;
					targetNodeUID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_00ed;
				}
				targetNodeUID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
			}
			else
			{
				if (b > b2)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(NodeReference<T>)), ((b2)), ((b)));
					return;
				}
				targetNodeUID = ((value != null) ? value._targetNodeUID : null);
				if (b != 0)
				{
					if (!MemoryPackSerializer.release)
					{
						targetNodeUID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
						}
					}
					else
					{
						targetNodeUID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						ExprUtility.Xor((-2097817526), (-2097817525));
					}
				}
				if (value != null)
				{
					goto IL_00ed;
				}
			}
			value = new NodeReference<T>();
			if (!MemoryPackSerializer.release)
			{
				if ((1) <= b)
				{
					value._targetNodeUID = targetNodeUID;
				}
			}
			else if ((1) <= b)
			{
				value._targetNodeUID = targetNodeUID;
			}
			return;
			IL_00ed:
			value._targetNodeUID = targetNodeUID;
		}
	}
}
