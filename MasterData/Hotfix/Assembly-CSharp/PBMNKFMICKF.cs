using System;

internal sealed class PBMNKFMICKF : IAALFCDMKDI
{
	public override bool JLLNDKCPGDC(BFBBAKLDKEM LBAGFFMFJLC)
	{
		if (base.JLLNDKCPGDC(LBAGFFMFJLC))
		{
			return LBAGFFMFJLC.KNKKPAIPJGC.GPOLBJDHLIF != null;
		}
		return false;
	}

	protected override void JLDHPONMAKF(BFBBAKLDKEM LBAGFFMFJLC, Action<bool> NBMEINEPCOJ)
	{
		if (!LBAGFFMFJLC.JLLDHKPBOFH("skill_id", out var IMBDBDFDNLH) && !LBAGFFMFJLC.JLLDHKPBOFH("skillId", out IMBDBDFDNLH) && !LBAGFFMFJLC.OPPPJGOIMOO(out IMBDBDFDNLH))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[NpcDialog] CastSkill missing skill_id tree:{LBAGFFMFJLC.FCILFNOMKLC}");
			NBMEINEPCOJ?.Invoke(obj: false);
		}
		else
		{
			new LBAEPBDNNMN(IMBDBDFDNLH).CGOLMBEAJIA(LBAGFFMFJLC.KNKKPAIPJGC);
			NBMEINEPCOJ?.Invoke(obj: true);
		}
	}
}
