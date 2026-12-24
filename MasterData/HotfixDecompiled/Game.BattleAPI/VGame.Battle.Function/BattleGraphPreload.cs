namespace VGame.Battle.Function
{
	internal sealed class BattleGraphPreload
	{
		private readonly List<PreloadSkillJob> _skills = new List<PreloadSkillJob>();

		private readonly List<PreloadFSMJob> _fsms = new List<PreloadFSMJob>();

		private readonly Dictionary<string, PreloadSkillJob> _skillByPath = new Dictionary<string, PreloadSkillJob>();

		private readonly Dictionary<string, PreloadFSMJob> _fsmByPath = new Dictionary<string, PreloadFSMJob>();

		private readonly object _gate = new object();

		public readonly Action<string> OnSkillLoaded;

		public readonly Action<string> OnFsmLoaded;

		public BattleGraphPreload()
		{
			OnSkillLoaded = StartSkill;
			OnFsmLoaded = StartFsm;
		}

		public void WantSkill(ALoader loader, string path)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(path))
					{
						return;
					}
					num = 2;
					break;
				case 2:
					if (BattleGraphPreload.IsCachedIn((ALoader)(loader), (string)(path)))
					{
						return;
					}
					num = 1;
					break;
				case 1:
				{
					object gate = _gate;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								Monitor.Enter(gate, ref lockTaken);
								if (_skillByPath.ContainsKey(path))
								{
									return;
								}
								break;
							case 1:
							{
								PreloadSkillJob preloadSkillJob = PreloadSkillJob.GetFromPool();
								preloadSkillJob.ProfilerTag = string.Intern("PreloadSkillJob");
								preloadSkillJob.skillPath = path;
								preloadSkillJob.Count = 1;
								_skillByPath.Add(path, preloadSkillJob);
								_skills.Add(preloadSkillJob);
								return;
							}
							}
							num = 1;
						}
					}
					finally
					{
						if (lockTaken)
						{
							Monitor.Exit(gate);
						}
					}
				}
				}
			}
		}

		public void WantFsm(ALoader loader, string path)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(path))
					{
						num = 0;
						break;
					}
					return;
				case 0:
					if (!BattleGraphPreload.IsCachedIn((ALoader)(loader), (string)(path)))
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					object gate = _gate;
					bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								Monitor.Enter(gate, ref lockTaken);
								if (_fsmByPath.ContainsKey(path))
								{
									return;
								}
								break;
							case 0:
							{
								PreloadFSMJob preloadFSMJob = PreloadFSMJob.GetFromPool();
								preloadFSMJob.ProfilerTag = string.Intern("PreloadFSMJob");
								preloadFSMJob.fsmPath = path;
								preloadFSMJob.Count = 1;
								_fsmByPath.Add(path, preloadFSMJob);
								_fsms.Add(preloadFSMJob);
								return;
							}
							}
							num = 0;
						}
					}
					finally
					{
						if (lockTaken)
						{
							Monitor.Exit(gate);
						}
					}
				}
				}
			}
		}

		public void ApplyCounts(Dictionary<string, int> skillCounts, Dictionary<string, FSMLoadingData> fsmData)
		{
			switch (0)
			{
			default:
			{
				object gate = _gate;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 6;
					PreloadSkillJob preloadSkillJob = default;
					int num3 = default;
					int value2 = default;
					PreloadFSMJob preloadFSMJob = default;
					int num2 = default;
					FSMLoadingData value = default;
					PreloadFSMJob preloadFSMJob4 = default;
					PreloadFSMJob preloadFSMJob2 = default;
					int count = default;
					while (true)
					{
						PreloadFSMJob preloadFSMJob5;
						int num4;
						switch (num)
						{
						case 12:
							preloadSkillJob = _skills[num3];
							if (skillCounts.TryGetValue(preloadSkillJob.skillPath, out value2))
							{
								num = 11;
								continue;
							}
							goto IL_00c3;
						case 11:
							if (value2 > 0)
							{
								num = 4;
								continue;
							}
							goto IL_00c3;
						case 9:
							preloadFSMJob = _fsms[num2];
							if (fsmData.TryGetValue(preloadFSMJob.fsmPath, out value))
							{
								num = 13;
								continue;
							}
							goto IL_01b1;
						case 7:
							preloadFSMJob5 = preloadFSMJob4;
							num4 = ExprUtility.Xor((-2097817526), (-2097817525));
							break;
						case 0:
							preloadFSMJob5 = preloadFSMJob4;
							num4 = value.Count;
							break;
						case 2:
							num2 = 0;
							goto IL_0112;
						case 5:
							num3 += 1;
							goto IL_0209;
						case 4:
							preloadSkillJob.Count = value2;
							goto IL_00c3;
						case 10:
							num2 += 1;
							goto IL_0112;
						case 13:
						{
							preloadFSMJob.fsmID = value.FsmId;
							PreloadFSMJob preloadFSMJob3 = preloadFSMJob;
							if (value.Count >= (1))
							{
								preloadFSMJob4 = preloadFSMJob3;
								num = 0;
							}
							else
							{
								preloadFSMJob4 = preloadFSMJob3;
								num = 7;
							}
							continue;
						}
						case 8:
							num = ((num3 >= _skills.Count) ? 2 : 12);
							continue;
						default:
							Monitor.Enter(gate, ref lockTaken);
							num3 = 0;
							goto IL_0209;
						case 3:
							preloadFSMJob2.Count = count;
							goto IL_01b1;
						case 1:
							{
								if (num2 < _fsms.Count)
								{
									num = 9;
									continue;
								}
								return;
							}
							IL_01b1:
							num = 10;
							continue;
							IL_00c3:
							num = 5;
							continue;
							IL_0209:
							num = 8;
							continue;
							IL_0112:
							num = 1;
							continue;
						}
						count = num4;
						preloadFSMJob2 = preloadFSMJob5;
						num = 3;
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(gate);
					}
				}
			}
			}
		}

		public void Clear()
		{
			switch (0)
			{
			default:
			{
				object gate = _gate;
				bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				try
				{
					int num = 2;
					int num3 = default;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 6:
							num = ((num3 >= _fsms.Count) ? 0 : 3);
							break;
						case 3:
							PreloadFSMJob.Release((PreloadFSMJob)(_fsms[num3]));
							num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_00c6;
						case 1:
							num = ((num2 >= _skills.Count) ? 5 : 4);
							break;
						default:
							Monitor.Enter(gate, ref lockTaken);
							num2 = 0;
							goto IL_0124;
						case 5:
							_skills.Clear();
							_skillByPath.Clear();
							num3 = 0;
							goto IL_00c6;
						case 4:
							PreloadSkillJob.Release((PreloadSkillJob)(_skills[num2]));
							num2 += 1;
							goto IL_0124;
						case 0:
							{
								_fsms.Clear();
								_fsmByPath.Clear();
								return;
							}
							IL_0124:
							num = 1;
							break;
							IL_00c6:
							num = 6;
							break;
						}
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(gate);
					}
				}
			}
			}
		}

		private void StartSkill(string path)
		{
			switch (0)
			{
			default:
			{
				object gate = _gate;
				bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				try
				{
					int num = 2;
					PreloadSkillJob value = default;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (value.Scheduled)
							{
								return;
							}
							num = 0;
							continue;
						case 0:
							((DeserializeJobBase)(value)).ScheduleParallel();
							value.Scheduled = (byte)(1) != 0;
							return;
						}
						Monitor.Enter(gate, ref lockTaken);
						if (_skillByPath.TryGetValue(path, out value))
						{
							num = 1;
							continue;
						}
						return;
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(gate);
					}
				}
			}
			}
		}

		private void StartFsm(string path)
		{
			switch (0)
			{
			default:
			{
				object gate = _gate;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 1;
					PreloadFSMJob value = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (value.Scheduled)
							{
								return;
							}
							num = 2;
							continue;
						case 2:
							((DeserializeJobBase)(value)).ScheduleParallel();
							value.Scheduled = (byte)(1) != 0;
							return;
						}
						Monitor.Enter(gate, ref lockTaken);
						if (!_fsmByPath.TryGetValue(path, out value))
						{
							return;
						}
						num = 0;
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(gate);
					}
				}
			}
			}
		}

		private static bool IsCachedIn(ALoader loader, string path)
		{
			int num;
			if (loader != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((HashSet<string>)(((ALoader)(loader)).ResCache)).Contains((string)(path));
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				if (((ALoader)(loader)).ResCache == null)
				{
					break;
				}
				num = 2;
			}
			goto IL_001c;
		}

		public void PushToCache(UnitComponent units)
		{
			if (units == null)
			{
				return;
			}
			int num = 17;
			Dictionary<string, Stack<SkillGraph>> dictionary = default;
			int num5 = default;
			int num2 = default;
			Stack<UniFSM> value2 = default;
			List<UniFSM> graphs = default;
			int num4 = default;
			PreloadSkillJob preloadSkillJob = default;
			Stack<SkillGraph> value = default;
			List<SkillGraph> graphs2 = default;
			int num3 = default;
			Dictionary<int, Stack<UniFSM>> dictionary2 = default;
			PreloadFSMJob preloadFSMJob = default;
			while (true)
			{
				switch (num)
				{
				default:
					dictionary = ((UnitComponent)(units)).SkillCache;
					num5 = 0;
					goto IL_022b;
				case 0:
					if (num2 >= _fsms.Count)
					{
						return;
					}
					num = 1;
					break;
				case 13:
					value2.Push(graphs[num4]);
					num4 += 1;
					goto IL_02a1;
				case 8:
					if (!dictionary.TryGetValue(preloadSkillJob.skillPath, out value))
					{
						num = 5;
						break;
					}
					goto IL_010e;
				case 12:
					value.Push(graphs2[num3]);
					num3 += 1;
					goto IL_0102;
				case 11:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0191;
				case 3:
					if (!dictionary2.TryGetValue(preloadFSMJob.fsmID, out value2))
					{
						num = 9;
						break;
					}
					goto IL_0200;
				case 9:
					value2 = new Stack<UniFSM>(graphs.Count);
					dictionary2.Add(preloadFSMJob.fsmID, value2);
					goto IL_0200;
				case 6:
					dictionary2 = ((UnitComponent)(units)).FSMCache;
					num2 = 0;
					goto IL_0191;
				case 2:
					num5 = ExprUtility.Add((num5), (1));
					goto IL_022b;
				case 4:
					preloadSkillJob = _skills[num5];
					graphs2 = preloadSkillJob.Graphs;
					if (graphs2.Count != 0)
					{
						num = 8;
						break;
					}
					goto IL_0274;
				case 16:
					num = ((num5 >= _skills.Count) ? 6 : 4);
					break;
				case 7:
					if (num3 >= graphs2.Count)
					{
						graphs2.Clear();
						goto IL_0274;
					}
					num = 12;
					break;
				case 15:
					num4 = 0;
					goto IL_02a1;
				case 10:
					num3 = 0;
					goto IL_0102;
				case 5:
					value = new Stack<SkillGraph>(graphs2.Count);
					dictionary.Add(preloadSkillJob.skillPath, value);
					goto IL_010e;
				case 14:
					if (num4 >= graphs.Count)
					{
						graphs.Clear();
						goto IL_02b9;
					}
					num = 13;
					break;
				case 1:
					{
						preloadFSMJob = _fsms[num2];
						graphs = preloadFSMJob.Graphs;
						if (graphs.Count != 0)
						{
							num = 3;
							break;
						}
						goto IL_02b9;
					}
					IL_0102:
					num = 7;
					break;
					IL_02b9:
					num = 11;
					break;
					IL_010e:
					num = 10;
					break;
					IL_02a1:
					num = 14;
					break;
					IL_0274:
					num = 2;
					break;
					IL_022b:
					num = 16;
					break;
					IL_0200:
					num = 15;
					break;
					IL_0191:
					num = 0;
					break;
				}
			}
		}
	}
}
