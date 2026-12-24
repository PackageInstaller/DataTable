namespace VGame.Battle.API.Progress
{
	public sealed class ProgressSession
	{
		private sealed class SegmentScope : IDisposable
		{
			private readonly ProgressSession _session;

			private readonly ProgressSegment _segment;

			private bool _disposed;

			public SegmentScope(ProgressSession session, ProgressSegment segment)
			{
				_session = session;
				_segment = segment;
			}

			public void Dispose()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (_disposed)
						{
							return;
						}
						break;
					case 0:
						_disposed = (byte)(1) != 0;
						((ProgressSession)(_session)).Complete((ProgressSegment)(_segment));
						return;
					}
					num = 0;
				}
			}
		}

		public const int TickIntervalMs = 100;

		private const float PublishThreshold = 0.002f;

		private readonly Dictionary<ProgressSegment, ProgressSegmentNode> _nodes = new Dictionary<ProgressSegment, ProgressSegmentNode>();

		private readonly List<ProgressSegment> _stack = new List<ProgressSegment>();

		private readonly List<(ProgressSegment Segment, long Elapsed)> _samples = new List<(ProgressSegment, long)>();

		private readonly Action<float> _publish;

		private readonly Action<ProgressSegment> _onEntered;

		private readonly Action<ProgressSegment, bool> _onLeft;

		private readonly Action<ProgressSegment, long> _onCompleted;

		private ProgressSegmentNode _root;

		private long _lastTick;

		private float _published;

		private bool _closed;

		public float Value { get; private set; }

		public ProgressSegment CurrentSegment { get; private set; }

		internal ProgressSession(ProgressSegmentDef[] defs, Action<float> publish, Action<ProgressSegment> onEntered, Action<ProgressSegment, bool> onLeft, Action<ProgressSegment, long> onCompleted)
		{
			_publish = publish;
			_onEntered = onEntered;
			_onLeft = onLeft;
			_onCompleted = onCompleted;
			_lastTick = TimeHelper.ClientFrameTime();
			((ProgressSession)(this)).Build((defs));
		}

		public bool HasPrefix(string prefix)
		{
			int num = 0;
			string name = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!string.IsNullOrEmpty(prefix)) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
				{
					Dictionary<ProgressSegment, ProgressSegmentNode>.Enumerator enumerator = _nodes.GetEnumerator();
					try
					{
						while (true)
						{
							IL_007e:
							num = 3;
							while (true)
							{
								switch (num)
								{
								default:
									name = enumerator.Current.Key.Name;
									if (name != null)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									if (name.StartsWith(prefix, (StringComparison)(4)))
									{
										num = 0;
										continue;
									}
									break;
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0065;
									}
									num = 2;
									continue;
								case 0:
									return (byte)(1) != 0;
								}
								goto IL_007e;
								continue;
								end_IL_0065:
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
				}
			}
		}

		public void CopyActive(List<ProgressSegment> dest)
		{
			switch (0)
			{
			default:
			{
				dest.Clear();
				Dictionary<ProgressSegment, ProgressSegmentNode>.Enumerator enumerator = _nodes.GetEnumerator();
				try
				{
					KeyValuePair<ProgressSegment, ProgressSegmentNode> current = default;
					ProgressSegmentNode value = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 4:
								dest.Add(current.Key);
								break;
							case 0:
								if (!((ProgressSegmentNode)(value)).IsCompleted)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								if (current.Key != null)
								{
									num = 4;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								value = current.Value;
								if (((ProgressSegmentNode)(value)).IsEntered)
								{
									num = 0;
									continue;
								}
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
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
		}

		internal void Tick(long now)
		{
						goto __obf_state_120_default;
			__obf_state_120_0:
				if (now - _lastTick < ExprUtility.Add((-2060908889), (2060908989)))
				{
					return;
				}
				goto __obf_state_120_2;
			__obf_state_120_default:
				if (_root != null)
				{
					goto __obf_state_120_0;
				}
				return;
			__obf_state_120_2:
				_lastTick = now;
				((ProgressSegmentNode)(_root)).Tick((now));
				((ProgressSession)(this)).Value = (((ProgressSegmentNode)(_root)).Local);
				((ProgressSession)(this)).Publish((((byte)(0))) != 0);
				return;


		}

		internal unsafe void Enter(ProgressSegment segment)
		{
			int num = 4;
			ProgressSegmentNode progressSegmentNode = default;
			Action<ProgressSegment> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				default:
					if (!((ProgressSession)(this)).TryGetNode((ProgressSegment)(segment), out *(ProgressSegmentNode*)((UIntPtr)(&progressSegmentNode))))
					{
						return;
					}
					num = 3;
					break;
				case 5:
					((ProgressSession)(this)).CurrentSegment = (ProgressSegment)(segment);
					return;
				case 3:
					num = ((!((ProgressSegmentNode)(progressSegmentNode)).IsEntered) ? 0 : 5);
					break;
				case 0:
				{
					long num2 = TimeHelper.ClientFrameTime();
					ProgressSession.EnterAncestors((ProgressSegmentNode)(progressSegmentNode), (num2));
					((ProgressSegmentNode)(progressSegmentNode)).Enter((num2));
					_stack.Add(segment);
					((ProgressSession)(this)).CurrentSegment = (ProgressSegment)(segment);
					Action<ProgressSegment> onEntered = _onEntered;
					if (onEntered == null)
					{
						action = onEntered;
						num = 1;
					}
					else
					{
						action = onEntered;
						num = 2;
					}
					break;
				}
				case 2:
					action(segment);
					return;
				}
			}
		}

		internal unsafe void Complete(ProgressSegment segment)
		{
			int num = 0;
			ProgressSegmentNode progressSegmentNode = default;
			Action<ProgressSegment, bool> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ProgressSession)(this)).TryGetNode((ProgressSegment)(segment), out *(ProgressSegmentNode*)((UIntPtr)(&progressSegmentNode))))
					{
						num = 3;
						break;
					}
					return;
				case 2:
					return;
				case 3:
				{
					((ProgressSegmentNode)(progressSegmentNode)).Complete((TimeHelper.ClientFrameTime()));
					((ProgressSession)(this)).Leave((ProgressSegment)(segment));
					Action<ProgressSegment, bool> onLeft = _onLeft;
					if (onLeft == null)
					{
						action = onLeft;
						num = 2;
					}
					else
					{
						action = onLeft;
						num = 1;
					}
					break;
				}
				case 1:
					action(segment, (byte)(0) != 0);
					return;
				}
			}
		}

		internal unsafe void Skip(ProgressSegment segment)
		{
			int num = 3;
			ProgressSegmentNode progressSegmentNode = default;
			Action<ProgressSegment, bool> action = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!((ProgressSegmentNode)(progressSegmentNode)).IsEntered)
					{
						num = 1;
						break;
					}
					goto IL_002f;
				case 1:
					((ProgressSession)(this)).Enter((ProgressSegment)(segment));
					goto IL_002f;
				default:
					if (((ProgressSession)(this)).TryGetNode((ProgressSegment)(segment), out *(ProgressSegmentNode*)((UIntPtr)(&progressSegmentNode))))
					{
						num = 5;
						break;
					}
					return;
				case 0:
					return;
				case 4:
				{
					((ProgressSegmentNode)(progressSegmentNode)).Skip();
					((ProgressSession)(this)).Leave((ProgressSegment)(segment));
					Action<ProgressSegment, bool> onLeft = _onLeft;
					if (onLeft == null)
					{
						action = onLeft;
						num = 0;
					}
					else
					{
						action = onLeft;
						num = 2;
					}
					break;
				}
				case 2:
					{
						action(segment, (byte)(1) != 0);
						return;
					}
					IL_002f:
					num = 4;
					break;
				}
			}
		}

		private void Leave(ProgressSegment segment)
		{
			int num = 8;
			ProgressSession progressSession2 = default;
			int num2 = default;
			ProgressSession progressSession = default;
			object obj = default;
			while (true)
			{
				ProgressSession progressSession3;
				object obj2;
				switch (num)
				{
				case 6:
					progressSession3 = progressSession2;
					obj2 = null;
					goto IL_0136;
				case 7:
					if (_stack.Count <= 0)
					{
						progressSession2 = this;
						num = 6;
					}
					else
					{
						progressSession2 = this;
						num = 0;
					}
					break;
				case 5:
					num2 -= 1;
					goto IL_0075;
				case 0:
				{
					progressSession3 = progressSession2;
					List<ProgressSegment> stack = _stack;
					obj2 = stack[ExprUtility.Subtract((stack.Count), (1))];
					goto IL_0136;
				}
				case 2:
					if (num2 < 0)
					{
						goto IL_007d;
					}
					num = 4;
					break;
				default:
					num2 = _stack.Count - (1);
					goto IL_0075;
				case 4:
					num = ((_stack[num2] != segment) ? 5 : 1);
					break;
				case 1:
					_stack.RemoveAt(num2);
					goto IL_007d;
				case 3:
					{
						((ProgressSession)(progressSession)).CurrentSegment = (ProgressSegment)(obj);
						return;
					}
					IL_007d:
					num = 7;
					break;
					IL_0136:
					obj = obj2;
					progressSession = progressSession3;
					num = 3;
					break;
					IL_0075:
					num = 2;
					break;
				}
			}
		}

		internal void Report(ProgressSegment segment, float progress)
		{
			if (segment == null)
			{
				return;
			}
			int num = 1;
			ProgressSegmentNode value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_nodes.TryGetValue(segment, out value))
					{
						break;
					}
					return;
				case 0:
					((ProgressSegmentNode)(value)).Report((progress));
					return;
				}
				num = 0;
			}
		}

		internal IDisposable Scope(ProgressSegment segment)
		{
			((ProgressSession)(this)).Enter((ProgressSegment)(segment));
			return new SegmentScope(this, segment);
		}

		internal void Finish()
		{
			int num = 8;
			int num4 = default;
			long num2 = default;
			int num3 = default;
			Action<ProgressSegment, long> action = default;
			ProgressSegmentNode value = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num4 < 0) ? 3 : 10);
					break;
				case 3:
					_stack.Clear();
					((ProgressSession)(this)).CurrentSegment = (ProgressSegment)(null);
					((ProgressSegmentNode)(_root)).Complete((num2));
					((ProgressSession)(this)).Value = (1908845755);
					((ProgressSession)(this)).Publish((((byte)(1))) != 0);
					((ProgressSession)(this)).Close();
					num3 = 0;
					goto IL_0114;
				default:
					if (_closed)
					{
						return;
					}
					num = 9;
					break;
				case 11:
				{
					Action<ProgressSegment, long> onCompleted = _onCompleted;
					if (onCompleted == null)
					{
						action = onCompleted;
						num = 0;
					}
					else
					{
						action = onCompleted;
						num = 2;
					}
					break;
				}
				case 7:
					num4 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_013a;
				case 10:
					if (_nodes.TryGetValue(_stack[num4], out value))
					{
						num = 12;
						break;
					}
					goto IL_00f7;
				case 5:
					num = ((num3 >= _samples.Count) ? 6 : 11);
					break;
				case 0:
					num = 1;
					break;
				case 2:
					action(_samples[num3].Segment, _samples[num3].Elapsed);
					goto case 0;
				case 9:
					num2 = TimeHelper.ClientFrameTime();
					num4 = _stack.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_013a;
				case 1:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0114;
				case 12:
					((ProgressSegmentNode)(value)).Complete((num2));
					goto IL_00f7;
				case 6:
					{
						_samples.Clear();
						return;
					}
					IL_0114:
					num = 5;
					break;
					IL_00f7:
					num = 7;
					break;
					IL_013a:
					num = 4;
					break;
				}
			}
		}

		internal void Abort()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_closed)
					{
						return;
					}
					break;
				case 0:
					((ProgressSession)(this)).Close();
					_samples.Clear();
					return;
				}
				num = 0;
			}
		}

		private void Close()
		{
			_closed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			_root = null;
		}

		private void Record(ProgressSegment segment, long elapsed)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_closed)
					{
						break;
					}
					return;
				case 1:
					_samples.Add((segment, elapsed));
					return;
				}
				num = 1;
			}
		}

		private void Publish(bool force)
		{
			int num;
			if (!force)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			num = 3;
			goto IL_0008;
			IL_0008:
			Action<float> action = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return;
				case 2:
					if (((ProgressSession)(this)).Value - _published < 881761525)
					{
						return;
					}
					break;
				case 3:
				{
					_published = ((ProgressSession)(this)).Value;
					Action<float> publish = _publish;
					if (publish == null)
					{
						action = publish;
						num = 4;
					}
					else
					{
						action = publish;
						num = 1;
					}
					continue;
				}
				default:
					if (((ProgressSession)(this)).Value < 1908845755)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					action(((ProgressSession)(this)).Value);
					return;
				}
				break;
			}
			goto IL_0024;
		}

		private void Build(ProgressSegmentDef[] defs)
		{
			int num = 13;
			ProgressSegmentNode progressSegmentNode = default;
			ProgressSegmentNode value = default;
			int num2 = default;
			ProgressSegmentNode value2 = default;
			ProgressSegment segment = default;
			int num3 = default;
			ProgressSegment segment2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((ProgressSegmentNode)(progressSegmentNode)).AddChild((ProgressSegmentNode)(value));
					goto IL_02ac;
				case 17:
					num2 = 0;
					goto IL_00e0;
				case 9:
					num = ((!_nodes.TryGetValue(defs[num2].Parent, out value2)) ? 6 : 3);
					break;
				case 3:
					progressSegmentNode = value2;
					goto IL_00c6;
				case 11:
					segment = defs[num3].Segment;
					if (segment != null)
					{
						num = 16;
						break;
					}
					goto IL_0083;
				default:
					_root = new ProgressSegmentNode(default, Record);
					if (defs != null)
					{
						num = 7;
						break;
					}
					return;
				case 16:
					num = (_nodes.ContainsKey(segment) ? 2 : 10);
					break;
				case 8:
					if (num2 < defs.Length)
					{
						num = 15;
						break;
					}
					return;
				case 12:
					num3 += 1;
					goto IL_0068;
				case 18:
					num3 = 0;
					goto IL_0068;
				case 14:
					progressSegmentNode = _root;
					if (defs[num2].Parent != null)
					{
						num = 9;
						break;
					}
					goto IL_00c6;
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00e0;
				case 1:
					num = ((num3 < defs.Length) ? 11 : 17);
					break;
				case 15:
					segment2 = defs[num2].Segment;
					if (segment2 != null)
					{
						num = 0;
						break;
					}
					goto IL_02ac;
				case 10:
					_nodes[segment] = new ProgressSegmentNode(defs[num3], Record);
					goto IL_0083;
				case 0:
					if (_nodes.TryGetValue(segment2, out value))
					{
						num = 14;
						break;
					}
					goto IL_02ac;
				case 6:
					Log.LogError((string)("[Progress] 进度段 {0} 的父节点 {1} 未登记，已挂到隐式根"), (ProgressSegment)(segment2), (ProgressSegment)(defs[num2].Parent));
					goto IL_00c6;
				case 7:
					if (defs.Length == 0)
					{
						return;
					}
					num = 18;
					break;
				case 2:
					{
						Log.LogError((string)("[Progress] 进度段 {0} 重复声明，已忽略后一项"), (ProgressSegment)(segment));
						goto IL_0083;
					}
					IL_00e0:
					num = 8;
					break;
					IL_0083:
					num = 12;
					break;
					IL_00c6:
					num = 5;
					break;
					IL_0068:
					num = 1;
					break;
					IL_02ac:
					num = 4;
					break;
				}
			}
		}

		private static void EnterAncestors(ProgressSegmentNode node, long now)
		{
			int num = 2;
			ProgressSegmentNode progressSegmentNode = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((ProgressSegmentNode)(progressSegmentNode)).IsEntered)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					ProgressSession.EnterAncestors((ProgressSegmentNode)(progressSegmentNode), (now));
					((ProgressSegmentNode)(progressSegmentNode)).Enter((now));
					return;
				}
				progressSegmentNode = ((ProgressSegmentNode)(node)).Parent;
				if (progressSegmentNode == null)
				{
					return;
				}
				num = 0;
			}
		}

		private bool TryGetNode(ProgressSegment segment, out ProgressSegmentNode node)
		{
			int num;
			if (segment != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 1:
					Log.LogInfo((string)("[Progress] 进度段 {0} 未登记在当前区间树中"), (ProgressSegment)(segment));
					node = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				if (!_nodes.TryGetValue(segment, out node))
				{
					break;
				}
				num = 2;
			}
			goto IL_0049;
		}
	}
}
