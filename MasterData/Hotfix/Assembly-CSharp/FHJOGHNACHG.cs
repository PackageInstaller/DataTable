using System;
using System.Collections.Generic;
using LogEngine;

public class FHJOGHNACHG
{
	private Dictionary<uint, MELBPPLPOBN> IAOKLAFFNKI = new Dictionary<uint, MELBPPLPOBN>(3);

	private Dictionary<uint, MELBPPLPOBN> ONEBKFFHJBI = new Dictionary<uint, MELBPPLPOBN>(3);

	private Dictionary<uint, MELBPPLPOBN> ENOBDKDHGOP = new Dictionary<uint, MELBPPLPOBN>(3);

	private Dictionary<uint, MELBPPLPOBN> LPHGNLALNKA = new Dictionary<uint, MELBPPLPOBN>(3);

	private int CHIPGBMEMOL;

	private int LIHOKILLPEI;

	public void NNOGEEDJIGN(in CPDLPDKHNJD FLNACJHPFDF, MAJHKFJDPAL PAPJDGEPNMB)
	{
		Dictionary<uint, MELBPPLPOBN> dictionary = KJJHJKBLDKO(PAPJDGEPNMB);
		if (dictionary.ContainsKey(FLNACJHPFDF.FGBALLEPPIP))
		{
			LoggerHelper.Error($"被重复添加了阻挡边 = {FLNACJHPFDF.FGBALLEPPIP}");
			return;
		}
		MELBPPLPOBN value = MELBPPLPOBN.CPHAJOBJLKL(FLNACJHPFDF);
		dictionary.Add(FLNACJHPFDF.FGBALLEPPIP, value);
		CHIPGBMEMOL |= 1 << (int)PAPJDGEPNMB;
		if (value.DJPJOKHMNBN())
		{
			LIHOKILLPEI |= 1 << (int)PAPJDGEPNMB;
		}
	}

	public bool IALGILAOCFN(MAJHKFJDPAL PAPJDGEPNMB)
	{
		int num = 1 << (int)PAPJDGEPNMB;
		return (CHIPGBMEMOL & num) == 0;
	}

	public bool AMDEDIGNPIL()
	{
		return CHIPGBMEMOL > 0;
	}

	private Dictionary<uint, MELBPPLPOBN> KJJHJKBLDKO(MAJHKFJDPAL PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			MAJHKFJDPAL.UP => IAOKLAFFNKI, 
			MAJHKFJDPAL.Right => ONEBKFFHJBI, 
			MAJHKFJDPAL.Down => ENOBDKDHGOP, 
			MAJHKFJDPAL.Left => LPHGNLALNKA, 
			_ => throw new Exception(), 
		};
	}

	public void KGAFPGFKEAP(in CPDLPDKHNJD FLNACJHPFDF, MAJHKFJDPAL PAPJDGEPNMB)
	{
		Dictionary<uint, MELBPPLPOBN> dictionary = KJJHJKBLDKO(PAPJDGEPNMB);
		dictionary.Remove(FLNACJHPFDF.FGBALLEPPIP);
		if (dictionary.Count <= 0)
		{
			int num = ~(1 << (int)PAPJDGEPNMB);
			CHIPGBMEMOL &= num;
			LIHOKILLPEI &= num;
		}
	}

	public bool FHJNPLNAIJF(MAJHKFJDPAL PAPJDGEPNMB)
	{
		int num = 1 << (int)PAPJDGEPNMB;
		return (LIHOKILLPEI & num) == num;
	}
}
