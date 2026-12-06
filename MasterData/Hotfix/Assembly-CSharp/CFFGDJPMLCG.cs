using System;
using System.Collections.Generic;
using ProtoCsmsg;
using UnityEngine;

public class CFFGDJPMLCG : NPJHBDMNFLC
{
	private int PDPKLFIFPPL;

	protected override void KPGMIPEDLLD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		LEADNIFHFPD.FKNAHMKGDBC(PLIAKPIMEOB.PAPJDGEPNMB, BPGBGHNBPBI.GuildwarBossrush.EBMDNLECIFP, (uint)PDPKLFIFPPL);
		base.KPGMIPEDLLD(IHIJNGMLPPK);
	}

	public CFFGDJPMLCG(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB)
		: base(NKAPEHMHMDB, DMLAAAJAFLL, IAFDJEGAPCB)
	{
		PDPKLFIFPPL = 0;
		StageOther stageOther = (StageOther)IAFDJEGAPCB.JOKJKBCBJAG("StageOther");
		if (stageOther == null || stageOther.GuildwarBossrush == null)
		{
			return;
		}
		LEADNIFHFPD.AKKOFPMMLNN.EEJDOMEICDN.NCGJHBNBBIP = stageOther.GuildwarBossrush.EBMDNLECIFP;
		foreach (KeyValuePair<uint, IGONAOMGKDB.GCLEBMIDKGK.FIIGHOJLJII> item in stageOther.GuildwarBossrush.PHMIPFILKJD)
		{
			if (item.Key == 1)
			{
				PDPKLFIFPPL += Math.Max(0, (int)Math.Round(item.Value.DPGBJOENADJ * 100f));
			}
		}
		LEADNIFHFPD.AKKOFPMMLNN.EEJDOMEICDN.CKAPKBFAFDH = (uint)PDPKLFIFPPL;
	}
}
