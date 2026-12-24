namespace StoryFlowSys
{
	[CreateAssetMenu(fileName = "BlendShapeCompositionConfig", menuName = "StoryFlowSys/BlendShape Composition Config")]
	public class BlendShapeCompositionConfig : ScriptableObject
	{
		[Header("口型组合 (phoneme -> 基础 BS)")]
		public List<BlendShapeCompositionGroup> phonemeCompositions = new List<BlendShapeCompositionGroup>();

		[Header("闭嘴 idle 组合")]
		public List<BlendShapeCompositionGroup> closeMouthCompositions = new List<BlendShapeCompositionGroup>();

		[Header("通用表情组合")]
		public List<BlendShapeCompositionGroup> genericCompositions = new List<BlendShapeCompositionGroup>();

		[Header("新旧绑定判定")]
		[Tooltip("旧版绑定的标志 BS：模型上存在其中任意一个即判为旧版")]
		public List<string> legacyCharacterSignatureBS = new List<string> { "Ao2", "Aa3", "I1", "UO", "U1", "Mouth_Smile4", "Mouth_M", "Mouth_W", "Mouth_UnHappy" };

		[Tooltip("新版绑定的标志 BS：不含旧版标志 BS 且命中数不少于下限时判为新版")]
		public List<string> newCharacterSignatureBS = new List<string>();

		[Tooltip("判定新版时 newCharacterSignatureBS 至少需要命中的个数")]
		public int newCharacterMinHitCount = 3;

		[Header("新角色目标 SMR 关键字")]
		[Tooltip("收集需要被口型驱动的新角色 SMR 时，按这些子串匹配 SkinnedMeshRenderer 的名字")]
		public List<string> targetRendererKeywords = new List<string> { "Face", "Oral" };

		public unsafe bool TryGetTargets(string targetName, out List<BlendShapeCompositionEntry> entries)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 1:
					num = (BlendShapeCompositionConfig.TryFindInList((List<BlendShapeCompositionGroup>)(closeMouthCompositions), (string)(targetName), out entries) ? 2 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 5:
					return (byte)(1) != 0;
				case 0:
					num = (BlendShapeCompositionConfig.TryFindInList((List<BlendShapeCompositionGroup>)(genericCompositions), (string)(targetName), out entries) ? 6 : 7);
					break;
				default:
					entries = null;
					num = (string.IsNullOrEmpty(targetName) ? 3 : 8);
					break;
				case 8:
					num = (BlendShapeCompositionConfig.TryFindInList((List<BlendShapeCompositionGroup>)(phonemeCompositions), (string)(targetName), out entries) ? 5 : 1);
					break;
				case 7:
					return (byte)(0) != 0;
				}
			}
		}

		public HashSet<string> CollectBaseBSNames()
		{
			HashSet<string> hashSet = new HashSet<string>();
			BlendShapeCompositionConfig.CollectFromList((List<BlendShapeCompositionGroup>)(phonemeCompositions), (HashSet<string>)(hashSet));
			BlendShapeCompositionConfig.CollectFromList((List<BlendShapeCompositionGroup>)(closeMouthCompositions), (HashSet<string>)(hashSet));
			BlendShapeCompositionConfig.CollectFromList((List<BlendShapeCompositionGroup>)(genericCompositions), (HashSet<string>)(hashSet));
			return hashSet;
		}

		public HashSet<string> CollectLipSyncBaseBSNames()
		{
			HashSet<string> hashSet = new HashSet<string>();
			BlendShapeCompositionConfig.CollectFromList((List<BlendShapeCompositionGroup>)(phonemeCompositions), (HashSet<string>)(hashSet));
			BlendShapeCompositionConfig.CollectFromList((List<BlendShapeCompositionGroup>)(closeMouthCompositions), (HashSet<string>)(hashSet));
			return hashSet;
		}

		private static bool TryFindInList(List<BlendShapeCompositionGroup> list, string targetName, out List<BlendShapeCompositionEntry> entries)
		{
			int num = 0;
			BlendShapeCompositionGroup current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				default:
					entries = null;
					num = ((list == null) ? 1 : 2);
					break;
				case 2:
				{
					List<BlendShapeCompositionGroup>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_006d:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 2:
									entries = current.entries;
									return (byte)(1) != 0;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									if (current.targetName == targetName)
									{
										num = 2;
										continue;
									}
									break;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0055;
								}
								goto IL_006d;
								continue;
								end_IL_0055:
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

		private static void CollectFromList(List<BlendShapeCompositionGroup> list, HashSet<string> result)
		{
			if (list == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				List<BlendShapeCompositionGroup>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					BlendShapeCompositionGroup current = default;
					BlendShapeCompositionEntry current2 = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								if (current.entries != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
							{
								List<BlendShapeCompositionEntry>.Enumerator enumerator2 = current.entries.GetEnumerator();
								try
								{
									while (true)
									{
										IL_00d3:
										num = 2;
										while (true)
										{
											switch (num)
											{
											default:
												current2 = enumerator2.Current;
												if (!string.IsNullOrEmpty(current2.blendShape))
												{
													num = 1;
													continue;
												}
												break;
											case 1:
												((HashSet<string>)(result)).Add((string)(current2.blendShape));
												break;
											case 2:
												if (enumerator2.MoveNext())
												{
													num = 0;
													continue;
												}
												goto end_IL_009c;
											}
											goto IL_00d3;
											continue;
											end_IL_009c:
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
								break;
							}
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
}
