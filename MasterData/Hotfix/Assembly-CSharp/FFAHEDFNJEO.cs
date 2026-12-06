using System;
using System.Text;
using GF2.FixedMath;

public sealed class FFAHEDFNJEO : PFOHOGPEOAD
{
	private const int PPCLBAEMKMC = 30;

	private const float PEJFBOGKOIG = 3f;

	private const float GIMDHADBDHA = 15f;

	private const float GINMFJGBPFH = 0.1f;

	private const float LMLHMLOPEBJ = 1f;

	private readonly float MANGHECEOLN;

	private readonly float FIOBIFDPIMG;

	private readonly float BBOKPIGIIIG;

	private readonly bool OGBJCKEJBJE;

	private readonly float NFEIJMLAPPF;

	private readonly float HLOJNADAECJ;

	private readonly float OKFGOBOKGJI;

	private readonly bool NMLJEKLOIPA;

	private long JOLLEJLBFIF;

	private fixV3 NBLGGAKJLCG;

	private bool DFNMIEJBNKN;

	private long MLFHFFLHNPA;

	private long OCOGLMJCGII;

	private fixV3 BCPMMBBDNEF;

	private uint NOGNCHLPOMH;

	private long HANJAIDJHJG;

	private float FCEJACEIBAK;

	private bool HPAAEKFGCHJ;

	private readonly JEMBCJNAHKL MPBJNDKAAFD = new JEMBCJNAHKL();

	private static bool FGFJJNEILJJ(ENDHLKKDEPG JDNMKPCKAOB, EECGILIAIAN FBDAJJHBKAD, out fixV3 AFEANGCIHIP)
	{
		if (AJDMEJFJFGD.OCKEEMGEBEL(JDNMKPCKAOB, FBDAJJHBKAD, out var IEELGIJIDAL))
		{
			AFEANGCIHIP = IEELGIJIDAL.BMPKMJAHGJB;
			return true;
		}
		AFEANGCIHIP = fixV3.zero;
		return false;
	}

	public FFAHEDFNJEO(EECGILIAIAN FBDAJJHBKAD, float NOLHGOOINKH, float NPIFIJPLBBO, float EOBJHFLCJMO, bool CPOOPANEHEL, float CBIPICCPJMI, float FMDKOLNEFHC, float MGGBJPHMOOK, bool JCDPMHFJAJO)
		: base(FBDAJJHBKAD)
	{
		MANGHECEOLN = ((NOLHGOOINKH < 0f) ? 0f : NOLHGOOINKH);
		FIOBIFDPIMG = ((NPIFIJPLBBO < MANGHECEOLN) ? MANGHECEOLN : NPIFIJPLBBO);
		BBOKPIGIIIG = ((EOBJHFLCJMO < 0f) ? 0f : EOBJHFLCJMO);
		OGBJCKEJBJE = CPOOPANEHEL;
		NFEIJMLAPPF = ((CBIPICCPJMI < 0f) ? 0f : CBIPICCPJMI);
		HLOJNADAECJ = ((FMDKOLNEFHC < NFEIJMLAPPF) ? NFEIJMLAPPF : FMDKOLNEFHC);
		OKFGOBOKGJI = ((MGGBJPHMOOK < 0f) ? 0f : MGGBJPHMOOK);
		NMLJEKLOIPA = JCDPMHFJAJO;
	}

