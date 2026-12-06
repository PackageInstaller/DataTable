using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class KHAAHMLILNE<TTabBase, TEnum> where TTabBase : global::ILIPKMFINDP<TEnum>, KKJBIFHOBME where TEnum : Enum
{
	[CompilerGenerated]
	private TEnum ABNBFBJDFJN__BackingField = (TEnum)(object)(-1);

	private readonly List<TTabBase> GBLGNOBFEOG = new List<TTabBase>();

	private Action<TEnum, TEnum> BMGLJBILAFC;

	public int PLOJGEPEHHL => GBLGNOBFEOG.Count;

	public TTabBase HKHDIBEKMFH => CLFKLDPMKCE(DGBPLICCMNP);

	public TEnum DGBPLICCMNP
	{
		[CompilerGenerated]
		get
		{
			return ABNBFBJDFJN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ABNBFBJDFJN__BackingField = value;
		}
	}

	public IReadOnlyList<TTabBase> COAHHEFIFAA => GBLGNOBFEOG;

	public void DKBKLDLGDNG(bool EIJJJNEBLLN = false)
	{
		if (PLOJGEPEHHL <= 0)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < GBLGNOBFEOG.Count; i++)
		{
			if (GBLGNOBFEOG.get_Item(i) == HKHDIBEKMFH)
			{
				num = i;
				break;
			}
		}
		num--;
		if (num < 0)
		{
			if (!EIJJJNEBLLN)
			{
				return;
			}
			num = PLOJGEPEHHL - 1;
		}
		MLOGMAKDOEA(GBLGNOBFEOG.get_Item(num).CFAFBBKOGLP);
	}

	private void BMFCNNGCNIO(global::ILIPKMFINDP<TEnum> IEILGMKCPBD)
	{
		if (IEILGMKCPBD == null)
		{
			TTabBase val = HKHDIBEKMFH;
			if (val != null)
			{
				val.NKKEJDKGIKJ(GFDABLKFBKG: false);
				BMGLJBILAFC?.Invoke(val.CFAFBBKOGLP, default);
			}
			return;
		}
		TEnum val2 = IEILGMKCPBD.CFAFBBKOGLP;
		if (DGBPLICCMNP.GetHashCode() == val2.GetHashCode())
		{
			EMKPGLBFOED.HCACLDKOOCC("[System]", "尝试点击已选中的页签!!!");
			return;
		}
		TTabBase val3 = HKHDIBEKMFH;
		val3?.NKKEJDKGIKJ(GFDABLKFBKG: false);
		IEILGMKCPBD.NKKEJDKGIKJ(GFDABLKFBKG: true);
		DGBPLICCMNP = val2;
		BMGLJBILAFC?.Invoke((val3 != null) ? val3.CFAFBBKOGLP : default(TEnum), val2);
	}

	public void MLOGMAKDOEA(TEnum JFDBEBMJNEE)
	{
		TTabBase iEILGMKCPBD = GBLGNOBFEOG.PIDHLKAKPIE(JFDBEBMJNEE.GetHashCode());
		BMFCNNGCNIO(iEILGMKCPBD);
	}

	public void CPJBEGADIPP()
	{
		foreach (TTabBase item in GBLGNOBFEOG)
		{
			item.OOBMAFNFHCM();
		}
	}

	public TTabBase CLFKLDPMKCE(TEnum JFDBEBMJNEE)
	{
		return GBLGNOBFEOG.PIDHLKAKPIE(JFDBEBMJNEE.GetHashCode());
	}

	public void LFGFNNMLBCC(Action<TEnum, TEnum> JJKNCOLEFOO)
	{
		BMGLJBILAFC = JJKNCOLEFOO;
	}

	public void GCOIBHGFMOC()
	{
		foreach (TTabBase item in GBLGNOBFEOG)
		{
			item.GCOIBHGFMOC();
		}
		GBLGNOBFEOG.Clear();
		DGBPLICCMNP = default;
		BMGLJBILAFC = null;
	}

	public void BABDJPIMKML(bool EIJJJNEBLLN = false)
	{
		if (PLOJGEPEHHL <= 0)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < GBLGNOBFEOG.Count; i++)
		{
			if (GBLGNOBFEOG.get_Item(i) == HKHDIBEKMFH)
			{
				num = i;
				break;
			}
		}
		num++;
		if (num >= PLOJGEPEHHL)
		{
			if (!EIJJJNEBLLN)
			{
				return;
			}
			num = 0;
		}
		MLOGMAKDOEA(GBLGNOBFEOG.get_Item(num).CFAFBBKOGLP);
	}

	public void EFODBKIKGHK(TTabBase PKLEOMAJGNO, TEnum OLPJCDCCCHI)
	{
		PKLEOMAJGNO.KFEHMMKEJLO(BMFCNNGCNIO);
		PKLEOMAJGNO.MMMEEOMOGDL(OLPJCDCCCHI);
		GBLGNOBFEOG.Add(PKLEOMAJGNO);
	}

	public bool IEJAJAJNHJO(TTabBase PKLEOMAJGNO)
	{
		return GBLGNOBFEOG.Remove(PKLEOMAJGNO);
	}
}
