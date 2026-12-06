using System.Runtime.CompilerServices;

public class MCANLJOHDIM : CMMJNCPELDF
{
	[CompilerGenerated]
	private uint NKJKMOGLOJE__BackingField;

	private HNOFFIFIPPD BLFOEJILJML;

	private AIDEPNELMKP KFMKGGBNAFL;

	public uint IKEKOKFEAHG
	{
		[CompilerGenerated]
		get
		{
			return NKJKMOGLOJE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NKJKMOGLOJE__BackingField = value;
		}
	}

	public uint ENGEDMIMLPD => BLFOEJILJML?.BIOHBMHOOOC ?? 0;

	public uint BALBOPDPDHC
	{
		get
		{
			if (KFMKGGBNAFL != null && KFMKGGBNAFL.CAKKDCGAPOG.Count != 0)
			{
				return KFMKGGBNAFL.CAKKDCGAPOG[0];
			}
			return 0u;
		}
	}

	public float BMEOCDDOOPL => NOPECNBKLGJ.IMEHFOJFKKB.PEBDIKPOPJN + (float)BLFOEJILJML.GMKPBCPJMOO / 1000f;

	public bool PMLPDLPEJHD
	{
		get
		{
			if (BLFOEJILJML != null)
			{
				return BLFOEJILJML.GMKPBCPJMOO != 0;
			}
			return true;
		}
	}

	public override void EEKLNAJGMBO(NOIBENINIII IEELGIJIDAL)
	{
		IEELGIJIDAL.JCOLNIOJDID.LMLJCKHHONP(new DIPCPDBNNKN(HFECNFHCGGM, EEKPIJAHOFK));
	}

	public override void DHHJALNBIDP(NOIBENINIII EMGFAHHJBDB)
	{
		EMGFAHHJBDB.JCOLNIOJDID.LMLJCKHHONP(new FDBDCLMCAII(HFECNFHCGGM, EEKPIJAHOFK));
	}

	public override void BCAPDAOGDPO(NOIBENINIII IEELGIJIDAL)
	{
		BCIDMEPMAIE dataById = LKPKEOCIFAI.FILDPFFGOPC.GetDataById(HFECNFHCGGM);
		if (dataById != null && dataById.JLPHJAJFFIP != 0)
		{
			CGBMGEDJEOK.GIHGGCIHBLK((int)dataById.JLPHJAJFFIP);
		}
	}

	private void DHMFGNNGHLF()
	{
		if (BLFOEJILJML == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovProjectile] item={0} projectile={1} 查不到投掷物配置,投掷相关取值全部按 0 处理", HFECNFHCGGM, IKEKOKFEAHG);
		}
		else if (KFMKGGBNAFL == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovProjectile] projectile={0} 指向的技能 {1} 不存在,生效范围按 0 处理,指示器不会显示范围", IKEKOKFEAHG, BLFOEJILJML.PAICNDDONKG);
		}
		else if (KFMKGGBNAFL.CAKKDCGAPOG.Count == 0)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovProjectile] projectile={0} 的技能 {1} 未配 effect_range_size,落点不画范围环,指示器走「带点」样式(玩具类属约定,其余需策划补表)", IKEKOKFEAHG, KFMKGGBNAFL.IHCHOJFOAAJ);
		}
	}

	public uint CHAPNABNELL(NOIBENINIII IEELGIJIDAL)
	{
		if (KFMKGGBNAFL != null && KFMKGGBNAFL.COLHNMDMKLP != 0 && IEELGIJIDAL != null && IEELGIJIDAL.OOCOIBFDPPE(KPNIDJECOML.SkillRangeBoostRatio) > 0)
		{
			return (uint)((float)BALBOPDPDHC * (1f + IEELGIJIDAL.EMNDFIBKDBE(KPNIDJECOML.SkillRangeBoostRatio)));
		}
		return BALBOPDPDHC;
	}

	protected override PFIMKIMGKJC EHDNNEELLOF()
	{
		return PFIMKIMGKJC.Projectile;
	}

	public MCANLJOHDIM(long FJLPDJOIEAI, uint KOKKEMABOMA)
		: base(FJLPDJOIEAI, KOKKEMABOMA)
	{
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(KOKKEMABOMA);
		IKEKOKFEAHG = uint.Parse(dataById.BGHNGDJOPPC);
		BLFOEJILJML = LKPKEOCIFAI.EDOIMEFIFAG.GetDataById(IKEKOKFEAHG);
		if (BLFOEJILJML != null)
		{
			KFMKGGBNAFL = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(BLFOEJILJML.PAICNDDONKG);
		}
		DHMFGNNGHLF();
	}
}
