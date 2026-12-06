using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using ProtoObject;

public class DPNJNJEFLBL
{
	public enum COCCGKEDOLG
	{
		Init,
		Start,
		Finish
	}

	[CompilerGenerated]
	private sealed class GFCFJKFKCEC
	{
		public IMIPKEGHHMP deadRole;

		public GFCFJKFKCEC()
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

		internal bool IALBJBJGADP(HCMEGELGGDA role)
		{
			return role.GPNEDNDNELJ == deadRole.GPNEDNDNELJ;
		}
	}

	[CompilerGenerated]
	private bool APBJHDNBENA__BackingField;

	private CNKOIKJPFCE BLFCDEBBPIG;

	private OILMPPCEINN EFFCDELKGKN;

	private bool NBNAJCNOPIP;

	private bool HHHFIJPMHIL;

	private bool PCLEDJNEGHP;

	protected readonly KGKGCEPHPHG DKBPNKNGMPK;

	private Action DFJILMPFMCI;

	private COCCGKEDOLG COHONPMLDLI;

	private int NMGDKKGPDPA;

	private bool FDAIJADHDAO;

	public bool CHBHOPHEGHL
	{
		[CompilerGenerated]
		get
		{
			return APBJHDNBENA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			APBJHDNBENA__BackingField = value;
		}
	}

	public event Action LCJPHCHEHGO
	{
		add
		{
			DFJILMPFMCI = (Action)Delegate.Combine(DFJILMPFMCI, value);
		}
		remove
		{
			DFJILMPFMCI = (Action)Delegate.Remove(DFJILMPFMCI, value);
		}
	}

