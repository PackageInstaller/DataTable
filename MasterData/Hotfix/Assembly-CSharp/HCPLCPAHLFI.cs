using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;

public abstract class HCPLCPAHLFI
{
	[CompilerGenerated]
	private DGDECMHEFHM PEDBEHKEJKL__BackingField;

	private List<DGAKFHDMKBN> BJBGGEBNIGP = new List<DGAKFHDMKBN>();

	[CompilerGenerated]
	private EFEFHGMPOHN GODMHBDPJJP__BackingField;

	private uint ABKPDPNOOPP;

	private bool IGIIDPCEIIL;

	private Dictionary<uint, List<Action<EFEFHGMPOHN, object>>> FCGENCBAPLK = new Dictionary<uint, List<Action<EFEFHGMPOHN, object>>>();

	private Dictionary<uint, List<Action<EFEFHGMPOHN, object>>> JJDKFIJBALH = new Dictionary<uint, List<Action<EFEFHGMPOHN, object>>>();

	public DGDECMHEFHM OJPKJKGGLJI
	{
		[CompilerGenerated]
		get
		{
			return PEDBEHKEJKL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PEDBEHKEJKL__BackingField = value;
		}
	}

	public EFEFHGMPOHN ANEELCHEKFD
	{
		[CompilerGenerated]
		get
		{
			return GODMHBDPJJP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GODMHBDPJJP__BackingField = value;
		}
	}

	protected bool MJEPJJMKBNE(LOMICLKFAFO EBIKBKEKOHI, Action<EFEFHGMPOHN, object> LBMGENDDBAI)
	{
		return PCIACAFKJBB(NKGHNHJAMHN: true, (uint)EBIKBKEKOHI, LBMGENDDBAI);
	}

	public virtual void LPGHBBNLIFA()
	{
		if (IGIIDPCEIIL)
		{
			LoggerHelper.Error("重复初始化World");
			return;
		}
		IGIIDPCEIIL = true;
		if (OJPKJKGGLJI == null)
		{
			OJPKJKGGLJI = new DGDECMHEFHM();
		}
		LJOGFDOAEAI();
		LAOAFNAIHLI();
	}

	public HCPLCPAHLFI()
	{
		ABKPDPNOOPP = 0u;
		ANEELCHEKFD = new EFEFHGMPOHN(this, ABKPDPNOOPP++, 0u, "");
		LPGHBBNLIFA();
	}

	private T KKEFBKJAOGA<T>() where T : class, DGAKFHDMKBN
	{
		foreach (DGAKFHDMKBN item in BJBGGEBNIGP)
		{
			if (item is T result)
			{
				return result;
			}
		}
		return null;
	}

	public void DLBEGMGMGEC(LOMICLKFAFO EBIKBKEKOHI, Action<EFEFHGMPOHN, object> LBMGENDDBAI)
	{
		LIBKOBENJJJ(NKGHNHJAMHN: true, (uint)EBIKBKEKOHI, LBMGENDDBAI);
	}

	private void LJOGFDOAEAI()
	{
		BJBGGEBNIGP.Clear();
		List<DGAKFHDMKBN> list = MMEOAGEPEEO();
		if (list == null)
		{
			return;
		}
		foreach (DGAKFHDMKBN item in list)
		{
			if (item != null)
			{
				item.LPGHBBNLIFA();
				BJBGGEBNIGP.Add(item);
			}
		}
	}

	public void EBHDOABJJBD(EFEFHGMPOHN DKCCIKDMMLJ)
	{
		DKCCIKDMMLJ.BGEOHDGJPOC();
	}

	public virtual void GCOIBHGFMOC()
	{
		MHEEICBDOEE();
		foreach (DGAKFHDMKBN item in BJBGGEBNIGP)
		{
			item.GCOIBHGFMOC();
		}
		BJBGGEBNIGP.Clear();
		ANEELCHEKFD?.BGEOHDGJPOC();
		ANEELCHEKFD = null;
		if (OJPKJKGGLJI != null)
		{
			OJPKJKGGLJI.GCOIBHGFMOC();
			OJPKJKGGLJI = null;
		}
		FCGENCBAPLK.Clear();
		JJDKFIJBALH.Clear();
	}

