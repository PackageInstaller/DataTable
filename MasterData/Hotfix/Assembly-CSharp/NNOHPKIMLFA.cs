using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class NNOHPKIMLFA : BCPEHIMIDCE
{
	public const float IOBJFOGJBGP = 0.5f;

	public const float OIEPGIBOECE = 0.1f;

	private readonly BCPEHIMIDCE CNHMALPJNCH;

	private readonly BCPEHIMIDCE JGBIPIHHLKL;

	private readonly List<Vector3> GDIHMGGKOLI = new List<Vector3>(64);

	private static readonly long[] JNMBCMFDCOD = new long[4];

	private static readonly long[] LABPCLAOBNA = new long[4];

	private const int FHOBEMAFJAL = 0;

	private const int OALJMGEPING = 1;

	private const int HCNFIMBDAJO = 2;

	private const int JLLKNDNCIOF = 3;

	private static float OCHHMKHBGOD;

	public string MOLMKCBPIAH => "Shadow(" + CNHMALPJNCH.MOLMKCBPIAH + "|" + JGBIPIHHLKL.MOLMKCBPIAH + ")";

	public bool CJMIODAMPAK => CNHMALPJNCH.CJMIODAMPAK;

	public bool OFCDBIPLNDJ(Vector3 HIBJHKBGELE, int JPGMGGBEMJG, out Vector3 HCAMKFEPJJI)
	{
		bool flag = CNHMALPJNCH.OFCDBIPLNDJ(HIBJHKBGELE, JPGMGGBEMJG, out HCAMKFEPJJI);
		bool flag2 = JGBIPIHHLKL.OFCDBIPLNDJ(HIBJHKBGELE, JPGMGGBEMJG, out var _);
		JNMBCMFDCOD[2]++;
		if (flag != flag2)
		{
			ELLCFAACJOI(2, $"edge p={HIBJHKBGELE} 主={flag} 参={flag2}");
		}
		return flag;
	}

	public bool OFBICPGPCLK(Vector3 HIBJHKBGELE, float FLFFOBIOCPG, int JPGMGGBEMJG, out Vector3 HCAMKFEPJJI)
	{
		bool flag = CNHMALPJNCH.OFBICPGPCLK(HIBJHKBGELE, FLFFOBIOCPG, JPGMGGBEMJG, out HCAMKFEPJJI);
		bool flag2 = JGBIPIHHLKL.OFBICPGPCLK(HIBJHKBGELE, FLFFOBIOCPG, JPGMGGBEMJG, out var HCAMKFEPJJI2);
		JNMBCMFDCOD[1]++;
		if (flag != flag2 || (flag && Vector3.Distance(HCAMKFEPJJI, HCAMKFEPJJI2) > 0.5f))
		{
			ELLCFAACJOI(1, $"sample p={HIBJHKBGELE} 主={flag}@{HCAMKFEPJJI} 参={flag2}@{HCAMKFEPJJI2}");
		}
		return flag;
	}

	public void KDJGOAOGOLM()
	{
		JGBIPIHHLKL.KDJGOAOGOLM();
	}

	public bool MIELPGNNDKD(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, int JPGMGGBEMJG, List<Vector3> PLDNADKNAIA)
	{
		bool flag = CNHMALPJNCH.MIELPGNNDKD(CONEILLICCH, JCECOLIPJCB, JPGMGGBEMJG, PLDNADKNAIA);
		bool flag2 = JGBIPIHHLKL.MIELPGNNDKD(CONEILLICCH, JCECOLIPJCB, JPGMGGBEMJG, GDIHMGGKOLI);
		JNMBCMFDCOD[0]++;
		bool flag3 = flag != flag2;
		if ((!flag3 & flag) && PLDNADKNAIA.Count > 0 && GDIHMGGKOLI.Count > 0)
		{
			float num = Vector3.Distance(PLDNADKNAIA.get_Item(PLDNADKNAIA.Count - 1), GDIHMGGKOLI.get_Item(GDIHMGGKOLI.Count - 1));
			float num2 = FHOICBFEHEM(PLDNADKNAIA);
			float num3 = FHOICBFEHEM(GDIHMGGKOLI);
			float num4 = Mathf.Abs(num2 - num3) / Mathf.Max(num2, 0.01f);
			flag3 = num > 0.5f || num4 > 0.1f;
		}
		if (flag3)
		{
			ELLCFAACJOI(0, $"path s={CONEILLICCH} e={JCECOLIPJCB} 主={flag}/{PLDNADKNAIA.Count}点 参={flag2}/{GDIHMGGKOLI.Count}点");
		}
		return flag;
	}

	private static float FHOICBFEHEM(List<Vector3> LJOKKHADJFE)
	{
		float num = 0f;
		for (int i = 1; i < LJOKKHADJFE.Count; i++)
		{
			num += Vector3.Distance(LJOKKHADJFE.get_Item(i - 1), LJOKKHADJFE.get_Item(i));
		}
		return num;
	}

	private static void ELLCFAACJOI(int IMFLEMKBNJJ, string GLGNFCLLIKL)
	{
		LABPCLAOBNA[IMFLEMKBNJJ]++;
		if (Time.realtimeSinceStartup >= OCHHMKHBGOD)
		{
			OCHHMKHBGOD = Time.realtimeSinceStartup + 2f;
			Debug.LogWarning("[RecastNav][Shadow差异] " + GLGNFCLLIKL + "\n" + JPIOELKNFBE());
		}
	}

	public bool IMHBIDPMKNF(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, int JPGMGGBEMJG, out Vector3 KDOGBLGEPFJ, out Vector3 AOAIDJBOEHA)
	{
		bool flag = CNHMALPJNCH.IMHBIDPMKNF(FEJNILNCPEL, BHPNAHLMIHE, JPGMGGBEMJG, out KDOGBLGEPFJ, out AOAIDJBOEHA);
		bool flag2 = JGBIPIHHLKL.IMHBIDPMKNF(FEJNILNCPEL, BHPNAHLMIHE, JPGMGGBEMJG, out var _, out var _);
		JNMBCMFDCOD[3]++;
		if (flag != flag2)
		{
			ELLCFAACJOI(3, $"raycast {FEJNILNCPEL}->{BHPNAHLMIHE} 主={flag} 参={flag2}");
		}
		return flag;
	}

	public static string JPIOELKNFBE()
	{
		string[] array = new string[4] { "CalculatePath", "SamplePosition", "FindClosestEdge", "Raycast" };
		StringBuilder stringBuilder = new StringBuilder("Shadow对照统计: ");
		for (int i = 0; i < 4; i++)
		{
			double num = ((JNMBCMFDCOD[i] > 0) ? ((double)LABPCLAOBNA[i] / (double)JNMBCMFDCOD[i] * 100.0) : 0.0);
			stringBuilder.Append($"{array[i]} {LABPCLAOBNA[i]}/{JNMBCMFDCOD[i]}({num:F2}%)  ");
		}
		return stringBuilder.ToString();
	}

	public NNOHPKIMLFA(BCPEHIMIDCE LFCANNJJHDF, BCPEHIMIDCE GPOBGIEPJFC)
	{
		CNHMALPJNCH = LFCANNJJHDF;
		JGBIPIHHLKL = GPOBGIEPJFC;
	}

	public bool IMHBIDPMKNF(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, int JPGMGGBEMJG)
	{
		bool flag = CNHMALPJNCH.IMHBIDPMKNF(FEJNILNCPEL, BHPNAHLMIHE, JPGMGGBEMJG);
		bool flag2 = JGBIPIHHLKL.IMHBIDPMKNF(FEJNILNCPEL, BHPNAHLMIHE, JPGMGGBEMJG);
		JNMBCMFDCOD[3]++;
		if (flag != flag2)
		{
			ELLCFAACJOI(3, $"raycast {FEJNILNCPEL}->{BHPNAHLMIHE} 主={flag} 参={flag2}");
		}
		return flag;
	}
}
