using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class JGNIOOFJLPI : INHMPGLAMAO
{
	[CompilerGenerated]
	private sealed class PDNPGODDMKD
	{
		public HIKBIPGBMCJ actor;

		public uint newPositionId;

		public JBMCOJOIJKO.FNFAPNNDOMG.HFEONDBAKJL pawnData;

		public JGNIOOFJLPI _003C_003E4__this;

		public Action _003C_003E9__4;

		public PDNPGODDMKD()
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

		internal void DPDLICMPLKF(object o)
		{
			Singleton<CKLDCNIBFAG>.Instance.DMMDEGIMLJD(pawnData.GCIBEMFJJKI, KNEIEALBCIK.OKKFIPFAADD, 1.5f);
			actor.HEBKNOICEHN.GBNCDMBLKMC()?.SetActive(value: true);
			actor.EKPALGJNNIE(1.5f);
		}

		internal void OOOKDEBKELO()
		{
			_003C_003E4__this.HOBJOPKIAIN();
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelBlockActivityTourMainPanel, null, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelCameraFollow, null, null);
		}

		internal void EABIEPKGMJJ(object o)
		{
			Singleton<HNODGCDADKL>.Instance.PAFBIECMEPE(newPositionId, JLFMIHIFGBK: true, actor.IHCHOJFOAAJ);
		}

		internal void FHNEBGJLKHM()
		{
			actor.HEBKNOICEHN.GBNCDMBLKMC()?.SetActive(value: false);
		}

		internal void GLIPMNPDLNO(object o)
		{
			Singleton<HAPJHGJPHMA>.Instance.MPHEOAJBPKB(newPositionId, () =>
			{
				_003C_003E4__this.HOBJOPKIAIN();
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelBlockActivityTourMainPanel, null, null);
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelCameraFollow, null, null);
			});
		}
	}

	public JGNIOOFJLPI()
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

	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		PDNPGODDMKD CS_0024_003C_003E8__locals21 = new PDNPGODDMKD();
		CS_0024_003C_003E8__locals21._003C_003E4__this = this;
		uint num = CBHLMCCJJEE.HIDCGGNOIOM.HCCEKGHIDPL;
		CS_0024_003C_003E8__locals21.newPositionId = CBHLMCCJJEE.HIDCGGNOIOM.BHHDFGNPJGE;
		CS_0024_003C_003E8__locals21.actor = Singleton<HAPJHGJPHMA>.Instance.PJOPLFMLOPC(num);
		if (CS_0024_003C_003E8__locals21.actor == null)
		{
			HOBJOPKIAIN();
			return;
		}
		CS_0024_003C_003E8__locals21.actor.PADJHECFOCO(KNEIEALBCIK.HIJFGJCLAKN.Idle);
		CS_0024_003C_003E8__locals21.actor.DCNCKLOKFJM = KNEIEALBCIK.HHACAGJIOLN.Idle;
		CS_0024_003C_003E8__locals21.actor.CHNPKOKJJID(KNEIEALBCIK.FPHCDCHJHEO.Bottom);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.BlockActivityTourMainPanel, null, null);
		CS_0024_003C_003E8__locals21.pawnData = Singleton<HNODGCDADKL>.Instance.KCMKEAGNNJL(num);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorMoveExitGrid, CS_0024_003C_003E8__locals21.actor, CS_0024_003C_003E8__locals21.actor.OCGEABOCHDJ.BJHIGAPDGBP);
		JIMOHDHHHHO(CS_0024_003C_003E8__locals21.actor);
		CS_0024_003C_003E8__locals21.actor.JFDGPGHLCKL(1f, () =>
		{
			CS_0024_003C_003E8__locals21.actor.HEBKNOICEHN.GBNCDMBLKMC()?.SetActive(value: false);
		});
		Singleton<CKLDCNIBFAG>.Instance.DMMDEGIMLJD(CS_0024_003C_003E8__locals21.pawnData.GCIBEMFJJKI, KNEIEALBCIK.OKKFIPFAADD, 1f);
		IGEEDENCGJL(1f, (object o) =>
		{
			Singleton<HNODGCDADKL>.Instance.PAFBIECMEPE(CS_0024_003C_003E8__locals21.newPositionId, JLFMIHIFGBK: true, CS_0024_003C_003E8__locals21.actor.IHCHOJFOAAJ);
		});
		IGEEDENCGJL(2f, (object o) =>
		{
			Singleton<CKLDCNIBFAG>.Instance.DMMDEGIMLJD(CS_0024_003C_003E8__locals21.pawnData.GCIBEMFJJKI, KNEIEALBCIK.OKKFIPFAADD, 1.5f);
			CS_0024_003C_003E8__locals21.actor.HEBKNOICEHN.GBNCDMBLKMC()?.SetActive(value: true);
			CS_0024_003C_003E8__locals21.actor.EKPALGJNNIE(1.5f);
		});
		IGEEDENCGJL(3.5f, (object o) =>
		{
			Singleton<HAPJHGJPHMA>.Instance.MPHEOAJBPKB(CS_0024_003C_003E8__locals21.newPositionId, () =>
			{
				CS_0024_003C_003E8__locals21._003C_003E4__this.HOBJOPKIAIN();
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelBlockActivityTourMainPanel, null, null);
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelCameraFollow, null, null);
			});
		});
	}

	public override void GCOIBHGFMOC()
	{
	}

	protected override void GONOJHNEOEH(object LCHDHKPOFMB)
	{
	}

	public override void NALMLFBHNBK()
	{
	}
}
