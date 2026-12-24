namespace StoryFlowSequencer
{
	[DisallowMultipleComponent]
	public sealed class StoryFlowCharacterAnchorCollection : MonoBehaviour
	{
		[Serializable]
		public struct AnchorEntry
		{
			[InspectorName("挂点名")]
			public string anchorName;

			[InspectorName("挂点 Transform")]
			public Transform anchor;
		}

		[UnityEngine.Header("角色挂点")]
		[InspectorName("挂点列表")]
		public List<AnchorEntry> anchors = new List<AnchorEntry>();

		public bool TryGetAnchor(string anchorName, out Transform anchor)
		{
			int num = 4;
			AnchorEntry anchorEntry = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					anchor = anchorEntry.anchor;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					if (anchorEntry.anchorName == anchorName)
					{
						num = 3;
						break;
					}
					goto IL_00d2;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0116;
				default:
					anchor = null;
					num = (string.IsNullOrEmpty(anchorName) ? 0 : 2);
					break;
				case 5:
					anchorEntry = anchors[num2];
					if ((UnityEngine.Object)(anchorEntry.anchor) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_00d2;
				case 0:
					return (byte)(0) != 0;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0116;
				case 6:
					num = ((num2 < anchors.Count) ? 5 : 8);
					break;
				case 8:
					{
						return (byte)(0) != 0;
					}
					IL_0116:
					num = 6;
					break;
					IL_00d2:
					num = 1;
					break;
				}
			}
		}

		public void GetAnchorNames(List<string> results)
		{
			if (results == null)
			{
				return;
			}
			int num = 0;
			AnchorEntry anchorEntry = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if ((UnityEngine.Object)(anchorEntry.anchor) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					break;
				default:
					results.Clear();
					num2 = 0;
					goto IL_0031;
				case 2:
					results.Add(anchorEntry.anchorName);
					break;
				case 1:
					num2 += 1;
					goto IL_0031;
				case 6:
					if (!results.Contains(anchorEntry.anchorName))
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					anchorEntry = anchors[num2];
					if (!string.IsNullOrEmpty(anchorEntry.anchorName))
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					{
						if (num2 < anchors.Count)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_0031:
					num = 5;
					continue;
				}
				num = 1;
			}
		}
	}
}
