using System.Collections.Generic;
using CommonFrameWork;

public class BOKKNKBDPAP : global::MMAJNENNFBA<BOKKNKBDPAP>
{
	public bool HPNLOOLLNGL = true;

	public bool JMPMDLNJKKJ = true;

	public Dictionary<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, CNHLOBBMOPE> JNAPKHHKCEA = new Dictionary<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, CNHLOBBMOPE>();

	private CNHLOBBMOPE FJAIHNGLKAG;

	public void FPNPPHIPMGF(bool JLDANEKNAAH)
	{
		JMPMDLNJKKJ = JLDANEKNAAH;
	}

	public bool PHFLOIOBCAF(CNHLOBBMOPE MEGIAJGNNDO)
	{
		if (HPNLOOLLNGL && JMPMDLNJKKJ)
		{
			return FJAIHNGLKAG == MEGIAJGNNDO;
		}
		return false;
	}

	public override void HDEEKGGDAHK()
	{
	}

	public void PDBDLCAKJLP(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF CHKIGDCEAAL, CNHLOBBMOPE MEGIAJGNNDO)
	{
		if (MEGIAJGNNDO != null)
		{
			if (!JNAPKHHKCEA.ContainsKey(CHKIGDCEAAL))
			{
				JNAPKHHKCEA.Add(CHKIGDCEAAL, MEGIAJGNNDO);
			}
			else
			{
				JNAPKHHKCEA.set_Item(CHKIGDCEAAL, MEGIAJGNNDO);
			}
		}
	}

	public override void CLOLOIGJNFF()
	{
	}

	public override void AOLIBMFIGEL()
	{
		IGBDKIBEDCI();
	}

	private void IGBDKIBEDCI()
	{
		foreach (KeyValuePair<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, CNHLOBBMOPE> item in JNAPKHHKCEA)
		{
			item.Value.FKBEHNIDJED();
		}
		JNAPKHHKCEA.Clear();
		FJAIHNGLKAG = null;
	}

	public override void OPHOBEECLBC()
	{
	}

	public void LEAGMODEHJF(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF CHKIGDCEAAL)
	{
		if (JNAPKHHKCEA.TryGetValue(CHKIGDCEAAL, out var value))
		{
			JNAPKHHKCEA.Remove(CHKIGDCEAAL);
			value?.BMEMGGNDHLN();
		}
	}

	public override void HIMGLOBHPPI()
	{
		if (!JPGGJIDOMLD() && HPNLOOLLNGL && JMPMDLNJKKJ && FJAIHNGLKAG != null)
		{
			FJAIHNGLKAG.IBHPHNEKABB();
		}
	}

	public void AIMFCPFBJJO(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF CHKIGDCEAAL)
	{
		if (CHKIGDCEAAL != null)
		{
			JNAPKHHKCEA.TryGetValue(CHKIGDCEAAL, out var value);
			FJAIHNGLKAG = value;
		}
	}

	private bool JPGGJIDOMLD()
	{
		if (!KECMOMBLHJL.DDKKIEHMBEG && !Singleton<POIKMNKBCAF>.Instance.OHNMBPMKECI)
		{
			return Singleton<KOOODOBOGBA>.Instance.AENCBLGOAAM;
		}
		return true;
	}
}
