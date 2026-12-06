using System.Collections.Generic;
using System.Text;

public sealed class MABNCAHKMFL
{
	private readonly HashSet<object> JBAJGAAGBNA = new HashSet<object>();

	public bool FEDDFGHEIIO => JBAJGAAGBNA.Count > 0;

	public int PLOJGEPEHHL => JBAJGAAGBNA.Count;

	public string DNPADPBJIKE
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			PJGOLEECNFG(stringBuilder);
			return stringBuilder.ToString();
		}
	}

	public void KNENHEMPCIB(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null)
		{
			JBAJGAAGBNA.Add(AGFOOEIJDHF);
		}
	}

	public bool KAKOHPGCOBC(object AGFOOEIJDHF, HashSet<object> COCLKJJGMJI)
	{
		foreach (object item in JBAJGAAGBNA)
		{
			if (item != AGFOOEIJDHF && (COCLKJJGMJI == null || !COCLKJJGMJI.Contains(item)))
			{
				return true;
			}
		}
		return false;
	}

	public void GCOIBHGFMOC(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null)
		{
			JBAJGAAGBNA.Remove(AGFOOEIJDHF);
		}
	}

	public void NIJCKENBIHJ()
	{
		JBAJGAAGBNA.Clear();
	}

	public void PJGOLEECNFG(StringBuilder NLPHAFMBOPM)
	{
		NLPHAFMBOPM.Append("owners=").Append(JBAJGAAGBNA.Count);
		foreach (object item in JBAJGAAGBNA)
		{
			NLPHAFMBOPM.Append(' ').Append(item.GetType().Name);
		}
	}

	public bool JOEIPAMMLIK(object AGFOOEIJDHF)
	{
		foreach (object item in JBAJGAAGBNA)
		{
			if (item != AGFOOEIJDHF)
			{
				return true;
			}
		}
		return false;
	}
}
