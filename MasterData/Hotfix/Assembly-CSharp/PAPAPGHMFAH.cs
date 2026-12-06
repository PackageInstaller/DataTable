using System.Collections.Generic;
using UnityEngine;

public class PAPAPGHMFAH : JJLHGCCHEDD, PNOFBKEHHPJ
{
	private struct DGIPEFGPPOH
	{
		public uint DECAHODEMEC;

		public Vector3 ADFJIOPPCGK;

		public Vector3 HAONHFGLJBK;

		public float JAMIDGHLGJM;
	}

	private sealed class HJMNMNHHHFB
	{
		public ulong MFKELOGAEBK;

		public int OCNCJAOJOKJ;

		public readonly CKECOGCMCLF BIMEIOHEKCE = new CKECOGCMCLF();

		public readonly List<Vector3> AHJGMLJPDKI = new List<Vector3>(16);

		public readonly List<DGIPEFGPPOH> DBCOMAOLBOO = new List<DGIPEFGPPOH>(4);

		public int LAFGIGMAAPH;

		public Vector3 BMPKMJAHGJB;

		public float JAMIDGHLGJM;

		public float KLLIGMINCFE;

		public float BIHLAPJDMIH;

		public bool BBOLBCGGAHP;

		public uint EOFADLKGBBM;

		public int IJJOPDLLKDO;
	}

	private const float NMLECBBINED = 1.5f;

	private const int LNAFNMCKBMN = 4;

	private const int KMLOLHKKGLL = 3;

	private const int CDOFPALFKEE = 400;

	private const float NGIPNEAMAHJ = 0.05f;

	private const ulong DDDCHMCNNGH = 4294967296uL;

	private const int ODDDHFMDOPN = 1;

	private const float IKKKLDMJHNE = 2f;

	public static bool DHGEHCGELIJ;

	private readonly Dictionary<ulong, HJMNMNHHHFB> LINAPBDHHOI = new Dictionary<ulong, HJMNMNHHHFB>();

	private readonly Dictionary<uint, ulong> IELMJBAKOEH = new Dictionary<uint, ulong>();

	private readonly Queue<(ulong key, int token)> NLPFHNLNHFD = new Queue<(ulong, int)>();

	private readonly Stack<HJMNMNHHHFB> AINHOBAANHB = new Stack<HJMNMNHHHFB>();

	private static List<Vector3> EFLCBJAONOF = new List<Vector3>(16);

	private float BGCLGAEJFCJ;

	private int CFLPEOANMOM;

	private static bool CGGDHAAGOGC(JCKMLKBLMDJ JKLAMMCFAPA)
	{
		if (JKLAMMCFAPA.LPKNPCOLKDJ != null)
		{
			return JKLAMMCFAPA.LPKNPCOLKDJ.Count > 0;
		}
		return false;
	}

	private static LPIDFFJBKED GAHGJMHCFDP()
	{
		return PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>()?.BBFLBABAMJG;
	}

	public override void PAKCEIGMFDA()
	{
	}

	public override void LPGHBBNLIFA()
	{
		LINAPBDHHOI.Clear();
		IELMJBAKOEH.Clear();
		NLPFHNLNHFD.Clear();
		BGCLGAEJFCJ = 0f;
		CFLPEOANMOM = 0;
		PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>()?.HGMMMCHFDHF(this);
	}

	private static void CLOODKOFHIC(HJMNMNHHHFB AKOPIEPIMGE, in DEADNLFFIOM DCNCKLOKFJM)
	{
		JCKMLKBLMDJ jCKMLKBLMDJ = (JCKMLKBLMDJ)DCNCKLOKFJM.MBJEKCKOAJM;
		if (!CGGDHAAGOGC(jCKMLKBLMDJ))
		{
			return;
		}
		int num = ((AKOPIEPIMGE.EOFADLKGBBM == 0 || jCKMLKBLMDJ.CAPFJNDIMAF != AKOPIEPIMGE.EOFADLKGBBM) ? 1 : 2);
		if (num > AKOPIEPIMGE.IJJOPDLLKDO)
		{
			AKOPIEPIMGE.BIMEIOHEKCE.PKBKGFGNFBL(jCKMLKBLMDJ.LPKNPCOLKDJ, jCKMLKBLMDJ.FMEDOOBLOFB, jCKMLKBLMDJ.IJDOCFBBHPN);
			if (DCNCKLOKFJM.HALMAHLOBFA != 0)
			{
				AKOPIEPIMGE.BIMEIOHEKCE.MACADBIKMJH(DCNCKLOKFJM.HALMAHLOBFA);
			}
			AKOPIEPIMGE.IJJOPDLLKDO = num;
			AKOPIEPIMGE.AHJGMLJPDKI.Clear();
			AKOPIEPIMGE.BBOLBCGGAHP = false;
			if (DHGEHCGELIJ)
			{
				_ = AKOPIEPIMGE.MFKELOGAEBK;
				_ = 4294967296L;
			}
		}
	}

