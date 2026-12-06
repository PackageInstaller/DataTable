using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EOMBKNCPDIA : NFPDBIOEFJF
{
	private uint HHIGMHJBDFC;

	private List<uint> MBCLJADMGKE = new List<uint>();

	private List<CGLKPIGDAOJ> PBNPHDDDOHB = new List<CGLKPIGDAOJ>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button HHLCCPMCHCB;

	private RectTransform HFGHFMJGDEH;

	private SuperGridScrollerController NBICILNDJNH;

	private CanvasGroup ABDMLPHPMIP;

	private RectTransform MDJMMBLOMJP;

	public void MHEEICBDOEE()
	{
		LPEAOJJJELJ();
		MBCLJADMGKE.Clear();
	}

	public override void NOPMBLMMANO(uint IHCHOJFOAAJ)
	{
		base.NOPMBLMMANO(IHCHOJFOAAJ);
		HHIGMHJBDFC = IHCHOJFOAAJ;
		BLNADMDHGNK();
		IIOABMACGMK.gameObject.SetActive(value: true);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		NBICILNDJNH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScrollCtrl");
		ABDMLPHPMIP = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvas");
		MDJMMBLOMJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Receive");
	}

	[CompilerGenerated]
	private void LJDCDEGFOGH(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			Singleton<DKLFMKBIOFE>.Instance.LPMJBJNIIGE();
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			Singleton<MessageSystemEx>.Instance.SendMessage(1511u, this);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public EOMBKNCPDIA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = FHFNGGGOEKD;
		NBICILNDJNH.FNDPOPNPFMI = KFPHNKPNIPP;
		NBICILNDJNH.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void IBKHNIKNMJB(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		CGLKPIGDAOJ cGLKPIGDAOJ = (CGLKPIGDAOJ)MHKAFCPGLBK.DMLAAAJAFLL;
		uint iHCHOJFOAAJ = MBCLJADMGKE.get_Item(AJHOHMNKFJH);
		cGLKPIGDAOJ.PKBKGFGNFBL(iHCHOJFOAAJ);
	}

	private void JPPGJHIOBIM()
	{
		for (int num = PBNPHDDDOHB.Count - 1; num >= 0; num--)
		{
			PBNPHDDDOHB.get_Item(num).MHEEICBDOEE();
		}
		NBICILNDJNH.NBMOCKPCHGI();
		PBNPHDDDOHB.Clear();
	}

	private void BLNADMDHGNK()
	{
		uint num = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(HHIGMHJBDFC).FKIOEOAJBEB;
		RepeatedField<uint> source = LKPKEOCIFAI.PPLCBEKFEFF.GetDataById(num).NCJEBBJBGDG;
		MBCLJADMGKE.Clear();
		MBCLJADMGKE = CPCHHGOFGPK.KNCONLNNDEP(source.ToList(), JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Treasure);
		NBICILNDJNH.NDHGHLJMJKB = MBCLJADMGKE.Count;
		bool active = Singleton<DKLFMKBIOFE>.Instance.CHHEAKIGKPM(HHIGMHJBDFC);
		MDJMMBLOMJP.gameObject.SetActive(active);
	}

	public override void LPEAOJJJELJ()
	{
		base.LPEAOJJJELJ();
		JPPGJHIOBIM();
		IIOABMACGMK.gameObject.SetActive(value: false);
	}

	public void GGELIJPMELK()
	{
		bool flag = Singleton<DKLFMKBIOFE>.Instance.KCALGMINMLD(HHIGMHJBDFC) != 0;
		HPDONOMOAGN.MKOJKNBKGLE(flag);
		if (IIOABMACGMK.gameObject.activeSelf)
		{
			uint num = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(HHIGMHJBDFC).FKIOEOAJBEB;
			RepeatedField<uint> source = LKPKEOCIFAI.PPLCBEKFEFF.GetDataById(num).NCJEBBJBGDG;
			MBCLJADMGKE.Clear();
			MBCLJADMGKE = CPCHHGOFGPK.KNCONLNNDEP(source.ToList(), JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Treasure);
			NBICILNDJNH.OOBMAFNFHCM();
			NBICILNDJNH.HCGEOCMKBIB();
			MDJMMBLOMJP.gameObject.SetActive(flag);
		}
	}

	private void FHFNGGGOEKD(GameObject PJIBLJBPEAO)
	{
		Singleton<DKLFMKBIOFE>.Instance.GPFFIKCDGJN((int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				Singleton<DKLFMKBIOFE>.Instance.LPMJBJNIIGE();
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				Singleton<MessageSystemEx>.Instance.SendMessage(1511u, this);
			}
		});
	}

	private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
	{
		CGLKPIGDAOJ item = (CGLKPIGDAOJ)(BPNAMLNEDMJ.DMLAAAJAFLL = new CGLKPIGDAOJ(BPNAMLNEDMJ.transform));
		PBNPHDDDOHB.Add(item);
	}
}
