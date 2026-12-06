using UnityEngine;
using UnityEngine.EventSystems;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/UguiPointerDownSe")]
public class UguiPointerDownSe : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
	public AudioClip se;

	public SoundPlayMode playMode;

	public void OnPointerDown(PointerEventData data)
	{
		int pointerId = data.pointerId;
		if ((uint)(pointerId - -1) <= 1u)
		{
			PlaySe(playMode, se);
		}
	}

	private void PlaySe(SoundPlayMode mode, AudioClip clip)
	{
		if (clip != null)
		{
			SoundManager instance = SoundManager.GetInstance();
			if ((bool)instance)
			{
				instance.PlaySe(clip, clip.name, mode);
			}
			else
			{
				AudioSource.PlayClipAtPoint(clip, Vector3.zero);
			}
		}
	}

	public UguiPointerDownSe()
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