	private static bool IIMCIOGAHNI(HJMNMNHHHFB AKOPIEPIMGE, out bool JGKEFACBDKF)
	{
		JGKEFACBDKF = false;
		if (!AKOPIEPIMGE.BIMEIOHEKCE.PJIEKMIFKHM(out var MNGAKMELDDN))
		{
			JGKEFACBDKF = true;
			return false;
		}
		EFLCBJAONOF.Clear();
		if (!EMKDCEAOPID.AMMHOPNKIPG(AKOPIEPIMGE.BMPKMJAHGJB, MNGAKMELDDN, 1, ref EFLCBJAONOF) || EFLCBJAONOF.Count == 0)
		{
			return false;
		}
		AKOPIEPIMGE.AHJGMLJPDKI.Clear();
		AKOPIEPIMGE.AHJGMLJPDKI.AddRange(EFLCBJAONOF);
		AKOPIEPIMGE.LAFGIGMAAPH = 0;
		AKOPIEPIMGE.BBOLBCGGAHP = true;
		return true;
	}

	private static float HCGHDFNLPNH(in DEADNLFFIOM DCNCKLOKFJM)
	{
		int num = 400;
		if (DCNCKLOKFJM.GGIPJPMBKJM != null && DCNCKLOKFJM.GGIPJPMBKJM.TryGetValue(5007, out var value) && value > 0)
		{
			num = value;
		}
		return (float)num * 0.01f;
	}

	private void JEAHFGEDAJM(HJMNMNHHHFB AKOPIEPIMGE)
	{
		AKOPIEPIMGE.AHJGMLJPDKI.Clear();
		AKOPIEPIMGE.DBCOMAOLBOO.Clear();
		AKOPIEPIMGE.BBOLBCGGAHP = false;
		AINHOBAANHB.Push(AKOPIEPIMGE);
	}

	public void FGGAEJDIODO(uint BELEJMIPJMO)
	{
		LPIDFFJBKED lPIDFFJBKED = GAHGJMHCFDP();
		if (lPIDFFJBKED == null || IELMJBAKOEH.ContainsKey(BELEJMIPJMO) || !lPIDFFJBKED.AMAABGFEOPB(BELEJMIPJMO, out var DCNCKLOKFJM) || !PDJOLOOAGIH(in DCNCKLOKFJM))
		{
			return;
		}
		JCKMLKBLMDJ jCKMLKBLMDJ = (JCKMLKBLMDJ)DCNCKLOKFJM.MBJEKCKOAJM;
		ILJHDKHNLJC jNMLMFHIDBM = jCKMLKBLMDJ.JNMLMFHIDBM;
		bool flag = jNMLMFHIDBM?.FABFCJJJIHG ?? false;
		if (flag || CGGDHAAGOGC(jCKMLKBLMDJ))
		{
			ulong num = (flag ? (0x100000000uL | (ulong)jCKMLKBLMDJ.NIGNAOPNOIE) : BELEJMIPJMO);
			if (!LINAPBDHHOI.TryGetValue(num, out var value))
			{
				uint bGKLLEAPNOK = ((flag && jNMLMFHIDBM.MGOPCNGBLJH.Count > 0) ? jNMLMFHIDBM.MGOPCNGBLJH[0] : 0u);
				value = LDLCLODAHFI(in DCNCKLOKFJM, num, bGKLLEAPNOK);
				LINAPBDHHOI.Add(num, value);
				value.KLLIGMINCFE = BGCLGAEJFCJ + 1.5f;
				value.BIHLAPJDMIH = BGCLGAEJFCJ;
				NLPFHNLNHFD.Enqueue((num, value.OCNCJAOJOKJ));
			}
			FHBCJJDONJI(value, in DCNCKLOKFJM);
			IELMJBAKOEH.Add(BELEJMIPJMO, num);
		}
	}

