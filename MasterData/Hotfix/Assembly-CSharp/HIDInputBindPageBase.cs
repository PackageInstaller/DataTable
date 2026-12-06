using System;
using CommonFrameWork;
using UnityEngine;

[Serializable]
public abstract class HIDInputBindPageBase : HIDInputMono
{
	protected MPHHOBGBBKB mStatus = MPHHOBGBBKB.UnHooked;

	[SerializeField]
	protected virtual MIIKKBHBBFB bindingType
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public bool IsRootPage => bindingType == MIIKKBHBBFB.RootPage;

	public bool IsGlobalPage => bindingType == MIIKKBHBBFB.GlobalPage;

	public bool IsSubPage => bindingType == MIIKKBHBBFB.SubPage;

	public MIIKKBHBBFB PageType => bindingType;

	public MPHHOBGBBKB Status
	{
		get
		{
			if (mStatus == MPHHOBGBBKB.None)
			{
				mStatus = MPHHOBGBBKB.UnHooked;
			}
			return mStatus;
		}
	}

	public abstract void LPGHBBNLIFA();

	public void LOBPLAJMABN()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			Singleton<NNIJOGMCHKA>.Instance.IGMBLNFGJFE(this);
		}
	}

	public abstract bool FKEGJICGHAG(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, HIDInputActionBinding HGAAIBGFCBO);

	public abstract bool MPLCALEGIII(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG);

	public abstract LMEDFHMFHBJ KDDJIHFFPHF(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG);

	public abstract void BFACPAECAPA();

	public abstract HIDInputActionBinding AFGJNKBKOBH(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG);

	public void IJHDOHIDJAF()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			Singleton<NNIJOGMCHKA>.Instance.HDIAOBHOEJP(this);
		}
	}

	public abstract void BLFKPGPENDP();

	public abstract void LNAGMGODIAE(HIDInputActionBinding HGAAIBGFCBO, bool NJHOOKGFIDN, bool HFCJENMMGEM = false);
}
