namespace StoryFlowSequencer
{
	[DisallowMultipleComponent]
	public class StoryFlowLookAtGameObjectMessage : MonoBehaviour
	{
		[InspectorName("看向 Tag")]
		[Tooltip("与 LookAt Clip 的 targetTag 匹配的标记字符串")]
		public string lookAtTag = "";

		public string CEditorLookAtTag
		{
			get
			{
				return lookAtTag;
			}
			set
			{
				lookAtTag = value;
			}
		}
	}
}