	public void OGFPJBNCIJC(Color HFEOMJHBPAO, Color FIMJCPJFDBP, bool HAKNJGLEMCM, float NCPCBJJDEPK)
	{
		if (LINAPBDHHOI.Count == 0)
		{
			return;
		}
		Color color = Gizmos.color;
		foreach (KeyValuePair<ulong, HJMNMNHHHFB> item in LINAPBDHHOI)
		{
			HJMNMNHHHFB value = item.Value;
			Gizmos.color = HFEOMJHBPAO;
			Gizmos.DrawSphere(value.BMPKMJAHGJB + Vector3.up * 0.2f, 0.35f);
			for (int i = 0; i < value.DBCOMAOLBOO.Count; i++)
			{
				Vector3 hAONHFGLJBK = value.DBCOMAOLBOO.get_Item(i).HAONHFGLJBK;
				Gizmos.DrawSphere(hAONHFGLJBK + Vector3.up * 0.2f, 0.2f);
				Gizmos.DrawLine(hAONHFGLJBK + Vector3.up * 0.1f, value.BMPKMJAHGJB + Vector3.up * 0.1f);
			}
			if (value.BBOLBCGGAHP)
			{
				Gizmos.color = FIMJCPJFDBP;
				Vector3 vector = value.BMPKMJAHGJB;
				for (int j = value.LAFGIGMAAPH; j < value.AHJGMLJPDKI.Count; j++)
				{
					Gizmos.DrawLine(vector + Vector3.up * 0.1f, value.AHJGMLJPDKI.get_Item(j) + Vector3.up * 0.1f);
					vector = value.AHJGMLJPDKI.get_Item(j);
				}
			}
		}
		Gizmos.color = color;
	}

	private static void FHBCJJDONJI(HJMNMNHHHFB AKOPIEPIMGE, in DEADNLFFIOM DCNCKLOKFJM)
	{
		DGIPEFGPPOH item = new DGIPEFGPPOH
		{
			DECAHODEMEC = DCNCKLOKFJM.DECAHODEMEC,
			ADFJIOPPCGK = DCNCKLOKFJM.MICOJKOEJPG - AKOPIEPIMGE.BMPKMJAHGJB,
			HAONHFGLJBK = DCNCKLOKFJM.MICOJKOEJPG,
			JAMIDGHLGJM = HCGHDFNLPNH(in DCNCKLOKFJM)
		};
		AKOPIEPIMGE.DBCOMAOLBOO.Add(item);
		AKOPIEPIMGE.JAMIDGHLGJM = ((AKOPIEPIMGE.JAMIDGHLGJM <= 0f) ? item.JAMIDGHLGJM : Mathf.Min(AKOPIEPIMGE.JAMIDGHLGJM, item.JAMIDGHLGJM));
		if (DHGEHCGELIJ)
		{
			_ = AKOPIEPIMGE.MFKELOGAEBK;
			_ = 4294967296L;
		}
		CLOODKOFHIC(AKOPIEPIMGE, in DCNCKLOKFJM);
	}

	private static bool PODDAMEMFKO(HJMNMNHHHFB AKOPIEPIMGE, uint BELEJMIPJMO, out DGIPEFGPPOH DIAJGPNDGOE)
	{
		for (int i = 0; i < AKOPIEPIMGE.DBCOMAOLBOO.Count; i++)
		{
			if (AKOPIEPIMGE.DBCOMAOLBOO.get_Item(i).DECAHODEMEC == BELEJMIPJMO)
			{
				DIAJGPNDGOE = AKOPIEPIMGE.DBCOMAOLBOO.get_Item(i);
				AKOPIEPIMGE.DBCOMAOLBOO.RemoveAt(i);
				PPBANIHPJNI(AKOPIEPIMGE);
				return true;
			}
		}
		DIAJGPNDGOE = default;
		return false;
	}

	public override void GCOIBHGFMOC()
	{
		LINAPBDHHOI.Clear();
		IELMJBAKOEH.Clear();
		NLPFHNLNHFD.Clear();
		AINHOBAANHB.Clear();
	}