	protected override KJDPLLNIBGE KAFJNIDDLCP(ENDHLKKDEPG JDNMKPCKAOB)
	{
		EECGILIAIAN oJMGDPAPKNL = OJMGDPAPKNL;
		if (oJMGDPAPKNL == null)
		{
			return KJDPLLNIBGE.FAIL;
		}
		if (!FGFJJNEILJJ(JDNMKPCKAOB, oJMGDPAPKNL, out var AFEANGCIHIP))
		{
			oJMGDPAPKNL.NDNNLKKPBPP();
			KGDAEFIIKGE();
			return KJDPLLNIBGE.FAIL;
		}
		fixV3 fixV4 = oJMGDPAPKNL.BMPKMJAHGJB;
		if (MPBJNDKAAFD.BICCMEBFAFG(JDNMKPCKAOB, oJMGDPAPKNL, AFEANGCIHIP, out var _))
		{
			KGDAEFIIKGE();
			JOLLEJLBFIF = 0L;
			return KJDPLLNIBGE.SUCC;
		}
		fix64 iMBDBDFDNLH = fixV3.CBMMNJHIOLH(AFEANGCIHIP, fixV4);
		if (!OGBJCKEJBJE)
		{
			if (fix64.KPIDMNAKHIJ(iMBDBDFDNLH) <= NFEIJMLAPPF)
			{
				oJMGDPAPKNL.NDNNLKKPBPP();
			}
			else
			{
				oJMGDPAPKNL.LIALFFGMDJG(AFEANGCIHIP);
			}
			return KJDPLLNIBGE.SUCC;
		}
		long num = JDNMKPCKAOB.KFFDPKCLPJH.CNFHLMJFGAJ();
		KJDPLLNIBGE result = (NMLJEKLOIPA ? KJDPLLNIBGE.RUNNING : KJDPLLNIBGE.SUCC);
		if (DFNMIEJBNKN)
		{
			JCJMHEMIFHC jCJMHEMIFHC = oJMGDPAPKNL.NNFNCNGPHEF();
			if (jCJMHEMIFHC.JHOFKPPGHHH != NOGNCHLPOMH)
			{
				KGDAEFIIKGE();
				JOLLEJLBFIF = num + (long)(1f * (float)JDNMKPCKAOB.KFFDPKCLPJH.OGFJJJNPFAM());
				return KJDPLLNIBGE.SUCC;
			}
			if (jCJMHEMIFHC.BFNMHCFDELN == BPLEJPNMLDF.Failed || jCJMHEMIFHC.BFNMHCFDELN == BPLEJPNMLDF.Cancelled)
			{
				return EHCECKCDNNC(JDNMKPCKAOB, num, "Movement request did not arrive");
			}
			long num2 = num - HANJAIDJHJG;
			HANJAIDJHJG = num;
			bool flag = jCJMHEMIFHC.BFNMHCFDELN == BPLEJPNMLDF.Suspended;
			if (flag || HPAAEKFGCHJ)
			{
				MLFHFFLHNPA += num2;
				OCOGLMJCGII += num2;
			}
			HPAAEKFGCHJ = flag;
			if (flag)
			{
				return result;
			}
			FCEJACEIBAK = Math.Max(FCEJACEIBAK, jCJMHEMIFHC.MDBCJDBEOHA + 1f);
			if (jCJMHEMIFHC.BFNMHCFDELN != BPLEJPNMLDF.Arrived)
			{
				if (fix64.KPIDMNAKHIJ(fixV3.CBMMNJHIOLH(fixV3.LIPKFHHPDOF(fixV4, BCPMMBBDNEF), fixV3.zero)) >= 0.1f)
				{
					BCPMMBBDNEF = fixV4;
					OCOGLMJCGII = num;
				}
				long num3 = JDNMKPCKAOB.KFFDPKCLPJH.OGFJJJNPFAM();
				if ((float)(num - MLFHFFLHNPA) >= FCEJACEIBAK * (float)num3)
				{
					return EHCECKCDNNC(JDNMKPCKAOB, num, "Move timeout");
				}
				if ((float)(num - OCOGLMJCGII) >= 3f * (float)num3)
				{
					return EHCECKCDNNC(JDNMKPCKAOB, num, "No movement progress");
				}
				return result;
			}
			KGDAEFIIKGE();
			JOLLEJLBFIF = num + (long)(BBOKPIGIIIG * (float)JDNMKPCKAOB.KFFDPKCLPJH.OGFJJJNPFAM());
			if (BBOKPIGIIIG > 0f)
			{
				return KJDPLLNIBGE.SUCC;
			}
		}
		if (num < JOLLEJLBFIF)
		{
			return KJDPLLNIBGE.SUCC;
		}
		fixV3? bPDHEMBCKMM = null;
		int num4 = 0;
		for (int i = 0; i < 30; i++)
		{
			if (oJMGDPAPKNL.BJMMKIEGCCI(AFEANGCIHIP, fixV4, MANGHECEOLN, FIOBIFDPIMG, NFEIJMLAPPF, HLOJNADAECJ, OKFGOBOKGJI, out var PLDNADKNAIA))
			{
				if (oJMGDPAPKNL.HCDHNKEKEDC(PLDNADKNAIA, EPFGMBGFDMK: false))
				{
					NBLGGAKJLCG = PLDNADKNAIA;
					DFNMIEJBNKN = true;
					MLFHFFLHNPA = num;
					OCOGLMJCGII = num;
					BCPMMBBDNEF = fixV4;
					JCJMHEMIFHC jCJMHEMIFHC2 = oJMGDPAPKNL.NNFNCNGPHEF();
					NOGNCHLPOMH = jCJMHEMIFHC2.JHOFKPPGHHH;
					FCEJACEIBAK = Math.Max(15f, jCJMHEMIFHC2.MDBCJDBEOHA + 1f);
					HANJAIDJHJG = num;
					oJMGDPAPKNL.BMIHLKDEJDB();
					oJMGDPAPKNL.AOECCINBPJE();
					return result;
				}
				bPDHEMBCKMM = PLDNADKNAIA;
				num4++;
			}
		}
		return EHCECKCDNNC(JDNMKPCKAOB, num, $"No reachable destination after {30} attempts; rejected={num4}", bPDHEMBCKMM);
	}

