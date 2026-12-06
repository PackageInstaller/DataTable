using System;
using System.Collections.Generic;
using UnityEngine;

public static class EIOCMKCIHCD
{
	private class AMCOPMLKEJD
	{
		private readonly List<Vector3> HPBAPHLCLHM = new List<Vector3>();

		private readonly List<Color> OGKIIJPKJMO = new List<Color>();

		private readonly List<int> LGAKJLJNDKP = new List<int>();

		public void GHJIPGMJLMI(Vector3 ACCGGGPIHAM, Vector3 FMDHHEJLPML, Vector3 EPCMFJADIGC, Color DEMILDDLMBN)
		{
			int count = HPBAPHLCLHM.Count;
			HPBAPHLCLHM.Add(ACCGGGPIHAM);
			HPBAPHLCLHM.Add(FMDHHEJLPML);
			HPBAPHLCLHM.Add(EPCMFJADIGC);
			OGKIIJPKJMO.Add(DEMILDDLMBN);
			OGKIIJPKJMO.Add(DEMILDDLMBN);
			OGKIIJPKJMO.Add(DEMILDDLMBN);
			LGAKJLJNDKP.Add(count);
			LGAKJLJNDKP.Add(count + 1);
			LGAKJLJNDKP.Add(count + 2);
		}

		public void IDBHLEOLBEP(Vector3 ACCGGGPIHAM, Vector3 FMDHHEJLPML, Vector3 EPCMFJADIGC, Vector3 GLMFLEDLPEK, Color DEMILDDLMBN)
		{
			GHJIPGMJLMI(ACCGGGPIHAM, FMDHHEJLPML, EPCMFJADIGC, DEMILDDLMBN);
			GHJIPGMJLMI(ACCGGGPIHAM, EPCMFJADIGC, GLMFLEDLPEK, DEMILDDLMBN);
		}

		public Mesh FIAGELLCJFP(string LOFOELMBDBM)
		{
			Mesh mesh = new Mesh();
			mesh.name = LOFOELMBDBM;
			mesh.SetVertices(HPBAPHLCLHM);
			mesh.SetColors(OGKIIJPKJMO);
			mesh.SetTriangles(LGAKJLJNDKP, 0);
			mesh.RecalculateBounds();
			return mesh;
		}
	}

	public const int MEAMKAFLPHL = -1;

	public const int BPCFJMHHOME = 0;

	public const int OFCFCINJNFK = 1;

	public const int KNKFIMGAHNG = 2;

	public const int FLNNPLKJEAP = 3;

	public const float OAPGCNNOPKA = 0.62f;

	private const float LOHPNDCNFJK = 0.011f;

	private const float JPHKDDFHIKH = 0.042f;

	private const float FDBGFJMBCBA = 0.16f;

	private const float FMMOGDNPIGA = 0.25f;

	private const float CFMACLHPIFO = 0.005f;

	private const float FGNMEGGCJFP = 0.105f;

	private const float LBMNEBHMDDJ = 0.01f;

	private const int IONEBDDAIKA = 8;

	private static void BHJKPAOEOBN(AMCOPMLKEJD MMPPIFAFIOM, Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, float KKLLNAOJDIL, Color DEMILDDLMBN)
	{
		Vector3 aINAKKLMPEA = BHPNAHLMIHE - FEJNILNCPEL;
		if (!(aINAKKLMPEA.sqrMagnitude < 1E-08f))
		{
			aINAKKLMPEA.Normalize();
			IGFJHMBMMEJ(aINAKKLMPEA, out var JHFANBOIACB, out var PDOJHIHOJKC);
			Vector3[] array = new Vector3[8];
			Vector3[] array2 = new Vector3[8];
			for (int i = 0; i < 8; i++)
			{
				float f = (float)i * (float)Math.PI * 2f / 8f;
				Vector3 vector = (JHFANBOIACB * Mathf.Cos(f) + PDOJHIHOJKC * Mathf.Sin(f)) * KKLLNAOJDIL;
				array[i] = FEJNILNCPEL + vector;
				array2[i] = BHPNAHLMIHE + vector;
			}
			for (int j = 0; j < 8; j++)
			{
				int num = (j + 1) % 8;
				MMPPIFAFIOM.IDBHLEOLBEP(array[j], array[num], array2[num], array2[j], DEMILDDLMBN);
			}
			HPMAMANNAHO(MMPPIFAFIOM, FEJNILNCPEL, array, DEMILDDLMBN);
			HPMAMANNAHO(MMPPIFAFIOM, BHPNAHLMIHE, array2, DEMILDDLMBN);
		}
	}

