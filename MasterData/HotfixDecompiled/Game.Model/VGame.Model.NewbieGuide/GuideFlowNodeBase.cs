namespace VGame.Model.NewbieGuide
{
	public abstract class GuideFlowNodeBase : GuideNodeBase
	{
		[Name("视为检查点", 0)]
		[Callback("OnCheckpointToggled")]
		[fsSerializeAs("IsCheckpoint")]
		[MemoryPackOrder(97)]
		public bool IsCheckpoint;

		[Name("检查点StepId(自动生成)", 0)]
		[ShowIf("IsCheckpoint", 1)]
		[fsSerializeAs("CheckpointStepId")]
		[MemoryPackOrder(96)]
		public int CheckpointStepId;

		[fsIgnore]
		public FlowOutput failureOutput;

		public void OnCheckpointToggled()
		{
						goto __obf_state_1244_default;
			__obf_state_1244_2:
				CheckpointStepId = ((GuideFlowNodeBase)(this)).NextCheckpointStepId();
				return;
			__obf_state_1244_0:
				if (CheckpointStepId <= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1244_2;
				}
				return;
			__obf_state_1244_default:
				if (IsCheckpoint)
				{
					goto __obf_state_1244_0;
				}
				return;


		}

		private int NextCheckpointStepId()
		{
			int num = 0;
			Graph graph = default;
			int num2 = default;
			GuideFlowNodeBase guideFlowNodeBase = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Graph)(graph)).allNodes != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					graph = ((Node)(this)).graph;
					if (graph != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
				{
					List<Node>.Enumerator enumerator = ((Graph)(graph)).allNodes.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00c1:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (guideFlowNodeBase.CheckpointStepId > num2)
									{
										num = 0;
										continue;
									}
									break;
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0083;
									}
									num = 3;
									continue;
								default:
									guideFlowNodeBase = enumerator.Current as GuideFlowNodeBase;
									if (guideFlowNodeBase != null)
									{
										num = 4;
										continue;
									}
									break;
								case 0:
									num2 = guideFlowNodeBase.CheckpointStepId;
									break;
								case 4:
									if (guideFlowNodeBase != this)
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_00c1;
								continue;
								end_IL_0083:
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
					break;
				}
				}
				break;
			}
			return 0 switch
			{
				_ => num2 + ExprUtility.Xor((-2097817526), (-2097817525)), 
			};
		}

		private bool IsCheckpointStepIdDuplicated()
		{
			int num = 1;
			Graph graph = default;
			GuideFlowNodeBase guideFlowNodeBase = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					graph = ((Node)(this)).graph;
					if (graph != null)
					{
						num = 3;
						break;
					}
					goto IL_0035;
				case 3:
					if (((Graph)(graph)).allNodes != null)
					{
						num = 2;
						break;
					}
					goto IL_0035;
				case 2:
					{
						List<Node>.Enumerator enumerator = ((Graph)(graph)).allNodes.GetEnumerator();
						try
						{
							while (true)
							{
								IL_010d:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 4:
										if (guideFlowNodeBase.IsCheckpoint)
										{
											num = 0;
											continue;
										}
										break;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0093;
										}
										num = 1;
										continue;
									case 3:
										return (byte)(1) != 0;
									default:
										guideFlowNodeBase = enumerator.Current as GuideFlowNodeBase;
										if (guideFlowNodeBase != null)
										{
											num = 5;
											continue;
										}
										break;
									case 0:
										if (guideFlowNodeBase.CheckpointStepId == CheckpointStepId)
										{
											num = 3;
											continue;
										}
										break;
									case 5:
										if (guideFlowNodeBase != this)
										{
											num = 4;
											continue;
										}
										break;
									}
									goto IL_010d;
									continue;
									end_IL_0093:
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
							_ => (byte)(0) != 0, 
						};
					}
					IL_0035:
					num = 0;
					break;
				}
			}
		}

		public static bool EnsureCheckpointStepIds(GuideFlowGraph flowGraph)
		{
			int num;
			if (flowGraph != null)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0059;
			IL_0059:
			num = 2;
			goto IL_0009;
			IL_0009:
			GuideFlowNodeBase guideFlowNodeBase = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
				{
					HashSet<int> hashSet = new HashSet<int>();
					List<GuideFlowNodeBase> list = new List<GuideFlowNodeBase>();
					List<Node>.Enumerator enumerator = ((Graph)(flowGraph)).allNodes.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ca:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (guideFlowNodeBase.CheckpointStepId > ExprUtility.Multiply((-1691519837), (0)))
									{
										num = 0;
										continue;
									}
									goto IL_012f;
								case 2:
									if (guideFlowNodeBase.IsCheckpoint)
									{
										num = 1;
										continue;
									}
									break;
								case 0:
									if (((HashSet<int>)(hashSet)).Add((guideFlowNodeBase.CheckpointStepId)))
									{
										break;
									}
									goto IL_012f;
								default:
									guideFlowNodeBase = enumerator.Current as GuideFlowNodeBase;
									if (guideFlowNodeBase != null)
									{
										num = 2;
										continue;
									}
									break;
								case 4:
									if (!enumerator.MoveNext())
									{
										goto end_IL_008b;
									}
									num = 5;
									continue;
								case 3:
									{
										list.Add(guideFlowNodeBase);
										break;
									}
									IL_012f:
									num = 3;
									continue;
								}
								goto IL_00ca;
								continue;
								end_IL_008b:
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
					switch (0)
					{
					default:
					{
						List<GuideFlowNodeBase>.Enumerator enumerator2 = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01bf:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_01ae;
										}
										num = 1;
										continue;
									}
									GuideFlowNodeBase current = enumerator2.Current;
									current.CheckpointStepId = 0;
									current.CheckpointStepId = ((GuideFlowNodeBase)(current)).NextCheckpointStepId();
									((HashSet<int>)(hashSet)).Add((current.CheckpointStepId));
									goto IL_01bf;
									continue;
									end_IL_01ae:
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						return 0 switch
						{
							_ => list.Count > 0, 
						};
					}
					}
				}
				}
				if (((Graph)(flowGraph)).allNodes != null)
				{
					num = 0;
					continue;
				}
				break;
			}
			goto IL_0059;
		}
	}
}