	private void KGDAEFIIKGE()
	{
		NBLGGAKJLCG = fixV3.zero;
		DFNMIEJBNKN = false;
		MLFHFFLHNPA = 0L;
		OCOGLMJCGII = 0L;
		BCPMMBBDNEF = fixV3.zero;
		HPAAEKFGCHJ = false;
	}

	protected override void DBACIKCGNHB(StringBuilder NLPHAFMBOPM, ENDHLKKDEPG JDNMKPCKAOB)
	{
		long num = ((JDNMKPCKAOB?.KFFDPKCLPJH != null) ? JDNMKPCKAOB.KFFDPKCLPJH.CNFHLMJFGAJ() : 0);
		NLPHAFMBOPM.Append(" | isBackOff=").Append(OGBJCKEJBJE).Append(" intervalSec=")
			.Append(BBOKPIGIIIG)
			.Append(" angle=[")
			.Append(MANGHECEOLN)
			.Append(',')
			.Append(FIOBIFDPIMG)
			.Append(']')
			.Append(" range=[")
			.Append(NFEIJMLAPPF)
			.Append(',')
			.Append(HLOJNADAECJ)
			.Append(']')
			.Append(" maxMove=")
			.Append(OKFGOBOKGJI)
			.Append(" waitReach=")
			.Append(NMLJEKLOIPA)
			.Append(" cached=")
			.Append(NBLGGAKJLCG)
			.Append(" hasMoveTarget=")
			.Append(DFNMIEJBNKN)
			.Append(" nextRandom=")
			.Append(JOLLEJLBFIF)
			.Append(" remainTicks=")
			.Append(JOLLEJLBFIF - num)
			.Append(" moveStart=")
			.Append(MLFHFFLHNPA)
			.Append(" lastProgress=")
			.Append(OCOGLMJCGII);
	}

	private KJDPLLNIBGE EHCECKCDNNC(ENDHLKKDEPG JDNMKPCKAOB, long NPCCFMGCDCI, string MOCNOCHBIGD, fixV3? BPDHEMBCKMM = null)
	{
		if (HIIGJCANFIE.JEKKLONAJKK && HIIGJCANFIE.GGIBHGKOILK(typeof(FFAHEDFNJEO)))
		{
			HIIGJCANFIE.CFAGEAGKLIM(NNMMEPDOHAB: string.Format("[EsKeepDistanceBattleNode] Recovery: {0}; goal={1}; elapsedTicks={2}", MOCNOCHBIGD, (BPDHEMBCKMM ?? (DFNMIEJBNKN ? new fixV3?(NBLGGAKJLCG) : ((fixV3?)null)))?.ToString() ?? "none", DFNMIEJBNKN ? (NPCCFMGCDCI - MLFHFFLHNPA) : 0), IHCHOJFOAAJ: IOFFDOCJKBK(JDNMKPCKAOB));
		}
		OJMGDPAPKNL.NDNNLKKPBPP();
		KGDAEFIIKGE();
		float num = ((BBOKPIGIIIG > 1f) ? BBOKPIGIIIG : 1f);
		JOLLEJLBFIF = NPCCFMGCDCI + (long)(num * (float)JDNMKPCKAOB.KFFDPKCLPJH.OGFJJJNPFAM());
		return KJDPLLNIBGE.SUCC;
	}
}
