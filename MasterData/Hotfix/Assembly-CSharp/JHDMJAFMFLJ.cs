using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public abstract class JHDMJAFMFLJ : global::OPNHILNJIEI<AAONPFIMGLM>
{
	protected List<BFBGKPLCHHB> BNKCLOJIPPL = new List<BFBGKPLCHHB>();

	protected BFBGKPLCHHB HAHNGKCKEJE;

	private int LEBLNKIAIOG;

	private float DLOOECOBGDA;

	private bool FBGFKICICDO;

	private BFBGKPLCHHB MGHEAABFLJM;

	private bool NHIEKPBMMGI;

	private bool PFIKHJDABAK;

	public override void KBIEPEIGKDF()
	{
		base.KBIEPEIGKDF();
		if (HAHNGKCKEJE == null)
		{
			return;
		}
		DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableAnimationLog);
		HAHNGKCKEJE.MKIPCPPLKBJ();
		if (GFKBKBMMPCO.MIHOMJODFHP && MGHEAABFLJM == null)
		{
			float magnitude = (JOPHHGNACBO.BMPKMJAHGJB - GFKBKBMMPCO.NOKABCIEPAB.DNDDFBCEICN).magnitude;
			if ((magnitude < JOPHHGNACBO.KHEOJPKDDPJ.RoleRadius + 0.9f * Mathf.Sqrt(2f) || (magnitude > DLOOECOBGDA && DLOOECOBGDA > 0f && magnitude < 1.8f * Mathf.Sqrt(2f))) && HAHNGKCKEJE.EDIHDDEOMGA)
			{
				DEOLKPJOOIJ();
			}
			DLOOECOBGDA = magnitude;
		}
	}

	protected void EBENBJLCNBF()
	{
		if (GFKBKBMMPCO.NOKABCIEPAB == null)
		{
			return;
		}
		float num = float.MaxValue;
		BFBGKPLCHHB bFBGKPLCHHB = null;
		foreach (BFBGKPLCHHB item in BNKCLOJIPPL)
		{
			float magnitude = (item.EODBMLMOJAP - GFKBKBMMPCO.NOKABCIEPAB.DNDDFBCEICN).magnitude;
			float magnitude2 = (item.EIKJBOCFHBH - GFKBKBMMPCO.NOKABCIEPAB.DNDDFBCEICN).magnitude;
			if (BNKCLOJIPPL.IndexOf(item) == BNKCLOJIPPL.Count - 1 && (item is JNJEOONEAPP || item is JABCNNBCDHJ || item is ALNOKHCKELC || item is PIFJBLHJBGO || item is PEMEKJOCHNG))
			{
				break;
			}
			if (magnitude < num)
			{
				bFBGKPLCHHB = item;
				num = magnitude;
			}
			if (magnitude2 < num)
			{
				bFBGKPLCHHB = item;
				num = magnitude2;
			}
		}
		bFBGKPLCHHB?.FLNAEOLGHGM();
	}

	public override void DEOLKPJOOIJ()
	{
		GFKBKBMMPCO.EDIHDDEOMGA = true;
		MGHEAABFLJM = HAHNGKCKEJE;
	}

	protected override void HPEMFOAJBLD()
	{
		if (OGAHJJLDFAI.LADOMFNPHAO)
		{
			MHIOJJOMPLN();
			return;
		}
		if (!PFIKHJDABAK)
		{
			if (!NHIEKPBMMGI)
			{
				NHIEKPBMMGI = true;
				AKPKMLFLGDP aKPKMLFLGDP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM?.BDAKCEJPGGK;
				Animator animator = (JOPHHGNACBO?.PPLFOJFOEFD as KMJEMIFKOOI)?.PPLFOJFOEFD;
				if (aKPKMLFLGDP != null && aKPKMLFLGDP.FMHDOCKNKHF && animator != null && !aKPKMLFLGDP.GNGFEBDBAMJ(animator, BCCDPFLHLLJ.Move))
				{
					aKPKMLFLGDP.CCFKEFFCPOA(animator, BCCDPFLHLLJ.Move, (bool NAPOICNDPCB) =>
					{
						PFIKHJDABAK = true;
					});
				}
				else
				{
					PFIKHJDABAK = true;
				}
			}
			if (!PFIKHJDABAK)
			{
				return;
			}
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
				if (HAHNGKCKEJE.EDIHDDEOMGA && MGHEAABFLJM == null)
				{
					DEOLKPJOOIJ();
				}
				else
				{
					HAHNGKCKEJE = null;
				}
			}
			else
			{
				DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableAnimationLog);
			}
		}
		while (HAHNGKCKEJE == null);
	}

	protected override void CPBMNOHGBKN()
	{
		OGAHJJLDFAI.JILALONNJLE.PPLFOJFOEFD.HOFNHGOGACB("IsRun", IMBDBDFDNLH: false);
		if (GFKBKBMMPCO.DACBHGOMDHL != null)
		{
			OGAHJJLDFAI.BEPDNMEENHG(GFKBKBMMPCO.DACBHGOMDHL);
		}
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

	protected override void HEDCNIKFCDC()
	{
		HAHNGKCKEJE = null;
		BNKCLOJIPPL.Clear();
		LEBLNKIAIOG = 0;
		FBGFKICICDO = false;
		NHIEKPBMMGI = false;
		PFIKHJDABAK = false;
		LFPPIPOANDF.HOFNHGOGACB("IsRun", IMBDBDFDNLH: true);
	}

	[CompilerGenerated]
	private void MHNMNNBKMEM(bool NAPOICNDPCB)
	{
		PFIKHJDABAK = true;
	}
}
