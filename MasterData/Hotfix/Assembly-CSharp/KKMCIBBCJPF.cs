using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class KKMCIBBCJPF : INHMPGLAMAO
{
	[CompilerGenerated]
	private sealed class FDFBKMMHJFG
	{
		public KKMCIBBCJPF _003C_003E4__this;

		public bool isStart;

		public Action _003C_003E9__4;

		internal void DEODIOGDPOL()
		{
			_003C_003E4__this.HOBJOPKIAIN();
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelBlockActivityTourMainPanel, null, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelCameraFollow, null, null);
		}

		internal void IHAEKHPPMDG(object o)
		{
			Singleton<HAPJHGJPHMA>.Instance.MPHEOAJBPKB(_003C_003E4__this.CBHLMCCJJEE.LOPFHKAOPHB.BHHDFGNPJGE, () =>
			{
				_003C_003E4__this.HOBJOPKIAIN();
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelBlockActivityTourMainPanel, null, null);
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelCameraFollow, null, null);
			});
		}

		internal void MIADNIOCDOJ(object o)
		{
			Singleton<KMLMIFNHHKP>.Instance.FONKDPBJGFO(isStart);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnDiceNumUpdate, null, null);
			Singleton<HNODGCDADKL>.Instance.PAFBIECMEPE(_003C_003E4__this.CBHLMCCJJEE.LOPFHKAOPHB.BHHDFGNPJGE, JLFMIHIFGBK: true, _003C_003E4__this.NENEFKAAIEO.IHCHOJFOAAJ);
		}

		internal void DOJECDHGNMO(object o)
		{
			Singleton<CKLDCNIBFAG>.Instance.DMMDEGIMLJD(Singleton<HNODGCDADKL>.Instance.FHCOGPOCKNB, KNEIEALBCIK.OKKFIPFAADD, 1.5f);
			_003C_003E4__this.NENEFKAAIEO.HEBKNOICEHN.GBNCDMBLKMC()?.SetActive(value: true);
			_003C_003E4__this.NENEFKAAIEO.EKPALGJNNIE(1.5f);
		}

		public FDFBKMMHJFG()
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

		internal void EMMKKOPMNAI()
		{
			_003C_003E4__this.NENEFKAAIEO.HEBKNOICEHN.GBNCDMBLKMC()?.SetActive(value: false);
		}
	}

	public override void NALMLFBHNBK()
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public override void GCOIBHGFMOC()
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void AONMIKLALDE(bool LKDOPCMKDKB)
	{
		FDFBKMMHJFG CS_0024_003C_003E8__locals10 = new FDFBKMMHJFG();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.isStart = LKDOPCMKDKB;
		NENEFKAAIEO.PADJHECFOCO(KNEIEALBCIK.HIJFGJCLAKN.Idle);
		NENEFKAAIEO.DCNCKLOKFJM = KNEIEALBCIK.HHACAGJIOLN.Idle;
		NENEFKAAIEO.CHNPKOKJJID(KNEIEALBCIK.FPHCDCHJHEO.Bottom);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorMoveExitGrid, NENEFKAAIEO, NENEFKAAIEO.OCGEABOCHDJ.BJHIGAPDGBP);
		JIMOHDHHHHO(NENEFKAAIEO);
		NENEFKAAIEO.JFDGPGHLCKL(1f, () =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.NENEFKAAIEO.HEBKNOICEHN.GBNCDMBLKMC()?.SetActive(value: false);
		});
		Singleton<CKLDCNIBFAG>.Instance.DMMDEGIMLJD(Singleton<HNODGCDADKL>.Instance.FHCOGPOCKNB, KNEIEALBCIK.OKKFIPFAADD, 1f);
		IGEEDENCGJL(1f, (object o) =>
		{
			Singleton<KMLMIFNHHKP>.Instance.FONKDPBJGFO(CS_0024_003C_003E8__locals10.isStart);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnDiceNumUpdate, null, null);
			Singleton<HNODGCDADKL>.Instance.PAFBIECMEPE(CS_0024_003C_003E8__locals10._003C_003E4__this.CBHLMCCJJEE.LOPFHKAOPHB.BHHDFGNPJGE, JLFMIHIFGBK: true, CS_0024_003C_003E8__locals10._003C_003E4__this.NENEFKAAIEO.IHCHOJFOAAJ);
		});
		IGEEDENCGJL(2f, (object o) =>
		{
			Singleton<CKLDCNIBFAG>.Instance.DMMDEGIMLJD(Singleton<HNODGCDADKL>.Instance.FHCOGPOCKNB, KNEIEALBCIK.OKKFIPFAADD, 1.5f);
			CS_0024_003C_003E8__locals10._003C_003E4__this.NENEFKAAIEO.HEBKNOICEHN.GBNCDMBLKMC()?.SetActive(value: true);
			CS_0024_003C_003E8__locals10._003C_003E4__this.NENEFKAAIEO.EKPALGJNNIE(1.5f);
		});
		IGEEDENCGJL(3.5f, (object o) =>
		{
			Singleton<HAPJHGJPHMA>.Instance.MPHEOAJBPKB(CS_0024_003C_003E8__locals10._003C_003E4__this.CBHLMCCJJEE.LOPFHKAOPHB.BHHDFGNPJGE, () =>
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.HOBJOPKIAIN();
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelBlockActivityTourMainPanel, null, null);
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelCameraFollow, null, null);
			});
		});
	}

	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		if (CBHLMCCJJEE.LOPFHKAOPHB.LLPAGCDGMIK == JBMCOJOIJKO.FNFAPNNDOMG.HNNFJDEABKH.In)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.BlockActivityTourMainPanel, null, null);
			Singleton<MessageSystemEx>.Instance.AddListener(1146u, JIENBHIFLOE);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourHiddenRouteDialog);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAddNewReport, LAPEEEBLNEP.HiddenMap, new List<int> { 0 });
		}
		else if (CBHLMCCJJEE.LOPFHKAOPHB.LLPAGCDGMIK == JBMCOJOIJKO.FNFAPNNDOMG.HNNFJDEABKH.Out)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.BlockActivityTourMainPanel, null, null);
			AONMIKLALDE(LKDOPCMKDKB: false);
		}
		else
		{
			HOBJOPKIAIN();
		}
	}

	private void JIENBHIFLOE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((int)DKMPBDOFJNA.NGKDJOAJPGD == 41050)
		{
			AONMIKLALDE(LKDOPCMKDKB: true);
		}
	}

	public KKMCIBBCJPF()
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

	protected override void GONOJHNEOEH(object LCHDHKPOFMB)
	{
		if (CBHLMCCJJEE.LOPFHKAOPHB.LLPAGCDGMIK == JBMCOJOIJKO.FNFAPNNDOMG.HNNFJDEABKH.In)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.HiddenMap, new List<int> { 0 });
		}
	}
}
