using System.Collections.Generic;
using AVG3D.Common;
using AVG3DSystem;
using CommonFrameWork;
using LogEngine;

public class DKEEBMAFFNM : MHBKGGJEDMD
{
	private AVG3DCommand_FullScreenPopup ELBNJAKJCPH;

	public long OPDMCHIGPOH;

	public long KJOMNIFOBBN;

	public long BHFCMMKBHOH;

	public string DMPIGGPKPKD = "";

	public string JLNGJAFEKPM = "";

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0004: Stack underflow*/^ 5;
		/*Error near IL_0004: Not a type handle*/;
	}

	public override void EKELMLFAEFL(AVG3DEngine KABEFJGNOMD)
	{
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		KAPNMPEJIFB.ECJLBHLGDAA dMLAAAJAFLL = new KAPNMPEJIFB.ECJLBHLGDAA
		{
			LPBHMOOJKAD = OPDMCHIGPOH,
			MDPOLFCKDLN = KJOMNIFOBBN,
			DLLJJCNIGME = BHFCMMKBHOH,
			BOGGLIHJPAM = DMPIGGPKPKD,
			EOFHOGENKDE = JLNGJAFEKPM
		};
		KABEFJGNOMD.BAECKMHJHKB.IKENELFKNCL.FJHPIEKOFFH(dMLAAAJAFLL);
		foreach (KeyValuePair<string, PJKAAPKBLLK> item in KABEFJGNOMD.MGBOHCMHCOJ.PJOHOJLIPML)
		{
			if (item.Key == KABEFJGNOMD.CAEHMHJDEHC.UIType2WindowName.get_Item(IIHAPHKNLBJ.WeddingDressFinish))
			{
				CBJJINHOECO.AMFGOLJENPM aMFGOLJENPM = new CBJJINHOECO.AMFGOLJENPM();
				aMFGOLJENPM.LPBHMOOJKAD = OPDMCHIGPOH;
				aMFGOLJENPM.MDPOLFCKDLN = KJOMNIFOBBN;
				aMFGOLJENPM.DLLJJCNIGME = BHFCMMKBHOH;
				aMFGOLJENPM.BOGGLIHJPAM = DMPIGGPKPKD;
				aMFGOLJENPM.EOFHOGENKDE = JLNGJAFEKPM;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbySkinWeddingDressFinishDialog, aMFGOLJENPM, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				break;
			}
		}
	}

	public override void FANBMNGPLKC(AVG3DEngine KABEFJGNOMD)
	{
	}

	public DKEEBMAFFNM(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		LoggerHelper.Info("avg3D AVG3DCommandFullScreenPopup");
		if (KILDIENPFIK != null)
		{
			ELBNJAKJCPH = KILDIENPFIK as AVG3DCommand_FullScreenPopup;
			OPDMCHIGPOH = ELBNJAKJCPH.titleAvgContentId;
			KJOMNIFOBBN = ELBNJAKJCPH.hintTextAvgContentId;
			BHFCMMKBHOH = ELBNJAKJCPH.contentTextAvgContentId;
			DMPIGGPKPKD = ELBNJAKJCPH.avatarAssetPath;
			JLNGJAFEKPM = ELBNJAKJCPH.nameImageAssetPath;
		}
		else
		{
			LoggerHelper.Error("avg3D AVG3DCommandFullScreenPopup avg3DCommandBase == null");
		}
	}

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
	}
}
