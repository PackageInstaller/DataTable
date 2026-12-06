using System.Collections.Generic;
using AVG3D.Common;
using AVG3DSystem;
using LogEngine;

public class INMDGLPECFJ : MHBKGGJEDMD
{
	private AVG3DCommand_NPCVisible CBBFOLEFKFC;

	public List<string> ABEPGOBJDML = new List<string>();

	public bool KGLHBNLBMMA;

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (KABEFJGNOMD.IBLHFEPPAHI.MetaData == null)
		{
			LoggerHelper.Error("AVG3D AVG3DCommandNPCVisible engine.DataManager.MetaData == null.");
			return;
		}
		foreach (string item in ABEPGOBJDML)
		{
			KABEFJGNOMD.IEMJPCPOJKP.IGADDKADIDP(item, KGLHBNLBMMA);
			GPDCPOHFKPD gPDCPOHFKPD = KABEFJGNOMD.IEMJPCPOJKP.ENCCNKJMGJM(item);
			if (gPDCPOHFKPD != null && KGLHBNLBMMA)
			{
				KABEFJGNOMD.IBLHFEPPAHI.MetaData.EHLOPKCFFIF(gPDCPOHFKPD);
			}
		}
	}

	public INMDGLPECFJ(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			CBBFOLEFKFC = KILDIENPFIK as AVG3DCommand_NPCVisible;
			ABEPGOBJDML = CBBFOLEFKFC.npcNames;
			KGLHBNLBMMA = CBBFOLEFKFC.visible;
		}
	}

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
}
