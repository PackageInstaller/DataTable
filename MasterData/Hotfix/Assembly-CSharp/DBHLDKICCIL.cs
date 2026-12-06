using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class DBHLDKICCIL : global::OPNHILNJIEI<NADNNHLKACF>
{
	protected List<BFBGKPLCHHB> BNKCLOJIPPL = new List<BFBGKPLCHHB>();

	protected BFBGKPLCHHB HAHNGKCKEJE;

	private int LEBLNKIAIOG;

	private bool FBGFKICICDO;

	protected override void HPEMFOAJBLD()
	{
		if (OGAHJJLDFAI.LADOMFNPHAO)
		{
			MHIOJJOMPLN();
			return;
		}
		do
		{
			if (HAHNGKCKEJE == null)
			{
				if (LEBLNKIAIOG >= BNKCLOJIPPL.Count)
				{
					MHIOJJOMPLN();
					break;
				}
				HAHNGKCKEJE = BNKCLOJIPPL.get_Item(LEBLNKIAIOG);
				HAHNGKCKEJE.Start();
				FBGFKICICDO = false;
				LEBLNKIAIOG++;
				if (!DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableAnimationLog))
				{
				}
			}
			if (!FBGFKICICDO && HAHNGKCKEJE.AMCHCGGPHAC(0.5f))
			{
				FBGFKICICDO = true;
				if (LEBLNKIAIOG < BNKCLOJIPPL.Count)
				{
					BNKCLOJIPPL.get_Item(LEBLNKIAIOG)?.MIOJLKOMEMC();
				}
			}
			if (HAHNGKCKEJE.COPDHIACDBJ())
			{
				DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableAnimationLog);
				HAHNGKCKEJE.EBOAIFHGNCL();
				HAHNGKCKEJE = null;
			}
			else
			{
				DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableAnimationLog);
			}
		}
		while (HAHNGKCKEJE == null);
	}

	[Conditional("DEBUG_MODEL")]
	protected void CMHFCBLMKEL(string IHIJNGMLPPK)
	{
		Vector3 vector = JOPHHGNACBO.BMPKMJAHGJB;
		Vector3 vector2 = JOPHHGNACBO.KEDKDBNFCJF;
		string text = ((HAHNGKCKEJE == null) ? "null" : HAHNGKCKEJE.GetType().ToString());
		IHIJNGMLPPK = $"{IHIJNGMLPPK} <color=#FFFFFF>{GFKBKBMMPCO.GHLHMEDANLJ.GetType()}</color> <color=#FF8A00>{text}</color> pos = ({vector.x}, {vector.y}, {vector.z}) forward = ({vector2.x}, {vector2.y}, {vector2.z}) {LFPPIPOANDF}";
		DebugCenter.BMPIGNHANKG(this, IHIJNGMLPPK);
	}

	protected override void CPBMNOHGBKN()
	{
		OGAHJJLDFAI.JILALONNJLE.PPLFOJFOEFD.HOFNHGOGACB("IsRun", IMBDBDFDNLH: false);
		if (GFKBKBMMPCO.DACBHGOMDHL != null)
		{
			OGAHJJLDFAI.BEPDNMEENHG(GFKBKBMMPCO.DACBHGOMDHL);
		}
	}

	public override void KBIEPEIGKDF()
	{
		base.KBIEPEIGKDF();
		if (HAHNGKCKEJE != null)
		{
			DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableAnimationLog);
			HAHNGKCKEJE.MKIPCPPLKBJ();
		}
	}

	protected override void HEDCNIKFCDC()
	{
		HAHNGKCKEJE = null;
		BNKCLOJIPPL.Clear();
		LEBLNKIAIOG = 0;
		FBGFKICICDO = false;
	}

	public override void DEOLKPJOOIJ()
	{
	}
}
