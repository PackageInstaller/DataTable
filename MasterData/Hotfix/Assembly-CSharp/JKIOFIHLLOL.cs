using System.Collections.Generic;

public class JKIOFIHLLOL
{
	private Dictionary<uint, FFKENNGPGKI> OCJBEBHBBGO = new Dictionary<uint, FFKENNGPGKI>();

	public void GCOIBHGFMOC()
	{
		OCJBEBHBBGO.Clear();
	}

	public BIPLIABKCJG AKPGHKELOPP(HNPDBOFHFHA KBMFJKLBODF)
	{
		/*Error: Read out of bounds.*/;
	}

	private FFKENNGPGKI LPMBAINFIIG(LGAFFKLLECD FPGBGDIPLOG)
	{
		switch (FPGBGDIPLOG)
		{
		case LGAFFKLLECD.UiAction:
			return new ECOBKBPNAAC();
		case LGAFFKLLECD.CommanderAction:
			return new IAMPNGAFLOD();
		case LGAFFKLLECD.SceneAction:
			return new JPOJABONKBC();
		case LGAFFKLLECD.GunAction:
			return new PILGFBADEGJ();
		case LGAFFKLLECD.AvgAction:
			return new ADFLFKOJJOL();
		case LGAFFKLLECD.AutodoorShutdown:
		case LGAFFKLLECD.DoorReplaceInteraction:
		case LGAFFKLLECD.FurnitureShutdown:
			return new EGFDHFPEFKG();
		case LGAFFKLLECD.FurnitureReplaceInteraction:
			return new HGPDKMODBHB();
		case LGAFFKLLECD.TututorialMessage:
			return new KAMDMAFJBOB();
		case LGAFFKLLECD.CommanderMessage:
			return new OGCPOLMOPAJ();
		case LGAFFKLLECD.WaitForInput:
			return new FLFBGHGGJIL();
		case LGAFFKLLECD.BlackScreen:
			return new HGKIFNMPKMA();
		case LGAFFKLLECD.OpenUi:
			return new JCAMENHEEDB();
		case LGAFFKLLECD.DaliyReward:
			return new JNCNKBKPDBP();
		case LGAFFKLLECD.BlockLobbyLevelUp:
			return new MELHOEIFJON();
		case LGAFFKLLECD.BlockCommanderInput:
			return new MJOMENDBDKB();
		case LGAFFKLLECD.UiCursor:
			return new FFAHIELPOOE();
		default:
			return new MMOIFLEHMEK();
		}
	}

	public FFKENNGPGKI JNMFOKPFGNO(HNPDBOFHFHA KBMFJKLBODF, LICEBHBMGND PHCODAGHAGI)
	{
		if (OCJBEBHBBGO.TryGetValue(KBMFJKLBODF.NHGHFOOABHC, out var value))
		{
			OCJBEBHBBGO.Remove(KBMFJKLBODF.NHGHFOOABHC);
		}
		else
		{
			value = LPMBAINFIIG((LGAFFKLLECD)KBMFJKLBODF.NHGHFOOABHC);
		}
		value?.LPGHBBNLIFA(KBMFJKLBODF, PHCODAGHAGI);
		return value;
	}

	public void NFMKKCMPBDE(FFKENNGPGKI EKKHGACDHMG)
	{
		if (EKKHGACDHMG != null)
		{
			uint key = (uint)EKKHGACDHMG.PGCPEMEDFHF;
			EKKHGACDHMG.GCOIBHGFMOC();
			if (!OCJBEBHBBGO.ContainsKey(key))
			{
				OCJBEBHBBGO.Add(key, EKKHGACDHMG);
			}
		}
	}
}
