using System.Collections.Generic;
using UnityEngine;

public static class AOCOMELACNG
{
	public struct GNALAGDLNCO
	{
		public float FJGEBJEBPJG;

		public string ODABMLGKIBL;

		public bool BEHJPHMPDJJ;
	}

	private const int OIONPMGFGGK = 64;

	private static readonly List<GNALAGDLNCO> BPFIAEGFEME = new List<GNALAGDLNCO>(64);

	public static int PLOJGEPEHHL => BPFIAEGFEME.Count;

	public static void AOKHNOKFMIC(List<GNALAGDLNCO> EJAPKFKLGAL)
	{
		EJAPKFKLGAL.Clear();
		EJAPKFKLGAL.AddRange(BPFIAEGFEME);
	}

	public static void CFAGEAGKLIM(string EFAOABPGIJN, bool BDNEIAJJCCF = false)
	{
		if (BPFIAEGFEME.Count >= 64)
		{
			BPFIAEGFEME.RemoveAt(0);
		}
		BPFIAEGFEME.Add(new GNALAGDLNCO
		{
			FJGEBJEBPJG = Time.realtimeSinceStartup,
			ODABMLGKIBL = EFAOABPGIJN,
			BEHJPHMPDJJ = BDNEIAJJCCF
		});
	}

	public static void NIJCKENBIHJ()
	{
		BPFIAEGFEME.Clear();
	}
}