	public void Update()
	{
		if (FDAIJADHDAO)
		{
			NMGDKKGPDPA++;
			if (NMGDKKGPDPA % 100 == 0)
			{
				NKPCJIMOOLG.GNFCOGGNDKE($"[战斗结算][BattleCompleteRunner] not settled: state={COHONPMLDLI}, stageEvent={BLFCDEBBPIG.ILFMDHCHEIA}, cmdsFinished={EFFCDELKGKN?.CHBHOPHEGHL()}, unfinished=[{(EFFCDELKGKN as JBGLABAJHFF)?.KLOOONCFGJK()}], withdrawFailedOpen={HHHFIJPMHIL}, waitForNextOp={NBNAJCNOPIP}");
			}
		}
		if (COHONPMLDLI != COCCGKEDOLG.Start || !EFFCDELKGKN.CHBHOPHEGHL())
		{
			return;
		}
		if (!PCLEDJNEGHP)
		{
			PCLEDJNEGHP = true;
			KOFJMHIGNFA();
		}
		if (BLFCDEBBPIG.ILFMDHCHEIA == EDJAKPLCBOF.StageFailed && HHHFIJPMHIL && !NBNAJCNOPIP)
		{
			NKPCJIMOOLG.GNFCOGGNDKE("[战斗结算][BattleCompleteRunner] withdraw-failed wait");
			DKBPNKNGMPK.AddListener(5001226u, POKMMLJKFPH);
			DKBPNKNGMPK.AddListener(675u, IALJAJDNHAD);
			DKBPNKNGMPK.AddListener(683u, OCGGMHHOPED);
			DKBPNKNGMPK.AddListener(686u, IABDHMLPDOI);
			Singleton<OGNDAJIEOHA>.Instance.CEBLJALDKEF = true;
			NBNAJCNOPIP = true;
		}
		else if (BLFCDEBBPIG.ILFMDHCHEIA != EDJAKPLCBOF.StageFailed || !HHHFIJPMHIL)
		{
			NKPCJIMOOLG.GNFCOGGNDKE($"[战斗结算][BattleCompleteRunner] RequestBattleFinish sent, stageEvent={BLFCDEBBPIG.ILFMDHCHEIA}");
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB != null)
			{
				Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.PDICOMHIJFN(PMPPDHAHPPK: true, BLFCDEBBPIG.ILFMDHCHEIA, BLFCDEBBPIG.HPMLIOLJFFH, BLFCDEBBPIG.GLOIKPNOPKP, BLFCDEBBPIG.HAGDNPJEBKE, BLFCDEBBPIG.MAAHNFPPCKM, BLFCDEBBPIG.OOPCDMFNNIE);
			}
			DKFMJIMEKBK.APBPGCIAAJM();
			Singleton<MFLIDGNAOFD>.Instance.EGHACGOKGOJ(BLFCDEBBPIG.ILFMDHCHEIA, BLFCDEBBPIG.HPMLIOLJFFH, BLFCDEBBPIG.GLOIKPNOPKP, BLFCDEBBPIG.HAGDNPJEBKE, BLFCDEBBPIG.MAAHNFPPCKM, BLFCDEBBPIG.OOPCDMFNNIE);
			DFJILMPFMCI?.Invoke();
			CHBHOPHEGHL = true;
			COHONPMLDLI = COCCGKEDOLG.Finish;
			FDAIJADHDAO = false;
		}
	}

	public void KOFJMHIGNFA()
	{
		if (BLFCDEBBPIG.ILFMDHCHEIA != EDJAKPLCBOF.StageFailed || !HHHFIJPMHIL)
		{
			(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM?.NKGFNBPBCGI<HGNAHHMJPDP>())?.HJDIOOGMHAB();
			return;
		}
		Singleton<OGNDAJIEOHA>.Instance.KCHPONNKJLN = true;
		Singleton<MessageSystemEx>.Instance.SendMessage(678u, null);
		Singleton<MessageSystemEx>.Instance.AddListener(679u, PCDFBGPCHEP);
	}

	public void BCAPDAOGDPO()
	{
		if (COHONPMLDLI != COCCGKEDOLG.Finish)
		{
			if (COHONPMLDLI == COCCGKEDOLG.Start)
			{
				OOKPKCMEAPO();
			}
			COHONPMLDLI = COCCGKEDOLG.Start;
			FDAIJADHDAO = true;
			NMGDKKGPDPA = 1;
			NKPCJIMOOLG.GNFCOGGNDKE("[战斗结算] [BattleCompleteRunner] Excute -> Start");
		}
	}

	private void OCGGMHHOPED(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.JOFKANPGNHN == 73)
		{
			PHGBMHNELJH();
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleDefeatPanel, new object[6]
			{
				false,
				Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB,
				0,
				BLFCDEBBPIG.GLOIKPNOPKP,
				Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BNFDLPKJGHE,
				BLFCDEBBPIG.MAAHNFPPCKM
			});
		}
		IMACBEIAMOK iMACBEIAMOK = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<IMACBEIAMOK>(LODPNJFOIBN.UICombatMainPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		if (iMACBEIAMOK != null)
		{
			iMACBEIAMOK.JIMBEGHOAAG = false;
		}
		Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	public void GAHHGNJJIBJ(CNKOIKJPFCE ILAPCPLMOOD)
	{
		if (COHONPMLDLI == COCCGKEDOLG.Init || COHONPMLDLI == COCCGKEDOLG.Finish)
		{
			BLFCDEBBPIG = ILAPCPLMOOD;
			HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
			HHHFIJPMHIL = hNOIJIAPLAD.PFIHIPFBJPN == 1 && hNOIJIAPLAD.PAPJDGEPNMB != 20;
			COHONPMLDLI = COCCGKEDOLG.Init;
			NKPCJIMOOLG.GNFCOGGNDKE($"[战斗结算][BattleCompleteRunner] SetBattleCompleter stageEvent={ILAPCPLMOOD.ILFMDHCHEIA} reason={ILAPCPLMOOD.MAAHNFPPCKM} withdrawFailedOpen={HHHFIJPMHIL}");
		}
	}

	private void PHGBMHNELJH()
	{
		List<HCMEGELGGDA> list = new List<HCMEGELGGDA>();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FIODGKHBNAF(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list);
		list.RemoveAll((HCMEGELGGDA x) => !(x is IMIPKEGHHMP));
		using (IEnumerator<IMIPKEGHHMP> enumerator = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.CGJHIIJCHAI().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GFCFJKFKCEC CS_0024_003C_003E8__locals3 = new GFCFJKFKCEC();
				CS_0024_003C_003E8__locals3.deadRole = enumerator.Current;
				if (!list.Exists((HCMEGELGGDA role) => role.GPNEDNDNELJ == CS_0024_003C_003E8__locals3.deadRole.GPNEDNDNELJ))
				{
					list.Add(CS_0024_003C_003E8__locals3.deadRole);
				}
			}
		}
		List<uint> mBKDIPHKEFF = list.Select((HCMEGELGGDA battleRole) => (uint)battleRole.MCGAGLHLLPG).ToList();
		StageProgress stageProgress = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NKGFNBPBCGI<IDOKMKAAFBL>().NLLJGCGMMOE();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIEndlessTowerSettlementDialog, new object[7]
		{
			false,
			Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB,
			0,
			BLFCDEBBPIG.GLOIKPNOPKP,
			Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BNFDLPKJGHE,
			BLFCDEBBPIG.MAAHNFPPCKM,
			new CHBKHAOAPLC.KMELAIPANJJ
			{
				KPHCPDGPJBC = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BPGBGHNBPBI.EndlessTower.KPHCPDGPJBC,
				PHFCPKNENHD = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BPGBGHNBPBI.EndlessTower.PHFCPKNENHD,
				MBKDIPHKEFF = mBKDIPHKEFF,
				EPDMNIHLPHF = true,
				NAEJIDJEDKH = Math.Max(0u, 100 - stageProgress.EnemyHpPercent),
				NBBFFJLIFIC = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.NBBFFJLIFIC,
				BOBPDHBCBFJ = new object[6] { BLFCDEBBPIG.ILFMDHCHEIA, BLFCDEBBPIG.HPMLIOLJFFH, BLFCDEBBPIG.GLOIKPNOPKP, BLFCDEBBPIG.HAGDNPJEBKE, BLFCDEBBPIG.MAAHNFPPCKM, BLFCDEBBPIG.OOPCDMFNNIE }
			}
		});
	}

	private void POKMMLJKFPH(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	private void OOKPKCMEAPO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(679u, PCDFBGPCHEP);
	}

	private void IABDHMLPDOI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		AKACFDCEELM();
	}

	public void GCOIBHGFMOC()
	{
		CHBHOPHEGHL = true;
		DFJILMPFMCI = null;
		AKACFDCEELM();
	}

	public DPNJNJEFLBL(INNEPKDCCGK LBAGFFMFJLC)
	{
		EFFCDELKGKN = LBAGFFMFJLC.NKGFNBPBCGI<OILMPPCEINN>();
		DKBPNKNGMPK = LBAGFFMFJLC.NKGFNBPBCGI<KGKGCEPHPHG>();
		COHONPMLDLI = COCCGKEDOLG.Init;
	}

	private void AKACFDCEELM()
	{
		COHONPMLDLI = COCCGKEDOLG.Finish;
		FDAIJADHDAO = false;
		DKBPNKNGMPK.RemoveListener(5001226u, POKMMLJKFPH);
		DKBPNKNGMPK.RemoveListener(675u, IALJAJDNHAD);
		DKBPNKNGMPK.RemoveListener(683u, OCGGMHHOPED);
		DKBPNKNGMPK.RemoveListener(686u, IABDHMLPDOI);
		NBNAJCNOPIP = false;
		PCLEDJNEGHP = false;
	}

	private void AFNCKMGBEGG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(684u, AFNCKMGBEGG);
		if (Singleton<OGNDAJIEOHA>.Instance.JOFKANPGNHN == 63)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(675u, false);
		}
		else if (Singleton<OGNDAJIEOHA>.Instance.JOFKANPGNHN == 73)
		{
			PHGBMHNELJH();
		}
		else if (BLFCDEBBPIG.MAAHNFPPCKM != JPKGADFIJAC.UserSetFinish)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleDefeatPanel, new object[6]
			{
				false,
				Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB,
				0,
				BLFCDEBBPIG.GLOIKPNOPKP,
				Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BNFDLPKJGHE,
				BLFCDEBBPIG.MAAHNFPPCKM
			});
		}
	}

	private void IALJAJDNHAD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (NBNAJCNOPIP)
		{
			((COFKOADEIAK)Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LEADNIFHFPD).AKKOFPMMLNN.OFCHJEBIIKP();
			DKBPNKNGMPK.RemoveListener(675u, IALJAJDNHAD);
			DKBPNKNGMPK.RemoveListener(683u, OCGGMHHOPED);
			Singleton<OGNDAJIEOHA>.Instance.CEBLJALDKEF = false;
			(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM?.NKGFNBPBCGI<HGNAHHMJPDP>())?.HJDIOOGMHAB();
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB != null)
			{
				Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.PDICOMHIJFN(PMPPDHAHPPK: true, BLFCDEBBPIG.ILFMDHCHEIA, BLFCDEBBPIG.HPMLIOLJFFH, BLFCDEBBPIG.GLOIKPNOPKP, BLFCDEBBPIG.HAGDNPJEBKE, BLFCDEBBPIG.MAAHNFPPCKM, BLFCDEBBPIG.OOPCDMFNNIE);
			}
			DKFMJIMEKBK.APBPGCIAAJM();
			Singleton<MFLIDGNAOFD>.Instance.EGHACGOKGOJ(BLFCDEBBPIG.ILFMDHCHEIA, BLFCDEBBPIG.HPMLIOLJFFH, BLFCDEBBPIG.GLOIKPNOPKP, BLFCDEBBPIG.HAGDNPJEBKE, BLFCDEBBPIG.MAAHNFPPCKM, BLFCDEBBPIG.OOPCDMFNNIE);
			NBNAJCNOPIP = false;
			PCLEDJNEGHP = false;
			CHBHOPHEGHL = true;
			COHONPMLDLI = COCCGKEDOLG.Finish;
			FDAIJADHDAO = false;
			DFJILMPFMCI?.Invoke();
		}
	}

	private void PCDFBGPCHEP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(679u, PCDFBGPCHEP);
		Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		Singleton<MessageSystemEx>.Instance.AddListener(684u, AFNCKMGBEGG);
	}
}
