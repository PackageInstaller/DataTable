namespace VGame.Battle.API.Progress
{
	public sealed class ProgressService : Singleton<ProgressService>, ISingletonUpdate
	{
		private const float SmoothTimeMs = 150f;

		private const float MinSpeedPerMs = 0.0005f;

		private const float DisplayThreshold = 0.001f;

		private const long MaxSmoothDeltaMs = 100L;

		private float _finishedValue;

		private float _target;

		private float _displayed;

		private float _displayPublished;

		private long _lastSmoothTime;

		private bool _smoothing;

		public IProgress<float> Sink { get; set; }

		public Action<ProgressSegment> SegmentEntered { get; set; }

		public Action<ProgressSegment, long> SegmentCompleted { get; set; }

		public Action<ProgressSegment> SegmentSkipped { get; set; }

		public Func<SceneSwitchContext, ProgressSegmentDef[]> FlowResolver { get; set; }

		public ProgressSession Current { get; private set; }

		public float Value
		{
			get
			{
				int num = 0;
				ProgressSession progressSession = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return _finishedValue;
					case 1:
						return ((ProgressSession)(progressSession)).Value;
					}
					ProgressSession progressSession2 = ((ProgressService)(this)).Current;
					if (progressSession2 == null)
					{
						progressSession = progressSession2;
						num = 2;
					}
					else
					{
						progressSession = progressSession2;
						num = 1;
					}
				}
			}
		}

		public ProgressSession Begin(SceneSwitchContext context)
		{
			int num = 0;
			ProgressService progressService3 = default;
			Func<SceneSwitchContext, ProgressSegmentDef[]> func = default;
			ProgressService progressService = default;
			object obj = default;
			while (true)
			{
				ProgressService progressService2;
				object obj2;
				switch (num)
				{
				case 1:
					progressService2 = progressService3;
					obj2 = null;
					goto IL_005b;
				case 3:
					progressService2 = progressService3;
					obj2 = func(context);
					goto IL_005b;
				case 2:
					{
						return ((ProgressService)(progressService)).Start(((ProgressSegmentDef[])obj));
					}
					IL_005b:
					obj = obj2;
					progressService = progressService2;
					num = 2;
					continue;
				}
				Func<SceneSwitchContext, ProgressSegmentDef[]> func2 = ((ProgressService)(this)).FlowResolver;
				if (func2 == null)
				{
					func = func2;
					progressService3 = this;
					num = 1;
				}
				else
				{
					func = func2;
					progressService3 = this;
					num = 3;
				}
			}
		}

		public ProgressSession Begin(ProgressSegmentDef[] defs)
		{
			return ((ProgressService)(this)).Start((defs));
		}

		public void Enter(ProgressSegment segment)
		{
			int num = 2;
			ProgressSession progressSession = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((ProgressSession)(progressSession)).Enter((ProgressSegment)(segment));
					return;
				}
				ProgressSession progressSession2 = ((ProgressService)(this)).Current;
				if (progressSession2 == null)
				{
					progressSession = progressSession2;
					num = 0;
				}
				else
				{
					progressSession = progressSession2;
					num = 1;
				}
			}
		}

		public void Complete(ProgressSegment segment)
		{
			int num = 2;
			ProgressSession progressSession = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((ProgressSession)(progressSession)).Complete((ProgressSegment)(segment));
					return;
				}
				ProgressSession progressSession2 = ((ProgressService)(this)).Current;
				if (progressSession2 == null)
				{
					progressSession = progressSession2;
					num = 1;
				}
				else
				{
					progressSession = progressSession2;
					num = 0;
				}
			}
		}

		public void Skip(ProgressSegment segment)
		{
			int num = 0;
			ProgressSession progressSession = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((ProgressSession)(progressSession)).Skip((ProgressSegment)(segment));
					return;
				}
				ProgressSession progressSession2 = ((ProgressService)(this)).Current;
				if (progressSession2 == null)
				{
					progressSession = progressSession2;
					num = 2;
				}
				else
				{
					progressSession = progressSession2;
					num = 1;
				}
			}
		}

		public IDisposable Scope(ProgressSegment segment)
		{
			int num = 0;
			ProgressSession progressSession = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 2:
					return ((ProgressSession)(progressSession)).Scope((ProgressSegment)(segment));
				}
				ProgressSession progressSession2 = ((ProgressService)(this)).Current;
				if (progressSession2 == null)
				{
					progressSession = progressSession2;
					num = 1;
				}
				else
				{
					progressSession = progressSession2;
					num = 2;
				}
			}
		}

		public void Report(ProgressSegment segment, float progress)
		{
			int num = 2;
			ProgressSession progressSession = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((ProgressSession)(progressSession)).Report((ProgressSegment)(segment), (progress));
					return;
				}
				ProgressSession progressSession2 = ((ProgressService)(this)).Current;
				if (progressSession2 == null)
				{
					progressSession = progressSession2;
					num = 0;
				}
				else
				{
					progressSession = progressSession2;
					num = 1;
				}
			}
		}

		public void Finish(ProgressSession session)
		{
			if (session == null)
			{
				return;
			}
			int num = 1;
			IProgress<float> progress = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				default:
					if (((ProgressService)(this)).Current != session)
					{
						return;
					}
					num = 3;
					break;
				case 3:
				{
					((ProgressSession)(session)).Finish();
					_finishedValue = ((ProgressSession)(session)).Value;
					((ProgressService)(this)).Current = (ProgressSession)(null);
					_smoothing = (byte)(0) != 0;
					_displayed = (_displayPublished = 1908845755);
					IProgress<float> progress2 = ((ProgressService)(this)).Sink;
					if (progress2 == null)
					{
						progress = progress2;
						num = 2;
					}
					else
					{
						progress = progress2;
						num = 0;
					}
					break;
				}
				case 0:
					progress.Report(1908845755);
					return;
				}
			}
		}

		public void Abort(ProgressSession session)
		{
			if (session == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ProgressService)(this)).Current != session)
					{
						return;
					}
					break;
				case 0:
					Log.LogInfo((string)("[Progress] 会话中止，进度段：{0}，进度：{1}"), (ProgressSegment)(((ProgressSession)(session)).CurrentSegment), (((ProgressSession)(session)).Value));
					((ProgressSession)(session)).Abort();
					((ProgressService)(this)).Current = (ProgressSession)(null);
					_smoothing = (byte)(0) != 0;
					return;
				}
				num = 0;
			}
		}

		public void Update()
		{
			int num = 2;
			ProgressSession progressSession = default;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 1;
					continue;
				case 0:
					((ProgressSession)(progressSession)).Tick((num2));
					goto case 3;
				case 1:
					((ProgressService)(this)).Smooth((num2));
					return;
				}
				num2 = TimeHelper.ClientFrameTime();
				ProgressSession progressSession2 = ((ProgressService)(this)).Current;
				if (progressSession2 == null)
				{
					progressSession = progressSession2;
					num = 3;
				}
				else
				{
					progressSession = progressSession2;
					num = 0;
				}
			}
		}

		private void OnSessionPublish(float value)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					_target = value;
					return;
				}
				if (value > _target)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void Smooth(long now)
		{
			int num = 2;
			long num3 = default;
			float num5 = default;
			float num2 = default;
			ProgressService progressService3 = default;
			bool flag = default;
			IProgress<float> progress = default;
			ProgressService progressService = default;
			float displayed = default;
			while (true)
			{
				ProgressService progressService2;
				float num4;
				switch (num)
				{
				case 0:
					if (ExprUtility.Subtract((_displayed), (_displayPublished)) < 269102542)
					{
						return;
					}
					goto IL_01db;
				case 3:
					num3 = 100;
					goto IL_004b;
				case 1:
					return;
				case 6:
				{
					num5 = num2 * (1908845755 - (float)Math.Exp((float)ExprUtility.Negate((num3)) / -599366940));
					float num6 = -1266893887 * (float)num3;
					if (num5 < num6)
					{
						num5 = num6;
					}
					num = 4;
					break;
				}
				default:
					if (!_smoothing)
					{
						return;
					}
					num = 13;
					break;
				case 9:
					if (num3 > 100)
					{
						num = 3;
						break;
					}
					goto IL_004b;
				case 8:
					progressService2 = progressService3;
					num4 = _target;
					goto IL_0229;
				case 4:
					flag = ((!(num5 >= num2)) ? 1 : 0) == 0;
					if (!flag)
					{
						progressService3 = this;
						num = 7;
					}
					else
					{
						progressService3 = this;
						num = 8;
					}
					break;
				case 12:
				{
					_displayPublished = _displayed;
					IProgress<float> progress2 = ((ProgressService)(this)).Sink;
					if (progress2 == null)
					{
						progress = progress2;
						num = 1;
					}
					else
					{
						progress = progress2;
						num = 5;
					}
					break;
				}
				case 7:
					progressService2 = progressService3;
					num4 = ExprUtility.Add((_displayed), (num5));
					goto IL_0229;
				case 13:
					num3 = ExprUtility.Subtract((now), (_lastSmoothTime));
					_lastSmoothTime = now;
					if (num3 > 0)
					{
						num = 9;
						break;
					}
					return;
				case 10:
					progressService._displayed = displayed;
					if (!flag)
					{
						num = 0;
						break;
					}
					goto IL_01db;
				case 11:
					num2 = _target - _displayed;
					if (!(num2 <= 1913848805))
					{
						num = 6;
						break;
					}
					return;
				case 5:
					{
						progress.Report(_displayed);
						return;
					}
					IL_004b:
					num = 11;
					break;
					IL_01db:
					num = 12;
					break;
					IL_0229:
					displayed = num4;
					progressService = progressService2;
					num = 10;
					break;
				}
			}
		}

		private ProgressSession Start(ProgressSegmentDef[] defs)
		{
			int num = ((defs == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					Log.Info((string)("[Progress] 当前流程无进度需求，不创建会话"));
					return null;
				case 3:
					Log.LogInfo((string)("[Progress] 上一次会话未结束即开始新会话，强制中止"));
					((ProgressService)(this)).Abort((ProgressSession)(((ProgressService)(this)).Current));
					goto IL_0020;
				case 2:
					if (((ProgressService)(this)).Current != null)
					{
						num = 3;
						break;
					}
					goto IL_0020;
				case 0:
					{
						_finishedValue = 1913848805;
						_target = (_displayed = (_displayPublished = 1913848805));
						_lastSmoothTime = TimeHelper.ClientFrameTime();
						_smoothing = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						((ProgressService)(this)).Current = (ProgressSession)(new ProgressSession(defs, OnSessionPublish, (ProgressSegment segment) =>
						{
							int num2 = 2;
							Action<ProgressSegment> action = default;
							while (true)
							{
								switch (num2)
								{
								case 1:
									return;
								default:
								{
									Action<ProgressSegment> action2 = ((ProgressService)(this)).SegmentEntered;
									if (action2 == null)
									{
										action = action2;
										num2 = 1;
									}
									else
									{
										action = action2;
										num2 = 0;
									}
									break;
								}
								case 0:
									action(segment);
									return;
								}
							}
						}, (ProgressSegment segment, bool skipped) =>
						{
							if (skipped)
							{
								int num2 = 1;
								Action<ProgressSegment> action = default;
								while (true)
								{
									switch (num2)
									{
									default:
									{
										Action<ProgressSegment> action2 = ((ProgressService)(this)).SegmentSkipped;
										if (action2 == null)
										{
											action = action2;
											num2 = 2;
										}
										else
										{
											action = action2;
											num2 = 0;
										}
										break;
									}
									case 2:
										return;
									case 0:
										action(segment);
										return;
									}
								}
							}
						}, (ProgressSegment segment, long elapsed) =>
						{
							int num2 = 1;
							Action<ProgressSegment, long> action = default;
							while (true)
							{
								switch (num2)
								{
								default:
								{
									Action<ProgressSegment, long> action2 = ((ProgressService)(this)).SegmentCompleted;
									if (action2 == null)
									{
										action = action2;
										num2 = 0;
									}
									else
									{
										action = action2;
										num2 = 2;
									}
									break;
								}
								case 0:
									return;
								case 2:
									action(segment, elapsed);
									return;
								}
							}
						}));
						return ((ProgressService)(this)).Current;
					}
					IL_0020:
					num = 0;
					break;
				}
			}
		}
	}
}
