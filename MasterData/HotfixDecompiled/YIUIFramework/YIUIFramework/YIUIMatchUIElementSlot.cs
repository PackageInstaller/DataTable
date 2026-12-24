namespace YIUIFramework
{
	[Serializable]
	[AddComponentMenu("YIUIBind/MatchSlot 非滚动多元素列表槽位")]
	public sealed class YIUIMatchUIElementSlot : MonoBehaviour
	{
		[HideInInspector]
		[SerializeField]
		public RectTransform rectTransform;

		[SerializeField]
		public YIUIMultipleElementAnimEventSettingDict MultipleElementAnimEventSetting = new YIUIMultipleElementAnimEventSettingDict();
	}
}
