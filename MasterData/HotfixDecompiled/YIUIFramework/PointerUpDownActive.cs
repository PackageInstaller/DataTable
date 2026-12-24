public class PointerUpDownActive : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	[SerializeField]
	private GameObject[] pointDownActives;

	[SerializeField]
	private GameObject[] pointUpActives;

	public void OnPointerDown(PointerEventData eventData)
	{
		if (WrappersManagerImpl.IsPatched(62))
		{
			WrappersManagerImpl.GetPatch(62).__Gen_Wrap_12(this, eventData);
		}
		else
		{
			Switch(isUp: false);
		}
	}

	public void Switch(bool isUp)
	{
		if (WrappersManagerImpl.IsPatched(63))
		{
			WrappersManagerImpl.GetPatch(63).__Gen_Wrap_22(this, isUp);
			return;
		}
		SwitchActive(pointDownActives, !isUp);
		SwitchActive(pointUpActives, isUp);
	}

	private void SwitchActive(GameObject[] gameObjects, bool active)
	{
		if (WrappersManagerImpl.IsPatched(64))
		{
			WrappersManagerImpl.GetPatch(64).__Gen_Wrap_24(this, gameObjects, active);
			return;
		}
		foreach (GameObject gameObject in gameObjects)
		{
			if ((bool)gameObject)
			{
				gameObject.SetActive(active);
			}
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (WrappersManagerImpl.IsPatched(65))
		{
			WrappersManagerImpl.GetPatch(65).__Gen_Wrap_12(this, eventData);
		}
		else
		{
			Switch(isUp: true);
		}
	}
}
