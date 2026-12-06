using System;
using System.Collections.Generic;

public class NPDDCHNJGHD : EGDFHCLGNNK
{
	private Dictionary<POJIACKEABB, global::NPLPILHHFFD<bool, bool>> JPALHBKINPG = new Dictionary<POJIACKEABB, global::NPLPILHHFFD<bool, bool>>();

	public readonly Dictionary<(uint, uint), POJIACKEABB> AGLCBLPEJCC = new Dictionary<(uint, uint), POJIACKEABB>();

	public readonly Dictionary<(uint, uint), GEHHDEMMJLD> HCHNMGBIJPB = new Dictionary<(uint, uint), GEHHDEMMJLD>();

	public readonly Dictionary<(uint, uint), uint> MFLKJENGMHD = new Dictionary<(uint, uint), uint>();

	public bool HDKIPPLFBNN(uint DPPJFGLOLAL, uint LAPHKKDGLKP, out GEHHDEMMJLD MGBBGFCFODI)
	{
		if (HCHNMGBIJPB.TryGetValue((DPPJFGLOLAL, LAPHKKDGLKP), out MGBBGFCFODI))
		{
			return true;
		}
		return false;
	}

	public void IBJPDHKLHPH(POJIACKEABB MGBBGFCFODI)
	{
		AGLCBLPEJCC.Add((MGBBGFCFODI.BJHIGAPDGBP, MGBBGFCFODI.HBLLANIANHO), MGBBGFCFODI);
		AIBANLGPMHI(MGBBGFCFODI, NHLLDNKMFMG: false, JOCLPKEJGPM: true);
	}

	public bool JLDFADONOKJ(uint JDIOPLGDMBD, uint LAPHKKDGLKP, out POJIACKEABB MGBBGFCFODI)
	{
		if (AGLCBLPEJCC.TryGetValue((JDIOPLGDMBD, LAPHKKDGLKP), out MGBBGFCFODI))
		{
			return true;
		}
		return false;
	}

	private void AIBANLGPMHI(POJIACKEABB JJHIEGJDPCP, bool NHLLDNKMFMG, bool JOCLPKEJGPM)
	{
		if (JPALHBKINPG.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value.HEKHPDNAFMB(JOCLPKEJGPM, NHLLDNKMFMG);
		}
	}

	public void KCJHDNNEGCE(GEHHDEMMJLD IJBDDIHBKPI)
	{
		HCHNMGBIJPB.Add((IJBDDIHBKPI.BMCFLALCNDC.IHCHOJFOAAJ, IJBDDIHBKPI.HBLLANIANHO), IJBDDIHBKPI);
		AIBANLGPMHI(IJBDDIHBKPI, NHLLDNKMFMG: false, JOCLPKEJGPM: true);
	}

	public bool BMABKANDOLO(GEHHDEMMJLD MGBBGFCFODI)
	{
		if (HCHNMGBIJPB.TryGetValue((MGBBGFCFODI.BMCFLALCNDC.IHCHOJFOAAJ, MGBBGFCFODI.HBLLANIANHO), out MGBBGFCFODI))
		{
			HCHNMGBIJPB.Remove((MGBBGFCFODI.BMCFLALCNDC.IHCHOJFOAAJ, MGBBGFCFODI.HBLLANIANHO));
			AIBANLGPMHI(MGBBGFCFODI, NHLLDNKMFMG: true, JOCLPKEJGPM: false);
			return true;
		}
		return false;
	}

	public void BCFHDEBAFEN()
	{
		AGLCBLPEJCC.Clear();
		HCHNMGBIJPB.Clear();
	}

	public override void GGMBBFPLMHH()
	{
	}

	public void MODICEEOPPK(POJIACKEABB JJHIEGJDPCP, Action<bool, bool> FGNENDIPBHM)
	{
		if (JPALHBKINPG.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value = global::NPLPILHHFFD<bool, bool>.LIPKFHHPDOF(value, FGNENDIPBHM);
		}
	}

	public bool OMEEPKAFEFA(POJIACKEABB MGBBGFCFODI)
	{
		if (AGLCBLPEJCC.TryGetValue((MGBBGFCFODI.BJHIGAPDGBP, MGBBGFCFODI.HBLLANIANHO), out MGBBGFCFODI))
		{
			AGLCBLPEJCC.Remove((MGBBGFCFODI.BJHIGAPDGBP, MGBBGFCFODI.HBLLANIANHO));
			AIBANLGPMHI(MGBBGFCFODI, NHLLDNKMFMG: true, JOCLPKEJGPM: false);
			return true;
		}
		return false;
	}

	public void BKLNOBHICGJ(POJIACKEABB JJHIEGJDPCP, Action<bool, bool> FGNENDIPBHM)
	{
		if (!JPALHBKINPG.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value = NNDNGNKGHKB.GMBACJEEACH<global::NPLPILHHFFD<bool, bool>>();
			JPALHBKINPG.Add(JJHIEGJDPCP, value);
		}
		value = global::NPLPILHHFFD<bool, bool>.PFGINIDOEPH(value, FGNENDIPBHM);
	}

	public override void NIJCKENBIHJ()
	{
	}
}
