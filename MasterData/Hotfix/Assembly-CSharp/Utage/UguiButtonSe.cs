using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/UguiButtonSe")]
public class UguiButtonSe : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, ISubmitHandler, IMoveHandler
{
	private Selectable selectable;

	public AudioClip clicked;

	public AudioClip highlited;

	public SoundPlayMode clickedPlayMode;

	public SoundPlayMode highlitedPlayMode;

	private Selectable Selectable => LHNGKALMHLN.MCJFCCOOKJM(this, ref selectable);

	public void OnPointerClick(PointerEventData data)
	{
		int pointerId = data.pointerId;
		if ((uint)(pointerId - -1) <= 1u)
		{
			PlayeSe(clickedPlayMode, clicked);
		}
	}

	public void OnPointerEnter(PointerEventData data)
	{
		PlayeSe(highlitedPlayMode, highlited);
	}

	public void OnSubmit(BaseEventData eventData)
	{
		PlayeSe(clickedPlayMode, clicked);
	}

	public void OnMove(AxisEventData eventData)
	{
		if (!(eventData.selectedObject == gameObject))
		{
			PlayeSe(highlitedPlayMode, highlited);
		}
	}

	private void PlayeSe(SoundPlayMode playMode, AudioClip clip)
	{
		if (!(Selectable == null) && Selectable.interactable && clip != null && !SoundManager.GetInstance())
		{
			AudioSource.PlayClipAtPoint(clip, Vector3.zero);
		}
	}

	public UguiButtonSe()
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
}
