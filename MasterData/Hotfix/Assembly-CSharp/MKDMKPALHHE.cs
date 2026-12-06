using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class MKDMKPALHHE : BOKNLBMHDEO, JCMIIHNGEBA, KHGLMFEDMKD, IHHDDGOALON, KCGNJLPELGI
{
	private enum OPEFKPDLJDC
	{
		Hit,
		Blur,
		OpticalCamouflage,
		Dissolve,
		Visible
	}

	private class ENJLJDGMAPE
	{
		public OPEFKPDLJDC HPJHGCMDJAB;

		public int GMMDDKGEFAI;

		public long EJINJNLEOFD;

		public bool FGGJCLBBOFN;

		[CompilerGenerated]
		private bool LBAICCFLNKJ__BackingField;

		[CompilerGenerated]
		private float EIEALFIDKCB__BackingField;

		private bool MPCHJBLOPBE;

		private float LEKKDDLJNLD;

		private float BJLLKNLOPEA;

		public bool PGGINMKDOID
		{
			[CompilerGenerated]
			get
			{
				return LBAICCFLNKJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LBAICCFLNKJ__BackingField = value;
			}
		}

		public float IEFDKAJHLFM
		{
			[CompilerGenerated]
			get
			{
				return EIEALFIDKCB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				EIEALFIDKCB__BackingField = value;
			}
		}

		public void IBNGOMEDHEE(float PCALPBONCLB)
		{
			IEFDKAJHLFM = Mathf.Max(IEFDKAJHLFM, PCALPBONCLB);
			PGGINMKDOID = true;
		}

		public ENJLJDGMAPE()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public void EIAEPMGABCM(float MKLGCENPBKL, float LDFDKFBCNIF)
		{
			MPCHJBLOPBE = MKLGCENPBKL > 0f;
			LEKKDDLJNLD = LDFDKFBCNIF;
			BJLLKNLOPEA = MKLGCENPBKL;
			IEFDKAJHLFM = 0f;
			PGGINMKDOID = false;
		}

		public void OKLKJLAPMGP(float PHLIBECGKMO)
		{
			if (!MPCHJBLOPBE || PGGINMKDOID)
			{
				return;
			}
			IEFDKAJHLFM += PHLIBECGKMO;
			if (LEKKDDLJNLD > 0f)
			{
				LEKKDDLJNLD -= PHLIBECGKMO;
				return;
			}
			BJLLKNLOPEA -= PHLIBECGKMO;
			if (BJLLKNLOPEA <= 0f)
			{
				PGGINMKDOID = true;
			}
		}
	}

	private class BMKODHJACMA
	{
		public Renderer[] KOGDDPLFAPL;

		public float OFANECFKGCB;

		public BMKODHJACMA()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class FOFDFJPOAAK
	{
		public int version;

		public MKDMKPALHHE _003C_003E4__this;

		public DitherSetting ditherSetting;

		public bool shadowVisible;

		public FOFDFJPOAAK()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void CIFGBMJDBOH()
		{
			if (version == _003C_003E4__this.HADINGOPKNK)
			{
				ditherSetting.IHBGFNGGAFK(shadowVisible);
			}
		}
	}

	[CompilerGenerated]
	private sealed class KFDIGIPPPCM
	{
		public int version;

		public MKDMKPALHHE _003C_003E4__this;

		public DitherSetting ditherSetting;

		public KFDIGIPPPCM()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void CJBAAFMJPEP()
		{
			if (version == _003C_003E4__this.HADINGOPKNK)
			{
				ditherSetting.IHBGFNGGAFK(KGLHBNLBMMA: true);
				ditherSetting.NNOLNKIPFIB(null);
			}
		}
	}

	[CompilerGenerated]
	private bool JNOHMGLIGGG__BackingField;

	private KIOINEHAAON BMEEPGHGCCD;

	private readonly List<ENJLJDGMAPE> HKKDDNDJAIM = new List<ENJLJDGMAPE>();

	private readonly List<ENJLJDGMAPE> JOMMNDGJNAB = new List<ENJLJDGMAPE>();

	private ENJLJDGMAPE GNGKPJCHDMJ;

	private long CEOIDIIGANP;

	private bool IMGNMKHDNOD;

	private BFFAANBHFPO HJHOFOPBNBL;

	private bool OFNIJGKKPEF;

	private bool OECEPFFJACN = true;

	private bool PNDDOEIBNDH;

	private bool GPDDOHKILHH;

	private Material OCMCMEBMIGC;

	private Material PNDDDLKDPBC;

	private string BHFEKHONKHK;

	private bool MPEOKLNFADL;

	private bool CKECOCKGJHL;

	private float FFIHNKDNJBJ;

	private float LCNEMBFBFFN = 2f;

	private const float BAIMJAHIFKP = 0.2f;

	private DitherSetting CEHKFAIHOOA;

	private bool LJIFALFHBJL;

	private MDIEFLOMDFB GLDBNHDAOCN;

	private MDIEFLOMDFB GNBAGHFNMJH;

	private float FKMDBAKAFCB = -1f;

	private int HADINGOPKNK;

	private bool IINFLDHNOMO;

	private Color NHEENICJHNE = Color.red;

	private const float BKPPHCDPEPA = 0.1f;

	private float EFEKGIJIBJD;

	private readonly Dictionary<uint, BMKODHJACMA> NJGEKKAIHCO = new Dictionary<uint, BMKODHJACMA>();

	private readonly List<uint> NIPNKOPNNML = new List<uint>();

	public bool KOOGAIKFNBN
	{
		[CompilerGenerated]
		get
		{
			return JNOHMGLIGGG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JNOHMGLIGGG__BackingField = value;
		}
	}

	public event Action FMDFBDFMENE;

	private void FKCFJHKEGMA()
	{
		IMGNMKHDNOD = false;
		HJHOFOPBNBL = default;
	}

	private void OHCMCBDKCNH(float PHLIBECGKMO)
	{
		bool flag = false;
		if (EFEKGIJIBJD > 0f)
		{
			EFEKGIJIBJD = Mathf.Max(0f, EFEKGIJIBJD - PHLIBECGKMO);
			flag = EFEKGIJIBJD <= 0f;
		}
		NIPNKOPNNML.Clear();
		foreach (KeyValuePair<uint, BMKODHJACMA> item in NJGEKKAIHCO)
		{
			item.Value.OFANECFKGCB -= PHLIBECGKMO;
			if (item.Value.OFANECFKGCB <= 0f || !LPJCMBHFLCJ(item.Value.KOGDDPLFAPL))
			{
				NIPNKOPNNML.Add(item.Key);
			}
		}
		for (int i = 0; i < NIPNKOPNNML.Count; i++)
		{
			NJGEKKAIHCO.Remove(NIPNKOPNNML.get_Item(i));
			flag = true;
		}
		NIPNKOPNNML.Clear();
		if (flag)
		{
			NLNGAGMJMAM();
		}
	}

	private void IPHLNAFILBH(int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		if (NHLLDNKMFMG <= 0 && JOCLPKEJGPM > 0)
		{
			GPDDOHKILHH = true;
			NDDEDHELDGD(OPEFKPDLJDC.Blur);
		}
		else if (NHLLDNKMFMG > 0 && JOCLPKEJGPM <= 0)
		{
			GPDDOHKILHH = false;
			JPAJMKGENOK(OPEFKPDLJDC.Blur);
		}
	}

	private void GKINIKKELMC(int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		if (NHLLDNKMFMG <= 0 && JOCLPKEJGPM > 0)
		{
			MPEOKLNFADL = true;
			NDDEDHELDGD(OPEFKPDLJDC.OpticalCamouflage);
		}
		else if (NHLLDNKMFMG > 0 && JOCLPKEJGPM <= 0)
		{
			MPEOKLNFADL = false;
			JPAJMKGENOK(OPEFKPDLJDC.OpticalCamouflage);
		}
	}

	private void EMNKNKMEPNP()
	{
		CEHKFAIHOOA = null;
		LJIFALFHBJL = false;
	}

	public void HKNEPIEJNNK(KLEJAKJNEKA IMKMEEMFBJP)
	{
		EMNKNKMEPNP();
		if (IMKMEEMFBJP.MPLBMOBPADA(out var BPNAMLNEDMJ))
		{
			switch (DNCPDCJEAIG.MAOHHLJACDI.EOOGFICNNAN)
			{
			case GAOIAFMJJNA.UnitCharacter:
				MGLNPIEHINE(BPNAMLNEDMJ, KLFLCLAAAAC.eGun, StageSide.Player1);
				break;
			case GAOIAFMJJNA.EnemyEntity:
				MGLNPIEHINE(BPNAMLNEDMJ, KLFLCLAAAAC.eEnemy, StageSide.Player2);
				break;
			}
			BMEEPGHGCCD?.NIJCKENBIHJ();
			FGEMPJJFBCI();
		}
	}

	private void NDDEDHELDGD(OPEFKPDLJDC KAAFGNGLFGL, float MKLGCENPBKL = 0f, float LDFDKFBCNIF = 0f)
	{
		ENJLJDGMAPE eNJLJDGMAPE = OJMPBDKPJCM(KAAFGNGLFGL);
		if (eNJLJDGMAPE == null)
		{
			eNJLJDGMAPE = new ENJLJDGMAPE
			{
				HPJHGCMDJAB = KAAFGNGLFGL,
				GMMDDKGEFAI = IHFLOBNIJFB(KAAFGNGLFGL)
			};
			HKKDDNDJAIM.Add(eNJLJDGMAPE);
		}
		eNJLJDGMAPE.EJINJNLEOFD = ++CEOIDIIGANP;
		eNJLJDGMAPE.EIAEPMGABCM(MKLGCENPBKL, LDFDKFBCNIF);
		DNPAKMMADPL(KAAFGNGLFGL);
	}

	private bool JMOLGJKKLMC()
	{
		if (BMEEPGHGCCD != null && !KOOGAIKFNBN && OJMPBDKPJCM(OPEFKPDLJDC.Dissolve) == null && (DNCPDCJEAIG.MAOHHLJACDI.EFNIKCHMADF == null || !DNCPDCJEAIG.MAOHHLJACDI.EFNIKCHMADF.KHPDGHODMFO))
		{
			if (DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB != null)
			{
				return DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB.JOKJKBCBJAG(8024) <= 0;
			}
			return true;
		}
		return false;
	}

	public void OCKAJJLDGID(bool KGLHBNLBMMA)
	{
		OFNIJGKKPEF = true;
		OECEPFFJACN = KGLHBNLBMMA;
		BMEEPGHGCCD?.LABGPBNBCIE(KGLHBNLBMMA);
	}

	private void OCNJHFNPKGA(CCHFMCOLAPB FEEFMPNHIOM)
	{
		if (!(FEEFMPNHIOM is MLDPBOHJMLB { JGHKDAJAPML: not false }))
		{
			JNAPHMHLJDI();
		}
	}

	private void PGFEEIPPLJK(bool EGJMJPGDGIL)
	{
		FOFDFJPOAAK CS_0024_003C_003E8__locals14 = new FOFDFJPOAAK();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.ditherSetting = FKIHMJDBDPI();
		if (CS_0024_003C_003E8__locals14.ditherSetting == null)
		{
			LoggerHelper.Error($"[DarKovUnitMaterialVHComp] DitherSetting unavailable, state = {GNBAGHFNMJH}");
			return;
		}
		DitherSetting ditherSetting = CS_0024_003C_003E8__locals14.ditherSetting;
		ENJLJDGMAPE eNJLJDGMAPE = OJMPBDKPJCM(OPEFKPDLJDC.Blur);
		ditherSetting.NNOLNKIPFIB((eNJLJDGMAPE != null && eNJLJDGMAPE.FGGJCLBBOFN) ? PNDDDLKDPBC : null);
		float num = HHFAIEEIMPN(GNBAGHFNMJH);
		float num2 = (EGJMJPGDGIL ? 0f : 0.2f);
		CS_0024_003C_003E8__locals14.shadowVisible = num < 0.999f;
		CS_0024_003C_003E8__locals14.version = ++HADINGOPKNK;
		if (num2 <= 0f)
		{
			CS_0024_003C_003E8__locals14.ditherSetting.CCNBBOEMFBM(num);
			CS_0024_003C_003E8__locals14.ditherSetting.IHBGFNGGAFK(CS_0024_003C_003E8__locals14.shadowVisible);
			return;
		}
		CS_0024_003C_003E8__locals14.ditherSetting.HFAMJKHDJDC(num, num2, MKHDLMMIPJG: false, () =>
		{
			if (CS_0024_003C_003E8__locals14.version == CS_0024_003C_003E8__locals14._003C_003E4__this.HADINGOPKNK)
			{
				CS_0024_003C_003E8__locals14.ditherSetting.IHBGFNGGAFK(CS_0024_003C_003E8__locals14.shadowVisible);
			}
		});
	}

	private static float HHFAIEEIMPN(MDIEFLOMDFB JOCOAFOLNIN)
	{
		return JOCOAFOLNIN switch
		{
			MDIEFLOMDFB.Opaque => 0f, 
			MDIEFLOMDFB.FullTransparent => 1f, 
			MDIEFLOMDFB.HalfTransparent => 0.5f, 
			_ => 0f, 
		};
	}

	public override void LPGHBBNLIFA()
	{
		if (DNCPDCJEAIG.MAOHHLJACDI.EOOGFICNNAN == GAOIAFMJJNA.EnemyEntity)
		{
			DNCPDCJEAIG.MAOHHLJACDI.EDOGJFBNOGG.BKLNOBHICGJ(GDNJENJKMKP.Damage, OCNJHFNPKGA);
			DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB?.BKLNOBHICGJ(8028, PNMHFBMGPCF);
			PNDDOEIBNDH = DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB != null && DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB.JOKJKBCBJAG(8028) > 0;
		}
		DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB?.BKLNOBHICGJ(8013, IPHLNAFILBH);
		GPDDOHKILHH = DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB != null && DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB.JOKJKBCBJAG(8013) > 0;
		DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB?.BKLNOBHICGJ(8021, GKINIKKELMC);
		MPEOKLNFADL = DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB != null && DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB.JOKJKBCBJAG(8021) > 0;
		DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB?.BKLNOBHICGJ(8002, BAPDNOFKKBM);
		CKECOCKGJHL = DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB != null && DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB.JOKJKBCBJAG(8002) > 0;
	}

	public void KLEBIBGJNCG(BFFAANBHFPO BLBAOLKJKLI, KDEONMIHJCC PMKMHMOLIID)
	{
		IMGNMKHDNOD = true;
		HJHOFOPBNBL = BLBAOLKJKLI;
		NNKEACDAEEO(BLBAOLKJKLI, PMKMHMOLIID);
	}

	private void BAPDNOFKKBM(int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		bool flag = JOCLPKEJGPM > 0;
		if (CKECOCKGJHL != flag)
		{
			CKECOCKGJHL = flag;
			JEHCFJDAPEG(GLDBNHDAOCN, KDEONMIHJCC.Lerp);
		}
	}

	private void LAGKMMKAKAP(OPEFKPDLJDC KAAFGNGLFGL, bool ECACABAAFDJ)
	{
		if (!ECACABAAFDJ)
		{
			JPAJMKGENOK(KAAFGNGLFGL, PFNEGMPNBJJ: false);
		}
		else if (OJMPBDKPJCM(KAAFGNGLFGL) == null)
		{
			HKKDDNDJAIM.Add(new ENJLJDGMAPE
			{
				HPJHGCMDJAB = KAAFGNGLFGL,
				GMMDDKGEFAI = IHFLOBNIJFB(KAAFGNGLFGL),
				EJINJNLEOFD = ++CEOIDIIGANP
			});
		}
	}

	private void LDMHBOJCOMF()
	{
		EFEKGIJIBJD = 0f;
		NJGEKKAIHCO.Clear();
		NIPNKOPNNML.Clear();
	}

	public void OKGJPLHBPJC(KLEJAKJNEKA IMKMEEMFBJP)
	{
	}

	public void MGLNPIEHINE(GameObject LLJMDMEOLKJ, KLFLCLAAAAC IHPGBEIMPGG, StageSide ECPLMNIMDGH)
	{
		LDMHBOJCOMF();
		JPAJMKGENOK(OPEFKPDLJDC.Hit);
		BMEEPGHGCCD?.AMOHKNICLME();
		BMEEPGHGCCD = KIOINEHAAON.MPENGAFKFIL(JPEBBLBBPFD.HKLKNDGMIDF(LLJMDMEOLKJ, IHPGBEIMPGG, ECPLMNIMDGH, MultiMeshMaterialSwitcher.AMIAAFKDOOL.Combat, HGNBBLKAJPG: true));
	}

	public override void GCOIBHGFMOC()
	{
		HHFCIKAIJID();
		DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB?.MODICEEOPPK(8013, IPHLNAFILBH);
		DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB?.MODICEEOPPK(8021, GKINIKKELMC);
		DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB?.MODICEEOPPK(8002, BAPDNOFKKBM);
		DNCPDCJEAIG.MAOHHLJACDI.MFIOGNJJLCB?.MODICEEOPPK(8028, PNMHFBMGPCF);
		if (BMEEPGHGCCD != null)
		{
			GGMBBFPLMHH();
			BMEEPGHGCCD.AMOHKNICLME();
			BMEEPGHGCCD = null;
		}
		CGMHGJHGOGB();
		MPEOKLNFADL = false;
		CKECOCKGJHL = false;
		PNDDOEIBNDH = false;
		GLDBNHDAOCN = MDIEFLOMDFB.Opaque;
		GNBAGHFNMJH = MDIEFLOMDFB.Opaque;
		OLKCLBBIMOA();
		base.GCOIBHGFMOC();
	}

	private void KONFENHMDBB()
	{
		if (OFNIJGKKPEF)
		{
			BMEEPGHGCCD?.LABGPBNBCIE(OECEPFFJACN);
		}
	}

	private void JEIBEOFHPCK()
	{
		BMEEPGHGCCD?.OGAJPHOPEJG();
		BMEEPGHGCCD?.AFKHCIHKKNL(NMBFAHLNFFF: false);
		DitherSetting ditherSetting = FKIHMJDBDPI();
		if (!(ditherSetting == null))
		{
			ditherSetting.NNOLNKIPFIB(null);
			ditherSetting.DAIKNLPJHPG();
			ditherSetting.OOBCAFEOAGD(0f);
		}
	}

	private void DNPAKMMADPL(OPEFKPDLJDC? AOEIKGMJILK = null)
	{
		if (BMEEPGHGCCD == null)
		{
			return;
		}
		ENJLJDGMAPE eNJLJDGMAPE = null;
		ENJLJDGMAPE eNJLJDGMAPE2 = null;
		for (int i = 0; i < HKKDDNDJAIM.Count; i++)
		{
			ENJLJDGMAPE eNJLJDGMAPE3 = HKKDDNDJAIM.get_Item(i);
			if (eNJLJDGMAPE == null || eNJLJDGMAPE3.GMMDDKGEFAI > eNJLJDGMAPE.GMMDDKGEFAI || (eNJLJDGMAPE3.GMMDDKGEFAI == eNJLJDGMAPE.GMMDDKGEFAI && eNJLJDGMAPE3.EJINJNLEOFD > eNJLJDGMAPE.EJINJNLEOFD))
			{
				eNJLJDGMAPE = eNJLJDGMAPE3;
			}
			if (eNJLJDGMAPE3.HPJHGCMDJAB != OPEFKPDLJDC.Visible && (eNJLJDGMAPE2 == null || eNJLJDGMAPE3.GMMDDKGEFAI > eNJLJDGMAPE2.GMMDDKGEFAI || (eNJLJDGMAPE3.GMMDDKGEFAI == eNJLJDGMAPE2.GMMDDKGEFAI && eNJLJDGMAPE3.EJINJNLEOFD > eNJLJDGMAPE2.EJINJNLEOFD)))
			{
				eNJLJDGMAPE2 = eNJLJDGMAPE3;
			}
		}
		ENJLJDGMAPE eNJLJDGMAPE4 = ((eNJLJDGMAPE != null && eNJLJDGMAPE.HPJHGCMDJAB == OPEFKPDLJDC.Visible && eNJLJDGMAPE2 != null && eNJLJDGMAPE2.HPJHGCMDJAB == OPEFKPDLJDC.Blur) ? eNJLJDGMAPE2 : null);
		for (int j = 0; j < HKKDDNDJAIM.Count; j++)
		{
			ENJLJDGMAPE eNJLJDGMAPE5 = HKKDDNDJAIM.get_Item(j);
			if (eNJLJDGMAPE5 != eNJLJDGMAPE && eNJLJDGMAPE5 != eNJLJDGMAPE4 && eNJLJDGMAPE5.FGGJCLBBOFN)
			{
				PEAJOPDBCKM(eNJLJDGMAPE5.HPJHGCMDJAB, ILLHDPHLIAJ: true);
				eNJLJDGMAPE5.FGGJCLBBOFN = false;
			}
		}
		GNGKPJCHDMJ = eNJLJDGMAPE;
		if (eNJLJDGMAPE != null)
		{
			if (eNJLJDGMAPE4 != null && !eNJLJDGMAPE4.FGGJCLBBOFN)
			{
				ADMMAMGIFPK(eNJLJDGMAPE4);
				eNJLJDGMAPE4.FGGJCLBBOFN = true;
			}
			if (!eNJLJDGMAPE.FGGJCLBBOFN)
			{
				ADMMAMGIFPK(eNJLJDGMAPE);
				eNJLJDGMAPE.FGGJCLBBOFN = true;
			}
			else if (AOEIKGMJILK.HasValue && eNJLJDGMAPE.HPJHGCMDJAB == AOEIKGMJILK.Value)
			{
				ADMMAMGIFPK(eNJLJDGMAPE);
			}
		}
	}

	private void OFHGNHIECAM()
	{
		if (BMEEPGHGCCD == null)
		{
			return;
		}
		BMEEPGHGCCD.BAAPGCDOJJP();
		if (EFEKGIJIBJD > 0f)
		{
			BMEEPGHGCCD.BNGCAIEBDAE(NHEENICJHNE);
		}
		foreach (BMKODHJACMA value in NJGEKKAIHCO.Values)
		{
			BMEEPGHGCCD.BNGCAIEBDAE(value.KOGDDPLFAPL, Color.white);
		}
	}

	public void KDOLFPLKILA(float LDFDKFBCNIF = 0f, float MKLGCENPBKL = 2f)
	{
		FFIHNKDNJBJ = LDFDKFBCNIF;
		LCNEMBFBFFN = MKLGCENPBKL;
		KOOGAIKFNBN = false;
		LDMHBOJCOMF();
		JPAJMKGENOK(OPEFKPDLJDC.Hit);
		NDDEDHELDGD(OPEFKPDLJDC.Dissolve, MKLGCENPBKL, LDFDKFBCNIF);
	}

	private void NNKEACDAEEO(BFFAANBHFPO BLBAOLKJKLI, KDEONMIHJCC PMKMHMOLIID)
	{
		BMEEPGHGCCD?.EPLGGAICGID(BLBAOLKJKLI, PMKMHMOLIID);
	}

	public void MPGBDIGEDLG(bool JLDANEKNAAH)
	{
		BMEEPGHGCCD?.MPGBDIGEDLG(JLDANEKNAAH);
	}

	private void KDLBKGODFAB()
	{
		BMEEPGHGCCD?.FELIHKPDNBG(!PNDDOEIBNDH);
	}

	private void HHFCIKAIJID()
	{
		LDMHBOJCOMF();
		JPAJMKGENOK(OPEFKPDLJDC.Hit);
		Action action = FMDFBDFMENE;
		FMDFBDFMENE = null;
		action?.Invoke();
	}

	private DitherSetting FKIHMJDBDPI()
	{
		if (LJIFALFHBJL && CEHKFAIHOOA != null)
		{
			return CEHKFAIHOOA;
		}
		if (DNCPDCJEAIG == null || !DNCPDCJEAIG.MPLBMOBPADA(out var BPNAMLNEDMJ) || BPNAMLNEDMJ == null)
		{
			return null;
		}
		CEHKFAIHOOA = BPNAMLNEDMJ.GetComponent<DitherSetting>();
		if (CEHKFAIHOOA == null)
		{
			CEHKFAIHOOA = BPNAMLNEDMJ.GetComponentInChildren<DitherSetting>(includeInactive: true);
		}
		if (CEHKFAIHOOA == null)
		{
			CEHKFAIHOOA = BPNAMLNEDMJ.AddComponent<DitherSetting>();
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Entity))
			{
				LoggerHelper.Info("[DarKovUnitMaterialVHComp] Add missing DitherSetting, model = " + BPNAMLNEDMJ.name);
			}
		}
		LJIFALFHBJL = CEHKFAIHOOA != null;
		return CEHKFAIHOOA;
	}

	public void HKALNJECLMP(bool POOPONGOOKN)
	{
		BMEEPGHGCCD?.HKALNJECLMP(POOPONGOOKN);
	}

	public void JEHCFJDAPEG(MDIEFLOMDFB JOCOAFOLNIN, KDEONMIHJCC PMKMHMOLIID)
	{
		GLDBNHDAOCN = JOCOAFOLNIN;
		if (CKECOCKGJHL)
		{
			JOCOAFOLNIN = MDIEFLOMDFB.Opaque;
		}
		float num = HHFAIEEIMPN(JOCOAFOLNIN);
		bool flag = PMKMHMOLIID == KDEONMIHJCC.Immediately;
		if (flag || !Mathf.Approximately(FKMDBAKAFCB, num))
		{
			GNBAGHFNMJH = JOCOAFOLNIN;
			FKMDBAKAFCB = num;
			IINFLDHNOMO = flag;
			if (num <= 0f)
			{
				JPAJMKGENOK(OPEFKPDLJDC.Visible);
			}
			else
			{
				NDDEDHELDGD(OPEFKPDLJDC.Visible);
			}
		}
	}

	private void EHFCEFBHMGL()
	{
		foreach (ENJLJDGMAPE item in HKKDDNDJAIM)
		{
			if (item.FGGJCLBBOFN)
			{
				PEAJOPDBCKM(item.HPJHGCMDJAB, ILLHDPHLIAJ: true);
				item.FGGJCLBBOFN = false;
			}
		}
	}

	private static int IHFLOBNIJFB(OPEFKPDLJDC KAAFGNGLFGL)
	{
		return KAAFGNGLFGL switch
		{
			OPEFKPDLJDC.Visible => 40, 
			OPEFKPDLJDC.Dissolve => 30, 
			OPEFKPDLJDC.OpticalCamouflage => 20, 
			OPEFKPDLJDC.Blur => 20, 
			OPEFKPDLJDC.Hit => 10, 
			_ => 0, 
		};
	}

	public void FGEMEAAKNNJ(float PHLIBECGKMO)
	{
		OHCMCBDKCNH(PHLIBECGKMO);
		if (HKKDDNDJAIM.Count == 0)
		{
			return;
		}
		JOMMNDGJNAB.Clear();
		for (int i = 0; i < HKKDDNDJAIM.Count; i++)
		{
			ENJLJDGMAPE eNJLJDGMAPE = HKKDDNDJAIM.get_Item(i);
			eNJLJDGMAPE.OKLKJLAPMGP(PHLIBECGKMO);
			if (eNJLJDGMAPE.PGGINMKDOID && (eNJLJDGMAPE.HPJHGCMDJAB != OPEFKPDLJDC.Dissolve || !KOOGAIKFNBN))
			{
				JOMMNDGJNAB.Add(eNJLJDGMAPE);
			}
		}
		for (int j = 0; j < JOMMNDGJNAB.Count; j++)
		{
			if (JOMMNDGJNAB.get_Item(j).HPJHGCMDJAB == OPEFKPDLJDC.Dissolve)
			{
				KOOGAIKFNBN = true;
				DNPAKMMADPL(OPEFKPDLJDC.Dissolve);
			}
			else
			{
				JPAJMKGENOK(JOMMNDGJNAB.get_Item(j).HPJHGCMDJAB);
			}
		}
		JOMMNDGJNAB.Clear();
	}

	private void CMKMOABLFBC()
	{
		Material material = BPLNCOFLALP();
		if (material == null)
		{
			LoggerHelper.Error("[DarKovUnitMaterialVHComp] BlurMaterial unavailable");
			return;
		}
		if (PNDDDLKDPBC == null)
		{
			PNDDDLKDPBC = new Material(material);
		}
		FKIHMJDBDPI()?.NNOLNKIPFIB((OJMPBDKPJCM(OPEFKPDLJDC.Visible) != null) ? PNDDDLKDPBC : null);
		BMEEPGHGCCD?.EKABFMCLCFC(PNDDDLKDPBC);
	}

	public void GGMBBFPLMHH()
	{
		OLKCLBBIMOA();
		FKCFJHKEGMA();
		HFFPNBIHPMI();
		if (BMEEPGHGCCD != null)
		{
			BMEEPGHGCCD.NIJCKENBIHJ();
		}
	}

	private void OLKCLBBIMOA()
	{
		KOOGAIKFNBN = false;
		LDMHBOJCOMF();
		EHFCEFBHMGL();
		GNGKPJCHDMJ = null;
		HKKDDNDJAIM.Clear();
		JOMMNDGJNAB.Clear();
	}

	private void PEAJOPDBCKM(OPEFKPDLJDC KAAFGNGLFGL, bool ILLHDPHLIAJ = false)
	{
		switch (KAAFGNGLFGL)
		{
		case OPEFKPDLJDC.Hit:
			BMEEPGHGCCD?.BAAPGCDOJJP();
			break;
		case OPEFKPDLJDC.Blur:
			JEIBEOFHPCK();
			break;
		case OPEFKPDLJDC.OpticalCamouflage:
			MKMCLHFELOM(0f);
			break;
		case OPEFKPDLJDC.Dissolve:
			BMEEPGHGCCD?.KIIKEEAJAKM();
			break;
		case OPEFKPDLJDC.Visible:
			PNBICHOCLLC(ILLHDPHLIAJ || IINFLDHNOMO);
			break;
		}
	}

	private ENJLJDGMAPE OJMPBDKPJCM(OPEFKPDLJDC KAAFGNGLFGL)
	{
		for (int i = 0; i < HKKDDNDJAIM.Count; i++)
		{
			if (HKKDDNDJAIM.get_Item(i).HPJHGCMDJAB == KAAFGNGLFGL)
			{
				return HKKDDNDJAIM.get_Item(i);
			}
		}
		return null;
	}

	private void NLNGAGMJMAM()
	{
		if (EFEKGIJIBJD > 0f || NJGEKKAIHCO.Count > 0)
		{
			NDDEDHELDGD(OPEFKPDLJDC.Hit);
		}
		else
		{
			JPAJMKGENOK(OPEFKPDLJDC.Hit);
		}
	}

	private static bool LPJCMBHFLCJ(Renderer[] AJIMMKEHFMD)
	{
		if (AJIMMKEHFMD == null)
		{
			return false;
		}
		for (int i = 0; i < AJIMMKEHFMD.Length; i++)
		{
			if (AJIMMKEHFMD[i] != null)
			{
				return true;
			}
		}
		return false;
	}

	private void PNBICHOCLLC(bool EGJMJPGDGIL)
	{
		KFDIGIPPPCM CS_0024_003C_003E8__locals12 = new KFDIGIPPPCM();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.ditherSetting = FKIHMJDBDPI();
		if (CS_0024_003C_003E8__locals12.ditherSetting == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals12.version = ++HADINGOPKNK;
		if (EGJMJPGDGIL)
		{
			CS_0024_003C_003E8__locals12.ditherSetting.CCNBBOEMFBM(0f);
			CS_0024_003C_003E8__locals12.ditherSetting.IHBGFNGGAFK(KGLHBNLBMMA: true);
			CS_0024_003C_003E8__locals12.ditherSetting.NNOLNKIPFIB(null);
			return;
		}
		CS_0024_003C_003E8__locals12.ditherSetting.HFAMJKHDJDC(0f, 0.2f, MKHDLMMIPJG: false, () =>
		{
			if (CS_0024_003C_003E8__locals12.version == CS_0024_003C_003E8__locals12._003C_003E4__this.HADINGOPKNK)
			{
				CS_0024_003C_003E8__locals12.ditherSetting.IHBGFNGGAFK(KGLHBNLBMMA: true);
				CS_0024_003C_003E8__locals12.ditherSetting.NNOLNKIPFIB(null);
			}
		});
	}

	public void PNLGPGHKBDG()
	{
		KOOGAIKFNBN = false;
		JPAJMKGENOK(OPEFKPDLJDC.Dissolve, PFNEGMPNBJJ: false);
		FGEMPJJFBCI();
	}

	private void HFFPNBIHPMI()
	{
		OFNIJGKKPEF = false;
		OECEPFFJACN = true;
		BMEEPGHGCCD?.JJPAINHJPAG();
	}

	private void MKMCLHFELOM(float IMBDBDFDNLH)
	{
		BMEEPGHGCCD?.AFKHCIHKKNL(IMBDBDFDNLH > 0.5f);
		DitherSetting ditherSetting = FKIHMJDBDPI();
		if (!(ditherSetting == null))
		{
			ditherSetting.OOBCAFEOAGD(IMBDBDFDNLH);
		}
	}

	public void LBDLCCAFBDM(KLEJAKJNEKA IMKMEEMFBJP)
	{
		HHFCIKAIJID();
		EHFCEFBHMGL();
		HADINGOPKNK++;
		CEHKFAIHOOA?.PEKBBHHIAFM();
		CEHKFAIHOOA?.AJACGKGABHO();
		BKOMELLAJKO();
		GOBHMMCIFMC();
		HKKDDNDJAIM.RemoveAll((ENJLJDGMAPE effect) => effect.HPJHGCMDJAB == OPEFKPDLJDC.Visible);
		foreach (ENJLJDGMAPE item in HKKDDNDJAIM)
		{
			item.FGGJCLBBOFN = false;
		}
		GNGKPJCHDMJ = null;
		JOMMNDGJNAB.Clear();
		if (BMEEPGHGCCD != null)
		{
			if (MPEOKLNFADL)
			{
				BMEEPGHGCCD.GKIGCMNOPFK(0f);
			}
			BMEEPGHGCCD.AFKHCIHKKNL(NMBFAHLNFFF: false);
			BMEEPGHGCCD.NIJCKENBIHJ();
			BMEEPGHGCCD.AMOHKNICLME();
			BMEEPGHGCCD = null;
		}
	}

	private void IIIBLHICENO(float BKAHDCCPEHL)
	{
		if (BMEEPGHGCCD != null)
		{
			Texture dILMMFILMGH = APEBDBONLFN.NEPNMLCOBMP(HICEHFOEPCO.eDisslove);
			BMEEPGHGCCD.KNEPBHAHGHF(dILMMFILMGH, FFIHNKDNJBJ, LCNEMBFBFFN, BKAHDCCPEHL);
		}
	}

	private void MNLCKLNPNOL()
	{
		if (IMGNMKHDNOD)
		{
			NNKEACDAEEO(HJHOFOPBNBL, KDEONMIHJCC.Immediately);
		}
	}

	public void GAIEKLEHGLC(uint HCAMDGNAELO, Renderer[] AJIMMKEHFMD)
	{
		if (JMOLGJKKLMC() && LPJCMBHFLCJ(AJIMMKEHFMD))
		{
			if (!NJGEKKAIHCO.TryGetValue(HCAMDGNAELO, out var value))
			{
				value = new BMKODHJACMA();
				NJGEKKAIHCO.Add(HCAMDGNAELO, value);
			}
			value.KOGDDPLFAPL = AJIMMKEHFMD;
			value.OFANECFKGCB = 0.1f;
			NLNGAGMJMAM();
		}
	}

	private void GOBHMMCIFMC()
	{
		EMNKNKMEPNP();
		FKMDBAKAFCB = -1f;
		GLDBNHDAOCN = MDIEFLOMDFB.Opaque;
		GNBAGHFNMJH = MDIEFLOMDFB.Opaque;
		IINFLDHNOMO = false;
	}

	private void BKOMELLAJKO()
	{
		CEHKFAIHOOA?.NNOLNKIPFIB(null);
		if (!(PNDDDLKDPBC == null))
		{
			UnityEngine.Object.Destroy(PNDDDLKDPBC);
			PNDDDLKDPBC = null;
		}
	}

	public void JNAPHMHLJDI()
	{
		if (JMOLGJKKLMC())
		{
			EFEKGIJIBJD = 0.1f;
			NLNGAGMJMAM();
		}
	}

	private void PNMHFBMGPCF(int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		bool flag = JOCLPKEJGPM > 0;
		if (PNDDOEIBNDH != flag)
		{
			PNDDOEIBNDH = flag;
			KDLBKGODFAB();
		}
	}

	private void FGEMPJJFBCI()
	{
		EHFCEFBHMGL();
		DMKADGNKAHF dMKADGNKAHF = DNCPDCJEAIG?.MAOHHLJACDI?.MFIOGNJJLCB;
		if (dMKADGNKAHF != null)
		{
			GPDDOHKILHH = dMKADGNKAHF.JOKJKBCBJAG(8013) > 0;
			MPEOKLNFADL = dMKADGNKAHF.JOKJKBCBJAG(8021) > 0;
			PNDDOEIBNDH = dMKADGNKAHF.JOKJKBCBJAG(8028) > 0;
		}
		if (DNCPDCJEAIG?.MAOHHLJACDI != null && !DNCPDCJEAIG.MAOHHLJACDI.BINOPALHLCI)
		{
			AGHPFPLIHLN eFNIKCHMADF = DNCPDCJEAIG.MAOHHLJACDI.EFNIKCHMADF;
			if (eFNIKCHMADF != null && eFNIKCHMADF.LADOMFNPHAO)
			{
				LAGKMMKAKAP(OPEFKPDLJDC.Dissolve, ECACABAAFDJ: true);
				OJMPBDKPJCM(OPEFKPDLJDC.Dissolve).IBNGOMEDHEE(FFIHNKDNJBJ + LCNEMBFBFFN);
				KOOGAIKFNBN = true;
			}
		}
		LAGKMMKAKAP(OPEFKPDLJDC.Blur, GPDDOHKILHH);
		LAGKMMKAKAP(OPEFKPDLJDC.OpticalCamouflage, MPEOKLNFADL);
		LAGKMMKAKAP(OPEFKPDLJDC.Visible, FKMDBAKAFCB > 0f);
		foreach (ENJLJDGMAPE item in HKKDDNDJAIM)
		{
			item.FGGJCLBBOFN = false;
		}
		GNGKPJCHDMJ = null;
		if (BMEEPGHGCCD != null)
		{
			FKIHMJDBDPI()?.BMGGPHHCIEH();
			KDLBKGODFAB();
			KONFENHMDBB();
			MNLCKLNPNOL();
			IINFLDHNOMO = true;
			DNPAKMMADPL();
		}
	}

	private Material BPLNCOFLALP()
	{
		if (OCMCMEBMIGC != null)
		{
			return OCMCMEBMIGC;
		}
		string text = LKPKEOCIFAI.PBKDJDIEMAG.GJLFNLHPBOL;
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		BHFEKHONKHK = Singleton<JIHMNDGPNMF>.Instance.HPDMLGGGKNB(text);
		if (string.IsNullOrEmpty(BHFEKHONKHK))
		{
			return null;
		}
		OCMCMEBMIGC = DMAIBPDOCDD.OMONKOHHOCG.EOOJPPCBNLE<Material>(BHFEKHONKHK);
		if (OCMCMEBMIGC == null)
		{
			DMAIBPDOCDD.OMONKOHHOCG.DEAGFOOGAHP(BHFEKHONKHK);
			BHFEKHONKHK = null;
		}
		return OCMCMEBMIGC;
	}

	private void JPAJMKGENOK(OPEFKPDLJDC KAAFGNGLFGL, bool PFNEGMPNBJJ = true)
	{
		ENJLJDGMAPE eNJLJDGMAPE = OJMPBDKPJCM(KAAFGNGLFGL);
		if (eNJLJDGMAPE != null)
		{
			bool flag = GNGKPJCHDMJ == eNJLJDGMAPE;
			if (eNJLJDGMAPE.FGGJCLBBOFN)
			{
				bool flag2 = eNJLJDGMAPE.HPJHGCMDJAB == OPEFKPDLJDC.Visible && (OJMPBDKPJCM(OPEFKPDLJDC.Blur)?.FGGJCLBBOFN ?? false);
				PEAJOPDBCKM(eNJLJDGMAPE.HPJHGCMDJAB, HKKDDNDJAIM.Count > 1 && !flag2);
				eNJLJDGMAPE.FGGJCLBBOFN = false;
			}
			HKKDDNDJAIM.Remove(eNJLJDGMAPE);
			if (flag)
			{
				GNGKPJCHDMJ = null;
			}
			if (PFNEGMPNBJJ)
			{
				DNPAKMMADPL();
			}
		}
	}

	public void GLAKPLADLGN(uint HCAMDGNAELO)
	{
		if (NJGEKKAIHCO.Remove(HCAMDGNAELO))
		{
			NLNGAGMJMAM();
		}
	}

	public void ODPCLAGMMFI(Color DEMILDDLMBN)
	{
		NHEENICJHNE = DEMILDDLMBN;
	}

	private void ADMMAMGIFPK(ENJLJDGMAPE OEHBJHOIKDN)
	{
		switch (OEHBJHOIKDN.HPJHGCMDJAB)
		{
		case OPEFKPDLJDC.Hit:
			OFHGNHIECAM();
			break;
		case OPEFKPDLJDC.Blur:
			CMKMOABLFBC();
			break;
		case OPEFKPDLJDC.OpticalCamouflage:
			MKMCLHFELOM(1f);
			break;
		case OPEFKPDLJDC.Dissolve:
			IIIBLHICENO(OEHBJHOIKDN.IEFDKAJHLFM);
			break;
		case OPEFKPDLJDC.Visible:
			PGFEEIPPLJK(IINFLDHNOMO);
			break;
		}
	}

	public void PNPOLEIIPPE(bool GFDABLKFBKG)
	{
		int num = (GFDABLKFBKG ? 1 : 0);
		Color dEMILDDLMBN = BJELBPNBMGF.DGMJEHPLIAO(LKPKEOCIFAI.CJBBBNEDPJE.ODJPMGAFOFI);
		BMEEPGHGCCD?.JCFEMIJDLDJ(num, dEMILDDLMBN);
	}

	public void DGGKOILCEBJ(float NCAKKBGLALN)
	{
		BMEEPGHGCCD?.CEDMHAJBHOE(NCAKKBGLALN);
	}

	private void CGMHGJHGOGB()
	{
		BKOMELLAJKO();
		GPDDOHKILHH = false;
		OCMCMEBMIGC = null;
		if (!string.IsNullOrEmpty(BHFEKHONKHK))
		{
			DMAIBPDOCDD.OMONKOHHOCG?.DEAGFOOGAHP(BHFEKHONKHK);
			BHFEKHONKHK = null;
		}
	}
}
