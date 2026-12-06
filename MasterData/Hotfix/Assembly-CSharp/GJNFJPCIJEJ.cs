using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GJNFJPCIJEJ
{
	[CompilerGenerated]
	private uint ENKOHPAHDIL__BackingField;

	private Action<uint> JPFDJCBIIKB;

	private bool PNPKGJGDIMB;

	private List<MJHJCPICCOD> OEGEFIMONFI = new List<MJHJCPICCOD>();

	private List<MPCAEBJJGFD> ILGGFPCLDGM = new List<MPCAEBJJGFD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EGGFMCMCMOK;

	private Button NMLEDDFACCG;

	private ScrollListChild KOAOKFEEHHA;

	private Image DFPALKFMADL;

	private RectTransform HJACHMMDFAL;

	private RectTransform GMJGMENDLDL;

	private RectTransform KKMMGECEJFO;

	private RectTransform BGEIEBECFHN;

	private RectTransform EDKBGHAIHEI;

	private RectTransform HLPHBIFMDFN;

	private RectTransform MDJMMBLOMJP;

	public uint IHCHOJFOAAJ
	{
		[CompilerGenerated]
		get
		{
			return ENKOHPAHDIL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ENKOHPAHDIL__BackingField = value;
		}
	}

	public GJNFJPCIJEJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = IHFNCJFDNOJ;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = null;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		DFPALKFMADL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar");
		HJACHMMDFAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Item");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		KKMMGECEJFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotFinished");
		BGEIEBECFHN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDecoNormal");
		EDKBGHAIHEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDeco");
		HLPHBIFMDFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpProgressBar");
		MDJMMBLOMJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Receive");
	}

	private void HHJFKIFEALP(bool PNPKGJGDIMB)
	{
		this.PNPKGJGDIMB = PNPKGJGDIMB;
		KKMMGECEJFO.KJKHOEOBEPE(!PNPKGJGDIMB);
	}

	public void KLGKJEGPMID(Action<uint> JJKNCOLEFOO)
	{
		JPFDJCBIIKB = JJKNCOLEFOO;
	}

	private void IHFNCJFDNOJ(GameObject ILBHDFODPJI)
	{
		JPFDJCBIIKB?.Invoke(IHCHOJFOAAJ);
	}

	private void MODEKFBNGND()
	{
		for (int i = 0; i < ILGGFPCLDGM.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (i < OEGEFIMONFI.Count)
			{
				mJHJCPICCOD = OEGEFIMONFI.get_Item(i);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(KOAOKFEEHHA.JBJILGPFMHJ());
				OEGEFIMONFI.Add(mJHJCPICCOD);
			}
			OEGEFIMONFI.get_Item(i).FPNPPHIPMGF(JMIBAFKJDJF: true);
			mJHJCPICCOD.AGBIEHDPONB(HOMJKCMHFCE.OMFPOKKFHHO(ILGGFPCLDGM.get_Item(i).IMJMMNPMIEH), ILGGFPCLDGM.get_Item(i).INBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		}
		for (int j = ILGGFPCLDGM.Count; j < OEGEFIMONFI.Count; j++)
		{
			OEGEFIMONFI.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
	}

	public void BHHGAGMDCOK(bool KKCICDCIBHO)
	{
		MDJMMBLOMJP.KJKHOEOBEPE(PNPKGJGDIMB && !KKCICDCIBHO);
		GMJGMENDLDL.KJKHOEOBEPE(KKCICDCIBHO);
	}

	public void PKBKGFGNFBL(KOKAKOFIFFO OHOBGIGFMNL, uint EHHIIFIMNMA)
	{
		IHCHOJFOAAJ = OHOBGIGFMNL.IHCHOJFOAAJ;
		if (EHHIIFIMNMA > OHOBGIGFMNL.ELFHGHBOKBE)
		{
			EHHIIFIMNMA = OHOBGIGFMNL.ELFHGHBOKBE;
		}
		string arg = ((EHHIIFIMNMA >= OHOBGIGFMNL.ELFHGHBOKBE) ? "000000" : "f26c1c");
		EGGFMCMCMOK.text = string.Format(OHOBGIGFMNL.CKDEHPPKOEB.EFBNCCHMFCE, $"<color=#{arg}>{EHHIIFIMNMA}</color>");
		DFPALKFMADL.fillAmount = (float)EHHIIFIMNMA / (float)OHOBGIGFMNL.ELFHGHBOKBE;
		ILGGFPCLDGM.Clear();
		foreach (KeyValuePair<uint, uint> item2 in OHOBGIGFMNL.MJBEIBBKNIN)
		{
			MPCAEBJJGFD item = new MPCAEBJJGFD
			{
				IMJMMNPMIEH = (int)item2.Key,
				INBEPFFJIJG = (int)item2.Value
			};
			ILGGFPCLDGM.Add(item);
		}
		ILGGFPCLDGM.Sort((MPCAEBJJGFD a, MPCAEBJJGFD b) =>
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(a.IMJMMNPMIEH);
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(b.IMJMMNPMIEH);
			if (dataById.LLHOLOLDGHL == dataById2.LLHOLOLDGHL)
			{
				if (dataById.IHCHOJFOAAJ <= dataById2.IHCHOJFOAAJ)
				{
					return -1;
				}
				return 1;
			}
			return (dataById.LLHOLOLDGHL > dataById2.LLHOLOLDGHL) ? 1 : (-1);
		});
		MODEKFBNGND();
		HHJFKIFEALP(EHHIIFIMNMA >= OHOBGIGFMNL.ELFHGHBOKBE);
	}
}
