namespace YIUIFramework
{
	[CreateAssetMenu(fileName = "UIAnimEventSetting", menuName = "UI/创建UI动画配置")]
	public class UIAnimSetting : SerializedScriptableObject
	{
		public Dictionary<string, AnimMappingItem> animationMappings = new Dictionary<string, AnimMappingItem>();

		[Tooltip("只保留配过的事件，配成 0 自动移除。仅显示事件可通过 Timeline 预览配置，隐藏/循环事件不开放")]
		public Dictionary<UIAnimationAdapter.UIAnimEvent, int> interactFrames = new Dictionary<UIAnimationAdapter.UIAnimEvent, int>(0);

		public Dictionary<UIAnimationAdapter.UIAnimEvent, UIAnimEventItem> animationEventMappings = new Dictionary<UIAnimationAdapter.UIAnimEvent, UIAnimEventItem>(1);

		public Dictionary<string, UIAnimEventItem> customEventMappings = new Dictionary<string, UIAnimEventItem>(1);

		private List<ValueDropdownItem> _cachedAnimClipDropdown;

		public void RefreshAnimClipDropdownCache()
		{
			if (WrappersManagerImpl.IsPatched(2196))
			{
				WrappersManagerImpl.GetPatch(2196).__Gen_Wrap_11(this);
				return;
			}
			_cachedAnimClipDropdown = new List<ValueDropdownItem>();
			if (animationMappings == null)
			{
				return;
			}
			foreach (KeyValuePair<string, AnimMappingItem> animationMapping in animationMappings)
			{
				_cachedAnimClipDropdown.Add(new ValueDropdownItem(animationMapping.Key, animationMapping.Key));
			}
		}

		public List<ValueDropdownItem> GetAnimClipCacheDropdown()
		{
			if (WrappersManagerImpl.IsPatched(2197))
			{
				return WrappersManagerImpl.GetPatch(2197).__Gen_Wrap_392(this);
			}
			if (_cachedAnimClipDropdown == null)
			{
				RefreshAnimClipDropdownCache();
			}
			return _cachedAnimClipDropdown;
		}
	}
}
