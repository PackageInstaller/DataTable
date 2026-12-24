namespace VGame.ModelView
{
	public abstract class CutsceneNodeBase : TriggerNode, ICutsceneNode, IResCollector
	{
		[BlackboardOnly]
		[fsSerializeAs("res")]
		[MemoryPackOrder(0)]
		[HideInInspector]
		public string res;

		[NonSerialized]
		public CutsceneResourceManifest cutsceneResourceManifest;

		[NonSerialized]
		public string manifestCollectionStatus;

		[HideInInspector]
		[fsSerializeAs("GraphIndex")]
		[MemoryPackOrder(99)]
		public int GraphIndex = -1;

		[fsSerializeAs("HideGoList")]
		[MemoryPackOrder(100)]
		[Game.Base.UniScript.CanvasCore.Design.Name("播放时隐藏对象列表", 0)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("ShowGoListInInspector", 1)]
		public List<string> HideGoList = new List<string>();

		[fsSerializeAs("ShowGoList")]
		[MemoryPackOrder(101)]
		[Game.Base.UniScript.CanvasCore.Design.Name("播放时显示对象列表", 0)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("ShowGoListInInspector", 1)]
		public List<string> ShowGoList = new List<string>();

		public bool hasEnter { get; set; }

		public bool callOutput { get; set; }

		public Cutscene cutscene { get; set; }

		public GameObject cutscenePrefab { get; set; }

		public GameObject sceneObj { get; set; }

		public List<GameObject> additiveSceneObjs { get; set; } = new List<GameObject>();

		public Dictionary<GameObject, ActorStateInfo> ChangedCharacterDict { get; set; } = new Dictionary<GameObject, ActorStateInfo>();

		protected virtual bool ShowGoListInInspector => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public bool hasPreloaded { get; set; }

		public virtual CutsceneResourceManifest GetBoundResourceManifest(string path)
		{
			return cutsceneResourceManifest;
		}

		public int EnsureGraphIndex()
		{
						goto __obf_state_915_default;
			__obf_state_915_1:
				if (((Node)(this)).graph != null)
				{
					goto __obf_state_915_2;
				}
				goto IL_0045;
			__obf_state_915_2:
				{
					Graph graph = ((Node)(this)).graph;
					TraceRt.ViewEnter((302611685));
					int graphIndex = ((Graph)(graph)).NextCutsceneIndex();
					TraceRt.ViewExit();
					GraphIndex = graphIndex;
					goto IL_0045;
				}
			__obf_state_915_default:
				if (GraphIndex < 0)
				{
					goto __obf_state_915_1;
				}
				goto IL_0045;
			__obf_state_915_0:
				{
					return GraphIndex;
				}
			IL_0045:
				goto __obf_state_915_0;


		}

		public void OnSetSceneObj()
		{
			int num = 3;
			string current = default;
			GameObject gameObject = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (HideGoList != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					if ((UnityEngine.Object)(((CutsceneNodeBase)(this)).sceneObj) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					if (HideGoList.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					break;
				case 1:
				{
					List<string>.Enumerator enumerator = HideGoList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00d4:
							num = 5;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (!string.IsNullOrEmpty(current))
									{
										num = 4;
										continue;
									}
									break;
								case 2:
									gameObject = ((UnityEngine.Component)(transform)).gameObject;
									if (!((CutsceneNodeBase)(this)).ChangedCharacterDict.ContainsKey(gameObject))
									{
										num = 3;
										continue;
									}
									break;
								case 1:
								{
									int num2 = current.IndexOf((char)47);
									transform = ((Transform)(((GameObject)(((CutsceneNodeBase)(this)).sceneObj)).transform)).Find((string)(current.Substring(ExprUtility.Add((num2), (1)))));
									if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
									{
										break;
									}
									goto IL_00f1;
								}
								case 5:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_00aa;
								case 4:
									transform = ((Transform)(((GameObject)(((CutsceneNodeBase)(this)).sceneObj)).transform)).Find((string)(current));
									if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
									{
										num = 1;
										continue;
									}
									goto IL_00f1;
								case 3:
									{
										ActorStateInfo actorStateInfo = new ActorStateInfo();
										actorStateInfo.ObjectActiveState = ((GameObject)(gameObject)).activeSelf;
										actorStateInfo.Position = ((Transform)(((GameObject)(gameObject)).transform)).localPosition;
										actorStateInfo.Rotation = ((Transform)(((GameObject)(gameObject)).transform)).localRotation;
										actorStateInfo.Scale = ((Transform)(((GameObject)(gameObject)).transform)).localScale;
										((CutsceneNodeBase)(this)).ChangedCharacterDict.TryAdd(gameObject, actorStateInfo);
										((GameObject)(gameObject)).SetActive((((byte)(0))) != 0);
										break;
									}
									IL_00f1:
									num = 2;
									continue;
								}
								goto IL_00d4;
								continue;
								end_IL_00aa:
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
			num = 2;
			Transform transform2 = default;
			string current2 = default;
			GameObject gameObject2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (ShowGoList != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					if (ShowGoList.Count > 0)
					{
						num = 0;
						break;
					}
					return;
				case 0:
				{
					List<string>.Enumerator enumerator = ShowGoList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 5:
									transform2 = ((Transform)(((GameObject)(((CutsceneNodeBase)(this)).sceneObj)).transform)).Find((string)(current2));
									if ((UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
									{
										num = 4;
										continue;
									}
									goto IL_0514;
								default:
									current2 = enumerator.Current;
									if (!string.IsNullOrEmpty(current2))
									{
										num = 5;
										continue;
									}
									break;
								case 1:
									gameObject2 = ((UnityEngine.Component)(transform2)).gameObject;
									if (!((CutsceneNodeBase)(this)).ChangedCharacterDict.ContainsKey(gameObject2))
									{
										num = 3;
										continue;
									}
									break;
								case 4:
								{
									int num3 = current2.IndexOf((char)47);
									transform2 = ((Transform)(((GameObject)(((CutsceneNodeBase)(this)).sceneObj)).transform)).Find((string)(current2.Substring(num3 + ExprUtility.Xor((-2097817526), (-2097817525)))));
									if ((UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
									{
										break;
									}
									goto IL_0514;
								}
								case 3:
								{
									ActorStateInfo actorStateInfo2 = new ActorStateInfo();
									actorStateInfo2.ObjectActiveState = ((GameObject)(gameObject2)).activeSelf;
									actorStateInfo2.Position = ((Transform)(((GameObject)(gameObject2)).transform)).localPosition;
									actorStateInfo2.Rotation = ((Transform)(((GameObject)(gameObject2)).transform)).localRotation;
									actorStateInfo2.Scale = ((Transform)(((GameObject)(gameObject2)).transform)).localScale;
									((CutsceneNodeBase)(this)).ChangedCharacterDict.TryAdd(gameObject2, actorStateInfo2);
									((GameObject)(gameObject2)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
									break;
								}
								case 2:
									{
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									}
									IL_0514:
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
		}

		public virtual void GatherResources(List<string> lstRes)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					lstRes.Add(res);
					return;
				}
				if (!string.IsNullOrEmpty(res))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public virtual bool Sample()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(((CutsceneNodeBase)(this)).cutscene) == (UnityEngine.Object)(null) ? 2 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					((Cutscene)(((CutsceneNodeBase)(this)).cutscene)).Sample();
					return (byte)(1) != 0;
				}
			}
		}

		public override void OnGraphPaused()
		{
						goto __obf_state_916_default;
			__obf_state_916_2:
				((Cutscene)(((CutsceneNodeBase)(this)).cutscene)).Pause();
				goto IL_0039;
			__obf_state_916_default:
				if ((UnityEngine.Object)(((CutsceneNodeBase)(this)).cutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_916_2;
				}
				goto IL_0039;
			__obf_state_916_1:
				{
					TraceRt.ViewEnter((289441673));
					((Node)(this)).OnGraphPaused();
					TraceRt.ViewExit();
					return;
				}
			IL_0039:
				goto __obf_state_916_1;


		}
	}
}
