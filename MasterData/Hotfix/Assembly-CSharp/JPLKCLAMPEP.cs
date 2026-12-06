using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;

public class JPLKCLAMPEP : INHMPGLAMAO
{
	private Tweener BNBMFFOPDEL;

	public override void NALMLFBHNBK()
	{
		if (CBHLMCCJJEE.FEEJPOONKEC.LJEOANJKIHD == 0)
		{
			NENEFKAAIEO.PADJHECFOCO(KNEIEALBCIK.HIJFGJCLAKN.Idle);
			NENEFKAAIEO.DCNCKLOKFJM = KNEIEALBCIK.HHACAGJIOLN.Idle;
			NENEFKAAIEO.CHNPKOKJJID(KNEIEALBCIK.FPHCDCHJHEO.Bottom);
		}
		if (BNBMFFOPDEL != null)
		{
			BNBMFFOPDEL.Kill();
			BNBMFFOPDEL = null;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelCameraFollow, null, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorMoveEnd, NENEFKAAIEO, null);
		if (BNBMFFOPDEL != null)
		{
			BNBMFFOPDEL.Kill();
			BNBMFFOPDEL = null;
		}
		BNBMFFOPDEL = null;
		NENEFKAAIEO = null;
	}

	private void CNLPNDOBJJO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldloca 14 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void GCOIBHGFMOC()
	{
	}

	protected override void GONOJHNEOEH(object LCHDHKPOFMB)
	{
		if (CBHLMCCJJEE.FEEJPOONKEC.LJEOANJKIHD == 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.StayGrid, new List<int>
			{
				(int)CBHLMCCJJEE.FEEJPOONKEC.KKGEHCPMFDC,
				(int)CBHLMCCJJEE.FEEJPOONKEC.BHHDFGNPJGE
			});
		}
	}

	private void INEBHNGIFEL()
	{
		NENEFKAAIEO.BEPDNMEENHG(CBHLMCCJJEE.FEEJPOONKEC.BHHDFGNPJGE);
		Singleton<HNODGCDADKL>.Instance.MFFFADKKKCD(CBHLMCCJJEE.FEEJPOONKEC.KKGEHCPMFDC, CBHLMCCJJEE.FEEJPOONKEC.BHHDFGNPJGE);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorMoveEnterGrid, NENEFKAAIEO, CBHLMCCJJEE.FEEJPOONKEC.LJEOANJKIHD);
		if (CBHLMCCJJEE.FEEJPOONKEC.LJEOANJKIHD == 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAddNewReport, LAPEEEBLNEP.StayGrid, new List<int>
			{
				(int)CBHLMCCJJEE.FEEJPOONKEC.KKGEHCPMFDC,
				(int)CBHLMCCJJEE.FEEJPOONKEC.BHHDFGNPJGE
			});
			Singleton<HAPJHGJPHMA>.Instance.MPHEOAJBPKB(CBHLMCCJJEE.FEEJPOONKEC.BHHDFGNPJGE, CNLPNDOBJJO);
		}
		else
		{
			HOBJOPKIAIN();
		}
	}

	[CompilerGenerated]
	private Vector3 GFBEGPMHGIO()
	{
		return NENEFKAAIEO.DIGBPALPCIE();
	}

	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		EKKKHKMDFCI eKKKHKMDFCI = Singleton<KMLMIFNHHKP>.Instance.JOICIHLOJPC(CBHLMCCJJEE.FEEJPOONKEC.BHHDFGNPJGE);
		if (eKKKHKMDFCI == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("找不到移动的目标点：" + CBHLMCCJJEE.FEEJPOONKEC.BHHDFGNPJGE);
			HOBJOPKIAIN();
			return;
		}
		Singleton<HNODGCDADKL>.Instance.PAFBIECMEPE(CBHLMCCJJEE.FEEJPOONKEC.BHHDFGNPJGE, JLFMIHIFGBK: false, CBHLMCCJJEE.FEEJPOONKEC.KKGEHCPMFDC);
		Singleton<HNODGCDADKL>.Instance.IGLBALHAEJP = CBHLMCCJJEE.FEEJPOONKEC.KKGEHCPMFDC;
		NENEFKAAIEO = Singleton<HAPJHGJPHMA>.Instance.PJOPLFMLOPC(CBHLMCCJJEE.FEEJPOONKEC.KKGEHCPMFDC);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorMoveStart, NENEFKAAIEO, CBHLMCCJJEE.FEEJPOONKEC.LJEOANJKIHD + 1);
		JIMOHDHHHHO(NENEFKAAIEO);
		NENEFKAAIEO.PADJHECFOCO(KNEIEALBCIK.HIJFGJCLAKN.Walk);
		NENEFKAAIEO.DCNCKLOKFJM = KNEIEALBCIK.HHACAGJIOLN.Walk;
		NENEFKAAIEO.CHNPKOKJJID(KNEIEALBCIK.FPHCDCHJHEO.Top);
		Vector3 a = HJFMEKNFHOF(NENEFKAAIEO.OCGEABOCHDJ);
		Vector3 vector = HJFMEKNFHOF(eKKKHKMDFCI);
		NENEFKAAIEO.NMNIEDPEKLD(eKKKHKMDFCI);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorMoveExitGrid, NENEFKAAIEO, NENEFKAAIEO.OCGEABOCHDJ.BJHIGAPDGBP);
		if (CBHLMCCJJEE.FEEJPOONKEC.LJEOANJKIHD != 0)
		{
			Singleton<HAPJHGJPHMA>.Instance.GGEEOPKHDJI(CBHLMCCJJEE.FEEJPOONKEC.KKGEHCPMFDC, CBHLMCCJJEE.FEEJPOONKEC.BHHDFGNPJGE);
		}
		float a2 = Vector3.Distance(a, vector) / KNEIEALBCIK.AKCLENMNPLF;
		a2 = Mathf.Max(a2, 0.01f);
		BNBMFFOPDEL = DOTween.To(() => NENEFKAAIEO.DIGBPALPCIE(), (Vector3 MDLJCPCEJCM) =>
		{
			NENEFKAAIEO.IKFEKJOELCN(MDLJCPCEJCM);
		}, vector, a2);
		BNBMFFOPDEL.SetTarget(NENEFKAAIEO.HEBKNOICEHN.GBNCDMBLKMC());
		BNBMFFOPDEL.SetEase(Ease.Linear);
		BNBMFFOPDEL.onComplete = INEBHNGIFEL;
	}

	[CompilerGenerated]
	private void EJMNPMLHKKE(Vector3 MDLJCPCEJCM)
	{
		NENEFKAAIEO.IKFEKJOELCN(MDLJCPCEJCM);
	}

	public JPLKCLAMPEP()
	{
		//IL_0005: Invalid comparison between I4 and Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3 < (int)/*Error near IL_0003: ldarg 52 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private Vector3 HJFMEKNFHOF(EKKKHKMDFCI JCMPGFFGENB)
	{
		return NENEFKAAIEO.CEDHICKOAEF(JCMPGFFGENB.PKGABAEELAA);
	}
}
