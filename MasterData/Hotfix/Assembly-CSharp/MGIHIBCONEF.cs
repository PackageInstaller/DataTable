using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class MGIHIBCONEF : ECBEDNOMCAB
{
	private global::HNKLHDJFJJL<JPEAOPCAEDK> INEKKKBCCKI;

	private bool ABHINHHJCAO;

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<JPEAOPCAEDK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.AddListener(1146u, JIENBHIFLOE);
		KNEIEALBCIK.AKCLENMNPLF = Mathf.Max((float)Singleton<CKLDCNIBFAG>.Instance.KGKDMPAAENL.JENMMJFKBCO, 1.8f);
		ABHINHHJCAO = false;
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.HideActivityTourMainPanel, null, null);
		float fFABEPFMOEI = Singleton<HNODGCDADKL>.Instance.GJGIIELJCOP();
		DebugCenter.Instance.MLOELOEPCIB(fFABEPFMOEI);
		Singleton<HAPJHGJPHMA>.Instance.LNHFJOLMMGG();
		LJPGJDCBBJL lJPGJDCBBJL = new LJPGJDCBBJL(Singleton<HAPJHGJPHMA>.Instance.PLLACMJHICP(), MIKODJNIDJE: false, DPAAKELPPOF);
		Singleton<GAHOKFNCHNN>.Instance.OBOONDNMPED<FOJGAHAEECE>(lJPGJDCBBJL);
	}

	private string GOHMBAEPIHM()
	{
		return $"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_{Singleton<HNODGCDADKL>.Instance.CALMBONCKAC}_RichMan_PPt";
	}

	private void DPAAKELPPOF()
	{
		if (Singleton<HNODGCDADKL>.Instance.NCOMDIFMKLO == NHEKIOAKAIL.Resume)
		{
			FGHIJIJOKNN();
			return;
		}
		IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
		{
			FGHIJIJOKNN();
		});
	}

	private void FGHIJIJOKNN()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.BlockActivityTourMainPanel, null, null);
		if (!FPBNBDAMIBO())
		{
			BPMCONEICDH();
		}
	}

	private void BPMCONEICDH()
	{
		if (Singleton<HNODGCDADKL>.Instance.NCOMDIFMKLO == NHEKIOAKAIL.Start)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourStartDialog);
		}
		else
		{
			INEKKKBCCKI.OBOONDNMPED<EOEOJJOFCKB>();
		}
	}

	private bool FPBNBDAMIBO()
	{
		ABHINHHJCAO = GameSettingConfig.GetInt(GOHMBAEPIHM()) != 1;
		if (ABHINHHJCAO)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnShowRichManPPT, null, null);
		}
		return ABHINHHJCAO;
	}

	[CompilerGenerated]
	private void AAEOJDGOFLH(object BPHHALPPCME)
	{
		FGHIJIJOKNN();
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<JPEAOPCAEDK> FFFGAJGEOLP, global::LKIEDBJHDOG<JPEAOPCAEDK> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1146u, JIENBHIFLOE);
		ABHINHHJCAO = false;
	}

	private void JIENBHIFLOE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int num = (int)DKMPBDOFJNA.NGKDJOAJPGD;
		if (ABHINHHJCAO)
		{
			if (num == 648 || num == 10060)
			{
				ABHINHHJCAO = false;
				GameSettingConfig.SetInt(GOHMBAEPIHM(), 1);
				BPMCONEICDH();
			}
		}
		else if (num == 11224)
		{
			INEKKKBCCKI.OBOONDNMPED<CEJCGMAEDGF>();
		}
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<JPEAOPCAEDK> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		INEKKKBCCKI = FFFGAJGEOLP;
	}
}
