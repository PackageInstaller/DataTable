namespace YIUIFramework
{
	public class CMultiScrollDragRelay : MonoBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
	{
		private CMultiScroll _owner;

		public void Init(CMultiScroll owner)
		{
			if (WrappersManagerImpl.IsPatched(1502))
			{
				WrappersManagerImpl.GetPatch(1502).__Gen_Wrap_12(this, owner);
			}
			else
			{
				_owner = owner;
			}
		}

		public void OnInitializePotentialDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1524))
			{
				WrappersManagerImpl.GetPatch(1524).__Gen_Wrap_12(this, eventData);
			}
			else if (_owner != null && _owner.isActiveAndEnabled)
			{
				_owner.OnInitializePotentialDrag(eventData);
			}
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1525))
			{
				WrappersManagerImpl.GetPatch(1525).__Gen_Wrap_12(this, eventData);
			}
			else if (_owner != null && _owner.isActiveAndEnabled)
			{
				_owner.OnBeginDrag(eventData);
			}
		}

		public void OnDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1526))
			{
				WrappersManagerImpl.GetPatch(1526).__Gen_Wrap_12(this, eventData);
			}
			else if (_owner != null && _owner.isActiveAndEnabled)
			{
				_owner.OnDrag(eventData);
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1527))
			{
				WrappersManagerImpl.GetPatch(1527).__Gen_Wrap_12(this, eventData);
			}
			else if (_owner != null)
			{
				_owner.OnEndDrag(eventData);
			}
		}
	}
}
