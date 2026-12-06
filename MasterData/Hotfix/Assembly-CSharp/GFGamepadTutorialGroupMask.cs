using System;
using UnityEngine;

public class GFGamepadTutorialGroupMask : GFGamepadGuideMask
{
	private const float GPBEKEMDMMF = 1f;

	private float NNLEMIBBEOP;

	public Action OnGamepadMaskClick;

	protected override void AADOHGMEKHM()
	{
		base.AADOHGMEKHM();
		GFGamepadGuideMask.masks.Add(this);
		NNLEMIBBEOP = 0f;
	}

	private void Update()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && NCLIFGJMABN.HMPIAHGAOHN() && NDLPBGGFIIO.NMEAPNCHJDD(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit) && Time.time - NNLEMIBBEOP > 1f)
		{
			NNLEMIBBEOP = Time.time;
			OnGamepadMaskClick?.Invoke();
		}
	}

	protected override void PMMCMFCDMEI()
	{
		base.PMMCMFCDMEI();
		GFGamepadGuideMask.masks.Remove(this);
	}
}
