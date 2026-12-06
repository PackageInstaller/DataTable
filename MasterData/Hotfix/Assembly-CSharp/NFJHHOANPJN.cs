using System.Collections.Generic;
using UnityEngine;

public static class NFJHHOANPJN
{
	public static Color PEEDBLNKMKB = new Color(0f, 1f, 1f, 1f);

	public static Color DJNMEPPCHJG = new Color(165f / 255f, 42f / 255f, 42f / 255f, 1f);

	public static Color GOAAONBOCIG = new Color(0f, 0f, 160f / 255f, 1f);

	public static Color GNNHKAILGPP = new Color(1f, 0f, 1f, 1f);

	public static Color PLEKCNPDAKK = new Color(173f / 255f, 216f / 255f, 230f / 255f, 1f);

	public static Color FMLCKAPDOIP = new Color(0f, 1f, 0f, 1f);

	public static Color LIOPNMCELKI = new Color(128f / 255f, 0f, 0f, 1f);

	public static Color GLLLANDPDGP = new Color(0f, 0f, 128f / 255f, 1f);

	public static Color JNMHFKMFOEA = new Color(128f / 255f, 128f / 255f, 0f, 1f);

	public static Color PMKLHKKBMAO = new Color(1f, 165f / 255f, 0f, 1f);

	public static Color MFKHIAKAHLO = new Color(128f / 255f, 0f, 128f / 255f, 1f);

	public static Color NHONMOHKMPA = new Color(192f / 255f, 192f / 255f, 192f / 255f, 1f);

	public static Color MBNLHMLNEPK = new Color(0f, 128f / 255f, 128f / 255f, 1f);

	public static Dictionary<string, Color> HEAKGGHKEHM = new Dictionary<string, Color>();

	public static void FEFCMDCNIAL(string LOFOELMBDBM, Color EPCMFJADIGC)
	{
		HEAKGGHKEHM.set_Item(LOFOELMBDBM, EPCMFJADIGC);
	}

	public static bool GMBACJEEACH(string LOFOELMBDBM, out Color DEMILDDLMBN)
	{
		if (HEAKGGHKEHM.TryGetValue(LOFOELMBDBM, out DEMILDDLMBN))
		{
			return true;
		}
		switch (LOFOELMBDBM)
		{
		case "aqua":
			DEMILDDLMBN = PEEDBLNKMKB;
			return true;
		case "brown":
			DEMILDDLMBN = DJNMEPPCHJG;
			return true;
		case "darkblue":
			DEMILDDLMBN = GOAAONBOCIG;
			return true;
		case "fuchsia":
			DEMILDDLMBN = GNNHKAILGPP;
			return true;
		case "lightblue":
			DEMILDDLMBN = PLEKCNPDAKK;
			return true;
		case "lime":
			DEMILDDLMBN = FMLCKAPDOIP;
			return true;
		case "maroon":
			DEMILDDLMBN = LIOPNMCELKI;
			return true;
		case "navy":
			DEMILDDLMBN = GLLLANDPDGP;
			return true;
		case "olive":
			DEMILDDLMBN = JNMHFKMFOEA;
			return true;
		case "orange":
			DEMILDDLMBN = PMKLHKKBMAO;
			return true;
		case "purple":
			DEMILDDLMBN = MFKHIAKAHLO;
			return true;
		case "silver":
			DEMILDDLMBN = NHONMOHKMPA;
			return true;
		case "teal":
			DEMILDDLMBN = MBNLHMLNEPK;
			return true;
		case "black":
			DEMILDDLMBN = Color.black;
			return true;
		case "blue":
			DEMILDDLMBN = Color.blue;
			return true;
		case "cyan":
			DEMILDDLMBN = Color.cyan;
			return true;
		case "green":
			DEMILDDLMBN = Color.green;
			return true;
		case "grey":
			DEMILDDLMBN = Color.grey;
			return true;
		case "magenta":
			DEMILDDLMBN = Color.magenta;
			return true;
		case "red":
			DEMILDDLMBN = Color.red;
			return true;
		case "white":
			DEMILDDLMBN = Color.white;
			return true;
		case "yellow":
			DEMILDDLMBN = Color.yellow;
			return true;
		case "R":
			DEMILDDLMBN = Color.red;
			return true;
		case "G":
			DEMILDDLMBN = Color.green;
			return true;
		case "B":
			DEMILDDLMBN = Color.blue;
			return true;
		case "K":
			DEMILDDLMBN = Color.black;
			return true;
		case "Y":
			DEMILDDLMBN = Color.yellow;
			return true;
		case "W":
			DEMILDDLMBN = Color.white;
			return true;
		default:
			DEMILDDLMBN = Color.white;
			return false;
		}
	}

	public static Color GMBACJEEACH(string LOFOELMBDBM, Color GLMFLEDLPEK)
	{
		if (GMBACJEEACH(LOFOELMBDBM, out var DEMILDDLMBN))
		{
			return DEMILDDLMBN;
		}
		return GLMFLEDLPEK;
	}
}
