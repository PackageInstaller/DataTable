namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowFaceDetailClipParams
	{
		[Tooltip("面部细节配置 ID；下拉列表来自面部细节配表（只列出已就绪的配置）")]
		public int faceDetailId;

		private IEnumerable FaceDetailOptions()
		{
			IReadOnlyList<StoryFlowFaceDetailOption> readOnlyList = default;
			int num2 = default;
			List<ValueDropdownItem<int>> list = default;
						goto __obf_state_676_default;
			__obf_state_676_0:
				{
					StoryFlowFaceDetailOption storyFlowFaceDetailOption = readOnlyList[num2];
					list.Add(new ValueDropdownItem<int>(storyFlowFaceDetailOption.displayName, storyFlowFaceDetailOption.faceDetailId));
					num2 += 1;
					goto IL_002e;
				}
			__obf_state_676_2:
				if (num2 < readOnlyList.Count)
				{
					goto __obf_state_676_0;
				}
				return list;
			__obf_state_676_default:
				{
					list = new List<ValueDropdownItem<int>>();
					readOnlyList = StoryFlowSequencerConfigManager.GetFaceDetailOptions();
					num2 = 0;
					goto IL_002e;
				}
			IL_002e:
				goto __obf_state_676_2;


		}
	}
}
