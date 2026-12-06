using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class MLFNNNDPGMD<TTabBase, TEnum> where TTabBase : global::ILIPKMFINDP<TEnum>, KKJBIFHOBME where TEnum : Enum
{
	[CompilerGenerated]
	private TEnum ABNBFBJDFJN__BackingField = (TEnum)(object)(-1);

	private readonly Dictionary<TEnum, TTabBase> GBLGNOBFEOG = new Dictionary<TEnum, TTabBase>();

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

	public IReadOnlyDictionary<TEnum, TTabBase> COAHHEFIFAA => GBLGNOBFEOG;

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<TEnum, TTabBase> item in GBLGNOBFEOG)
		{
			item.Value.GCOIBHGFMOC();
		}
		GBLGNOBFEOG.Clear();
		DGBPLICCMNP = default;
		BMGLJBILAFC = null;
	}

	public TTabBase CLFKLDPMKCE(TEnum JFDBEBMJNEE)
	{
		GBLGNOBFEOG.TryGetValue(JFDBEBMJNEE, out var value);
		return value;
	}

	public void CPJBEGADIPP()
	{
		foreach (KeyValuePair<TEnum, TTabBase> item in GBLGNOBFEOG)
		{
			item.Value.OOBMAFNFHCM();
		}
	}

	public void LFGFNNMLBCC(Action<TEnum, TEnum> JJKNCOLEFOO)
	{
		BMGLJBILAFC = JJKNCOLEFOO;
	}

	public bool IEJAJAJNHJO(TEnum JFDBEBMJNEE)
	{
		return GBLGNOBFEOG.Remove(JFDBEBMJNEE);
	}

	public void MLOGMAKDOEA(TEnum JFDBEBMJNEE)
	{
		if (GBLGNOBFEOG.TryGetValue(JFDBEBMJNEE, out var value))
		{
			BMFCNNGCNIO(value);
		}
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

	public void EFODBKIKGHK(TTabBase PKLEOMAJGNO, TEnum OLPJCDCCCHI)
	{
		PKLEOMAJGNO.KFEHMMKEJLO(BMFCNNGCNIO);
		PKLEOMAJGNO.MMMEEOMOGDL(OLPJCDCCCHI);
		GBLGNOBFEOG.Add(OLPJCDCCCHI, PKLEOMAJGNO);
	}
}