	private static void HPMAMANNAHO(AMCOPMLKEJD MMPPIFAFIOM, Vector3 OEKBDIEELED, Vector3[] COINLLBFIAL, Color DEMILDDLMBN)
	{
		for (int i = 0; i < COINLLBFIAL.Length; i++)
		{
			MMPPIFAFIOM.GHJIPGMJLMI(OEKBDIEELED, COINLLBFIAL[(i + 1) % COINLLBFIAL.Length], COINLLBFIAL[i], DEMILDDLMBN);
		}
	}

	private static void CINGJBGENBA(AMCOPMLKEJD MMPPIFAFIOM, Vector3 MAFGBGEHLBJ, Color DEMILDDLMBN)
	{
		Vector3 vector = MAFGBGEHLBJ * 0.46f;
		BHJKPAOEOBN(MMPPIFAFIOM, Vector3.zero, vector, 0.011f, DEMILDDLMBN);
		KLFNCJPHHGN(MMPPIFAFIOM, vector, MAFGBGEHLBJ, 0.042f, 0.16f, DEMILDDLMBN);
	}

	private static void FIGNKFEHFJB(AMCOPMLKEJD MMPPIFAFIOM, Vector3 OEKBDIEELED, float KKLLNAOJDIL, float GHONGKHEBKK, Color DEMILDDLMBN)
	{
		Vector3 fEJNILNCPEL = OEKBDIEELED + Vector3.up * KKLLNAOJDIL;
		Vector3 fEJNILNCPEL2 = OEKBDIEELED + Vector3.down * KKLLNAOJDIL;
		Vector3[] array = new Vector3[4]
		{
			OEKBDIEELED + Vector3.right * KKLLNAOJDIL,
			OEKBDIEELED + Vector3.forward * KKLLNAOJDIL,
			OEKBDIEELED + Vector3.left * KKLLNAOJDIL,
			OEKBDIEELED + Vector3.back * KKLLNAOJDIL
		};
		for (int i = 0; i < array.Length; i++)
		{
			LPLCBGDFHHL(MMPPIFAFIOM, fEJNILNCPEL, array[i], GHONGKHEBKK, DEMILDDLMBN);
			LPLCBGDFHHL(MMPPIFAFIOM, fEJNILNCPEL2, array[i], GHONGKHEBKK, DEMILDDLMBN);
			LPLCBGDFHHL(MMPPIFAFIOM, array[i], array[(i + 1) % array.Length], GHONGKHEBKK, DEMILDDLMBN);
		}
	}

	private static void GPEBNICCIPD(AMCOPMLKEJD MMPPIFAFIOM, Vector3 OEKBDIEELED, float GFJLMPOGPAJ, float GHONGKHEBKK, Color DEMILDDLMBN)
	{
		Vector3[] array = new Vector3[8];
		for (int i = 0; i < 8; i++)
		{
			array[i] = OEKBDIEELED + new Vector3(((i & 1) == 0) ? (0f - GFJLMPOGPAJ) : GFJLMPOGPAJ, ((i & 2) == 0) ? (0f - GFJLMPOGPAJ) : GFJLMPOGPAJ, ((i & 4) == 0) ? (0f - GFJLMPOGPAJ) : GFJLMPOGPAJ);
		}
		int[,] array2 = new int[12, 2]
		{
			{ 0, 1 },
			{ 2, 3 },
			{ 4, 5 },
			{ 6, 7 },
			{ 0, 2 },
			{ 1, 3 },
			{ 4, 6 },
			{ 5, 7 },
			{ 0, 4 },
			{ 1, 5 },
			{ 2, 6 },
			{ 3, 7 }
		};
		for (int j = 0; j < array2.GetLength(0); j++)
		{
			LPLCBGDFHHL(MMPPIFAFIOM, array[array2[j, 0]], array[array2[j, 1]], GHONGKHEBKK, DEMILDDLMBN);
		}
	}

	public static Mesh LCDPGLOIAGK(int CJKGLABBHBE)
	{
		AMCOPMLKEJD aMCOPMLKEJD = new AMCOPMLKEJD();
		GPEBNICCIPD(aMCOPMLKEJD, new Vector3(0f, 0.25f, 0f), 0.25f, 0.005f, GFHFGNBNGKC.DEPGNFPHGON);
		FIGNKFEHFJB(DEMILDDLMBN: (CJKGLABBHBE == 3) ? GFHFGNBNGKC.OADPGCHPHBB : GFHFGNBNGKC.HPAMMOJKFOL, MMPPIFAFIOM: aMCOPMLKEJD, OEKBDIEELED: Vector3.zero, KKLLNAOJDIL: 0.105f, GHONGKHEBKK: 0.01f);
		CINGJBGENBA(aMCOPMLKEJD, Vector3.right, KFIJHAOJHEH(0, CJKGLABBHBE));
		CINGJBGENBA(aMCOPMLKEJD, Vector3.up, KFIJHAOJHEH(1, CJKGLABBHBE));
		CINGJBGENBA(aMCOPMLKEJD, Vector3.forward, KFIJHAOJHEH(2, CJKGLABBHBE));
		return aMCOPMLKEJD.FIAGELLCJFP("CharacterTestOriginGizmo");
	}

