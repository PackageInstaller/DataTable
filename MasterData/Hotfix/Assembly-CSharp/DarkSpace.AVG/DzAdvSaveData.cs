using System;

namespace DarkSpace.AVG;

[Serializable]
public class DzAdvSaveData
{
	public enum BLLIEEGNKPF
	{
		Default,
		Quick,
		Auto
	}

	public BLLIEEGNKPF Type { get; private set; }

	public string Title { get; private set; }

	public DateTime Date { get; set; }

	public bool IsSaved
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public int FileVersion { get; private set; }

	public void OMINADPEKCO(DzAdvSaveData HEJNEKJLMBD, KFLHJODDAMO KABEFJGNOMD)
	{
	}

	public DzAdvSaveData(BLLIEEGNKPF PAPJDGEPNMB)
	{
		Type = PAPJDGEPNMB;
		NIJCKENBIHJ();
	}

	public void EJIMHALMPBD(KFLHJODDAMO KABEFJGNOMD)
	{
		NIJCKENBIHJ();
		Title = KABEFJGNOMD.HFHHKHIGFJG.NHPBAIJCBBG;
	}

	public BNCJLEOOJHL NAEGAHOMAFP(KFLHJODDAMO KABEFJGNOMD)
	{
		return new BNCJLEOOJHL();
	}

	public void HHDHFHJLKDM(KFLHJODDAMO KABEFJGNOMD)
	{
	}

	public void NIJCKENBIHJ()
	{
		Title = "";
	}
}
