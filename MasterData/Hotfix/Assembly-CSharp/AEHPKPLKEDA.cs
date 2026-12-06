using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class AEHPKPLKEDA
{
	private struct FJLHIECHPFD
	{
		public int DKIGHLFECAF;

		public int IACCAELJBDL;

		public int HGCGPBKFAEK;

		public int NNEGOPEONOH;

		public bool OLAOMMEDBLM;
	}

	public const float BGEJNLCOECM = 4f;

	private const float IDLOEBAKAAP = 0.25f;

	private const int JMGOMFBIBGC = 1024;

	private const int LNLOPOHNPGM = 256;

	private readonly Dictionary<uint, FJLHIECHPFD> DMDLPOAJLHA = new Dictionary<uint, FJLHIECHPFD>(64);

	private readonly Dictionary<long, List<uint>> DKFIOGEGPGO = new Dictionary<long, List<uint>>(256);

	private readonly List<uint> BIMOJFIDBEP = new List<uint>(4);

	private readonly List<Vector4> OLBKIGPHLNK = new List<Vector4>(4);

	private readonly Queue<List<uint>> DJGAICEJGMK = new Queue<List<uint>>(64);

	private readonly Dictionary<uint, int> CPPDGBAPPJP = new Dictionary<uint, int>(64);

	private int MKLHKDOGFDO;

	public int MNELADAJEDD => DMDLPOAJLHA.Count;

	public int OCFOCECLEJC => DKFIOGEGPGO.Count;

	public int LEIOOPILBFH => BIMOJFIDBEP.Count;

	private static int NCNKMEFOGOP(float NECKPKCEBJM)
	{
		return Mathf.FloorToInt(NECKPKCEBJM * 0.25f);
	}

	public void LANOHJBHLHJ(uint IHCHOJFOAAJ, float MDLJCPCEJCM, float DMDHHKAKIGL, float KKLLNAOJDIL)
	{
		if (DMDLPOAJLHA.ContainsKey(IHCHOJFOAAJ))
		{
			return;
		}
		if (float.IsPositiveInfinity(KKLLNAOJDIL))
		{
			DMDLPOAJLHA.Add(IHCHOJFOAAJ, new FJLHIECHPFD
			{
				OLAOMMEDBLM = true
			});
			BIMOJFIDBEP.Add(IHCHOJFOAAJ);
			OLBKIGPHLNK.Add(new Vector4(float.NegativeInfinity, float.NegativeInfinity, float.PositiveInfinity, float.PositiveInfinity));
			return;
		}
		FJLHIECHPFD value = default;
		value.DKIGHLFECAF = NCNKMEFOGOP(MDLJCPCEJCM - KKLLNAOJDIL);
		value.HGCGPBKFAEK = NCNKMEFOGOP(MDLJCPCEJCM + KKLLNAOJDIL);
		value.IACCAELJBDL = NCNKMEFOGOP(DMDHHKAKIGL - KKLLNAOJDIL);
		value.NNEGOPEONOH = NCNKMEFOGOP(DMDHHKAKIGL + KKLLNAOJDIL);
		if ((long)(value.HGCGPBKFAEK - value.DKIGHLFECAF + 1) * (long)(value.NNEGOPEONOH - value.IACCAELJBDL + 1) > 1024)
		{
			value.OLAOMMEDBLM = true;
			DMDLPOAJLHA.Add(IHCHOJFOAAJ, value);
			BIMOJFIDBEP.Add(IHCHOJFOAAJ);
			OLBKIGPHLNK.Add(new Vector4(MDLJCPCEJCM - KKLLNAOJDIL, DMDHHKAKIGL - KKLLNAOJDIL, MDLJCPCEJCM + KKLLNAOJDIL, DMDHHKAKIGL + KKLLNAOJDIL));
			Debug.LogWarning($"[SightOccluderGrid] huge 成员 id:{IHCHOJFOAAJ} 中心:({MDLJCPCEJCM:F1},{DMDHHKAKIGL:F1}) XZ AABB 尺寸:{KKLLNAOJDIL * 2f:F1}x{KKLLNAOJDIL * 2f:F1}m 进线性表");
			return;
		}
		value.OLAOMMEDBLM = false;
		DMDLPOAJLHA.Add(IHCHOJFOAAJ, value);
		for (int i = value.DKIGHLFECAF; i <= value.HGCGPBKFAEK; i++)
		{
			for (int j = value.IACCAELJBDL; j <= value.NNEGOPEONOH; j++)
			{
				long key = BBBNMJBJKFD(i, j);
				if (!DKFIOGEGPGO.TryGetValue(key, out var value2))
				{
					value2 = ((DJGAICEJGMK.Count > 0) ? DJGAICEJGMK.Dequeue() : new List<uint>(4));
					DKFIOGEGPGO.Add(key, value2);
				}
				value2.Add(IHCHOJFOAAJ);
			}
		}
	}

	public void KOANJDHKMEL(List<uint> PLDNADKNAIA)
	{
		foreach (uint key in DMDLPOAJLHA.Keys)
		{
			PLDNADKNAIA.Add(key);
		}
	}

	public void NIJCKENBIHJ()
	{
		foreach (KeyValuePair<long, List<uint>> item in DKFIOGEGPGO)
		{
			item.Value.Clear();
			DJGAICEJGMK.Enqueue(item.Value);
		}
		DKFIOGEGPGO.Clear();
		DMDLPOAJLHA.Clear();
		BIMOJFIDBEP.Clear();
		OLBKIGPHLNK.Clear();
		CPPDGBAPPJP.Clear();
		MKLHKDOGFDO = 0;
	}

	public void PFMBPMHEMKM(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, List<uint> PLDNADKNAIA)
	{
		MKLHKDOGFDO++;
		int num = NCNKMEFOGOP(FEJNILNCPEL.x);
		int num2 = NCNKMEFOGOP(FEJNILNCPEL.z);
		int num3 = NCNKMEFOGOP(BHPNAHLMIHE.x);
		int num4 = NCNKMEFOGOP(BHPNAHLMIHE.z);
		float num5 = BHPNAHLMIHE.x - FEJNILNCPEL.x;
		float num6 = BHPNAHLMIHE.z - FEJNILNCPEL.z;
		int num7 = ((num5 > 0f) ? 1 : ((num5 < 0f) ? (-1) : 0));
		int num8 = ((num6 > 0f) ? 1 : ((num6 < 0f) ? (-1) : 0));
		float num9 = float.MaxValue;
		float num10 = float.MaxValue;
		float num11 = float.MaxValue;
		float num12 = float.MaxValue;
		if (num7 != 0)
		{
			num9 = ((float)((num7 > 0) ? (num + 1) : num) * 4f - FEJNILNCPEL.x) / num5;
			num11 = 4f / Mathf.Abs(num5);
		}
		if (num8 != 0)
		{
			num10 = ((float)((num8 > 0) ? (num2 + 1) : num2) * 4f - FEJNILNCPEL.z) / num6;
			num12 = 4f / Mathf.Abs(num6);
		}
		long num13 = Math.Abs((long)num3 - (long)num) + Math.Abs((long)num4 - (long)num2) + 2;
		int num14 = (int)((num13 < 256) ? num13 : 256);
		while (true)
		{
			OANEHFBBCDE(num, num2, PLDNADKNAIA);
			if (num == num3 && num2 == num4)
			{
				break;
			}
			num14--;
			if (num14 < 0)
			{
				OANEHFBBCDE(num3, num4, PLDNADKNAIA);
				break;
			}
			if (num9 < num10)
			{
				num += num7;
				num9 += num11;
			}
			else
			{
				num2 += num8;
				num10 += num12;
			}
		}
		float num15 = ((FEJNILNCPEL.x < BHPNAHLMIHE.x) ? FEJNILNCPEL.x : BHPNAHLMIHE.x);
		float num16 = ((FEJNILNCPEL.x < BHPNAHLMIHE.x) ? BHPNAHLMIHE.x : FEJNILNCPEL.x);
		float num17 = ((FEJNILNCPEL.z < BHPNAHLMIHE.z) ? FEJNILNCPEL.z : BHPNAHLMIHE.z);
		float num18 = ((FEJNILNCPEL.z < BHPNAHLMIHE.z) ? BHPNAHLMIHE.z : FEJNILNCPEL.z);
		for (int i = 0; i < BIMOJFIDBEP.Count; i++)
		{
			Vector4 vector = OLBKIGPHLNK.get_Item(i);
			if (!(num16 < vector.x) && !(num15 > vector.z) && !(num18 < vector.y) && !(num17 > vector.w))
			{
				PLDNADKNAIA.Add(BIMOJFIDBEP.get_Item(i));
			}
		}
	}

	private void OANEHFBBCDE(int EGCOIJFBDHL, int AMMLMJHEIJE, List<uint> PLDNADKNAIA)
	{
		if (!DKFIOGEGPGO.TryGetValue(BBBNMJBJKFD(EGCOIJFBDHL, AMMLMJHEIJE), out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			uint num = value.get_Item(i);
			if (!CPPDGBAPPJP.TryGetValue(num, out var value2) || value2 != MKLHKDOGFDO)
			{
				CPPDGBAPPJP.set_Item(num, MKLHKDOGFDO);
				PLDNADKNAIA.Add(num);
			}
		}
	}

	private static long BBBNMJBJKFD(int EGCOIJFBDHL, int AMMLMJHEIJE)
	{
		return ((long)EGCOIJFBDHL << 32) | (uint)AMMLMJHEIJE;
	}

	public bool IFJABGMAMOB(uint IHCHOJFOAAJ)
	{
		return DMDLPOAJLHA.ContainsKey(IHCHOJFOAAJ);
	}

	public void OFNPKPPBOOG(float MDLJCPCEJCM, float DMDHHKAKIGL, float KKLLNAOJDIL, List<long> PLDNADKNAIA)
	{
		int num = NCNKMEFOGOP(MDLJCPCEJCM - KKLLNAOJDIL);
		int num2 = NCNKMEFOGOP(MDLJCPCEJCM + KKLLNAOJDIL);
		int num3 = NCNKMEFOGOP(DMDHHKAKIGL - KKLLNAOJDIL);
		int num4 = NCNKMEFOGOP(DMDHHKAKIGL + KKLLNAOJDIL);
		for (int i = num; i <= num2; i++)
		{
			for (int j = num3; j <= num4; j++)
			{
				long num5 = BBBNMJBJKFD(i, j);
				if (DKFIOGEGPGO.ContainsKey(num5))
				{
					PLDNADKNAIA.Add(num5);
				}
			}
		}
	}

	public void BPHECINOEEH(uint IHCHOJFOAAJ)
	{
		if (!DMDLPOAJLHA.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return;
		}
		DMDLPOAJLHA.Remove(IHCHOJFOAAJ);
		CPPDGBAPPJP.Remove(IHCHOJFOAAJ);
		if (value.OLAOMMEDBLM)
		{
			int num = BIMOJFIDBEP.IndexOf(IHCHOJFOAAJ);
			if (num >= 0)
			{
				BIMOJFIDBEP.RemoveAt(num);
				OLBKIGPHLNK.RemoveAt(num);
			}
			return;
		}
		for (int i = value.DKIGHLFECAF; i <= value.HGCGPBKFAEK; i++)
		{
			for (int j = value.IACCAELJBDL; j <= value.NNEGOPEONOH; j++)
			{
				long key = BBBNMJBJKFD(i, j);
				if (DKFIOGEGPGO.TryGetValue(key, out var value2))
				{
					value2.Remove(IHCHOJFOAAJ);
					if (value2.Count == 0)
					{
						DKFIOGEGPGO.Remove(key);
						DJGAICEJGMK.Enqueue(value2);
					}
				}
			}
		}
	}
}
