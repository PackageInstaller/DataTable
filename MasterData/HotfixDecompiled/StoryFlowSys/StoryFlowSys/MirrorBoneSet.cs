namespace StoryFlowSys
{
	public sealed class MirrorBoneSet
	{
		public readonly AnimMirrorTable Table;

		public readonly IReadOnlyList<Transform> Sources;

		public readonly IReadOnlyList<Transform> Targets;

		private MirrorBoneSet(AnimMirrorTable table, List<Transform> sources, List<Transform> targets)
		{
			Table = table;
			Sources = sources;
			Targets = targets;
		}

		public static MirrorBoneSet Resolve(AnimMirrorTable table, Animator animator)
		{
			int num = 0;
			List<Transform> list2 = default;
			List<Transform> list3 = default;
			MirrorBoneSet result = default;
			Transform transform2 = default;
			AnimMirrorTable.MirrorEntry current = default;
			Transform transform3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (table.entries.Count == 0)
					{
						goto IL_004d;
					}
					num = 5;
					break;
				default:
					list2 = new List<Transform>();
					list3 = new List<Transform>();
					result = new MirrorBoneSet(table, list2, list3);
					if (!(UnityEngine.Object)(table) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_004d;
				case 4:
					StoryDebug.LogWarning((string)("[MirrorBoneSet] animator is null, mirror is passthrough"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return result;
				case 2:
					StoryDebug.LogWarning((string)("[MirrorBoneSet] mirror table is null or empty, mirror is passthrough"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return result;
				case 5:
					num = ((!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null)) ? 3 : 4);
					break;
				case 1:
					if (table.entries != null)
					{
						num = 6;
						break;
					}
					goto IL_004d;
				case 3:
					{
						Transform transform = ((UnityEngine.Component)(animator)).transform;
						List<string> list = null;
						List<AnimMirrorTable.MirrorEntry>.Enumerator enumerator = table.entries.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01a8:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 2:
										transform2 = ((Transform)(transform)).Find((string)(current.sourceBonePath));
										transform3 = ((Transform)(transform)).Find((string)(current.targetBonePath));
										if (!(UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
										{
											num = 0;
											continue;
										}
										goto IL_0234;
									case 4:
										if (!enumerator.MoveNext())
										{
											goto end_IL_013d;
										}
										num = 1;
										continue;
									case 0:
										if ((UnityEngine.Object)(transform3) == (UnityEngine.Object)(null))
										{
											goto IL_0234;
										}
										num = 3;
										continue;
									case 6:
										if (!string.IsNullOrEmpty(current.targetBonePath))
										{
											num = 2;
											continue;
										}
										break;
									case 3:
										list2.Add(transform2);
										list3.Add(transform3);
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 5;
											continue;
										}
										break;
									case 7:
										list.Add(StoryFlowStringUtility.Concat((string)(current.sourceBonePath), (string)("→"), (string)(current.targetBonePath)));
										break;
									case 5:
										{
											if (!string.IsNullOrEmpty(current.sourceBonePath))
											{
												num = 6;
												continue;
											}
											break;
										}
										IL_0234:
										if (list == null)
										{
											list = new List<string>();
										}
										num = 7;
										continue;
									}
									goto IL_01a8;
									continue;
									end_IL_013d:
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
						if (list != null)
						{
							switch (0)
							{
							}
							StoryDebug.LogWarning((string)(StoryFlowStringUtility.Concat((string)("[MirrorBoneSet] mirror entries skipped (bone not found): "), (string)(StoryFlowStringUtility.Join((string)(", "), (IEnumerable<string>)(list))))), (((byte)(0))) != 0);
						}
						return result;
					}
					IL_004d:
					num = 2;
					break;
				}
			}
		}
	}
}
