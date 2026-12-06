using System.Collections.Generic;

public sealed class PCBNMHLNDKN : HALNGHODANF
{
	private const string BLFEEBACAFL = "DarKovGuideAccountDone";

	private const char ODIPDIEHKKB = ';';

	private readonly HashSet<string> FCJOBPPFALO = new HashSet<string>();

	private bool BJANOHGBNGC;

	private void NMIOIHNAHIA()
	{
		if (BJANOHGBNGC)
		{
			return;
		}
		BJANOHGBNGC = true;
		if (!PGCDLFJOLEL.DJBIKILEOPP("DarKovGuideAccountDone"))
		{
			return;
		}
		string text = PGCDLFJOLEL.IEHPKLPNECJ("DarKovGuideAccountDone");
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				FCJOBPPFALO.Add(array[i]);
			}
		}
	}

	public bool AOPLGLFGGIA(string JJHIEGJDPCP)
	{
		if (string.IsNullOrEmpty(JJHIEGJDPCP))
		{
			return false;
		}
		NMIOIHNAHIA();
		return FCJOBPPFALO.Contains(JJHIEGJDPCP);
	}

	public void NIJCKENBIHJ()
	{
		FCJOBPPFALO.Clear();
		BJANOHGBNGC = true;
		PGCDLFJOLEL.JPCNGMNFEIE("DarKovGuideAccountDone");
	}

	public void LDLOOKIHCMO(string JJHIEGJDPCP)
	{
		if (!string.IsNullOrEmpty(JJHIEGJDPCP))
		{
			NMIOIHNAHIA();
			if (FCJOBPPFALO.Add(JJHIEGJDPCP))
			{
				PGCDLFJOLEL.IAJOODHADFC("DarKovGuideAccountDone", string.Join(';'.ToString(), FCJOBPPFALO));
			}
		}
	}

	public void FDJBNFOCFGA(List<string> PLDNADKNAIA)
	{
		if (PLDNADKNAIA != null)
		{
			NMIOIHNAHIA();
			PLDNADKNAIA.AddRange(FCJOBPPFALO);
		}
	}
}
