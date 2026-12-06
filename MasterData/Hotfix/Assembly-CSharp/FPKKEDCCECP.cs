using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FPKKEDCCECP
{
	private JGBDPAFHCOJ FCCAIMEGIKH;

	private int GBFDGLCHEBG;

	private List<Transform> OMPHGICNKLO = new List<Transform>();

	private bool FBIPNIBICGL = true;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton GCJCMIONHLJ;

	private Text ALECGJNLLNK;

	private RectTransform PJPPICIFPCH;

	private RectTransform ECDNALKABAH;

	private Animator LLJAHEKFGPE;

	private RectTransform ONCBDDEICML;

	private RectTransform CLMPAPHJOFA;

	public FPKKEDCCECP(Transform IIHMKDNGOAA, JGBDPAFHCOJ NMMILDIJDLE)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FCCAIMEGIKH = NMMILDIJDLE;
		MHCKECCEIAH.DCCGIKDBLPO(GCJCMIONHLJ).onClick = HPOMOPFMMLA;
		FBIPNIBICGL = true;
		for (int i = 0; i < 4; i++)
		{
			if (i >= PJPPICIFPCH.childCount)
			{
				Object.Instantiate(ECDNALKABAH, PJPPICIFPCH, worldPositionStays: false);
			}
			OMPHGICNKLO.Add(PJPPICIFPCH.GetChild(i));
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		int index = Singleton<IDIKFEAIMIJ>.Instance.DJELGKODPBN.get_Item(GBFDGLCHEBG);
		ulong eBBDFJIBJKH = Singleton<IDIKFEAIMIJ>.Instance.PJPJILKCMFH[index];
		List<PPBLPOHELCD> list = FCCAIMEGIKH.IDJCAJEGJEG.NEAGCEMNBGG(eBBDFJIBJKH);
		int num = 0;
		bool flag = false;
		for (int i = 0; i < 4; i++)
		{
			OMPHGICNKLO.get_Item(i).KJKHOEOBEPE(list.Count > i);
			if (list.Count > i)
			{
				PPBLPOHELCD pPBLPOHELCD = list.get_Item(i);
				PACDLCIAFCK.LENPMNLPDAK(OMPHGICNKLO.get_Item(i), pPBLPOHELCD, FCCAIMEGIKH.IDJCAJEGJEG);
				num += pPBLPOHELCD.BJCIDJFDBED / 10;
				flag = flag || pPBLPOHELCD.BJCIDJFDBED / 10 < 100;
			}
		}
		ONCBDDEICML.KJKHOEOBEPE(num >= list.Count * 150 && !flag && FBIPNIBICGL);
		CLMPAPHJOFA.KJKHOEOBEPE(num >= list.Count * 150 && !flag && !FBIPNIBICGL);
		FBIPNIBICGL = false;
		LLJAHEKFGPE.SetBool("Choose", FCCAIMEGIKH.PLNDEKDFFBJ == JFDBEBMJNEE);
		string text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(254015), JFDBEBMJNEE + 1);
		string text2 = string.Format(arg0: (num > FCCAIMEGIKH.NAOGMDGDHKD) ? $"<color=#00b77d>+{num}%</color>" : ((num >= FCCAIMEGIKH.NAOGMDGDHKD) ? $"+{num}%" : $"<color=#cf473e>+{num}%</color>"), format: HOMJKCMHFCE.OEFJKLGKDEC(254017));
		ALECGJNLLNK.text = text + text2;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCJCMIONHLJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Choose");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		PJPPICIFPCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AttrParent");
		ECDNALKABAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AttrItem");
		LLJAHEKFGPE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Choose");
		ONCBDDEICML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLight");
		CLMPAPHJOFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLight01");
	}

	private void HPOMOPFMMLA(GameObject PJIBLJBPEAO)
	{
		FCCAIMEGIKH.BHMGLFGDPGC(GBFDGLCHEBG);
	}
}
