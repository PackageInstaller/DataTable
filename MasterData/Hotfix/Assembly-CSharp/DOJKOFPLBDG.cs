using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DOJKOFPLBDG
{
	[CompilerGenerated]
	private sealed class FIBCGNKGIHK
	{
		public Action<DOJKOFPLBDG> clickEvt;

		public DOJKOFPLBDG _003C_003E4__this;

		public FIBCGNKGIHK()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void BKCCEEPOPLL(GameObject go)
		{
			clickEvt?.Invoke(_003C_003E4__this);
		}
	}

	private MDMJDHJHNHF NEEBPPIPBBP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Animator EOBHELMIIEL;

	private GFButton BHMBNPHKLKN;

	public MDMJDHJHNHF MDOEPDEILIN => NEEBPPIPBBP;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
	}

	public void PKBKGFGNFBL(MDMJDHJHNHF DMLAAAJAFLL)
	{
		NEEBPPIPBBP = DMLAAAJAFLL;
		if (NEEBPPIPBBP != null)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.LJKFCBPIPDA(MDOEPDEILIN.PCIDGPFCDKC);
		}
		else
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.EHPGOAAHIPF("Icon_Professional_ALL_W");
		}
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void OCJHPGDFPFE(bool JGOFOKFGDKI)
	{
		BHMBNPHKLKN.interactable = !JGOFOKFGDKI;
	}

	public DOJKOFPLBDG(Transform IIHMKDNGOAA, Action<DOJKOFPLBDG> BIHOLGMJIFL)
	{
		FIBCGNKGIHK CS_0024_003C_003E8__locals4 = new FIBCGNKGIHK();
		CS_0024_003C_003E8__locals4.clickEvt = BIHOLGMJIFL;
		base._002Ector();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(BHMBNPHKLKN).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.clickEvt?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
		};
	}
}
