using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DMBKEHODEHE
{
	public enum IMEAGNCLCNI
	{
		Weapon = 1,
		Equip,
		Bag,
		Stash,
		QuickSlot,
		Season
	}

	[CompilerGenerated]
	private sealed class DOKJHOHOLHF
	{
		public Action callback;

		internal void BGJEEKCAHIN(GameObject o)
		{
			callback?.Invoke();
		}

		public DOKJHOHOLHF()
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
	}

	public static Dictionary<IMEAGNCLCNI, string> MHEOFPKFHEI = new Dictionary<IMEAGNCLCNI, string>
	{
		{
			IMEAGNCLCNI.Weapon,
			"UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_Weapon"
		},
		{
			IMEAGNCLCNI.Equip,
			"UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_TabEquipment"
		},
		{
			IMEAGNCLCNI.Bag,
			"UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_TabPag"
		},
		{
			IMEAGNCLCNI.Stash,
			"UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_Stash"
		},
		{
			IMEAGNCLCNI.QuickSlot,
			"UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_QuickSlot"
		},
		{
			IMEAGNCLCNI.Season,
			"UIRes/Atlas/ES/Season/Icon_ESSeasonLogo_1"
		}
	};

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton GOJONAKGHHL;

	private Image GCLAMIDCKEG;

	private Animator MIDACMAKBKC;

	public void MHEEICBDOEE()
	{
	}

	public void CBPCLMFBBAI(bool EJFIDFBKJKB)
	{
		GOJONAKGHHL.interactable = !EJFIDFBKJKB;
	}

	public DMBKEHODEHE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GOJONAKGHHL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ESPropsQuickComItem");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		MIDACMAKBKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ESPropsQuickComItem");
	}

	public void BBMFFFNGJKJ(Action JJKNCOLEFOO)
	{
		DOKJHOHOLHF CS_0024_003C_003E8__locals2 = new DOKJHOHOLHF();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		MHCKECCEIAH.DCCGIKDBLPO(GOJONAKGHHL).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		};
	}

	public void HACMGHNIMIE(IMEAGNCLCNI PAPJDGEPNMB)
	{
		if (MHEOFPKFHEI.TryGetValue(PAPJDGEPNMB, out var value))
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.OOIALDOLBOF(value);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
