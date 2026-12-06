using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.Message;
using UnityEngine;
using XLua.LuaUiBind;

public class JMJPOODICMD : global::ONKMKGKDLOA<LBOIMNHJOBI>
{
	private bool MGKBIPBIACH;

	private JKCMFPPOBNF APOGHFCBNIE;

	private CBLDHOCDJNM GODEMAAJIBI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform GNFHEGJOLAO;

	private RectTransform OHKMBHIGNEL;

	private void MCABAEIPOND(DNJBEJGCEKM IHIJNGMLPPK)
	{
		APOGHFCBNIE.PKBKGFGNFBL(JPCDKDEOKMG);
	}

	protected override void IBFLLHDMMKE()
	{
		APOGHFCBNIE.MHEEICBDOEE();
		GODEMAAJIBI.MHEEICBDOEE();
		base.IBFLLHDMMKE();
	}

	public void IOGCLGKELPJ(uint LCHBIFICKIB)
	{
		APOGHFCBNIE.IOGCLGKELPJ(LCHBIFICKIB);
		GODEMAAJIBI.IOGCLGKELPJ(LCHBIFICKIB);
	}

	public JMJPOODICMD(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA, (KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF)null)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		APOGHFCBNIE = new JKCMFPPOBNF(GNFHEGJOLAO);
		GODEMAAJIBI = new CBLDHOCDJNM(OHKMBHIGNEL);
	}

	protected override UniTask ABFGFMNBKDO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(42401u, COIPLCODIFE);
		Singleton<MessageSystemEx>.Instance.AddListener(42400u, MCABAEIPOND);
		Singleton<MessageSystemEx>.Instance.AddListener(42405u, OOBKADHPDOJ);
		Singleton<MessageSystemEx>.Instance.AddListener(2020u, GOHIBEJIOHL);
		if (JPCDKDEOKMG != null && !JPCDKDEOKMG.COLCLFFJDDI)
		{
			GODEMAAJIBI.ALEEDCKHBAA();
		}
		return base.ABFGFMNBKDO();
	}

	protected override UniTask HAPIHHEIADM()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(42401u, COIPLCODIFE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(42400u, MCABAEIPOND);
		Singleton<MessageSystemEx>.Instance.RemoveListener(42405u, OOBKADHPDOJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2020u, GOHIBEJIOHL);
		GODEMAAJIBI.FGJKDHKKPIG();
		return base.HAPIHHEIADM();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GNFHEGJOLAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLeft");
		OHKMBHIGNEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRight");
	}

	private void COIPLCODIFE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		APOGHFCBNIE.PKBKGFGNFBL(JPCDKDEOKMG);
	}

	protected override void JCIJBBHKLCP()
	{
		APOGHFCBNIE.PKBKGFGNFBL(JPCDKDEOKMG);
		GODEMAAJIBI.PKBKGFGNFBL(JPCDKDEOKMG);
		IOGCLGKELPJ(JPCDKDEOKMG.HLCEPNJOOLH);
		if (!MGKBIPBIACH && JPCDKDEOKMG.COLCLFFJDDI)
		{
			Singleton<JEPOOGBMJDN>.Instance.NDHLHNPKHOJ();
			MGKBIPBIACH = true;
		}
	}

	private void OOBKADHPDOJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		GODEMAAJIBI.PKBKGFGNFBL(JPCDKDEOKMG);
	}

	private void GOHIBEJIOHL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		APOGHFCBNIE.PKBKGFGNFBL(JPCDKDEOKMG);
	}
}
