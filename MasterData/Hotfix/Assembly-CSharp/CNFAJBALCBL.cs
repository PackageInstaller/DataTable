using System;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;

public class CNFAJBALCBL : DACCCKOONAM
{
	private OGJHECHBGCD PFGACNOGCPA;

	public override void KPBLCBLOJDO(Texture2D AJFJAIAOOCK)
	{
		base.KPBLCBLOJDO(AJFJAIAOOCK);
		if (PFGACNOGCPA != null)
		{
			PFGACNOGCPA.GDLOFMJIAKO(FJHBAODIMPM.CJEINDNILHC, AJFJAIAOOCK);
		}
	}

	public override void MGELEELBENL()
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			try
			{
				EEHDDDMMJEN.get_Item(i).LFLBDCIIPNO(FAACJNEEKPB.MGOPAAIBMGG, IAFHCILEGPE);
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
		}
		foreach (OGJHECHBGCD item in EEHDDDMMJEN)
		{
			_ = item;
		}
	}

	private void GKPBACDLOCO(Renderer BBDIJKAODIH, int INLLLLLKLDA)
	{
		if (PFGACNOGCPA != null || INLLLLLKLDA >= EEHDDDMMJEN.Count)
		{
			return;
		}
		for (int i = INLLLLLKLDA; i < EEHDDDMMJEN.Count; i++)
		{
			if (EEHDDDMMJEN.get_Item(i).DNMGBAKKOCC())
			{
				PFGACNOGCPA = EEHDDDMMJEN.get_Item(i);
				BBDIJKAODIH.shadowCastingMode = ShadowCastingMode.Off;
			}
		}
	}

	protected override bool HJGDHFCIEFH(Renderer BBDIJKAODIH)
	{
		int count = EEHDDDMMJEN.Count;
		bool result = base.HJGDHFCIEFH(BBDIJKAODIH);
		GKPBACDLOCO(BBDIJKAODIH, count);
		return result;
	}

	public override void NGNIIEJPBPD(Vector2 GOKNMDIDKNB)
	{
		base.NGNIIEJPBPD(GOKNMDIDKNB);
		if (PFGACNOGCPA != null)
		{
			PFGACNOGCPA.JEOAIODMKAC(FJHBAODIMPM.CJEINDNILHC, GOKNMDIDKNB);
		}
	}

	public CNFAJBALCBL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (float)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xAC*/;
	}
}
