using System;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

namespace UI._3DModel.FacilityBarrack.FacilityLoungeModelInteract;

[DisallowMultipleComponent]
public class FacilityLoungeModelInteract : MonoBehaviour
{
	public FAMGGOOGBPM facilityLoungeModelExcuteEnum = FAMGGOOGBPM.None;

	public NPMKFBENPNB facilityLoungeModelInteractMessage = new NPMKFBENPNB(FAMGGOOGBPM.None, null);

	public IDisposable Subscribe;

	public virtual void OnDestroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(31501u, EONEIMBEEIF);
	}

	public virtual void OnEnable()
	{
	}

	public virtual void DOPEPMNAEKH()
	{
	}

	public virtual void KNADEHHDPEF()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(KDPKPGFBFNK(), facilityLoungeModelInteractMessage);
	}

	private void Awake()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(31501u, EONEIMBEEIF);
	}

	internal virtual uint KDPKPGFBFNK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void OnDisable()
	{
		FKBEHNIDJED();
	}

	public virtual void FKBEHNIDJED()
	{
		Subscribe?.Dispose();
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
}
