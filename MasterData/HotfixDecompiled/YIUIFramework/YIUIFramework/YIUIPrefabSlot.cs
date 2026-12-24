namespace YIUIFramework
{
	[Serializable]
	[AddComponentMenu("YIUIBind/★ PrefabSlot 预制体占位符")]
	public sealed class YIUIPrefabSlot : MonoBehaviour
	{
		[Header("第三步设置对应状态")]
		[SerializeReference]
		public StateBindTreeNode StateBindTreeNode = new StateBindTreeNode();

		[Header("第四步设置动画延迟")]
		[SerializeReference]
		public OverrideUIAnimDelayFrameTreeNode OverridUIAnimDelayFrameTreeNode = new OverrideUIAnimDelayFrameTreeNode();

		[HideInInspector]
		public RefDict_string_StateBindRecorder StateBindRecorderDic = new RefDict_string_StateBindRecorder();

		[HideInInspector]
		public UIBase rumTimeChildUIBase;

		[HideInInspector]
		[SerializeField]
		public RectTransform rectTransform;
	}
}
