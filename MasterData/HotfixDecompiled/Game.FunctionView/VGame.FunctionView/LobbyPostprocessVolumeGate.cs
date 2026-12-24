namespace VGame.FunctionView
{
	internal static class LobbyPostprocessVolumeGate
	{
		private static Graph _activeGraph;

		private static readonly List<int> CameraSlots = new List<int>();

		private static readonly List<Volume> Volumes = new List<Volume>();

		private static readonly HashSet<Volume> Suppressed = new HashSet<Volume>();

		public static void Start(Graph graph)
		{
			if (graph == null)
			{
				return;
			}
						goto __obf_state_216_default;
			__obf_state_216_default:
				if (_activeGraph == graph)
				{
					return;
				}
				if (_activeGraph != null)
				{
					goto __obf_state_216_2;
				}
				goto IL_001c;
			__obf_state_216_2:
				LobbyPostprocessVolumeGate.Stop((Graph)(_activeGraph));
				goto IL_001c;
			__obf_state_216_0:
				{
					_activeGraph = graph;
					StorySceneManager.PostprocessTemplateChanged += (Action<PostprocessTemplateInfo>)(new Action<PostprocessTemplateInfo>(Apply));
					return;
				}
			IL_001c:
				goto __obf_state_216_0;


		}

		public unsafe static void Stop(Graph graph)
		{
			if (graph == null)
			{
				return;
			}
			int num = 0;
			Volume volume = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_activeGraph != graph)
					{
						return;
					}
					break;
				case 1:
				{
					StorySceneManager.PostprocessTemplateChanged -= (Action<PostprocessTemplateInfo>)(new Action<PostprocessTemplateInfo>(Apply));
					_activeGraph = null;
					CameraSlots.Clear();
					HashSet<Volume>.Enumerator enumerator = Suppressed.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0085:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									((Behaviour)(volume)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
									break;
								case 0:
									if (((HashSet<Volume>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0071;
								default:
									volume = ((HashSet<Volume>.Enumerator*)((nint)(&enumerator)))->Current;
									if ((UnityEngine.Object)(volume) != (UnityEngine.Object)(null))
									{
										num = 1;
										continue;
									}
									break;
								}
								goto IL_0085;
								continue;
								end_IL_0071:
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
					}
					((HashSet<Volume>)(Suppressed)).Clear();
					return;
				}
				}
				num = 1;
			}
		}

		public static void OnCameraPlaying(Graph graph, DisplayContext context)
		{
			if (_activeGraph == null)
			{
				return;
			}
			int num = 1;
			PostprocessTemplateInfo current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					CameraSlots.Clear();
					CameraSlots.AddRange(((DisplayContext)(context)).PlayingCameraSlots);
					if (!StoryFlowSys.MonoSingleton<StorySceneManager>.HasInstance())
					{
						return;
					}
					num = 3;
					break;
				default:
					if (_activeGraph == graph)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					if (((DisplayContext)(context)).GetExtra<LobbySlotPlan>() != null)
					{
						num = 2;
						break;
					}
					return;
				case 3:
				{
					List<PostprocessTemplateInfo>.Enumerator enumerator = StoryFlowSys.MonoSingleton<StorySceneManager>.instance.postprocessTemplates.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current.owners.Count > 0)
									{
										num = 2;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								case 2:
									LobbyPostprocessVolumeGate.Apply((PostprocessTemplateInfo)(current));
									break;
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
		}

		private static bool ShouldSuppress(PostprocessTemplateInfo template)
		{
			switch (0)
			{
			default:
			{
				List<object>.Enumerator enumerator = template.owners.GetEnumerator();
				try
				{
					DisplayNode displayNode = default;
					CPostProcessTemplateClip cPostProcessTemplateClip = default;
					Cutscene cutscene = default;
					while (true)
					{
						switch (0)
						{
						default:
						{
							if (!enumerator.MoveNext())
							{
								break;
							}
							int num = 2;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (((Node)(displayNode)).graph == _activeGraph)
									{
										num = 5;
										continue;
									}
									goto IL_00b2;
								case 0:
									return (byte)(0) != 0;
								case 6:
									if (!(UnityEngine.Object)(cPostProcessTemplateClip) == (UnityEngine.Object)(null))
									{
										num = 1;
										continue;
									}
									goto IL_00b2;
								case 4:
									displayNode = cutscene.fromNode as DisplayNode;
									if (displayNode != null)
									{
										num = 3;
										continue;
									}
									goto IL_00b2;
								default:
									cPostProcessTemplateClip = enumerator.Current as CPostProcessTemplateClip;
									if ((object)cPostProcessTemplateClip != null)
									{
										num = 6;
										continue;
									}
									goto IL_00b2;
								case 1:
									cutscene = ((Slate.ActionClip)(cPostProcessTemplateClip)).root as Cutscene;
									if ((object)cutscene != null)
									{
										num = 4;
										continue;
									}
									goto IL_00b2;
								case 5:
									break;
									IL_00b2:
									num = 0;
									continue;
								}
								break;
							}
							List<int>.Enumerator enumerator2 = displayNode.slotIndices.GetEnumerator();
							try
							{
								while (true)
								{
									IL_018e:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_012f;
											}
											num = 1;
											continue;
										case 2:
											return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										}
										int current = enumerator2.Current;
										if (CameraSlots.Contains(current))
										{
											num = 2;
											continue;
										}
										goto IL_018e;
										continue;
										end_IL_012f:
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
							continue;
						}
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
					_ => template.owners.Count > 0, 
				};
			}
			}
		}

		private static void Apply(PostprocessTemplateInfo template)
		{
			int num = 1;
			Volume current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(template.templateInstance) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					bool flag = LobbyPostprocessVolumeGate.ShouldSuppress((PostprocessTemplateInfo)(template));
					((GameObject)(template.templateInstance)).GetComponentsInChildren((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (List<Volume>)(Volumes));
					List<Volume>.Enumerator enumerator = Volumes.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0133:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (((HashSet<Volume>)(Suppressed)).Remove((Volume)(current)))
									{
										num = 1;
										continue;
									}
									break;
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0084;
									}
									num = 4;
									continue;
								case 2:
									if (((Behaviour)(current)).enabled)
									{
										num = 5;
										continue;
									}
									goto IL_00de;
								default:
									current = enumerator.Current;
									if (((Volume)(current)).isGlobal)
									{
										break;
									}
									if (flag)
									{
										num = 2;
										continue;
									}
									goto IL_00de;
								case 1:
									((Behaviour)(current)).enabled = (((byte)(1))) != 0;
									break;
								case 5:
									{
										((HashSet<Volume>)(Suppressed)).Add((Volume)(current));
										((Behaviour)(current)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
										break;
									}
									IL_00de:
									if (!flag)
									{
										num = 3;
										continue;
									}
									break;
								}
								goto IL_0133;
								continue;
								end_IL_0084:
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
					}
					Volumes.Clear();
					return;
				}
				}
				num = 0;
			}
		}
	}
}
