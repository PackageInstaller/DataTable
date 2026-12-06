using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MPEKJJEANNN
{
	private uint HHIGMHJBDFC;

	private Action<uint> NNCOKHGMMKC;

	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private ScrollListChild FAALMOIFKAC;

	private Button GLPJIOOPPGJ;

	private Button NMLEDDFACCG;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GLPJIOOPPGJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoto");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ)
	{
		HHIGMHJBDFC = IHCHOJFOAAJ;
		GFDAHGDBCJG dataById = LKPKEOCIFAI.BLCBKGPCDLC.GetDataById(IHCHOJFOAAJ);
		MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH);
		KKGGKIDOGJK();
		for (int i = 0; i < dataById.NLDIEBOKMDP.OMLJOLDNBOE.Count; i++)
		{
			uint iHCHOJFOAAJ = dataById.NLDIEBOKMDP.OMLJOLDNBOE[i];
			uint iNBEPFFJIJG = dataById.NLDIEBOKMDP.DNKINNAGKKE[i];
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
			mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, (int)iNBEPFFJIJG, 0L);
			JHDGFPINPLC.Add(mJHJCPICCOD);
		}
		OJHGAFLCGFF();
		OJEBPCEDGBL();
	}

	private void FHFNGGGOEKD(GameObject PJIBLJBPEAO)
	{
		NNCOKHGMMKC?.Invoke(HHIGMHJBDFC);
	}

	public void MHEEICBDOEE()
	{
		KKGGKIDOGJK();
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void OJHGAFLCGFF()
	{
		int num = Singleton<JEFAJDDPMFO>.Instance.PDGJLOLEHNK(HHIGMHJBDFC);
		BPANIINPJPH.gameObject.SetActive(num == 0);
		NMLEDDFACCG.gameObject.SetActive(num == 1);
		GLPJIOOPPGJ.gameObject.SetActive(value: false);
		GMJGMENDLDL.gameObject.SetActive(num == 2);
		for (int i = 0; i < JHDGFPINPLC.Count; i++)
		{
			JHDGFPINPLC.get_Item(i).OEHACFHOMIH(num == 2);
		}
	}

	public MPEKJJEANNN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = FHFNGGGOEKD;
	}

	public void JMBIMIDECAE(Action<uint> GLOMABFJPLO)
	{
		NNCOKHGMMKC = GLOMABFJPLO;
	}

	private void KKGGKIDOGJK()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
