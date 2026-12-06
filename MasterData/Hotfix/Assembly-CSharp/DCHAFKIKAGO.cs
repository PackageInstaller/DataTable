using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DCHAFKIKAGO
{
	private uint HHIGMHJBDFC;

	private uint JDELLKJPCJH;

	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform GOCCGKIDBLE;

	private Text MDPHBEDHNFI;

	private Text ALECGJNLLNK;

	private ScrollListChild FAALMOIFKAC;

	private Button GLPJIOOPPGJ;

	private Button NMLEDDFACCG;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	private SmoothMask MDGEMPAAABJ;

	private void FFOIIHJFIBC()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
	}

	private void FHFNGGGOEKD(GameObject PJIBLJBPEAO)
	{
		List<uint> list = JHJDMJIDBAH(HHIGMHJBDFC);
		Singleton<LPLPFHDNJHM>.Instance.GIHDLJJCEOL(JDELLKJPCJH, list.ToArray(), (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
				{
					_ = 7;
					/*Error near IL_0001: Unknown opcode: 0xE3*/;
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	private List<uint> JHJDMJIDBAH(uint IHCHOJFOAAJ)
	{
		List<uint> list = new List<uint>();
		while (Singleton<LPLPFHDNJHM>.Instance.PDGJLOLEHNK(IHCHOJFOAAJ) == 1)
		{
			list.Add(IHCHOJFOAAJ);
			PPINCBMOFCF dataById = LKPKEOCIFAI.BDLGJJAIIMI.GetDataById(IHCHOJFOAAJ);
			if (dataById.CLDLIGCIGFA == 0)
			{
				break;
			}
			IHCHOJFOAAJ = dataById.DMJJLPHPDGF;
		}
		return list;
	}

	[CompilerGenerated]
	private void FKBMOBFIBAL()
	{
		_ = 7;
		/*Error near IL_0001: Unknown opcode: 0xE3*/;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		FFOIIHJFIBC();
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void PKBKGFGNFBL(uint BBADBPKMNDA, uint HNPMAKOFEGO)
	{
		HHIGMHJBDFC = HNPMAKOFEGO;
		JDELLKJPCJH = BBADBPKMNDA;
		PPINCBMOFCF dataById = LKPKEOCIFAI.BDLGJJAIIMI.GetDataById(HNPMAKOFEGO);
		MDPHBEDHNFI.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		uint num = Singleton<LPLPFHDNJHM>.Instance.NMOEJPCPDPL(HNPMAKOFEGO);
		ALECGJNLLNK.text = $"{num}/{dataById.HBKAGACFDJP}";
		MDGEMPAAABJ.FillAmount = (float)num / (float)dataById.HBKAGACFDJP;
		int num2 = Singleton<LPLPFHDNJHM>.Instance.PDGJLOLEHNK(HNPMAKOFEGO);
		GMJGMENDLDL.gameObject.SetActive(num2 == 2);
		BPANIINPJPH.gameObject.SetActive(num2 == 0);
		NMLEDDFACCG.gameObject.SetActive(num2 == 1);
		GLPJIOOPPGJ.gameObject.SetActive(value: false);
		PPINCBMOFCF dataById2 = LKPKEOCIFAI.BDLGJJAIIMI.GetDataById(HNPMAKOFEGO);
		GOCCGKIDBLE.gameObject.SetActive(dataById2.CLDLIGCIGFA != 0);
		FFOIIHJFIBC();
		for (int i = 0; i < dataById.BNILCAFJPPH.OMLJOLDNBOE.Count; i++)
		{
			uint iHCHOJFOAAJ = dataById.BNILCAFJPPH.OMLJOLDNBOE[i];
			uint iNBEPFFJIJG = dataById.BNILCAFJPPH.DNKINNAGKKE[i];
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
			mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, (int)iNBEPFFJIJG, 0L);
			JHDGFPINPLC.Add(mJHJCPICCOD);
		}
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = FHFNGGGOEKD;
	}

	[CompilerGenerated]
	private void KNLDEPFGFLG(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				_ = 7;
				/*Error near IL_0001: Unknown opcode: 0xE3*/;
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GOCCGKIDBLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTips");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GLPJIOOPPGJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoto");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		MDGEMPAAABJ = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_ProgressBar");
	}

	public DCHAFKIKAGO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
