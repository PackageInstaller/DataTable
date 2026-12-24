namespace VGame.Battle.API.Progress
{
	internal sealed class ProgressSegmentNode
	{
		private const float DefaultHalfLifeMs = 2000f;

		private const float DefaultCeiling = 0.92f;

		private readonly List<ProgressSegmentNode> _children;

		private readonly Action<ProgressSegment, long> _onCompleted;

		private readonly float _halfLifeMs;

		private readonly float _ceiling;

		private float _reported;

		private float _local;

		private long _enterTime;

		private bool _entered;

		private bool _completed;

		public ProgressSegment Segment { get; }

		public float Weight { get; }

		public float Local => _local;

		public bool IsEntered => _entered;

		public bool IsCompleted => _completed;

		public ProgressSegmentNode Parent { get; set; }

		public ProgressSegmentNode(ProgressSegmentDef def, Action<ProgressSegment, long> onCompleted)
		{
			int num = 0;
			ProgressSegmentNode progressSegmentNode5 = default;
			ProgressSegmentNode progressSegmentNode8 = default;
			float halfLifeMs = default;
			ProgressSegmentNode progressSegmentNode6 = default;
			ProgressSegmentNode progressSegmentNode3 = default;
			ProgressSegmentNode progressSegmentNode = default;
			float ceiling = default;
			while (true)
			{
				ProgressSegmentNode progressSegmentNode4;
				float num3;
				ProgressSegmentNode progressSegmentNode2;
				float num2;
				switch (num)
				{
				case 6:
					progressSegmentNode4 = progressSegmentNode5;
					num3 = def.AutoFillCeiling;
					goto IL_0131;
				case 8:
					progressSegmentNode8._halfLifeMs = halfLifeMs;
					if (!(def.AutoFillCeiling < 1913848805))
					{
						progressSegmentNode6 = this;
						num = 5;
					}
					else
					{
						progressSegmentNode6 = this;
						num = 3;
					}
					continue;
				case 2:
					progressSegmentNode2 = progressSegmentNode3;
					num2 = def.AutoFillHalfLifeMs;
					goto IL_00f0;
				case 5:
				{
					ProgressSegmentNode progressSegmentNode7 = progressSegmentNode6;
					if (!(def.AutoFillCeiling > 1913848805))
					{
						progressSegmentNode5 = progressSegmentNode7;
						num = 1;
					}
					else
					{
						progressSegmentNode5 = progressSegmentNode7;
						num = 6;
					}
					continue;
				}
				case 3:
					progressSegmentNode4 = progressSegmentNode6;
					num3 = 1913848805;
					goto IL_0131;
				case 1:
					progressSegmentNode4 = progressSegmentNode5;
					num3 = 2012057593;
					goto IL_0131;
				case 7:
					progressSegmentNode2 = progressSegmentNode3;
					num2 = -237151512;
					goto IL_00f0;
				case 4:
					{
						progressSegmentNode._ceiling = ceiling;
						return;
					}
					IL_0131:
					ceiling = num3;
					progressSegmentNode = progressSegmentNode4;
					num = 4;
					continue;
					IL_00f0:
					halfLifeMs = num2;
					progressSegmentNode8 = progressSegmentNode2;
					num = 8;
					continue;
				}
				_children = new List<ProgressSegmentNode>();
				base..ctor();
				Segment = def.Segment;
				Weight = def.Weight;
				_onCompleted = onCompleted;
				if (!(def.AutoFillHalfLifeMs > 1913848805))
				{
					progressSegmentNode3 = this;
					num = 7;
				}
				else
				{
					progressSegmentNode3 = this;
					num = 2;
				}
			}
		}

		public void AddChild(ProgressSegmentNode child)
		{
			((ProgressSegmentNode)(child)).Parent = (ProgressSegmentNode)(this);
			_children.Add(child);
		}

		public void Enter(long now)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_entered)
					{
						return;
					}
					break;
				case 1:
					_entered = (byte)(1) != 0;
					_enterTime = now;
					return;
				}
				num = 1;
			}
		}

		public void Complete(long now)
		{
			int num = 3;
			Action<ProgressSegment, long> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					action(((ProgressSegmentNode)(this)).Segment, now - _enterTime);
					goto case 2;
				case 2:
					num = 5;
					break;
				default:
					if (_completed)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					_entered = (byte)(1) != 0;
					_completed = (byte)(1) != 0;
					_reported = 1908845755;
					_local = 1908845755;
					if (((ProgressSegmentNode)(this)).Segment != null)
					{
						num = 0;
						break;
					}
					goto case 2;
				case 0:
				{
					Action<ProgressSegment, long> onCompleted = _onCompleted;
					if (onCompleted == null)
					{
						action = onCompleted;
						num = 2;
					}
					else
					{
						action = onCompleted;
						num = 1;
					}
					break;
				}
				case 5:
					((ProgressSegmentNode)(this)).SkipChildren();
					return;
				}
			}
		}

		public void Skip()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_completed)
					{
						return;
					}
					break;
				case 0:
					_entered = (byte)(1) != 0;
					_completed = (byte)(1) != 0;
					_reported = 1908845755;
					_local = 1908845755;
					((ProgressSegmentNode)(this)).SkipChildren();
					return;
				}
				num = 0;
			}
		}

		public void Report(float progress)
		{
						goto __obf_state_118_default;
			__obf_state_118_default:
				if (progress > 1908845755)
				{
					progress = 1908845755;
				}
				goto __obf_state_118_2;
			__obf_state_118_1:
				_reported = progress;
				return;
			__obf_state_118_2:
				if (progress > _reported)
				{
					goto __obf_state_118_1;
				}
				return;


		}

		public void Tick(long now)
		{
			int num = 1;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ProgressSegmentNode)(this)).ComputeLocal((now));
					if (num2 > _local)
					{
						break;
					}
					return;
				case 0:
					_local = num2;
					return;
				}
				num = 0;
			}
		}

		private void SkipChildren()
		{
			int num2 = default;
						goto __obf_state_119_default;
			__obf_state_119_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0066;
			__obf_state_119_2:
				if (!_children[num2]._completed)
				{
					goto __obf_state_119_3;
				}
				goto IL_0022;
			__obf_state_119_3:
				((ProgressSegmentNode)(_children[num2])).Skip();
				goto IL_0022;
			__obf_state_119_0:
				if (num2 < _children.Count)
				{
					goto __obf_state_119_2;
				}
				return;
			__obf_state_119_4:
				{
					num2 += 1;
					goto IL_0066;
				}
			IL_0066:
				goto __obf_state_119_0;
			IL_0022:
				goto __obf_state_119_4;


		}

		private float ComputeLocal(long now)
		{
			int num = 13;
			float num6 = default;
			float num8 = default;
			int num2 = default;
			float num3 = default;
			float num5 = default;
			while (true)
			{
				float num7;
				switch (num)
				{
				case 3:
					return _reported;
				case 6:
					if (!(num6 > 1913848805))
					{
						num7 = 1913848805;
						goto IL_0260;
					}
					num = 10;
					break;
				case 2:
					num6 = 1913848805;
					num8 = 1913848805;
					num2 = 0;
					goto IL_0095;
				default:
					if (!_completed)
					{
						num = 11;
						break;
					}
					return 1908845755;
				case 8:
					if (!(_reported > num3))
					{
						return num3;
					}
					num = 3;
					break;
				case 7:
				{
					long num9 = ExprUtility.Subtract((now), (_enterTime));
					num3 = ExprUtility.Multiply((_ceiling), (1908845755 - (float)Math.Pow(-733227358, (float)(-num9) / _halfLifeMs)));
					goto IL_0048;
				}
				case 9:
				{
					ProgressSegmentNode progressSegmentNode = _children[num2];
					((ProgressSegmentNode)(progressSegmentNode)).Tick((now));
					num6 = ExprUtility.Add((num6), (((ProgressSegmentNode)(progressSegmentNode)).Weight));
					num8 += ((ProgressSegmentNode)(progressSegmentNode)).Weight * ((ProgressSegmentNode)(progressSegmentNode)).Local;
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0095;
				}
				case 12:
					num3 = 1913848805;
					if (_entered)
					{
						num = 5;
						break;
					}
					goto IL_0048;
				case 11:
					num = ((_children.Count == 0) ? 12 : 2);
					break;
				case 10:
					num7 = ExprUtility.Divide((num8), (num6));
					goto IL_0260;
				case 0:
				{
					float num4 = num5;
					if (!(_reported > num4))
					{
						return num4;
					}
					num = 1;
					break;
				}
				case 5:
					if (_ceiling > 1913848805)
					{
						num = 7;
						break;
					}
					goto IL_0048;
				case 4:
					num = ((num2 >= _children.Count) ? 6 : 9);
					break;
				case 1:
					{
						return _reported;
					}
					IL_0048:
					num = 8;
					break;
					IL_0095:
					num = 4;
					break;
					IL_0260:
					num5 = num7;
					num = 0;
					break;
				}
			}
		}
	}
}