	public override void ANFGKNDPANM(float PHLIBECGKMO)
	{
		BGCLGAEJFCJ += PHLIBECGKMO;
		if (NLPFHNLNHFD.Count == 0)
		{
			return;
		}
		LPIDFFJBKED lPIDFFJBKED = GAHGJMHCFDP();
		if (lPIDFFJBKED == null)
		{
			return;
		}
		int num = 0;
		while (num < 4 && NLPFHNLNHFD.Count > 0)
		{
			(ulong, int) tuple = NLPFHNLNHFD.Peek();
			if (!LINAPBDHHOI.TryGetValue(tuple.Item1, out var value) || value.OCNCJAOJOKJ != tuple.Item2)
			{
				NLPFHNLNHFD.Dequeue();
				continue;
			}
			if (!(BGCLGAEJFCJ < value.KLLIGMINCFE))
			{
				NLPFHNLNHFD.Dequeue();
				num++;
				if (DINJHFDGOJI(value, lPIDFFJBKED))
				{
					value.KLLIGMINCFE = BGCLGAEJFCJ + 1.5f;
					NLPFHNLNHFD.Enqueue((value.MFKELOGAEBK, value.OCNCJAOJOKJ));
				}
				continue;
			}
			break;
		}
	}

	private bool DINJHFDGOJI(HJMNMNHHHFB AKOPIEPIMGE, LPIDFFJBKED AOEIKJKPOFL)
	{
		bool nABGHGIBNJN = AKOPIEPIMGE.MFKELOGAEBK >= 4294967296L;
		bool flag = false;
		for (int num = AKOPIEPIMGE.DBCOMAOLBOO.Count - 1; num >= 0; num--)
		{
			if (!AOEIKJKPOFL.AMAABGFEOPB(AKOPIEPIMGE.DBCOMAOLBOO.get_Item(num).DECAHODEMEC, out var HLABJKKJEDK) || !MBMCNJKKEJE(in HLABJKKJEDK, nABGHGIBNJN))
			{
				if (DHGEHCGELIJ)
				{
					_ = AKOPIEPIMGE.MFKELOGAEBK;
					_ = 4294967296L;
				}
				IELMJBAKOEH.Remove(AKOPIEPIMGE.DBCOMAOLBOO.get_Item(num).DECAHODEMEC);
				AKOPIEPIMGE.DBCOMAOLBOO.RemoveAt(num);
				flag = true;
			}
		}
		if (AKOPIEPIMGE.DBCOMAOLBOO.Count == 0)
		{
			LINAPBDHHOI.Remove(AKOPIEPIMGE.MFKELOGAEBK);
			JEAHFGEDAJM(AKOPIEPIMGE);
			return false;
		}
		if (flag)
		{
			PPBANIHPJNI(AKOPIEPIMGE);
		}
		Vector3 AOAIDJBOEHA;
		for (int i = 0; i < AKOPIEPIMGE.DBCOMAOLBOO.Count; i++)
		{
			DGIPEFGPPOH value = AKOPIEPIMGE.DBCOMAOLBOO.get_Item(i);
			if (!AOEIKJKPOFL.AMAABGFEOPB(value.DECAHODEMEC, out var HLABJKKJEDK2))
			{
				continue;
			}
			AOAIDJBOEHA = HLABJKKJEDK2.MICOJKOEJPG - value.HAONHFGLJBK;
			if (!(AOAIDJBOEHA.sqrMagnitude <= 0.0025000002f))
			{
				if (i == 0)
				{
					AKOPIEPIMGE.BMPKMJAHGJB += HLABJKKJEDK2.MICOJKOEJPG - (AKOPIEPIMGE.BMPKMJAHGJB + value.ADFJIOPPCGK);
					AKOPIEPIMGE.AHJGMLJPDKI.Clear();
					AKOPIEPIMGE.BBOLBCGGAHP = false;
				}
				else
				{
					value.ADFJIOPPCGK = HLABJKKJEDK2.MICOJKOEJPG - AKOPIEPIMGE.BMPKMJAHGJB;
				}
				value.HAONHFGLJBK = HLABJKKJEDK2.MICOJKOEJPG;
				AKOPIEPIMGE.DBCOMAOLBOO.set_Item(i, value);
				if (DHGEHCGELIJ)
				{
					_ = AKOPIEPIMGE.MFKELOGAEBK;
					_ = 4294967296L;
				}
			}
		}
		float num2 = BGCLGAEJFCJ - AKOPIEPIMGE.BIHLAPJDMIH;
		AKOPIEPIMGE.BIHLAPJDMIH = BGCLGAEJFCJ;
		if (num2 <= 0f)
		{
			return true;
		}
		if (AKOPIEPIMGE.IJJOPDLLKDO == 0)
		{
			return true;
		}
		int num3 = 0;
		if (!AKOPIEPIMGE.BBOLBCGGAHP)
		{
			if (!IIMCIOGAHNI(AKOPIEPIMGE, out var JGKEFACBDKF))
			{
				if (JGKEFACBDKF)
				{
					CJLIFECGECE(AKOPIEPIMGE);
					return false;
				}
				return true;
			}
			num3++;
		}
		float num4 = AKOPIEPIMGE.JAMIDGHLGJM * num2;
		bool flag2 = false;
		while (num4 > 0f)
		{
			if (AKOPIEPIMGE.LAFGIGMAAPH >= AKOPIEPIMGE.AHJGMLJPDKI.Count)
			{
				AKOPIEPIMGE.BBOLBCGGAHP = false;
				if (num3 >= 3 || !IIMCIOGAHNI(AKOPIEPIMGE, out var _))
				{
					break;
				}
				num3++;
				continue;
			}
			Vector3 vector = AKOPIEPIMGE.AHJGMLJPDKI.get_Item(AKOPIEPIMGE.LAFGIGMAAPH);
			Vector3 vector2 = vector - AKOPIEPIMGE.BMPKMJAHGJB;
			float magnitude = vector2.magnitude;
			if (magnitude <= num4)
			{
				AKOPIEPIMGE.BMPKMJAHGJB = vector;
				AKOPIEPIMGE.LAFGIGMAAPH++;
				num4 -= magnitude;
				flag2 = true;
			}
			else
			{
				AKOPIEPIMGE.BMPKMJAHGJB += vector2 * (num4 / magnitude);
				num4 = 0f;
				flag2 = true;
			}
		}
		if (flag2)
		{
			int hALMAHLOBFA = AKOPIEPIMGE.BIMEIOHEKCE.DEIOEKOIKCJ();
			bool flag3 = false;
			Quaternion oLILFLGEDOJ = Quaternion.identity;
			if (AKOPIEPIMGE.LAFGIGMAAPH < AKOPIEPIMGE.AHJGMLJPDKI.Count)
			{
				Vector3 forward = AKOPIEPIMGE.AHJGMLJPDKI.get_Item(AKOPIEPIMGE.LAFGIGMAAPH) - AKOPIEPIMGE.BMPKMJAHGJB;
				forward.y = 0f;
				if (forward.sqrMagnitude > 0.0001f)
				{
					oLILFLGEDOJ = Quaternion.LookRotation(forward);
					flag3 = true;
				}
			}
			for (int j = 0; j < AKOPIEPIMGE.DBCOMAOLBOO.Count; j++)
			{
				DGIPEFGPPOH value2 = AKOPIEPIMGE.DBCOMAOLBOO.get_Item(j);
				if (!AOEIKJKPOFL.AMAABGFEOPB(value2.DECAHODEMEC, out var HLABJKKJEDK3))
				{
					continue;
				}
				Vector3 vector3 = AKOPIEPIMGE.BMPKMJAHGJB + value2.ADFJIOPPCGK;
				if (value2.ADFJIOPPCGK.sqrMagnitude > 1E-06f)
				{
					if (EMKDCEAOPID.IMHBIDPMKNF(AKOPIEPIMGE.BMPKMJAHGJB, vector3, out var KDOGBLGEPFJ, out AOAIDJBOEHA, 1))
					{
						vector3 = KDOGBLGEPFJ;
					}
					if (EMKDCEAOPID.FMGGODHBDBA(vector3, out var DPPELIBFEDH, 2f, 1))
					{
						AOAIDJBOEHA = DPPELIBFEDH - vector3;
						if (AOAIDJBOEHA.sqrMagnitude <= 4f)
						{
							vector3 = DPPELIBFEDH;
							goto IL_041f;
						}
					}
					vector3 = value2.HAONHFGLJBK;
					if (DHGEHCGELIJ)
					{
						_ = AKOPIEPIMGE.MFKELOGAEBK;
						_ = 4294967296L;
					}
				}
				goto IL_041f;
				IL_041f:
				HLABJKKJEDK3.MICOJKOEJPG = vector3;
				HLABJKKJEDK3.HOKPNKIMFFG = true;
				if (flag3)
				{
					HLABJKKJEDK3.OLILFLGEDOJ = oLILFLGEDOJ;
				}
				HLABJKKJEDK3.HALMAHLOBFA = hALMAHLOBFA;
				AOEIKJKPOFL.EMIPHNEDBMN(HLABJKKJEDK3);
				value2.HAONHFGLJBK = vector3;
				AKOPIEPIMGE.DBCOMAOLBOO.set_Item(j, value2);
			}
		}
		return true;
	}

