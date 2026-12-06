using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Model;
using GF2.Physics;
using LogEngine;
using UnityEngine;

public class NEKIGIEABBJ : ENCNFDNCNNN, DAOMBDEIFKC
{
	[CompilerGenerated]
	private readonly GameObject BNCHIOJPNOP__BackingField;

	[CompilerGenerated]
	private ModelLgpBehaviour FCBGGHDJOLE__BackingField;

	[CompilerGenerated]
	private readonly HGDAPNHKOBM JLCIPOIFFAC__BackingField;

	[CompilerGenerated]
	private readonly bool BODFJCOJCJG__BackingField;

	private KIOINEHAAON DGHEKPKIGJO;

	[CompilerGenerated]
	private readonly AnimConfig OPAOPBKPKGD__BackingField;

	[CompilerGenerated]
	private readonly RagdollMonitor JFEADPAOBLM__BackingField;

	[CompilerGenerated]
	private readonly DFGCIEMFOOG LKOEAJDIDNG__BackingField;

	[CompilerGenerated]
	private readonly HHJDAHGOEAP MFALKOMHDML__BackingField;

	[CompilerGenerated]
	private readonly FKMFCFOHBLN FOKKANJMAIK__BackingField;

	[CompilerGenerated]
	private IMMHBFHMCNC GGAMNECHMHA__BackingField;

	private Dictionary<PIMILFHPNJI, PNKNHPBGGFG> DIAJIHGEOOD;

	private IKDBLFHJGFF GDOIIMABJAF;

	private GameObject LLJMDMEOLKJ
	{
		[CompilerGenerated]
		get
		{
			return BNCHIOJPNOP__BackingField;
		}
	}

	public UnityEngine.Object JLJJLHALGAD => LLJMDMEOLKJ;

	public Vector3 BMPKMJAHGJB
	{
		get
		{
			if (GDOIIMABJAF != null)
			{
				return GDOIIMABJAF.FMFKPIGFEJD.position;
			}
			LoggerHelper.Error("DzAnimatedModel get Position gameObject is null");
			return Vector3.zero;
		}
		set
		{
			IKFEKJOELCN(value);
		}
	}

	public Vector3 KEDKDBNFCJF
	{
		get
		{
			if (GDOIIMABJAF != null)
			{
				return GDOIIMABJAF.FMFKPIGFEJD.forward;
			}
			LoggerHelper.Error("DzAnimatedModel get Forward gameObject is null");
			return Vector3.zero;
		}
		set
		{
			NMEMPNFCFNJ(value);
		}
	}

	public ModelLgpBehaviour APHJFHFCLKM
	{
		[CompilerGenerated]
		get
		{
			return FCBGGHDJOLE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FCBGGHDJOLE__BackingField = value;
		}
	}

	public HGDAPNHKOBM CIENNEBFEHB
	{
		[CompilerGenerated]
		get
		{
			return JLCIPOIFFAC__BackingField;
		}
	}

	public float BBKECHPMGFP
	{
		get
		{
			return PPLFOJFOEFD.JENMMJFKBCO;
		}
		set
		{
			if (!Mathf.Approximately(value, 1f) && !Mathf.Approximately(PPLFOJFOEFD.JENMMJFKBCO, 1f))
			{
				Debug.LogError("动画器速度未重置就被继续设值，不合法");
			}
			else
			{
				PPLFOJFOEFD.JENMMJFKBCO = value;
			}
		}
	}

	public bool PMMBBFKOCED => CIENNEBFEHB.LNJFPFIEJKP;

	public bool JAODIHNOHNI
	{
		[CompilerGenerated]
		get
		{
			return BODFJCOJCJG__BackingField;
		}
	}

	public LHKHIPOIJKD KGKLBBJNEKO => DGHEKPKIGJO;

	public AnimConfig KHEOJPKDDPJ
	{
		[CompilerGenerated]
		get
		{
			return OPAOPBKPKGD__BackingField;
		}
	}

