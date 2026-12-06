using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.SDK;
using MICASDK;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JPLPBAEFHDP
{
	[CompilerGenerated]
	private sealed class PIBNDMLFBHC
	{
		public ONFEOKGDFMJ config;

		public JPLPBAEFHDP _003C_003E4__this;

		public Action _003C_003E9__4;

		public FPMEMJGMAJF _003C_003E9__3;

		internal void PAFDINKFOHP(GameObject o)
		{
			Singleton<OKFGMLFEPHC>.Instance.MHJMNKAIKIP(config.IHCHOJFOAAJ, (int code) =>
			{
				if (code == -1000001)
				{
					PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
					{
						if (!(_003C_003E4__this.IIOABMACGMK == null))
						{
							_003C_003E4__this.MDJMMBLOMJP.gameObject.SetActive(value: false);
							_003C_003E4__this.GNKBEFFADIE.gameObject.SetActive(value: true);
						}
					});
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
				}
			});
		}

		internal void LLGIGHIACDN()
		{
			if (!(_003C_003E4__this.IIOABMACGMK == null))
			{
				_003C_003E4__this.MDJMMBLOMJP.gameObject.SetActive(value: false);
				_003C_003E4__this.GNKBEFFADIE.gameObject.SetActive(value: true);
			}
		}

		internal void AHJGIHDPLNG(GameObject o)
		{
			Singleton<OKFGMLFEPHC>.Instance.HNHJEDFHEEP(config.IHCHOJFOAAJ);
			_003C_003E4__this.IHPLCLABJPD.gameObject.SetActive(value: false);
			_003C_003E4__this.MDJMMBLOMJP.gameObject.SetActive(value: true);
			if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(config.IAEENNJJCLB))
			{
				HELGKFALMAF.FJCKNDEFDKB(config.NHJLBBCFBII, DBCBNIIACHO.OutSourceURL);
			}
		}

		internal void NNPGPJGHMOD(int code)
		{
			if (code != -1000001)
			{
				return;
			}
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				if (!(_003C_003E4__this.IIOABMACGMK == null))
				{
					_003C_003E4__this.MDJMMBLOMJP.gameObject.SetActive(value: false);
					_003C_003E4__this.GNKBEFFADIE.gameObject.SetActive(value: true);
				}
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}

		internal void IONALCKIEOG(GameObject o)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuidingActivityExplainDialog, config.IHCHOJFOAAJ);
		}

		public PIBNDMLFBHC()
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

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private GFButton IHPLCLABJPD;

	private GFButton MDJMMBLOMJP;

	private RectTransform GNKBEFFADIE;

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public JPLPBAEFHDP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(ONFEOKGDFMJ OHOBGIGFMNL)
	{
		PIBNDMLFBHC CS_0024_003C_003E8__locals21 = new PIBNDMLFBHC();
		CS_0024_003C_003E8__locals21.config = OHOBGIGFMNL;
		CS_0024_003C_003E8__locals21._003C_003E4__this = this;
		GCLAMIDCKEG.gameObject.SetActive(!MFOJJCADFLK.FNGCCMMKDEK(CS_0024_003C_003E8__locals21.config.HJANMMINPGN));
		if (!MFOJJCADFLK.FNGCCMMKDEK(CS_0024_003C_003E8__locals21.config.HJANMMINPGN))
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.CEJALICDPPC(CS_0024_003C_003E8__locals21.config.HJANMMINPGN);
		}
		GEAEPJCBPKE gEAEPJCBPKE = Singleton<OKFGMLFEPHC>.Instance.ONGIAJCCOKF(CS_0024_003C_003E8__locals21.config.IHCHOJFOAAJ);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(CS_0024_003C_003E8__locals21.config.FOCMHLKGOKE);
		if (gEAEPJCBPKE != null)
		{
			if (Singleton<OKFGMLFEPHC>.Instance.EOGLFFGCAAF(CS_0024_003C_003E8__locals21.config.IHCHOJFOAAJ))
			{
				IHPLCLABJPD.gameObject.SetActive(value: false);
				MDJMMBLOMJP.gameObject.SetActive(gEAEPJCBPKE.BFNMHCFDELN != NMKOLJCEHFA.Getted);
			}
			else
			{
				IHPLCLABJPD.gameObject.SetActive(gEAEPJCBPKE.BFNMHCFDELN == NMKOLJCEHFA.None);
				MDJMMBLOMJP.gameObject.SetActive(gEAEPJCBPKE.BFNMHCFDELN == NMKOLJCEHFA.Checked);
			}
			GNKBEFFADIE.gameObject.SetActive(gEAEPJCBPKE.BFNMHCFDELN == NMKOLJCEHFA.Getted);
		}
		else
		{
			IHPLCLABJPD.gameObject.SetActive(!Singleton<OKFGMLFEPHC>.Instance.EOGLFFGCAAF(CS_0024_003C_003E8__locals21.config.IHCHOJFOAAJ));
			MDJMMBLOMJP.gameObject.SetActive(Singleton<OKFGMLFEPHC>.Instance.EOGLFFGCAAF(CS_0024_003C_003E8__locals21.config.IHCHOJFOAAJ));
			GNKBEFFADIE.gameObject.SetActive(value: false);
		}
		if (MFOJJCADFLK.FNGCCMMKDEK(CS_0024_003C_003E8__locals21.config.NHJLBBCFBII))
		{
			MHCKECCEIAH.DCCGIKDBLPO(IHPLCLABJPD).onClick = (GameObject o) =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuidingActivityExplainDialog, CS_0024_003C_003E8__locals21.config.IHCHOJFOAAJ);
			};
		}
		else
		{
			MHCKECCEIAH.DCCGIKDBLPO(IHPLCLABJPD).onClick = (GameObject o) =>
			{
				Singleton<OKFGMLFEPHC>.Instance.HNHJEDFHEEP(CS_0024_003C_003E8__locals21.config.IHCHOJFOAAJ);
				CS_0024_003C_003E8__locals21._003C_003E4__this.IHPLCLABJPD.gameObject.SetActive(value: false);
				CS_0024_003C_003E8__locals21._003C_003E4__this.MDJMMBLOMJP.gameObject.SetActive(value: true);
				if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(CS_0024_003C_003E8__locals21.config.IAEENNJJCLB))
				{
					HELGKFALMAF.FJCKNDEFDKB(CS_0024_003C_003E8__locals21.config.NHJLBBCFBII, DBCBNIIACHO.OutSourceURL);
				}
			};
		}
		MHCKECCEIAH.DCCGIKDBLPO(MDJMMBLOMJP).onClick = (GameObject o) =>
		{
			Singleton<OKFGMLFEPHC>.Instance.MHJMNKAIKIP(CS_0024_003C_003E8__locals21.config.IHCHOJFOAAJ, (int code) =>
			{
				if (code == -1000001)
				{
					PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
					{
						if (!(CS_0024_003C_003E8__locals21._003C_003E4__this.IIOABMACGMK == null))
						{
							CS_0024_003C_003E8__locals21._003C_003E4__this.MDJMMBLOMJP.gameObject.SetActive(value: false);
							CS_0024_003C_003E8__locals21._003C_003E4__this.GNKBEFFADIE.gameObject.SetActive(value: true);
						}
					});
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
				}
			});
		};
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		IHPLCLABJPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mTrans_Goto");
		MDJMMBLOMJP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mTrans_Receive");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
