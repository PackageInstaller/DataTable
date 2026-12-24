public class PointerUpDownChangeColor : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	[SerializeField]
	private Color DonwColor = Color.black;

	[SerializeField]
	private Color UpColor = Color.black;

	[SerializeField]
	private MaskableGraphic component;

	public void SetColor(Color donwColor, Color upColor)
	{
		if (WrappersManagerImpl.IsPatched(66))
		{
			WrappersManagerImpl.GetPatch(66).__Gen_Wrap_25(this, donwColor, upColor);
			return;
		}
		DonwColor = donwColor;
		UpColor = upColor;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (WrappersManagerImpl.IsPatched(67))
		{
			WrappersManagerImpl.GetPatch(67).__Gen_Wrap_12(this, eventData);
		}
		else if ((bool)component)
		{
			component.color = DonwColor;
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (WrappersManagerImpl.IsPatched(68))
		{
			WrappersManagerImpl.GetPatch(68).__Gen_Wrap_12(this, eventData);
		}
		else if ((bool)component)
		{
			component.color = UpColor;
		}
	}
}
