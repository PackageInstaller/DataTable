using System;
using System.Collections.Generic;
using System.Text;
using AVG3DSystem;
using LogEngine;

public class INLAKKOIMAP
{
	public uint BJHIGAPDGBP;

	public string BPOBEPCMNIC = "";

	public string FOPAOAMGKIC = "";

	public List<string> IIENJIMFEAJ = new List<string>();

	public List<int> CDNHHGCEBPD = new List<int>();

	public uint LEKOIKNENMC;

	public uint JPBDHEBDCGC;

	public List<bool> NLEHJJPOGHH = new List<bool>();

	public List<uint> NPLONMCKDBL = new List<uint>();

	public Action<Action> PIMKFHGDCDL;

	public INLAKKOIMAP(AVG3DEngine KABEFJGNOMD, BIMHIAPDNGO KIIEAPKCGMK, List<int> FNABKCDNAAD)
	{
		if (KIIEAPKCGMK != null)
		{
			BJHIGAPDGBP = KIIEAPKCGMK.BJHIGAPDGBP;
			BPOBEPCMNIC = KIIEAPKCGMK.BPOBEPCMNIC;
			FOPAOAMGKIC = KIIEAPKCGMK.FOPAOAMGKIC;
			IIENJIMFEAJ = KIIEAPKCGMK.IIENJIMFEAJ;
			CDNHHGCEBPD = KIIEAPKCGMK.OLBGFPPNGOG;
			NLEHJJPOGHH = KIIEAPKCGMK.MPGAELOIKBD;
			PIMKFHGDCDL = KIIEAPKCGMK.PIMKFHGDCDL;
			if (KABEFJGNOMD != null)
			{
				LEKOIKNENMC = KABEFJGNOMD.FJGEBJEBPJG.LOKNOGHDFLN();
				JPBDHEBDCGC = KABEFJGNOMD.FJGEBJEBPJG.CFEIGOMPBNE();
				NPLONMCKDBL = KABEFJGNOMD.IBLHFEPPAHI.AllMetaDataIdList;
			}
			JKPDCGABGJH();
		}
	}

	private void JKPDCGABGJH()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("[AVG3D] AVG3DEndEventInfo");
		stringBuilder.AppendLine($"Id = {BJHIGAPDGBP}");
		stringBuilder.AppendLine("FileName = " + BPOBEPCMNIC);
		stringBuilder.AppendLine("Keywords = " + FOPAOAMGKIC);
		for (int i = 0; i < IIENJIMFEAJ.Count; i++)
		{
			stringBuilder.AppendLine($"PlayedPageIds: index = {i}, Value = {IIENJIMFEAJ.get_Item(i)}");
		}
		for (int j = 0; j < CDNHHGCEBPD.Count; j++)
		{
			stringBuilder.AppendLine($"SelectedIndex: index = {j}, Value = {CDNHHGCEBPD.get_Item(j)}");
		}
		stringBuilder.AppendLine($"Avg3DPlayedSecond = {LEKOIKNENMC}");
		stringBuilder.AppendLine($"Avg3DPlayedSecondManual = {JPBDHEBDCGC}");
		for (int k = 0; k < NLEHJJPOGHH.Count; k++)
		{
			stringBuilder.AppendLine($"Avg3DSelectedBuy: index = {k}, Value = {NLEHJJPOGHH.get_Item(k)}");
		}
		LoggerHelper.Info(stringBuilder.ToString());
	}
}