	protected EFEFHGMPOHN BBFDDONONDH(uint DEEFGAJACKE, string OHOBGIGFMNL)
	{
		return BBFDDONONDH(ANEELCHEKFD, DEEFGAJACKE, OHOBGIGFMNL);
	}

	public abstract void MHEEICBDOEE();

	public void MMGCNDAMEKL(LOMICLKFAFO EBIKBKEKOHI, EFEFHGMPOHN DKCCIKDMMLJ, object LCHDHKPOFMB = null)
	{
		LGOJLLJNIMG(NKGHNHJAMHN: true, (uint)EBIKBKEKOHI, DKCCIKDMMLJ, LCHDHKPOFMB);
	}

	protected EFEFHGMPOHN BBFDDONONDH(EFEFHGMPOHN NMMILDIJDLE, uint DEEFGAJACKE, string OHOBGIGFMNL)
	{
		if (NMMILDIJDLE == null)
		{
			return null;
		}
		EFEFHGMPOHN eFEFHGMPOHN = new EFEFHGMPOHN(this, ABKPDPNOOPP++, DEEFGAJACKE, OHOBGIGFMNL);
		NMMILDIJDLE.LNILLCFJMOJ(eFEFHGMPOHN);
		return eFEFHGMPOHN;
	}

	public void Update()
	{
		foreach (DGAKFHDMKBN item in BJBGGEBNIGP)
		{
			item.Update();
		}
	}

	protected bool PCIACAFKJBB(bool NKGHNHJAMHN, uint EBIKBKEKOHI, Action<EFEFHGMPOHN, object> LBMGENDDBAI)
	{
		if (!(NKGHNHJAMHN ? JJDKFIJBALH : FCGENCBAPLK).TryGetValue(EBIKBKEKOHI, out var value))
		{
			return false;
		}
		return value.Remove(LBMGENDDBAI);
	}

	protected void LIBKOBENJJJ(bool NKGHNHJAMHN, uint EBIKBKEKOHI, Action<EFEFHGMPOHN, object> LBMGENDDBAI)
	{
		Dictionary<uint, List<Action<EFEFHGMPOHN, object>>> dictionary = (NKGHNHJAMHN ? JJDKFIJBALH : FCGENCBAPLK);
		if (!dictionary.TryGetValue(EBIKBKEKOHI, out var value))
		{
			value = new List<Action<EFEFHGMPOHN, object>>();
			dictionary.set_Item(EBIKBKEKOHI, value);
		}
		if (value.Contains(LBMGENDDBAI))
		{
			LoggerHelper.Error("重复添加事件");
		}
		else
		{
			value.Add(LBMGENDDBAI);
		}
	}

	public abstract void LAOAFNAIHLI();

	public abstract List<DGAKFHDMKBN> MMEOAGEPEEO();

	protected void LGOJLLJNIMG(bool NKGHNHJAMHN, uint EBIKBKEKOHI, EFEFHGMPOHN DKCCIKDMMLJ, object LCHDHKPOFMB)
	{
		Dictionary<uint, List<Action<EFEFHGMPOHN, object>>> dictionary = (NKGHNHJAMHN ? JJDKFIJBALH : FCGENCBAPLK);
		if (DKCCIKDMMLJ == null)
		{
			LoggerHelper.Error("Error entity is null");
		}
		else
		{
			if (!dictionary.TryGetValue(EBIKBKEKOHI, out var value))
			{
				return;
			}
			foreach (Action<EFEFHGMPOHN, object> item in value)
			{
				item.OIGDDKFNLFK(DKCCIKDMMLJ, LCHDHKPOFMB);
			}
		}
	}
}
