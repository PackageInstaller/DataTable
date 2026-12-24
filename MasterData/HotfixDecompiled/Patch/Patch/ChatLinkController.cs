namespace Patch
{
	public class ChatLinkController : MonoBehaviour
	{
		public float imgSourceHeightThreshold = 1435f;

		public float nameHeightThreshold = 1435f;

		public float contentHeightThreshold = 1496f;

		public float imgSourceHeightThreshold1 = 200f;

		public float nameHeightThreshold1 = 150f;

		public float contentHeightThreshold1 = 100f;

		private RectTransform _rectTransform;

		public GameObject _chatLinkItem;

		public Transform _imgSourceBg;

		public Transform _txtLinkName;

		public Transform _txtLinkContent;

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(104))
			{
				WrappersManagerImpl.GetPatch(104).__Gen_Wrap_4(this);
			}
			else
			{
				_rectTransform = GetComponent<RectTransform>();
			}
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(105))
			{
				WrappersManagerImpl.GetPatch(105).__Gen_Wrap_4(this);
				return;
			}
			if (_chatLinkItem == null)
			{
				CacheChatLinkComponents();
				return;
			}
			imgSourceHeightThreshold1 = _imgSourceBg.transform.position.y;
			nameHeightThreshold1 = _txtLinkName.transform.position.y;
			contentHeightThreshold1 = _txtLinkContent.transform.position.y;
			UpdateChildState(_imgSourceBg, _imgSourceBg.transform.position.y < imgSourceHeightThreshold);
			UpdateChildState(_txtLinkName, _txtLinkName.transform.position.y < nameHeightThreshold);
			UpdateChildState(_txtLinkContent, _txtLinkContent.transform.position.y < contentHeightThreshold);
		}

		private void CacheChatLinkComponents()
		{
			if (WrappersManagerImpl.IsPatched(106))
			{
				WrappersManagerImpl.GetPatch(106).__Gen_Wrap_4(this);
				return;
			}
			foreach (Transform item in base.transform)
			{
				if (!(item.name != "ChatLinkItem(Clone)"))
				{
					_chatLinkItem = item.gameObject;
					_imgSourceBg = item.gameObject.transform.FindChildByName("LinkParrent/ChatBG/ImgLinkBG");
					_txtLinkName = item.gameObject.transform.FindChildByName("LinkParrent/ChatBG/TxtLinkName");
					_txtLinkContent = item.gameObject.transform.FindChildByName("LinkParrent/ChatBG/TxtLinkContent");
					break;
				}
			}
		}

		private Transform FindGrandchild(Transform parent, string targetName)
		{
			if (WrappersManagerImpl.IsPatched(108))
			{
				return WrappersManagerImpl.GetPatch(108).__Gen_Wrap_25(this, parent, targetName);
			}
			Transform transform = parent.Find(targetName);
			if (transform != null)
			{
				return transform;
			}
			for (int i = 0; i < 5; i++)
			{
			}
			foreach (Transform item in parent)
			{
				transform = item.Find(targetName);
				if (transform != null)
				{
					return transform;
				}
				foreach (Transform item2 in item)
				{
					_ = item2;
					transform = item.Find(targetName);
					if (transform != null)
					{
						return transform;
					}
				}
			}
			return null;
		}

		private void UpdateChildState(Transform target, bool shouldShow)
		{
			if (WrappersManagerImpl.IsPatched(107))
			{
				WrappersManagerImpl.GetPatch(107).__Gen_Wrap_24(this, target, shouldShow);
			}
			else if (target != null && target.gameObject.activeSelf != shouldShow)
			{
				target.gameObject.SetActive(shouldShow);
			}
		}

		private void OnTransformChildrenChanged()
		{
			if (WrappersManagerImpl.IsPatched(109))
			{
				WrappersManagerImpl.GetPatch(109).__Gen_Wrap_4(this);
			}
			else if (_chatLinkItem == null || !_chatLinkItem.activeInHierarchy)
			{
				CacheChatLinkComponents();
			}
		}
	}
}