	private void CJLIFECGECE(HJMNMNHHHFB AKOPIEPIMGE)
	{
		if (DHGEHCGELIJ)
		{
			_ = AKOPIEPIMGE.MFKELOGAEBK;
			_ = 4294967296L;
		}
		for (int i = 0; i < AKOPIEPIMGE.DBCOMAOLBOO.Count; i++)
		{
			IELMJBAKOEH.Remove(AKOPIEPIMGE.DBCOMAOLBOO.get_Item(i).DECAHODEMEC);
		}
		LINAPBDHHOI.Remove(AKOPIEPIMGE.MFKELOGAEBK);
		JEAHFGEDAJM(AKOPIEPIMGE);
	}

	public void LINBMPBMJBL(uint BELEJMIPJMO)
	{
		if (!IELMJBAKOEH.TryGetValue(BELEJMIPJMO, out var value))
		{
			return;
		}
		IELMJBAKOEH.Remove(BELEJMIPJMO);
		if (LINAPBDHHOI.TryGetValue(value, out var value2))
		{
			if (PODDAMEMFKO(value2, BELEJMIPJMO, out var _) && DHGEHCGELIJ)
			{
				_ = 4294967296L;
			}
			if (value2.DBCOMAOLBOO.Count == 0)
			{
				LINAPBDHHOI.Remove(value);
				JEAHFGEDAJM(value2);
			}
		}
	}

