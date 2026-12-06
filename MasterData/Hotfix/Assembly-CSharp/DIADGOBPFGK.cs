using System;
using System.Collections.Generic;
using GF.DarKov;
using UnityEngine;

public sealed class DIADGOBPFGK : LEPKCPEDLNM
{
	public static bool JHPBPHNNDNB = true;

	private ColliderExportData NEEBPPIPBBP;

	private bool PCBCEFHGBFC;

	private float[] EBBIJNHGJIJ;

	private float[] DDKFEDPINLG;

	private float[] EGGAGJKJKLC;

	private ExportBoxData[] CBKNDPABOKH;

	private int MHOEADDDLBN;

	private readonly Dictionary<long, long> EBLNGOGNECM = new Dictionary<long, long>();

	private int[] JNHCJEHHNJJ;

	private float PLLOJFGHDDM;

	private float KALFIHJAHNP;

	private float MDCPDLKEGKO;

	private float HNMEDNOAEGM;

	private int OBCBEFPIDOK;

	private int FCBDDLJLIIF;

	private int NGLLEBGLFPL;

	private readonly HashSet<int> JJMGGAEFGMK = new HashSet<int>();

	private readonly HashSet<int> HLEFGOAHCJF = new HashSet<int>();

	private readonly List<int> AOKAJMAHDLM = new List<int>();

	private readonly List<int> BHBFNLPFNPJ = new List<int>();

	private readonly Dictionary<int, uint> JMCIKINDHAK = new Dictionary<int, uint>();

	private Func<Vector3> HGKHKLPBACJ;

	private float BOBGPDLPMKD;

	private float HGOHHGNIPOH;

	private float BHCMNKNBNBP;

	private bool JFDFKCPILID = true;

	private const float KALAMIJALMK = 2f;

	private const float AGGFNNLKIDP = 4f;

	private float EANLFAIMJEC = 60f;

	private float POCDPAGAMFH;

	public bool HKIAHPPIIPP => PCBCEFHGBFC;

	public float MNLDMHBPNNP => EANLFAIMJEC;

	public int GNEKBELJDNP => JJMGGAEFGMK.Count;

	public int AHFBOPDKEPG => MHOEADDDLBN;

	public event Action<ExportBoxData> ENELJKFFPCF;

	public event Action<ExportBoxData> PJIGDEOIDHM;

	private static long BBBNMJBJKFD(int MDLJCPCEJCM, int JNMGEKPDOCF, int DMDHHKAKIGL)
	{
		return (long)((ulong)((long)MDLJCPCEJCM << 42) | ((ulong)(uint)(JNMGEKPDOCF & 0x1FFFFF) << 21) | (uint)(DMDHHKAKIGL & 0x1FFFFF));
	}

	public void FDKPMILCMFG(Func<Vector3> KAHJNDHCJBE)
	{
		HGKHKLPBACJ = KAHJNDHCJBE;
	}

	private void GJCHNJGMHJD(int MKIOJFEGEHK)
	{
		if (JHPBPHNNDNB)
		{
			GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
			if (gBKHGKCNLLH != null && JMCIKINDHAK.TryGetValue(MKIOJFEGEHK, out var value))
			{
				gBKHGKCNLLH.GGNIPKNAHKJ(value, 4u);
			}
		}
	}

