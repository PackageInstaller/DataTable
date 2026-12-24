namespace YIUIFramework
{
	[AddComponentMenu("YIUI/CEdgeDetect")]
	public class CEdgeDetect : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		[SerializeField]
		private bool interact = true;

		public event Action OnEnterArea;

		public event Action OnExitArea;

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(1493))
			{
				WrappersManagerImpl.GetPatch(1493).__Gen_Wrap_11(this);
			}
		}

		public void SetInteract(bool value)
		{
			if (WrappersManagerImpl.IsPatched(1494))
			{
				WrappersManagerImpl.GetPatch(1494).__Gen_Wrap_22(this, value);
			}
			else
			{
				interact = value;
			}
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1495))
			{
				WrappersManagerImpl.GetPatch(1495).__Gen_Wrap_12(this, eventData);
			}
			else if (interact)
			{
				OnEnterArea?.Invoke();
			}
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1496))
			{
				WrappersManagerImpl.GetPatch(1496).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				if (!interact)
				{
					return;
				}
				foreach (GameObject item in eventData.hovered)
				{
					if (!(item == gameObject) && item.transform.IsChildOf(transform))
					{
						return;
					}
				}
				OnExitArea?.Invoke();
			}
		}
	}
}