	public override void NHLCAJHFPLF()
	{
	}

	private HJMNMNHHHFB LDLCLODAHFI(in DEADNLFFIOM DCNCKLOKFJM, ulong JJHIEGJDPCP, uint BGKLLEAPNOK)
	{
		HJMNMNHHHFB hJMNMNHHHFB = ((AINHOBAANHB.Count > 0) ? AINHOBAANHB.Pop() : new HJMNMNHHHFB());
		hJMNMNHHHFB.MFKELOGAEBK = JJHIEGJDPCP;
		hJMNMNHHHFB.OCNCJAOJOKJ = ++CFLPEOANMOM;
		hJMNMNHHHFB.BIMEIOHEKCE.NIJCKENBIHJ();
		hJMNMNHHHFB.EOFADLKGBBM = BGKLLEAPNOK;
		hJMNMNHHHFB.IJJOPDLLKDO = 0;
		hJMNMNHHHFB.AHJGMLJPDKI.Clear();
		hJMNMNHHHFB.DBCOMAOLBOO.Clear();
		hJMNMNHHHFB.LAFGIGMAAPH = 0;
		hJMNMNHHHFB.BBOLBCGGAHP = false;
		hJMNMNHHHFB.BMPKMJAHGJB = DCNCKLOKFJM.MICOJKOEJPG;
		hJMNMNHHHFB.JAMIDGHLGJM = 0f;
		return hJMNMNHHHFB;
	}

	private static void PPBANIHPJNI(HJMNMNHHHFB AKOPIEPIMGE)
	{
		float num = 0f;
		for (int i = 0; i < AKOPIEPIMGE.DBCOMAOLBOO.Count; i++)
		{
			float jAMIDGHLGJM = AKOPIEPIMGE.DBCOMAOLBOO.get_Item(i).JAMIDGHLGJM;
			num = ((num <= 0f) ? jAMIDGHLGJM : Mathf.Min(num, jAMIDGHLGJM));
		}
		AKOPIEPIMGE.JAMIDGHLGJM = num;
	}

	private static bool MBMCNJKKEJE(in DEADNLFFIOM DCNCKLOKFJM, bool NABGHGIBNJN)
	{
		if (!PDJOLOOAGIH(in DCNCKLOKFJM))
		{
			return false;
		}
		if (!NABGHGIBNJN)
		{
			return CGGDHAAGOGC((JCKMLKBLMDJ)DCNCKLOKFJM.MBJEKCKOAJM);
		}
		return true;
	}

	private static bool PDJOLOOAGIH(in DEADNLFFIOM DCNCKLOKFJM)
	{
		if (!DCNCKLOKFJM.ODAEEKNENEM && DCNCKLOKFJM.IGIGMFBACPM && !DCNCKLOKFJM.LADOMFNPHAO && !DCNCKLOKFJM.DIDKOHGHABA && !DCNCKLOKFJM.MKLKIMEMKAM)
		{
			return DCNCKLOKFJM.MBJEKCKOAJM is JCKMLKBLMDJ;
		}
		return false;
	}
}
