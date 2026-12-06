using System.Collections.Generic;
using UnityEngine;

public abstract class LFLLPMBIKGI
{
	public enum GEHILKEDDLP
	{
		Pending,
		InProgress,
		Completed
	}

	private List<LFLLPMBIKGI> BFIOILJKMNI;

	private GEHILKEDDLP AMDENPJBNDF;

	public GEHILKEDDLP BFNMHCFDELN => AMDENPJBNDF;

	public void DILLPJHOINI(params LFLLPMBIKGI[] BLPPMOENDDC)
	{
		if (BLPPMOENDDC == null || BLPPMOENDDC.Length == 0)
		{
			Debug.LogError("传入错误的参数！");
		}
		if (BFIOILJKMNI == null)
		{
			BFIOILJKMNI = global::CBJBMMNFNCJ<List<LFLLPMBIKGI>>.BPNNBLKPKGL();
		}
		BFIOILJKMNI.AddRange(BLPPMOENDDC);
	}

	public LFLLPMBIKGI CFJOCDICHPF(LFLLPMBIKGI CALAGKJPPDG)
	{
		if (BFIOILJKMNI == null)
		{
			BFIOILJKMNI = global::CBJBMMNFNCJ<List<LFLLPMBIKGI>>.BPNNBLKPKGL();
		}
		BFIOILJKMNI.Add(CALAGKJPPDG);
		return CALAGKJPPDG;
	}

	protected void MCHDLFOLIFB()
	{
		if (AMDENPJBNDF == GEHILKEDDLP.Completed)
		{
			return;
		}
		AMDENPJBNDF = GEHILKEDDLP.Completed;
		if (BFIOILJKMNI != null)
		{
			int count = BFIOILJKMNI.Count;
			for (int i = 0; i < count; i++)
			{
				BFIOILJKMNI.get_Item(i).AMDENPJBNDF = GEHILKEDDLP.InProgress;
				BFIOILJKMNI.get_Item(i).DGFCIHCNDKP();
			}
		}
	}

	public virtual void GCOIBHGFMOC()
	{
		if (BFIOILJKMNI != null)
		{
			for (int i = 0; i < BFIOILJKMNI.Count; i++)
			{
				BFIOILJKMNI.get_Item(i).GCOIBHGFMOC();
			}
			BFIOILJKMNI.Clear();
			global::CBJBMMNFNCJ<List<LFLLPMBIKGI>>.ReleaseGlobal(BFIOILJKMNI);
			BFIOILJKMNI = null;
		}
	}

	public void Update(float PBJNMIALFIJ, float BBJGKMCLDNF)
	{
		if (AMDENPJBNDF == GEHILKEDDLP.InProgress)
		{
			LKOLLIOIEBI(PBJNMIALFIJ, BBJGKMCLDNF);
		}
		else if (AMDENPJBNDF == GEHILKEDDLP.Completed && BFIOILJKMNI != null)
		{
			for (int i = 0; i < BFIOILJKMNI.Count; i++)
			{
				BFIOILJKMNI.get_Item(i).Update(PBJNMIALFIJ, BBJGKMCLDNF);
			}
		}
	}

	protected abstract void LKOLLIOIEBI(float PBJNMIALFIJ, float BBJGKMCLDNF);

	protected LFLLPMBIKGI()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public abstract void DGFCIHCNDKP();
}
