namespace StoryFlowSequencer
{
	internal sealed class StoryFlowPlacementContext : StoryFlowDepartmentContextBase<StoryFlowPlacementSubmission, StoryFlowPlacementContext.StoredPlacementSubmission>
	{
		internal readonly struct StoredPlacementSubmission(object owner, StoryFlowPlacementSubmission submission, int submitOrder)
		{
			public readonly object owner = owner;

			public readonly StoryFlowPlacementSubmission submission = submission;

			public readonly int submitOrder = submitOrder;
		}

		private readonly List<object> _rewoundOwnerBuffer = new List<object>();

		internal bool PrunePlacementRewound(int incomingScopeId, float incomingRootTime)
		{
			switch (0)
			{
			default:
			{
				_rewoundOwnerBuffer.Clear();
				Dictionary<object, StoredPlacementSubmission>.ValueCollection.Enumerator enumerator = ((StoryFlowDepartmentContextBase<StoryFlowPlacementSubmission, StoryFlowPlacementContext.StoredPlacementSubmission>)(this)).storedSubmissions.GetEnumerator();
				int num;
				try
				{
					StoredPlacementSubmission current = default;
					while (true)
					{
						IL_00c5:
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (current.submission.rootTime > incomingRootTime + 240918158)
								{
									num = 0;
									continue;
								}
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0041;
								}
								num = 1;
								continue;
							default:
								current = enumerator.Current;
								if (current.submission.sourceId.cutsceneScopeId == incomingScopeId)
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								_rewoundOwnerBuffer.Add(current.owner);
								break;
							}
							goto IL_00c5;
							continue;
							end_IL_0041:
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
				num = 2;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						((StoryFlowDepartmentContextBase<StoryFlowPlacementSubmission, StoryFlowPlacementContext.StoredPlacementSubmission>)(this)).RemoveSubmissionsForOwner((_rewoundOwnerBuffer[num2]));
						num2 += 1;
						goto IL_017c;
					default:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_017c;
					case 1:
						num = ((num2 < _rewoundOwnerBuffer.Count) ? 3 : 0);
						break;
					case 0:
						{
							return _rewoundOwnerBuffer.Count > ExprUtility.Multiply((-1691519837), (0));
						}
						IL_017c:
						num = 1;
						break;
					}
				}
			}
			}
		}

		internal bool TrySelectWinner(out StoredPlacementSubmission winner)
		{
			switch (0)
			{
			default:
			{
				winner = default;
				bool flag = (byte)(0) != 0;
				Dictionary<object, StoredPlacementSubmission>.ValueCollection.Enumerator enumerator = ((StoryFlowDepartmentContextBase<StoryFlowPlacementSubmission, StoryFlowPlacementContext.StoredPlacementSubmission>)(this)).storedSubmissions.GetEnumerator();
				try
				{
					StoredPlacementSubmission current = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return flag;
							default:
								current = enumerator.Current;
								if (flag)
								{
									num = 2;
									continue;
								}
								goto IL_005e;
							case 0:
								winner = current;
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							case 2:
								{
									if (current.submitOrder < winner.submitOrder)
									{
										break;
									}
									goto IL_005e;
								}
								IL_005e:
								num = 0;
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

		protected override StoryFlowPlacementSubmission PrepareSubmission(StoryFlowPlacementSubmission submission)
		{
			return submission;
		}

		protected override bool AreEquivalent(StoredPlacementSubmission previousSubmission, StoryFlowPlacementSubmission currentSubmission)
		{
			return StoryFlowPlacementContext.ArePlacementSubmissionsEquivalent((previousSubmission.submission), (currentSubmission));
		}

		protected override StoredPlacementSubmission CreateStoredSubmission(object owner, StoryFlowPlacementSubmission submission, int submitOrder)
		{
			return new StoredPlacementSubmission(owner, submission, submitOrder);
		}

		private static bool ArePlacementSubmissionsEquivalent(StoryFlowPlacementSubmission left, StoryFlowPlacementSubmission right)
		{
						goto __obf_state_116_default;
			__obf_state_116_1:
				if (left.transitionMode == right.transitionMode)
				{
					goto __obf_state_116_0;
				}
				goto IL_004a;
			__obf_state_116_6:
				if (left.hasRealClipCoverage == right.hasRealClipCoverage)
				{
					goto __obf_state_116_3;
				}
				goto IL_004a;
			__obf_state_116_0:
				if (left.lifecyclePolicy == right.lifecyclePolicy)
				{
					goto __obf_state_116_6;
				}
				goto IL_004a;
			__obf_state_116_default:
				if (Mathf.Approximately((left.rootTime), (right.rootTime)))
				{
					goto __obf_state_116_2;
				}
				goto IL_004a;
			__obf_state_116_3:
				return StoryFlowPlacementContext.AreBranchAnchorsEquivalent((left.branchAnchors), (right.branchAnchors));
			__obf_state_116_2:
				if (Mathf.Approximately((left.previousRootTime), (right.previousRootTime)))
				{
					goto __obf_state_116_1;
				}
				goto IL_004a;
			__obf_state_116_4:
				{
					return (byte)(0) != 0;
				}
			IL_004a:
				goto __obf_state_116_4;


		}

		private static bool AreBranchAnchorsEquivalent(StoryFlowPlacementBranchAnchor[] left, StoryFlowPlacementBranchAnchor[] right)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 < left.Length) ? 3 : 9);
					break;
				case 3:
					num = ((!left[num2].Equals(right[num2])) ? 8 : 6);
					break;
				default:
					if (left == right)
					{
						num = 4;
						break;
					}
					if (left != null && right != null)
					{
						num = 5;
						break;
					}
					goto IL_0117;
				case 4:
					return (byte)(1) != 0;
				case 6:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_012d;
				case 5:
					if (left.Length == right.Length)
					{
						num = 7;
						break;
					}
					goto IL_0117;
				case 8:
					return (byte)(0) != 0;
				case 7:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_012d;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					{
						return (byte)(1) != 0;
					}
					IL_012d:
					num = 1;
					break;
					IL_0117:
					num = 0;
					break;
				}
			}
		}
	}
}