	private static void IGFJHMBMMEJ(Vector3 AINAKKLMPEA, out Vector3 JHFANBOIACB, out Vector3 PDOJHIHOJKC)
	{
		Vector3 rhs = ((Mathf.Abs(AINAKKLMPEA.y) > 0.9f) ? Vector3.right : Vector3.up);
		JHFANBOIACB = Vector3.Cross(AINAKKLMPEA, rhs).normalized;
		PDOJHIHOJKC = Vector3.Cross(AINAKKLMPEA, JHFANBOIACB).normalized;
	}

	private static void LPLCBGDFHHL(AMCOPMLKEJD MMPPIFAFIOM, Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, float KKLLNAOJDIL, Color DEMILDDLMBN)
	{
		Vector3 aINAKKLMPEA = BHPNAHLMIHE - FEJNILNCPEL;
		if (!(aINAKKLMPEA.sqrMagnitude < 1E-08f))
		{
			aINAKKLMPEA.Normalize();
			IGFJHMBMMEJ(aINAKKLMPEA, out var JHFANBOIACB, out var PDOJHIHOJKC);
			Vector3[] array = new Vector3[3];
			Vector3[] array2 = new Vector3[3];
			for (int i = 0; i < 3; i++)
			{
				float f = ((float)i * 120f + 30f) * ((float)Math.PI / 180f);
				Vector3 vector = (JHFANBOIACB * Mathf.Cos(f) + PDOJHIHOJKC * Mathf.Sin(f)) * KKLLNAOJDIL;
				array[i] = FEJNILNCPEL + vector;
				array2[i] = BHPNAHLMIHE + vector;
			}
			for (int j = 0; j < 3; j++)
			{
				int num = (j + 1) % 3;
				MMPPIFAFIOM.IDBHLEOLBEP(array[j], array[num], array2[num], array2[j], DEMILDDLMBN);
			}
			MMPPIFAFIOM.GHJIPGMJLMI(array[0], array[2], array[1], DEMILDDLMBN);
			MMPPIFAFIOM.GHJIPGMJLMI(array2[0], array2[1], array2[2], DEMILDDLMBN);
		}
	}

	private static Color KFIJHAOJHEH(int AINAKKLMPEA, int CJKGLABBHBE)
	{
		if (AINAKKLMPEA == CJKGLABBHBE)
		{
			return GFHFGNBNGKC.OADPGCHPHBB;
		}
		return AINAKKLMPEA switch
		{
			0 => GFHFGNBNGKC.NOILGBDPCPG, 
			1 => GFHFGNBNGKC.NGIKCFMANAC, 
			_ => GFHFGNBNGKC.GAILBCOOKJD, 
		};
	}

	private static void KLFNCJPHHGN(AMCOPMLKEJD MMPPIFAFIOM, Vector3 IMHIGIIAJNJ, Vector3 MAFGBGEHLBJ, float KKLLNAOJDIL, float JKGKBGCPPDN, Color DEMILDDLMBN)
	{
		Vector3 ePCMFJADIGC = IMHIGIIAJNJ + MAFGBGEHLBJ * JKGKBGCPPDN;
		IGFJHMBMMEJ(MAFGBGEHLBJ, out var JHFANBOIACB, out var PDOJHIHOJKC);
		Vector3[] array = new Vector3[8];
		for (int i = 0; i < 8; i++)
		{
			float f = (float)i * (float)Math.PI * 2f / 8f;
			array[i] = IMHIGIIAJNJ + (JHFANBOIACB * Mathf.Cos(f) + PDOJHIHOJKC * Mathf.Sin(f)) * KKLLNAOJDIL;
		}
		for (int j = 0; j < 8; j++)
		{
			MMPPIFAFIOM.GHJIPGMJLMI(array[j], array[(j + 1) % 8], ePCMFJADIGC, DEMILDDLMBN);
		}
		HPMAMANNAHO(MMPPIFAFIOM, IMHIGIIAJNJ, array, DEMILDDLMBN);
	}
}
