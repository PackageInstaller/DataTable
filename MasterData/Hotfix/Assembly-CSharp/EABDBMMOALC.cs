using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class EABDBMMOALC : INHMPGLAMAO
{
	private List<uint> KLKFAOGMGOL = new List<uint>();

	private uint BFEEGDKECMB;

	public override void NALMLFBHNBK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnClickGrid, FFGHCLLKNKH);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.LeaveSelectDirectionGrid, null, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnSelectAllLayer, null, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorMoveEnd, NENEFKAAIEO, null);
		KLKFAOGMGOL.Clear();
	}

	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnClickGrid, FFGHCLLKNKH);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.EnterSelectDirectionGrid, null, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorMoveEnterGrid, NENEFKAAIEO, CBHLMCCJJEE.LPKNPCOLKDJ.FEEJPOONKEC);
		KLKFAOGMGOL.Clear();
		NENEFKAAIEO.OCGEABOCHDJ.ONCNJENJDAH(KLKFAOGMGOL);
		foreach (uint item in NENEFKAAIEO.OCGEABOCHDJ.CPOALNHNLDA)
		{
			Singleton<KMLMIFNHHKP>.Instance.AAHAFAJOEDN<HKGFIKHPODN>(item)?.MMEIPDNHDAF(NENEFKAAIEO.OCGEABOCHDJ.PKGABAEELAA);
		}
		NENEFKAAIEO.PADJHECFOCO(KNEIEALBCIK.HIJFGJCLAKN.Idle);
		NENEFKAAIEO.DCNCKLOKFJM = KNEIEALBCIK.HHACAGJIOLN.Idle;
		JIMOHDHHHHO(NENEFKAAIEO, MIKODJNIDJE: true);
		MFCPALMODFH(NENEFKAAIEO, DGALNBLAHJG.CPHAJOBJLKL(KMPFLAKLOMF.FBFOMFLBAKJ.Direction, HOMJKCMHFCE.OEFJKLGKDEC(410136), BOGGAFBDAMH: true));
		KKNKMFIMPED(NMBFAHLNFFF: true);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnOnlySelectGroundLayer, null, null);
	}

	private void KKNKMFIMPED(bool NMBFAHLNFFF)
	{
		Singleton<JPEAOPCAEDK>.Instance.DAFOBJKFBJG(NMBFAHLNFFF);
	}

	[CompilerGenerated]
	private void NEIICLMELDA(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnClickCancel, null, null);
			ACKLAPEALLI();
		}
		else
		{
			JPEAOPCAEDK.MLMGJKIELBH($"选择岔路失败, 当前点{BFEEGDKECMB}");
		}
	}

	private void ACKLAPEALLI()
	{
		foreach (uint item in KLKFAOGMGOL)
		{
			Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<HKGFIKHPODN>(item);
		}
		EHGFMGIPOBL(NENEFKAAIEO);
		KKNKMFIMPED(NMBFAHLNFFF: false);
		IGEEDENCGJL(0.3f, (object BPHHALPPCME) =>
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
		});
	}

	private void FFGHCLLKNKH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (OGLKPEKPCIA)
		{
			return;
		}
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		if (!KLKFAOGMGOL.Contains(num))
		{
			return;
		}
		JIMOHDHHHHO(NENEFKAAIEO);
		BFEEGDKECMB = num;
		Singleton<HNODGCDADKL>.Instance.LICGCIICIDL(BFEEGDKECMB, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnClickCancel, null, null);
				ACKLAPEALLI();
			}
			else
			{
				JPEAOPCAEDK.MLMGJKIELBH($"选择岔路失败, 当前点{BFEEGDKECMB}");
			}
		});
	}

	[CompilerGenerated]
	private void FOLMIMEBPEB(object BPHHALPPCME)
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
}