	public RagdollMonitor PJHLADMGOIM
	{
		[CompilerGenerated]
		get
		{
			return JFEADPAOBLM__BackingField;
		}
	}

	public DFGCIEMFOOG PPLFOJFOEFD
	{
		[CompilerGenerated]
		get
		{
			return LKOEAJDIDNG__BackingField;
		}
	}

	public HHJDAHGOEAP ACPDBHOHOEF
	{
		[CompilerGenerated]
		get
		{
			return MFALKOMHDML__BackingField;
		}
	}

	public FKMFCFOHBLN LHMFELNJBPH
	{
		[CompilerGenerated]
		get
		{
			return FOKKANJMAIK__BackingField;
		}
	}

	public IMMHBFHMCNC ONIDKPLJLLL
	{
		[CompilerGenerated]
		get
		{
			return GGAMNECHMHA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GGAMNECHMHA__BackingField = value;
		}
	}

	public void FPNPPHIPMGF(bool IMBDBDFDNLH)
	{
		if (!LLJMDMEOLKJ)
		{
			LLJMDMEOLKJ.SetActive(IMBDBDFDNLH);
		}
	}

	public bool JMPMDLNJKKJ()
	{
		return LLJMDMEOLKJ.activeSelf;
	}

	private void NMEMPNFCFNJ(Vector3 KJHBGFCCFCE)
	{
		GDOIIMABJAF.FMFKPIGFEJD.forward = KJHBGFCCFCE;
	}

	public void BNGCAIEBDAE(Color DEMILDDLMBN)
	{
		if (KGKLBBJNEKO != null)
		{
			KGKLBBJNEKO.BNGCAIEBDAE(DEMILDDLMBN);
		}
	}

	public NEKIGIEABBJ(IKDBLFHJGFF IMKMEEMFBJP, HBNAENDIDKG CINJEKNFILK, long IHCHOJFOAAJ)
	{
		if (IMKMEEMFBJP == null || !IMKMEEMFBJP.MPLBMOBPADA(out var BPNAMLNEDMJ))
		{
			LoggerHelper.Error("DzAnimatedModel 传入的显示层对象 为 null");
			return;
		}
		BNCHIOJPNOP__BackingField = BPNAMLNEDMJ;
		GDOIIMABJAF = IMKMEEMFBJP;
		DIAJIHGEOOD = new Dictionary<PIMILFHPNJI, PNKNHPBGGFG>(10);
		APHJFHFCLKM = LLJMDMEOLKJ.GetComponent<ModelLgpBehaviour>();
		if (APHJFHFCLKM == null)
		{
			LoggerHelper.Error("DzAnimatedModel ModelLgpBehaviour is Null");
		}
		else
		{
			GCOIGGMKOHF();
		}
		try
		{
			OPAOPBKPKGD__BackingField = LLJMDMEOLKJ.GetComponent<AnimConfig>();
			JFEADPAOBLM__BackingField = LLJMDMEOLKJ.GetComponent<RagdollMonitor>();
			DGHEKPKIGJO = KIOINEHAAON.HDPFFPLFGCA(LLJMDMEOLKJ, JKFPMJLPPCG: false, MultiMeshMaterialSwitcher.AMIAAFKDOOL.Combat);
			MFALKOMHDML__BackingField = new HHJDAHGOEAP(LLJMDMEOLKJ.transform, KHEOJPKDDPJ);
			FOKKANJMAIK__BackingField = new FKMFCFOHBLN(LLJMDMEOLKJ.transform, KHEOJPKDDPJ);
			Animator component = LLJMDMEOLKJ.GetComponent<Animator>();
			LKOEAJDIDNG__BackingField = new KMJEMIFKOOI(component, IHCHOJFOAAJ);
			JLCIPOIFFAC__BackingField = CINJEKNFILK;
			ONIDKPLJLLL = new IMMHBFHMCNC(this);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
		}
	}

