using System;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

namespace UI._3DModel.FacilityBarrack.FacilityBarrackModelInteract;

[DisallowMultipleComponent]
public class FacilityBarrackModelInteract : MonoBehaviour
{
	public NKMLDIEEAHL facilityBarrackModelExcuteEnum = NKMLDIEEAHL.None;

	public HCDHDIEDHGC facilityBarrackModelInteractMessage = new HCDHDIEDHGC(NKMLDIEEAHL.None, null);

	public IDisposable Subscribe;

	public virtual void DOPEPMNAEKH()
	{
	}

	public virtual void KNADEHHDPEF()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(KDPKPGFBFNK(), facilityBarrackModelInteractMessage);
	}

	public virtual void OnEnable()
	{
	}

	internal virtual uint KDPKPGFBFNK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void Awake()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(31501u, EONEIMBEEIF);
	}

	public virtual void OnDisable()
	{
	}

	public virtual void EONEIMBEEIF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((bool)DKMPBDOFJNA.PGLIFEADPLM)
		{
			DOPEPMNAEKH();
		}
		else
		{
			FKBEHNIDJED();
		}
	}

	public virtual void OnDestroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(31501u, EONEIMBEEIF);
	}

	public virtual void FKBEHNIDJED()
	{
		Subscribe?.Dispose();
	}
}
