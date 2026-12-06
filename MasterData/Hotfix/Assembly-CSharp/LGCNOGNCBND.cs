using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LGCNOGNCBND
{
	private EOICOPLMKAL HFFBNOLPGEK;

	private HEGCPBKNPCI NPCCBAOBGJA;

	private MMOPEINPKMF OBBBGJMBOFL;

	private float FGBPHFOBPIL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Button AHPKDCHMMLK;

	private ScrollListChild BCOGFCNNJGF;

	private ScrollListChild ODBIJHHEEID;

	private Image JLAOPHIJGLJ;

	private RectTransform EJGGFKJKHPB;

	private RectTransform LCJBOPKNICI;

	private Text ALECGJNLLNK;

	private Image GJMJBJBOALH;

	private Image HBNPALDAEOB;

	private Text MIFDJNKHAEC;

	private Animation EEDNBGAEAAL;

	private Button MNCNJLGEFJC;

	private void MJINOKCANJC(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<CBKFICBBIIB>.Instance.LHKFHFBCIJK(HFFBNOLPGEK.OMPKIALFHKL).hasMax && Singleton<IPBMGBAOIHH>.Instance.AMCJJLGKHLL(new List<uint> { HFFBNOLPGEK.OMPKIALFHKL }))
		{
			Singleton<IPBMGBAOIHH>.Instance.HAIKKBKHAHM(HFFBNOLPGEK.OMPKIALFHKL);
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(800807));
		}
	}

	private void LBCCEJJHPBL()
	{
		if (HFFBNOLPGEK == null || HFFBNOLPGEK.FFHKAFDGNAD == null || HFFBNOLPGEK.KHPNDKKKENF == null)
		{
			return;
		}
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.LLABCDOFIJG("Avatar", HFFBNOLPGEK.FFHKAFDGNAD.EIKDDGKKAMG);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(HFFBNOLPGEK.KHPNDKKKENF.MOLMKCBPIAH);
		if (HFFBNOLPGEK.GNJKHHNHNDO != null)
		{
			bool item = Singleton<CBKFICBBIIB>.Instance.LHKFHFBCIJK(HFFBNOLPGEK.OMPKIALFHKL).hasMax;
			BCOGFCNNJGF.gameObject.SetActive(value: true);
			BCOGFCNNJGF.PNIJEOPHBEE();
			NPCCBAOBGJA = new HEGCPBKNPCI(BCOGFCNNJGF.JBJILGPFMHJ());
			NPCCBAOBGJA.PKBKGFGNFBL(HFFBNOLPGEK);
			(uint nowShowExp, uint maxShowExp) tuple = Singleton<CBKFICBBIIB>.Instance.JNHEPGOODEC(HFFBNOLPGEK.OMPKIALFHKL);
			uint item2 = tuple.nowShowExp;
			uint item3 = tuple.maxShowExp;
			int a = Singleton<IPBMGBAOIHH>.Instance.OFICAGNHCAO(HFFBNOLPGEK.OMPKIALFHKL);
			int num = Singleton<IPBMGBAOIHH>.Instance.PNMALGNIKPF();
			a = Mathf.Min(a, num);
			ODBIJHHEEID.gameObject.SetActive(value: true);
			ODBIJHHEEID.PNIJEOPHBEE();
			OBBBGJMBOFL = new MMOPEINPKMF(ODBIJHHEEID.JBJILGPFMHJ());
			ALECGJNLLNK.text = $"<color=#ffcd4c>{item2}</color>/{item3}";
			if (item)
			{
				LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: false);
				EJGGFKJKHPB.KJKHOEOBEPE(JLDANEKNAAH: true);
				a = Singleton<IPBMGBAOIHH>.Instance.JPLKFLEEIIJ(a);
				num = Singleton<IPBMGBAOIHH>.Instance.JPLKFLEEIIJ(num);
				OBBBGJMBOFL.MPMFKFDPKNM(a, num);
				ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(810146);
				MIFDJNKHAEC.text = HOMJKCMHFCE.OEFJKLGKDEC(810146);
				HBNPALDAEOB.fillAmount = 0f;
			}
			else if (item2 >= item3)
			{
				LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: true);
				EJGGFKJKHPB.KJKHOEOBEPE(JLDANEKNAAH: false);
				OBBBGJMBOFL.AOEHIHKMOKG(a, num);
				MIFDJNKHAEC.text = $"<color=#ffcd4c>{a}</color>/{num}";
				HBNPALDAEOB.fillAmount = Mathf.Lerp(0.098f, 0.91f, (float)a / (float)num);
				HBNPALDAEOB.color = BJELBPNBMGF.JPDCCPKBBJJ((a >= num) ? "ffcd4c" : "2AC5EB");
			}
			else
			{
				LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: false);
				EJGGFKJKHPB.KJKHOEOBEPE(JLDANEKNAAH: false);
				OBBBGJMBOFL.AOEHIHKMOKG(a, num);
				MIFDJNKHAEC.text = $"<color=#ffcd4c>{a}</color>/{num}";
				HBNPALDAEOB.fillAmount = Mathf.Lerp(0.098f, 0.91f, (float)a / (float)num);
				HBNPALDAEOB.color = BJELBPNBMGF.JPDCCPKBBJJ((a >= num) ? "ffcd4c" : "2AC5EB");
			}
			GJMJBJBOALH.fillAmount = Mathf.Lerp(0.098f, 0.91f, (float)item2 / (float)item3);
			GJMJBJBOALH.color = BJELBPNBMGF.JPDCCPKBBJJ((item2 >= item3) ? "ffcd4c" : "FFF100");
		}
	}

	public LGCNOGNCBND(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BKLNOBHICGJ();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void LANGPACDPED(EOICOPLMKAL HFFBNOLPGEK)
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		EEDNBGAEAAL.Play();
		this.HFFBNOLPGEK = HFFBNOLPGEK;
		FGBPHFOBPIL = 0f;
		LBCCEJJHPBL();
	}

	private void OKDPPAHLMGK(GameObject PJIBLJBPEAO)
	{
		if (HFFBNOLPGEK.GNJKHHNHNDO != null && !CPCHHGOFGPK.NADKMOPHAHO())
		{
			uint num = Singleton<CBKFICBBIIB>.Instance.FKPBBLLPLKM(HFFBNOLPGEK.OMPKIALFHKL);
			if (num != 0)
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)num);
			}
		}
	}

	private void BKLNOBHICGJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = OKDPPAHLMGK;
		MHCKECCEIAH.DCCGIKDBLPO(MNCNJLGEFJC).onClick = MJINOKCANJC;
	}

	public void LKOLLIOIEBI()
	{
		if (IIOABMACGMK.gameObject.activeSelf)
		{
			FGBPHFOBPIL += Time.deltaTime;
			if (FGBPHFOBPIL > 1f)
			{
				LBCCEJJHPBL();
				FGBPHFOBPIL = 0f;
			}
		}
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		BCOGFCNNJGF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDormLoveVow");
		ODBIJHHEEID = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpVowProgress");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		EJGGFKJKHPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Max");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GJMJBJBOALH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ExpBar");
		HBNPALDAEOB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ExpBar_1");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		EEDNBGAEAAL = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation");
		MNCNJLGEFJC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnVow");
	}
}
