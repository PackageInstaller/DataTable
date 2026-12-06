using System.Collections.Generic;
using Google.Protobuf.Collections;

public class MHDPLPOODJA
{
	public uint NAJIIMOICOE;

	public HashSet<uint> BNJDFMEJPJJ;

	public MHDPLPOODJA(uint HMDEPLAEOAL, NMHEDPFIJCD IHIJNGMLPPK)
	{
		NAJIIMOICOE = HMDEPLAEOAL;
		BNJDFMEJPJJ = new HashSet<uint>();
		if (IHIJNGMLPPK == null)
		{
			return;
		}
		foreach (uint item in IHIJNGMLPPK.BNJDFMEJPJJ)
		{
			BNJDFMEJPJJ.Add(item);
		}
	}

	public MHDPLPOODJA(uint HMDEPLAEOAL, RepeatedField<uint> FCCLKAPJDNH)
	{
		NAJIIMOICOE = HMDEPLAEOAL;
		BNJDFMEJPJJ = new HashSet<uint>();
		if (FCCLKAPJDNH == null)
		{
			return;
		}
		foreach (uint item in FCCLKAPJDNH)
		{
			BNJDFMEJPJJ.Add(item);
		}
	}

	public void NPOHCEBFPFI(RepeatedField<uint> FCCLKAPJDNH)
	{
		if (FCCLKAPJDNH == null)
		{
			return;
		}
		foreach (uint item in FCCLKAPJDNH)
		{
			if (!BNJDFMEJPJJ.Contains(item))
			{
				BNJDFMEJPJJ.Add(item);
			}
		}
	}
}
