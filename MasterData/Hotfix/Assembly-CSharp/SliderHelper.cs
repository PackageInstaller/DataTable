using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class SliderHelper : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IEndDragHandler, IBeginDragHandler
{
	public int m_BeginDragSoundId;

	public int m_EndDragSoundId;

	public int m_PointerDownSoundId;

	public int m_PointerUpSoundId;

	public int m_ValueChangeSoundId;

	public void BDKNOKGCHKB(float IMBDBDFDNLH)
	{
		CGBMGEDJEOK.MMHPCCHOEDP(m_ValueChangeSoundId, GCKPICGHAPN: true);
	}

	private void OnDisable()
	{
		GetComponent<Slider>().onValueChanged.RemoveListener(BDKNOKGCHKB);
	}

	public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		CGBMGEDJEOK.MMHPCCHOEDP(m_BeginDragSoundId, GCKPICGHAPN: true);
	}

	public SliderHelper()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		CGBMGEDJEOK.MMHPCCHOEDP(m_PointerDownSoundId, GCKPICGHAPN: true);
	}

	public void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		CGBMGEDJEOK.MMHPCCHOEDP(m_EndDragSoundId, GCKPICGHAPN: true);
	}

	private void Awake()
	{
		GetComponent<Slider>().onValueChanged.AddListener(BDKNOKGCHKB);
	}

	public void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		CGBMGEDJEOK.MMHPCCHOEDP(m_PointerUpSoundId, GCKPICGHAPN: true);
	}
}