	public void BFAONBCJNCE(float PHLIBECGKMO)
	{
		ACPDBHOHOEF?.Update(PHLIBECGKMO);
		LHMFELNJBPH?.Update(PHLIBECGKMO);
	}

	public void PFCMPBFODBB(float LDFDKFBCNIF, float MKLGCENPBKL, uint BNNEPNCJAHK, uint PAPJDGEPNMB, bool IEKENHGJGHD)
	{
		if (KGKLBBJNEKO != null)
		{
			DGHEKPKIGJO.FIDAKHOOELG(LDFDKFBCNIF, MKLGCENPBKL, BNNEPNCJAHK, PAPJDGEPNMB, IEKENHGJGHD);
		}
	}

	public void GCOIGGMKOHF()
	{
		DIAJIHGEOOD.Clear();
		for (int i = 0; i < APHJFHFCLKM.Lgps.Length; i++)
		{
			Lgp lgp = APHJFHFCLKM.Lgps[i];
			if (!DIAJIHGEOOD.ContainsKey(lgp.LgpType))
			{
				if (lgp.LgpObject == null)
				{
					LoggerHelper.Error($"DzAnimatedModel ModelLgpBehaviour Lgps({lgp.LgpType}) is Null");
				}
				else
				{
					DIAJIHGEOOD.Add(lgp.LgpType, new PNKNHPBGGFG(lgp.LgpObject));
				}
			}
		}
	}

	private void IKFEKJOELCN(Vector3 OPADFCOKLIM)
	{
		GDOIIMABJAF.FMFKPIGFEJD.position = OPADFCOKLIM;
		MNKAFJGFJGM(OPADFCOKLIM);
	}

	public void BGEOHDGJPOC()
	{
	}

	public void BAAPGCDOJJP()
	{
		if (KGKLBBJNEKO != null)
		{
			KGKLBBJNEKO.BAAPGCDOJJP();
		}
	}

	public void AMMKJEMOPGE(float PHLIBECGKMO)
	{
		if ((bool)LLJMDMEOLKJ)
		{
			MNKAFJGFJGM(LLJMDMEOLKJ.transform.position);
		}
	}

	private void MNKAFJGFJGM(Vector3 HIBJHKBGELE)
	{
		if (GDOIIMABJAF.HKIAHPPIIPP && GDOIIMABJAF.MAOHHLJACDI.PNPOIHHMNJD())
		{
			GDOIIMABJAF.GCKMBLNNGPO?.DJGIEFHKCNL((GBFJEBDJMMP comp, Vector3 vec) =>
			{
				comp.EFDKEBDPDIO(vec);
			}, HIBJHKBGELE);
		}
	}

	public PNKNHPBGGFG MPJKALMKEDE(PIMILFHPNJI PAPJDGEPNMB)
	{
		if (DIAJIHGEOOD == null)
		{
			LoggerHelper.Error("DzAnimatedModel GetLogicPoint is Failed, 未被初始化");
			return null;
		}
		if (!DIAJIHGEOOD.TryGetValue(PAPJDGEPNMB, out var value))
		{
			LoggerHelper.Error($"DzAnimatedModel GetLogicPoint is Failed, 无法找到节点类型 = {PAPJDGEPNMB}");
			return null;
		}
		return value;
	}

	public void AHGCLCBPJIC()
	{
		if (!LLJMDMEOLKJ)
		{
			LoggerHelper.Error("RefreshDataByLogic Error gameObject is null");
		}
	}

	public void KDOLFPLKILA(float LDFDKFBCNIF, float MKLGCENPBKL)
	{
		if (KGKLBBJNEKO != null)
		{
			Texture dILMMFILMGH = APEBDBONLFN.NEPNMLCOBMP(HICEHFOEPCO.eDisslove);
			DGHEKPKIGJO.KNEPBHAHGHF(dILMMFILMGH, LDFDKFBCNIF, MKLGCENPBKL);
		}
	}
}