	private void PHGGCDNLDEH(ColliderExportData DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.objects == null || DMLAAAJAFLL.objects.Length == 0)
		{
			JNHCJEHHNJJ = Array.Empty<int>();
			return;
		}
		Dictionary<long, List<int>> dictionary = new Dictionary<long, List<int>>();
		for (int i = 0; i < DMLAAAJAFLL.objects.Length; i++)
		{
			ExportObjectData exportObjectData = DMLAAAJAFLL.objects[i];
			long key = BBBNMJBJKFD(exportObjectData.cellX, exportObjectData.cellY, exportObjectData.cellZ);
			if (!dictionary.TryGetValue(key, out var value))
			{
				value = new List<int>();
				dictionary.set_Item(key, value);
			}
			value.Add(i);
		}
		JNHCJEHHNJJ = new int[DMLAAAJAFLL.objects.Length];
		int num = 0;
		foreach (KeyValuePair<long, List<int>> item in dictionary)
		{
			List<int> value2 = item.Value;
			long value3 = ((long)num << 32) | (uint)value2.Count;
			EBLNGOGNECM.set_Item(item.Key, value3);
			for (int j = 0; j < value2.Count; j++)
			{
				JNHCJEHHNJJ[num++] = value2.get_Item(j);
			}
		}
	}

	public DIADGOBPFGK()
	{
	}

	public void IDPNLNHIJEK(List<ExportBoxData> JNPKKNPHAOK)
	{
		JNPKKNPHAOK.Clear();
		foreach (int item in JJMGGAEFGMK)
		{
			if ((uint)item < (uint)MHOEADDDLBN)
			{
				JNPKKNPHAOK.Add(CBKNDPABOKH[item]);
			}
		}
	}

	public void OKLKJLAPMGP()
	{
		if (!PCBCEFHGBFC || NEEBPPIPBBP == null || HGKHKLPBACJ == null)
		{
			return;
		}
		Vector3 vector = HGKHKLPBACJ();
		float x = vector.x;
		float y = vector.y;
		float z = vector.z;
		if (!JFDFKCPILID)
		{
			float num = x - BOBGPDLPMKD;
			float num2 = y - HGOHHGNIPOH;
			float num3 = z - BHCMNKNBNBP;
			if (num * num + num2 * num2 + num3 * num3 < 4f)
			{
				return;
			}
		}
		BOBGPDLPMKD = x;
		HGOHHGNIPOH = y;
		BHCMNKNBNBP = z;
		JFDFKCPILID = false;
		float num4 = EANLFAIMJEC + 2f;
		float num5 = num4 * num4;
		float num6 = EANLFAIMJEC + 4f;
		float num7 = num6 * num6;
		float hNMEDNOAEGM = HNMEDNOAEGM;
		int num8 = CHFJFDPPDAG((x - num6 - PLLOJFGHDDM) * hNMEDNOAEGM);
		int num9 = CHFJFDPPDAG((x + num6 - PLLOJFGHDDM) * hNMEDNOAEGM);
		int num10 = CHFJFDPPDAG((y - num6 - KALFIHJAHNP) * hNMEDNOAEGM);
		int num11 = CHFJFDPPDAG((y + num6 - KALFIHJAHNP) * hNMEDNOAEGM);
		int num12 = CHFJFDPPDAG((z - num6 - MDCPDLKEGKO) * hNMEDNOAEGM);
		int num13 = CHFJFDPPDAG((z + num6 - MDCPDLKEGKO) * hNMEDNOAEGM);
		if (num8 < 0)
		{
			num8 = 0;
		}
		if (num9 >= OBCBEFPIDOK)
		{
			num9 = OBCBEFPIDOK - 1;
		}
		if (num10 < 0)
		{
			num10 = 0;
		}
		if (num11 >= FCBDDLJLIIF)
		{
			num11 = FCBDDLJLIIF - 1;
		}
		if (num12 < 0)
		{
			num12 = 0;
		}
		if (num13 >= NGLLEBGLFPL)
		{
			num13 = NGLLEBGLFPL - 1;
		}
		HLEFGOAHCJF.Clear();
		ExportObjectData[] objects = NEEBPPIPBBP.objects;
		float[] eBBIJNHGJIJ = EBBIJNHGJIJ;
		float[] eGGAGJKJKLC = EGGAGJKJKLC;
		for (int i = num8; i <= num9; i++)
		{
			for (int j = num10; j <= num11; j++)
			{
				for (int k = num12; k <= num13; k++)
				{
					long key = BBBNMJBJKFD(i, j, k);
					if (!EBLNGOGNECM.TryGetValue(key, out var value))
					{
						continue;
					}
					int num14 = (int)(value >> 32);
					int num15 = (int)(value & 0xFFFFFFFFu);
					int l = num14;
					for (int num16 = num14 + num15; l < num16; l++)
					{
						int num17 = JNHCJEHHNJJ[l];
						if ((uint)num17 >= (uint)objects.Length)
						{
							continue;
						}
						ExportBoxData[] boxes = objects[num17].boxes;
						if (boxes == null)
						{
							continue;
						}
						for (int m = 0; m < boxes.Length; m++)
						{
							int id = boxes[m].id;
							if ((uint)id < (uint)MHOEADDDLBN)
							{
								float num18 = eBBIJNHGJIJ[id] - x;
								float num19 = eGGAGJKJKLC[id] - z;
								float num20 = num18 * num18 + num19 * num19;
								if (num20 <= num5 || (num20 <= num7 && JJMGGAEFGMK.Contains(id)))
								{
									HLEFGOAHCJF.Add(id);
								}
							}
						}
					}
				}
			}
		}
		AOKAJMAHDLM.Clear();
		BHBFNLPFNPJ.Clear();
		foreach (int item in HLEFGOAHCJF)
		{
			if (!JJMGGAEFGMK.Contains(item))
			{
				AOKAJMAHDLM.Add(item);
			}
		}
		foreach (int item2 in JJMGGAEFGMK)
		{
			if (!HLEFGOAHCJF.Contains(item2))
			{
				BHBFNLPFNPJ.Add(item2);
			}
		}
		if (AOKAJMAHDLM.Count == 0 && BHBFNLPFNPJ.Count == 0)
		{
			return;
		}
		for (int n = 0; n < BHBFNLPFNPJ.Count; n++)
		{
			int num21 = BHBFNLPFNPJ.get_Item(n);
			JJMGGAEFGMK.Remove(num21);
			GJCHNJGMHJD(num21);
			if ((uint)num21 < (uint)MHOEADDDLBN)
			{
				PJIGDEOIDHM?.Invoke(CBKNDPABOKH[num21]);
			}
		}
		for (int num22 = 0; num22 < AOKAJMAHDLM.Count; num22++)
		{
			int num23 = AOKAJMAHDLM.get_Item(num22);
			JJMGGAEFGMK.Add(num23);
			if ((uint)num23 < (uint)MHOEADDDLBN)
			{
				PDIODDNMPGO(num23, ref CBKNDPABOKH[num23]);
				ENELJKFFPCF?.Invoke(CBKNDPABOKH[num23]);
			}
		}
	}

	public void NIJCKENBIHJ()
	{
		foreach (int item in JJMGGAEFGMK)
		{
			GJCHNJGMHJD(item);
			if (CBKNDPABOKH != null && (uint)item < (uint)MHOEADDDLBN)
			{
				PJIGDEOIDHM?.Invoke(CBKNDPABOKH[item]);
			}
		}
		JJMGGAEFGMK.Clear();
		HLEFGOAHCJF.Clear();
		AOKAJMAHDLM.Clear();
		BHBFNLPFNPJ.Clear();
		EBLNGOGNECM.Clear();
		JNHCJEHHNJJ = null;
		EBBIJNHGJIJ = null;
		DDKFEDPINLG = null;
		EGGAGJKJKLC = null;
		CBKNDPABOKH = null;
		MHOEADDDLBN = 0;
		NEEBPPIPBBP = null;
		PCBCEFHGBFC = false;
		JFDFKCPILID = true;
	}

	public bool MBDHLEONMFG(int MKIOJFEGEHK)
	{
		return JJMGGAEFGMK.Contains(MKIOJFEGEHK);
	}

	public void HCNACLAIJAB(ColliderExportData DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			Debug.LogError("[ColliderManager] Load failed: data is null.");
			return;
		}
		NIJCKENBIHJ();
		NEEBPPIPBBP = DMLAAAJAFLL;
		float[] originOffset = DMLAAAJAFLL.originOffset;
		PLLOJFGHDDM = originOffset[0];
		KALFIHJAHNP = originOffset[1];
		MDCPDLKEGKO = originOffset[2];
		float num = ((DMLAAAJAFLL.cellSize > 1f) ? DMLAAAJAFLL.cellSize : 1f);
		HNMEDNOAEGM = 1f / num;
		OBCBEFPIDOK = DMLAAAJAFLL.cellCountX;
		FCBDDLJLIIF = DMLAAAJAFLL.cellCountY;
		NGLLEBGLFPL = DMLAAAJAFLL.cellCountZ;
		MHOEADDDLBN = DMLAAAJAFLL.totalBoxCount;
		EBBIJNHGJIJ = new float[MHOEADDDLBN];
		DDKFEDPINLG = new float[MHOEADDDLBN];
		EGGAGJKJKLC = new float[MHOEADDDLBN];
		CBKNDPABOKH = new ExportBoxData[MHOEADDDLBN];
		if (DMLAAAJAFLL.objects != null)
		{
			for (int i = 0; i < DMLAAAJAFLL.objects.Length; i++)
			{
				ExportObjectData exportObjectData = DMLAAAJAFLL.objects[i];
				if (exportObjectData.boxes == null)
				{
					continue;
				}
				for (int j = 0; j < exportObjectData.boxes.Length; j++)
				{
					ExportBoxData exportBoxData = exportObjectData.boxes[j];
					int id = exportBoxData.id;
					if ((uint)id < (uint)MHOEADDDLBN)
					{
						EBBIJNHGJIJ[id] = exportBoxData.d[0];
						DDKFEDPINLG[id] = exportBoxData.d[1];
						EGGAGJKJKLC[id] = exportBoxData.d[2];
						CBKNDPABOKH[id] = exportBoxData;
					}
				}
			}
		}
		PHGGCDNLDEH(DMLAAAJAFLL);
		POCDPAGAMFH = EANLFAIMJEC * EANLFAIMJEC;
		JFDFKCPILID = true;
		PCBCEFHGBFC = true;
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Scene))
		{
			Debug.Log($"[ColliderManager] Loaded: {MHOEADDDLBN} boxes, " + $"{DMLAAAJAFLL.totalObjectCount} objects, " + $"{EBLNGOGNECM.Count} cells. " + $"Activation radius = {EANLFAIMJEC}m");
		}
	}

	private void PDIODDNMPGO(int MKIOJFEGEHK, ref ExportBoxData IIHMHEMIEPJ)
	{
		if (!JHPBPHNNDNB)
		{
			return;
		}
		GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
		if (gBKHGKCNLLH != null)
		{
			if (!JMCIKINDHAK.TryGetValue(MKIOJFEGEHK, out var value))
			{
				GBKHGKCNLLH.DDMOFGMNPKJ dDMOFGMNPKJ = new GBKHGKCNLLH.DDMOFGMNPKJ();
				dDMOFGMNPKJ.HCGOICAFHMJ = new GBKHGKCNLLH.ICBOBKCDFBF[1]
				{
					new GBKHGKCNLLH.ICBOBKCDFBF()
				};
				dDMOFGMNPKJ.HCGOICAFHMJ[0].NLCEOGLCJCH = JJHIGFGHGMP.Cube;
				dDMOFGMNPKJ.HCGOICAFHMJ[0].OCIPEFDNGOB = IIHMHEMIEPJ.Size;
				dDMOFGMNPKJ.IILIILDOLFG = true;
				dDMOFGMNPKJ.IEDCOHHHLFK = (uint)IIHMHEMIEPJ.surfaceType;
				dDMOFGMNPKJ.BMPKMJAHGJB = IIHMHEMIEPJ.Position;
				dDMOFGMNPKJ.MBBACMGANGM = IIHMHEMIEPJ.Rotation;
				dDMOFGMNPKJ.AJDDJIHICGJ = true;
				dDMOFGMNPKJ.KEKGDAEMPKO = IAJKGPBALMF.Static;
				value = gBKHGKCNLLH.HAPGGBKAPNI(dDMOFGMNPKJ);
				JMCIKINDHAK.Add(MKIOJFEGEHK, value);
			}
			gBKHGKCNLLH.CHEOANDAGAM(value, 4u);
		}
	}

	public DIADGOBPFGK(Func<Vector3> AIPMINJOONN)
	{
		HGKHKLPBACJ = AIPMINJOONN;
	}

	public void NMCIOCDOHJC(float KKLLNAOJDIL)
	{
		EANLFAIMJEC = ((KKLLNAOJDIL > 1f) ? KKLLNAOJDIL : 1f);
		POCDPAGAMFH = EANLFAIMJEC * EANLFAIMJEC;
		JFDFKCPILID = true;
	}

	private static int CHFJFDPPDAG(float NECKPKCEBJM)
	{
		int num = (int)NECKPKCEBJM;
		if (!(NECKPKCEBJM < (float)num))
		{
			return num;
		}
		return num - 1;
	}
}
