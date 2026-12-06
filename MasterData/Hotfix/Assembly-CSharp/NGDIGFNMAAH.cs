using System;
using System.Text;
using GF2.FixedMath;

public sealed class NGDIGFNMAAH : PFOHOGPEOAD
{
	public const string NDIOJCFPGNI = "es_share_target_to_friendly_in_range";

	private readonly float JOAFNNFMIBI;

	private readonly long MGOEJIKEABO;

	private readonly long IJOHCHLMNPM;

	private long HFAMFHJBAMB;

	private uint KPHLKCBEBEO;

	private int DMGDJBPLHJG;

	private string ALHMDIGGOAD = "init";

	public NGDIGFNMAAH(EECGILIAIAN FBDAJJHBKAD, float DIBPDOKAJCM, long GPEDCDJIALC, long LEKBPCLLOJE)
		: base(FBDAJJHBKAD)
	{
		JOAFNNFMIBI = Math.Max(0f, DIBPDOKAJCM);
		MGOEJIKEABO = Math.Max(0L, GPEDCDJIALC);
		IJOHCHLMNPM = Math.Max(0L, LEKBPCLLOJE);
	}

	protected override void DBACIKCGNHB(StringBuilder NLPHAFMBOPM, ENDHLKKDEPG JDNMKPCKAOB)
	{
		NLPHAFMBOPM.Append(" | radius=").Append(JOAFNNFMIBI);
		NLPHAFMBOPM.Append(" cooldownMs=").Append(MGOEJIKEABO);
		NLPHAFMBOPM.Append(" omniMs=").Append(IJOHCHLMNPM);
		NLPHAFMBOPM.Append(" target=").Append((KPHLKCBEBEO != 0) ? KPHLKCBEBEO.ToString() : "-");
		NLPHAFMBOPM.Append(" shared=").Append(DMGDJBPLHJG);
		NLPHAFMBOPM.Append(" nextShare=").Append(HFAMFHJBAMB);
		NLPHAFMBOPM.Append(" cdLeftMs=");
		if (JDNMKPCKAOB != null && HFAMFHJBAMB > 0)
		{
			long num = JDNMKPCKAOB.KFFDPKCLPJH.CNFHLMJFGAJ();
			long num2 = Math.Max(0L, HFAMFHJBAMB - num);
			NLPHAFMBOPM.Append(num2 * 1000 / JDNMKPCKAOB.KFFDPKCLPJH.OGFJJJNPFAM());
		}
		else
		{
			NLPHAFMBOPM.Append('-');
		}
		NLPHAFMBOPM.Append(" reason=").Append(ALHMDIGGOAD);
	}

	protected override KJDPLLNIBGE KAFJNIDDLCP(ENDHLKKDEPG JDNMKPCKAOB)
	{
		long num = JDNMKPCKAOB.KFFDPKCLPJH.CNFHLMJFGAJ();
		if (HFAMFHJBAMB > 0 && num < HFAMFHJBAMB)
		{
			DMGDJBPLHJG = 0;
			ALHMDIGGOAD = "cooldown";
			return KJDPLLNIBGE.SUCC;
		}
		if (OJMGDPAPKNL == null || !AJDMEJFJFGD.OCKEEMGEBEL(JDNMKPCKAOB, OJMGDPAPKNL, out var IEELGIJIDAL) || !IEELGIJIDAL.FLLNDMIMMII)
		{
			KPHLKCBEBEO = 0u;
			DMGDJBPLHJG = 0;
			ALHMDIGGOAD = "no_target";
			return KJDPLLNIBGE.SUCC;
		}
		KPHLKCBEBEO = IEELGIJIDAL.EAAJCAGDKEI;
		DMGDJBPLHJG = OJMGDPAPKNL.JNGBDALCJLD(IEELGIJIDAL, fix64.MEKONCAOKFG(JOAFNNFMIBI), IJOHCHLMNPM);
		HFAMFHJBAMB = num + MGOEJIKEABO * JDNMKPCKAOB.KFFDPKCLPJH.OGFJJJNPFAM() / 1000;
		ALHMDIGGOAD = ((DMGDJBPLHJG > 0) ? "shared" : "no_receiver");
		return KJDPLLNIBGE.SUCC;
	}
}
