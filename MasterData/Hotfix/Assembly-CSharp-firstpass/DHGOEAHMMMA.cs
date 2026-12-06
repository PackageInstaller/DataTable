using System.Collections.Generic;

public class DHGOEAHMMMA
{
	public const int DCIJDOCHEKI = 100;

	private List<HJCDBFJANLM> NKJCBOBHCEF = new List<HJCDBFJANLM>();

	private int MNDLGODPAFI = int.MaxValue;

	public float PJJOPANPFEF;

	public float AOJAPHMKDOO = 20f;

	private int PMJAOJMPBEO;

	private float DAEEKECHNNG;

	private float OKHFEKOEMDO;

	public void Update(bool EMLKIPEMFDD)
	{
		int count = NKJCBOBHCEF.Count;
		if (count == 0 || MNDLGODPAFI >= count)
		{
			return;
		}
		int num = 0;
		for (int i = MNDLGODPAFI; i < count; i++)
		{
			num++;
			HJCDBFJANLM hJCDBFJANLM = NKJCBOBHCEF.get_Item(i);
			MNDLGODPAFI++;
			hJCDBFJANLM.LEININEHDNG();
			if (i == 0)
			{
				hJCDBFJANLM.ODMGACIKCMG = DAEEKECHNNG;
				hJCDBFJANLM.HPLPGPCDHAN = hJCDBFJANLM.DAMHBCEGGAI - OKHFEKOEMDO;
			}
			else
			{
				hJCDBFJANLM.ODMGACIKCMG = NKJCBOBHCEF.get_Item(i - 1).HPLPGPCDHAN + DAEEKECHNNG;
				hJCDBFJANLM.HPLPGPCDHAN = hJCDBFJANLM.ODMGACIKCMG + hJCDBFJANLM.DAMHBCEGGAI - OKHFEKOEMDO;
			}
			if (!EMLKIPEMFDD && num > 1)
			{
				break;
			}
		}
	}

	public bool FBCGHHMHPKA(float HIBJHKBGELE, ref int JFDBEBMJNEE, ref float IHOCPHIEBCH)
	{
		Update(EMLKIPEMFDD: true);
		JFDBEBMJNEE = 0;
		IHOCPHIEBCH = 0f;
		int count = NKJCBOBHCEF.Count;
		if (count == 0)
		{
			return true;
		}
		HJCDBFJANLM hJCDBFJANLM = null;
		int num = 0;
		int num2 = count - 1;
		if (AOJAPHMKDOO == 0f)
		{
			if (PMJAOJMPBEO < 0)
			{
				PMJAOJMPBEO = 0;
			}
			num2 = PMJAOJMPBEO;
		}
		while (num <= num2)
		{
			int num3 = (num + num2) / 2;
			HJCDBFJANLM hJCDBFJANLM2 = NKJCBOBHCEF.get_Item(num3);
			if (hJCDBFJANLM2.ODMGACIKCMG <= HIBJHKBGELE && hJCDBFJANLM2.HPLPGPCDHAN >= HIBJHKBGELE)
			{
				hJCDBFJANLM = hJCDBFJANLM2;
				break;
			}
			if (HIBJHKBGELE > hJCDBFJANLM2.HPLPGPCDHAN)
			{
				num = num3 + 1;
			}
			else
			{
				num2 = num3 - 1;
			}
		}
		int num4 = -1;
		if (hJCDBFJANLM != null)
		{
			num4 = hJCDBFJANLM.KONKLPMNBNF(HIBJHKBGELE - hJCDBFJANLM.ODMGACIKCMG);
			if (num4 < 0)
			{
				return false;
			}
			JFDBEBMJNEE = num4 + hJCDBFJANLM.GAEAECLKKCF * 100;
			IHOCPHIEBCH = hJCDBFJANLM.LFKGIDIMODJ(num4);
			return true;
		}
		return false;
	}

	public DHGOEAHMMMA(float HHAMOAGBMLN, float PFONKJHKFED, float HCHEHGAOHAG)
	{
		AOJAPHMKDOO = HHAMOAGBMLN;
		DAEEKECHNNG = PFONKJHKFED;
		OKHFEKOEMDO = HCHEHGAOHAG;
	}

	public DHGOEAHMMMA(float HHAMOAGBMLN)
	{
		AOJAPHMKDOO = HHAMOAGBMLN;
	}

	public float OIBLGLBDHCL(int FBLOLLOFEGM)
	{
		Update(EMLKIPEMFDD: true);
		int index = FBLOLLOFEGM / 100;
		int jFDBEBMJNEE = FBLOLLOFEGM % 100;
		return NKJCBOBHCEF.get_Item(index).LFKGIDIMODJ(jFDBEBMJNEE);
	}

	public void MELFNIGCDHO(int NNCCABNHDEN)
	{
		MNDLGODPAFI = 0;
		PJJOPANPFEF = 0f;
		int cCFNJIAIHMB;
		int num = (cCFNJIAIHMB = NNCCABNHDEN % 100);
		int num2 = NNCCABNHDEN / 100;
		if (num > 0)
		{
			num2++;
		}
		else
		{
			cCFNJIAIHMB = 100;
		}
		int count = NKJCBOBHCEF.Count;
		if (count > num2)
		{
			int count2 = count - num2;
			NKJCBOBHCEF.RemoveRange(num2, count2);
		}
		else if (count < num2)
		{
			if (count > 0)
			{
				NKJCBOBHCEF.get_Item(count - 1).IKPLFMIINBP();
			}
			int num3 = num2 - count;
			for (int i = 0; i < num3; i++)
			{
				HJCDBFJANLM item = new HJCDBFJANLM(count + i, AOJAPHMKDOO);
				NKJCBOBHCEF.Add(item);
			}
		}
		else if (count > 0)
		{
			NKJCBOBHCEF.get_Item(count - 1).IKPLFMIINBP();
		}
		count = NKJCBOBHCEF.Count;
		if (count - 1 < PMJAOJMPBEO)
		{
			PMJAOJMPBEO = count - 1;
		}
		if (PMJAOJMPBEO < 0)
		{
			PMJAOJMPBEO = 0;
		}
		if (count != 0)
		{
			for (int j = 0; j < count - 1; j++)
			{
				NKJCBOBHCEF.get_Item(j).HGIGBNPEKFG(100);
			}
			NKJCBOBHCEF.get_Item(count - 1).HGIGBNPEKFG(cCFNJIAIHMB);
			for (int k = 0; k < count; k++)
			{
				PJJOPANPFEF += NKJCBOBHCEF.get_Item(k).DAMHBCEGGAI;
			}
		}
	}

	public void EADEJGFFEEP(int FBLOLLOFEGM, float MICLJJNHJEA)
	{
		int num = FBLOLLOFEGM / 100;
		int jFDBEBMJNEE = FBLOLLOFEGM % 100;
		float num2 = NKJCBOBHCEF.get_Item(num).EADEJGFFEEP(jFDBEBMJNEE, MICLJJNHJEA);
		if (num2 != 0f && num < MNDLGODPAFI)
		{
			MNDLGODPAFI = num;
		}
		PJJOPANPFEF += num2;
		if (num > PMJAOJMPBEO && MICLJJNHJEA > 0f)
		{
			PMJAOJMPBEO = num;
		}
	}
}
