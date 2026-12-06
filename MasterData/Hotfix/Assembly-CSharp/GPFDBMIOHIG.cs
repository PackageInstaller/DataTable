using System;
using System.Collections.Generic;
using GF.DarKov.Cutscene;
using UnityEngine;

internal sealed class GPFDBMIOHIG
{
	private readonly Dictionary<string, DarKovCutsceneAnchorData> MENOEEDJDDH = new Dictionary<string, DarKovCutsceneAnchorData>(StringComparer.Ordinal);

	private bool BJANOHGBNGC;

	private uint NLLOMKBHNHA;

	private string JJOFKEFIIHM = string.Empty;

	private static uint KGFJAHMKCIL()
	{
		//IL_0002: Invalid comparison between Unknown and I8
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0017: Invalid comparison between Unknown and I4
		if ((long)/*Error near IL_0004: Stack underflow*/ > 7L)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ != -967166434)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ < /*Error near IL_0010: ldloca 61 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ < /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0019: Stack underflow*/ < 8)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0019: ldarg 2 (out-of-bounds)*/;
		/*Error near IL_001a: Read out of bounds.*/;
	}

	private void NAHCENGDMDK(string PGJKIKKCAPJ)
	{
		JJOFKEFIIHM = PGJKIKKCAPJ;
		ICGIBJMKKJL.JDBICMFCDPD("[Cutscene] anchor library empty: " + PGJKIKKCAPJ);
	}

	public bool LJOPGANNILO(string JNNIIDNFONJ, out Vector3 HIBJHKBGELE, out Vector3 NHLPKFFGLCK, out string PGJKIKKCAPJ)
	{
		HIBJHKBGELE = Vector3.zero;
		NHLPKFFGLCK = Vector3.zero;
		PGJKIKKCAPJ = string.Empty;
		if (string.IsNullOrEmpty(JNNIIDNFONJ))
		{
			PGJKIKKCAPJ = "anchor name is empty";
			return false;
		}
		NMIOIHNAHIA(KGFJAHMKCIL());
		if (!string.IsNullOrEmpty(JJOFKEFIIHM))
		{
			PGJKIKKCAPJ = JJOFKEFIIHM;
			return false;
		}
		if (!MENOEEDJDDH.TryGetValue(JNNIIDNFONJ, out var value))
		{
			PGJKIKKCAPJ = $"anchor not found name={JNNIIDNFONJ} levelId={NLLOMKBHNHA}";
			return false;
		}
		HIBJHKBGELE = value.position.ToVector3();
		NHLPKFFGLCK = value.euler.ToVector3();
		return true;
	}

	public void NIJCKENBIHJ()
	{
		MENOEEDJDDH.Clear();
		BJANOHGBNGC = false;
		NLLOMKBHNHA = 0u;
		JJOFKEFIIHM = string.Empty;
	}

	private void NMIOIHNAHIA(uint NAJIIMOICOE)
	{
		if (BJANOHGBNGC && NLLOMKBHNHA == NAJIIMOICOE)
		{
			return;
		}
		MENOEEDJDDH.Clear();
		BJANOHGBNGC = true;
		NLLOMKBHNHA = NAJIIMOICOE;
		JJOFKEFIIHM = string.Empty;
		if (NAJIIMOICOE == 0)
		{
			NAHCENGDMDK("level id is 0, anchor file unknown");
			return;
		}
		string text = FFHMEDHDOCG.NNELJJGNCFL(NAJIIMOICOE);
		TextAsset textAsset = PBBDCHLHEGL.EOOJPPCBNLE<TextAsset>(text);
		if (textAsset == null)
		{
			NAHCENGDMDK("anchor json not found, path=" + text);
			return;
		}
		string text2 = textAsset.text;
		PBBDCHLHEGL.DEAGFOOGAHP(textAsset);
		if (string.IsNullOrEmpty(text2))
		{
			NAHCENGDMDK("anchor json empty, path=" + text);
			return;
		}
		DarKovCutsceneAnchorFile darKovCutsceneAnchorFile;
		try
		{
			darKovCutsceneAnchorFile = JsonUtility.FromJson<DarKovCutsceneAnchorFile>(text2);
		}
		catch (Exception ex)
		{
			NAHCENGDMDK("anchor json parse failed, path=" + text + ", err=" + ex.Message);
			return;
		}
		if (darKovCutsceneAnchorFile == null || darKovCutsceneAnchorFile.anchors == null)
		{
			NAHCENGDMDK("anchor json deserialized to null, path=" + text);
			return;
		}
		for (int i = 0; i < darKovCutsceneAnchorFile.anchors.Count; i++)
		{
			DarKovCutsceneAnchorData darKovCutsceneAnchorData = darKovCutsceneAnchorFile.anchors.get_Item(i);
			if (darKovCutsceneAnchorData != null && !string.IsNullOrEmpty(darKovCutsceneAnchorData.name))
			{
				MENOEEDJDDH.set_Item(darKovCutsceneAnchorData.name, darKovCutsceneAnchorData);
			}
		}
	}
}
