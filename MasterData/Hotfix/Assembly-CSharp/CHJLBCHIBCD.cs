using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CHJLBCHIBCD
{
	[CompilerGenerated]
	private sealed class JHBAHCCKDKE
	{
		public Action<IFJCCKIFPHC> onClick;

		public CHJLBCHIBCD _003C_003E4__this;

		public JHBAHCCKDKE()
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

		internal void AHJGIHDPLNG()
		{
			_003C_003E4__this.CDGEDHEMCBH.LHGNNBJCFLD(_003C_003E4__this.JPCDKDEOKMG.PNPKGJGDIMB && !_003C_003E4__this.JPCDKDEOKMG.CEBFNMDHFAA);
		}

		internal void IONALCKIEOG(GameObject go)
		{
			onClick?.OIGDDKFNLFK(_003C_003E4__this.JPCDKDEOKMG);
		}
	}

	private Dictionary<int, MJHJCPICCOD> NPFOFOHOBEP = new Dictionary<int, MJHJCPICCOD>();

	private HIMOBAGFBCF CDGEDHEMCBH;

	private IFJCCKIFPHC JPCDKDEOKMG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ACHMCPDFFNM;

	private Text AMFPGGLMNAH;

	private RectTransform MMCHBCCBLJP;

	private Button MDJMMBLOMJP;

	private Image EOAAGAGMPAC;

	private RectTransform GMJGMENDLDL;

	private ScrollListChild BNPPHGGBLOF;

	private RectTransform CNADEPEPMNC;

	private RectTransform JLBLDNOCPGP;

	private GFPSHighlight DIOIFNJHDHN;

	public void MHEEICBDOEE()
	{
		foreach (KeyValuePair<int, MJHJCPICCOD> item in NPFOFOHOBEP)
		{
			item.Value.MHEEICBDOEE();
		}
		NPFOFOHOBEP.Clear();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		MMCHBCCBLJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinished");
		MDJMMBLOMJP = EBPOFLJGDIC.GMBACJEEACH<Button>("mTrans_Receive");
		EOAAGAGMPAC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Progress");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		BNPPHGGBLOF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollItem_Atom");
		CNADEPEPMNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EmptyRewardSlot1");
		JLBLDNOCPGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EmptyRewardSlot2");
		DIOIFNJHDHN = EBPOFLJGDIC.GMBACJEEACH<GFPSHighlight>("mGFPSHighlight_WeeklyChallengeProgressItem");
	}

	private void PCHJACLDKCP()
	{
		ACHMCPDFFNM.text = JPCDKDEOKMG.LOFOELMBDBM;
		AMFPGGLMNAH.text = HOMJKCMHFCE.OEFJKLGKDEC(112016).LDCKJACLBFO(CPCHHGOFGPK.EJFGEPCKBFA(JPCDKDEOKMG.GPBFNMIBNGM), CPCHHGOFGPK.EJFGEPCKBFA(JPCDKDEOKMG.GEHEJEKGCGI));
		AMFPGGLMNAH.color = (JPCDKDEOKMG.PNPKGJGDIMB ? OGHFECDKBND.PFFBANLKLAO : OGHFECDKBND.BGOMBGMLEAC);
		EOAAGAGMPAC.fillAmount = JPCDKDEOKMG.DIKLJMOJEML();
		MMCHBCCBLJP.KJKHOEOBEPE(!JPCDKDEOKMG.PNPKGJGDIMB);
		MDJMMBLOMJP.KJKHOEOBEPE(JPCDKDEOKMG.PNPKGJGDIMB && !JPCDKDEOKMG.CEBFNMDHFAA);
		EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint").KJKHOEOBEPE(JPCDKDEOKMG.PNPKGJGDIMB && !JPCDKDEOKMG.CEBFNMDHFAA);
		GMJGMENDLDL.KJKHOEOBEPE(JPCDKDEOKMG.PNPKGJGDIMB && JPCDKDEOKMG.CEBFNMDHFAA);
		foreach (KeyValuePair<int, MJHJCPICCOD> item in NPFOFOHOBEP)
		{
			item.Value.MHEEICBDOEE();
		}
		NPFOFOHOBEP.Clear();
		for (int i = 0; i < JPCDKDEOKMG.AGIAEBKPEIM.OMLJOLDNBOE.Count; i++)
		{
			if (!NPFOFOHOBEP.TryGetValue(i, out var value))
			{
				value = new MJHJCPICCOD(BNPPHGGBLOF.GHHMGPGKEBD());
				NPFOFOHOBEP.set_Item(i, value);
			}
			value.AGBIEHDPONB(HOMJKCMHFCE.OMFPOKKFHHO(JPCDKDEOKMG.AGIAEBKPEIM.OMLJOLDNBOE[i]), (int)JPCDKDEOKMG.AGIAEBKPEIM.DNKINNAGKKE[i], 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			value.HOODHEPCCMM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		int count = JPCDKDEOKMG.AGIAEBKPEIM.OMLJOLDNBOE.Count;
		CNADEPEPMNC.KJKHOEOBEPE(count <= 0);
		JLBLDNOCPGP.KJKHOEOBEPE(count <= 1);
		CNADEPEPMNC.SetAsLastSibling();
		JLBLDNOCPGP.SetAsLastSibling();
	}

	public CHJLBCHIBCD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(HIMOBAGFBCF NNDIEAFJEBN, IFJCCKIFPHC DMLAAAJAFLL, Action<IFJCCKIFPHC> FAPMMFAGJFE)
	{
		JHBAHCCKDKE CS_0024_003C_003E8__locals7 = new JHBAHCCKDKE();
		CS_0024_003C_003E8__locals7.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		JPCDKDEOKMG = DMLAAAJAFLL;
		CDGEDHEMCBH = NNDIEAFJEBN;
		MDJMMBLOMJP.HNHNMLLJGOI((GameObject go) =>
		{
			CS_0024_003C_003E8__locals7.onClick?.OIGDDKFNLFK(CS_0024_003C_003E8__locals7._003C_003E4__this.JPCDKDEOKMG);
		});
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			DIOIFNJHDHN.OBDCMCFKGJD(() =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.CDGEDHEMCBH.LHGNNBJCFLD(CS_0024_003C_003E8__locals7._003C_003E4__this.JPCDKDEOKMG.PNPKGJGDIMB && !CS_0024_003C_003E8__locals7._003C_003E4__this.JPCDKDEOKMG.CEBFNMDHFAA);
			});
		}
		PCHJACLDKCP();
	}
}
