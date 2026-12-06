using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OOFOEEAPFJM
{
	private uint HHIGMHJBDFC;

	private uint JDELLKJPCJH;

	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	private Action PDKHPNJPKJH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HFGHFMJGDEH;

	private Text ALECGJNLLNK;

	private RectTransform CILAKNEDOOF;

	private RectTransform DCHGFHLMKMJ;

	private Button NMLEDDFACCG;

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = FHFNGGGOEKD;
	}

	private void OKCIDFPCPOB(JHCFGJPMEPJ GLDNHPMNLLD)
	{
		if (JHDGFPINPLC == null)
		{
			JHDGFPINPLC = new List<MJHJCPICCOD>();
		}
		for (int i = JHDGFPINPLC.Count; i < GLDNHPMNLLD.OMLJOLDNBOE.Count; i++)
		{
			JHDGFPINPLC.Add(null);
		}
		for (int j = 0; j < GLDNHPMNLLD.OMLJOLDNBOE.Count; j++)
		{
			uint iHCHOJFOAAJ = GLDNHPMNLLD.OMLJOLDNBOE[j];
			uint iNBEPFFJIJG = GLDNHPMNLLD.DNKINNAGKKE[j];
			if (JHDGFPINPLC.get_Item(j) == null)
			{
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(HFGHFMJGDEH, OCGOGGDCOFE: true);
				mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, (int)iNBEPFFJIJG, 0L);
				JHDGFPINPLC.set_Item(j, mJHJCPICCOD);
			}
			else
			{
				JHDGFPINPLC.get_Item(j).OEFDOBHINHI(iHCHOJFOAAJ, (int)iNBEPFFJIJG, 0L);
			}
		}
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, uint BBADBPKMNDA)
	{
		HHIGMHJBDFC = IHCHOJFOAAJ;
		JDELLKJPCJH = BBADBPKMNDA;
		JAIJAOGNCNJ();
		CINGBNDIAGE();
		OJEBPCEDGBL();
	}

	private void JAIJAOGNCNJ()
	{
		IBHIMAKAALD dataById = LKPKEOCIFAI.OIOPAOCIDED.GetDataById(HHIGMHJBDFC);
		ALECGJNLLNK.text = Singleton<LPLPFHDNJHM>.Instance.EDKBABOPDHN(JDELLKJPCJH, dataById.PGEGCPLKGHO);
		OKCIDFPCPOB(dataById.IEJMHKIGCLA);
	}

	public void MHEEICBDOEE()
	{
		PAALJGMPJPF();
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void PAALJGMPJPF()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
	}

	private void FHFNGGGOEKD(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<LPLPFHDNJHM>.Instance.EKHLFLHBOFC(JDELLKJPCJH, HHIGMHJBDFC, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
				{
					PDKHPNJPKJH?.Invoke();
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	[CompilerGenerated]
	private void INGBGKMLGNM()
	{
		PDKHPNJPKJH?.Invoke();
	}

	[CompilerGenerated]
	private void FLECICAJEDK(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				PDKHPNJPKJH?.Invoke();
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		CILAKNEDOOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextUnCompleted");
		DCHGFHLMKMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextCompleted");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
	}

	public OOFOEEAPFJM(Transform IIHMKDNGOAA, Action PDKHPNJPKJH)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		this.PDKHPNJPKJH = PDKHPNJPKJH;
	}

	private void CINGBNDIAGE()
	{
		int num = Singleton<LPLPFHDNJHM>.Instance.LHDFDPMICOG(JDELLKJPCJH, HHIGMHJBDFC);
		CILAKNEDOOF.gameObject.SetActive(num == 0);
		NMLEDDFACCG.gameObject.SetActive(num == 1);
		DCHGFHLMKMJ.gameObject.SetActive(num == 2);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
