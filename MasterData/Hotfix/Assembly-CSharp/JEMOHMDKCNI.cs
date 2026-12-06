using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.Animations;

public abstract class JEMOHMDKCNI : BOJFGPGNBNC, FKIJHJBGOOL
{
	public readonly FOLIEOFGDCF FGHIOHCPJCF;

	private RuntimeAnimatorController ELEKJLNKPAN;

	private Animator MBGGIBKDDBJ;

	private BIKFOMBGOAC HKCLCDGGJGH;

	private PositionConstraint ABCEKJLMGFP;

	[CompilerGenerated]
	private RandomEmotionCtrl JAPCDJJCAIJ__BackingField;

	[CompilerGenerated]
	private Transform OADICIEMIOM__BackingField;

	[CompilerGenerated]
	private Vector3 OCIKLDIKIGN__BackingField;

	[CompilerGenerated]
	private Vector3 HNBIMCCJFOF__BackingField;

	protected List<OMHLKPAOINB> CBLEMEMIFNI;

	private JIOOIDKNHCO AIKPLDAEOAG;

	[CompilerGenerated]
	private OHMJJOBIMHE HHJEOHIFNNN__BackingField;

	public HGMCBKNLAEM KAALBFPOOKC => OHMJJOBIMHE.KAALBFPOOKC;

	public RandomEmotionCtrl DGLONCGNBNA
	{
		[CompilerGenerated]
		get
		{
			return JAPCDJJCAIJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JAPCDJJCAIJ__BackingField = value;
		}
	}

	public Transform GJBBAIJOELD
	{
		[CompilerGenerated]
		get
		{
			return OADICIEMIOM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OADICIEMIOM__BackingField = value;
		}
	}

	public Vector3 OJCMHBFMPAM
	{
		[CompilerGenerated]
		get
		{
			return OCIKLDIKIGN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OCIKLDIKIGN__BackingField = value;
		}
	}

	public Vector3 MPJEJAKBPIH
	{
		[CompilerGenerated]
		get
		{
			return HNBIMCCJFOF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HNBIMCCJFOF__BackingField = value;
		}
	}

	public IReadOnlyList<OMHLKPAOINB> JKJKJEOGMCO => CBLEMEMIFNI;

	public OHMJJOBIMHE OHMJJOBIMHE
	{
		[CompilerGenerated]
		get
		{
			return HHJEOHIFNNN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HHJEOHIFNNN__BackingField = value;
		}
	}

	protected override bool AGNHNECFBOD => FGHIOHCPJCF.AGNHNECFBOD;

	public override bool OGBAHCALEMB
	{
		get
		{
			return NHEHCKPBAGN;
		}
		set
		{
			base.OGBAHCALEMB = value;
			if (CBLEMEMIFNI == null)
			{
				return;
			}
			foreach (OMHLKPAOINB item in CBLEMEMIFNI)
			{
				if (item != null && item.JLJJLHALGAD != null)
				{
					item.OGBAHCALEMB = value;
				}
			}
		}
	}

	public void PDNFCHDDDBL(OMHLKPAOINB OHHHABIEANC)
	{
		if (OHHHABIEANC != null)
		{
			CBLEMEMIFNI.Remove(OHHHABIEANC);
		}
	}

	public override void ACCGEHLMDBC()
	{
		PHHCBNKDDML();
		base.ACCGEHLMDBC();
		foreach (OMHLKPAOINB item in CBLEMEMIFNI)
		{
			item.ACCGEHLMDBC();
		}
		if (AIKPLDAEOAG != null)
		{
			AIKPLDAEOAG.NIJCKENBIHJ();
		}
		if (HKCLCDGGJGH != null)
		{
			HKCLCDGGJGH.NIJCKENBIHJ();
		}
	}

	public Renderer IIBJCCNHIAC(int JJDBINEHHEK)
	{
		Renderer[] array = MCJFBKBCHEO.GLLIKLGKAGO(JJDBINEHHEK);
		if (array != null && array.Length != 0)
		{
			string value = KAALBFPOOKC.AGBMLGIJPOO();
			Renderer renderer = null;
			Renderer[] array2 = array;
			foreach (Renderer renderer2 in array2)
			{
				if (!(null == renderer2) && !(renderer2.gameObject == null))
				{
					string name = renderer2.gameObject.name;
					if (name.Contains(value))
					{
						return renderer2;
					}
					if (renderer == null && renderer2.gameObject.transform.parent == MCJFBKBCHEO.transform && name.IndexOf("WL_lod", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						renderer = renderer2;
					}
				}
			}
			return renderer;
		}
		return null;
	}

	public void GKAKGENMOGH(OMHLKPAOINB OHHHABIEANC)
	{
		if (OHHHABIEANC != null)
		{
			CBLEMEMIFNI.Add(OHHHABIEANC);
		}
	}

	public override void GCOIBHGFMOC(bool MNNGPDJEIKF = true)
	{
		PHHCBNKDDML();
		DGHEKPKIGJO.OGJKMGLPIMP();
		JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI;
		if (jPIBEPHOMCD == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("Model释放顺序错误");
		}
		if (MNNGPDJEIKF && jPIBEPHOMCD != null && jPIBEPHOMCD.FKNNEIIHFDK(FNBPEMFDKOM, KAALBFPOOKC, out var JFAPFGPBLIB))
		{
			jPIBEPHOMCD.MHKGEBCFAKA(KAALBFPOOKC, JFAPFGPBLIB);
		}
		base.GCOIBHGFMOC(MNNGPDJEIKF);
		if (FNBPEMFDKOM != null)
		{
			jPIBEPHOMCD?.GENJAPLEAPK(OHMJJOBIMHE, FNBPEMFDKOM, MNCGGLPHFII());
			FNBPEMFDKOM = null;
		}
		foreach (OMHLKPAOINB item in CBLEMEMIFNI)
		{
			item.GCOIBHGFMOC(MNNGPDJEIKF);
		}
		ABCEKJLMGFP = null;
		DGLONCGNBNA = null;
		OHMJJOBIMHE = default;
		if (AIKPLDAEOAG != null)
		{
			AIKPLDAEOAG.NIJCKENBIHJ();
		}
		AIKPLDAEOAG = null;
		if (HKCLCDGGJGH != null)
		{
			HKCLCDGGJGH.NIJCKENBIHJ();
		}
		HKCLCDGGJGH = null;
	}

	public PositionConstraint LLCEPKCLHLM()
	{
		if (ABCEKJLMGFP == null)
		{
			ABCEKJLMGFP = FNBPEMFDKOM.GGIKAPJFCNL<PositionConstraint>();
			return ABCEKJLMGFP;
		}
		return ABCEKJLMGFP;
	}

	protected override void IKOCNDLCPEB(Transform BBLMDLANAKJ, bool EHPOKFBPGMB, out KIOINEHAAON IINKOPCEIEO)
	{
		if (CIENNEBFEHB != null && CIENNEBFEHB.HGNEHDNOFMH == 4)
		{
			List<Renderer> list = new List<Renderer>();
			for (int i = 0; i <= 1; i++)
			{
				Renderer renderer = IIBJCCNHIAC(i);
				if (renderer != null)
				{
					list.Add(renderer);
				}
			}
			Transform transform = CGALHNDBCOK.Find("Weapon");
			if (transform != null)
			{
				Renderer[] componentsInChildren = transform.GetComponentsInChildren<Renderer>();
				foreach (Renderer item in componentsInChildren)
				{
					list.Add(item);
				}
			}
			AIKPLDAEOAG = new JIOOIDKNHCO(list);
			AIKPLDAEOAG.NNGHNNEAEMH(Singleton<JIHMNDGPNMF>.Instance.MBGKFNGPJBI());
		}
		MultiMeshMaterialSwitcher.AMIAAFKDOOL lINFGFJNNEP = (EHPOKFBPGMB ? MultiMeshMaterialSwitcher.AMIAAFKDOOL.Combat : MultiMeshMaterialSwitcher.AMIAAFKDOOL.Normal);
		JPEBBLBBPFD jPEBBLBBPFD = JPEBBLBBPFD.HKLKNDGMIDF(BBLMDLANAKJ.gameObject, KLFLCLAAAAC, FGHIOHCPJCF.HPMLIOLJFFH, lINFGFJNNEP);
		jPEBBLBBPFD.JDILFIPPPDL(FGHIOHCPJCF);
		IINKOPCEIEO = KIOINEHAAON.MPENGAFKFIL(jPEBBLBBPFD);
	}

	public virtual void KGOMPKAFNJO()
	{
	}

	protected virtual DPAAPGDMIKK MNCGGLPHFII()
	{
		return default;
	}

	protected virtual GameObject EHNKLLOKPBM(OHMJJOBIMHE KJLDMPIDMEC, KLFLCLAAAAC PAPJDGEPNMB)
	{
		return Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FLIJFAFOMKP(KJLDMPIDMEC, this);
	}

	public void POJOPDPABLL(OHMJJOBIMHE KJLDMPIDMEC, GameObject LLJMDMEOLKJ, KLFLCLAAAAC PAPJDGEPNMB)
	{
		OHMJJOBIMHE = KJLDMPIDMEC;
		OJCMHBFMPAM = KJLDMPIDMEC.CIENNEBFEHB.IMLIPDGHFHP;
		MPJEJAKBPIH = KJLDMPIDMEC.CIENNEBFEHB.DHIKLJGOBKN;
		if (!(LLJMDMEOLKJ == null))
		{
			LLJMDMEOLKJ.SetActive(value: true);
			DNOKEFJFPGD(KJLDMPIDMEC.CIENNEBFEHB, PAPJDGEPNMB, LLJMDMEOLKJ, OBKPJFDACDL: false);
			DGLONCGNBNA = LLJMDMEOLKJ.GetComponentInChildren<RandomEmotionCtrl>();
		}
	}

	private void PHHCBNKDDML()
	{
		if (!(ELEKJLNKPAN == null))
		{
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.BDAKCEJPGGK.HFLNINNCPIK(MBGGIBKDDBJ);
			if (MBGGIBKDDBJ != null && MBGGIBKDDBJ.runtimeAnimatorController == ELEKJLNKPAN)
			{
				MBGGIBKDDBJ.runtimeAnimatorController = null;
			}
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ELEKJLNKPAN);
			ELEKJLNKPAN = null;
			MBGGIBKDDBJ = null;
		}
	}

	protected JEMOHMDKCNI(FOLIEOFGDCF AJCECMHHPDG)
		: base(AJCECMHHPDG.GPNEDNDNELJ)
	{
		FGHIOHCPJCF = AJCECMHHPDG;
		CBLEMEMIFNI = new List<OMHLKPAOINB>();
	}

	private RuntimeAnimatorController CIPKFDOPJPM(OHMJJOBIMHE KJLDMPIDMEC, bool HMGCGPEGJNL, bool GKBBIJKAJJF, out string AIAFJJENNMK, out bool DJILECOCMMF)
	{
		DJILECOCMMF = false;
		RuntimeAnimatorController runtimeAnimatorController = CPHDGBPDNHH(KJLDMPIDMEC, HMGCGPEGJNL, GKBBIJKAJJF, out AIAFJJENNMK);
		if (runtimeAnimatorController != null || !HMGCGPEGJNL || string.IsNullOrEmpty(AIAFJJENNMK))
		{
			return runtimeAnimatorController;
		}
		string arg = AIAFJJENNMK;
		runtimeAnimatorController = CPHDGBPDNHH(KJLDMPIDMEC, HMGCGPEGJNL: false, GKBBIJKAJJF, out AIAFJJENNMK);
		if (runtimeAnimatorController != null)
		{
			DJILECOCMMF = true;
			LoggerHelper.Error($"Generated animator controller not found. ModelId: {KJLDMPIDMEC.CIENNEBFEHB.BJHIGAPDGBP}, path: {arg}; loaded non-generated controller: {AIAFJJENNMK}.");
		}
		return runtimeAnimatorController;
	}

	public void DNOKEFJFPGD(OHMJJOBIMHE KJLDMPIDMEC, KLFLCLAAAAC PAPJDGEPNMB, bool FHADDEDEOGD = true, bool EHPOKFBPGMB = true)
	{
		OHMJJOBIMHE = KJLDMPIDMEC;
		OJCMHBFMPAM = KJLDMPIDMEC.CIENNEBFEHB.IMLIPDGHFHP;
		MPJEJAKBPIH = KJLDMPIDMEC.CIENNEBFEHB.DHIKLJGOBKN;
		if (KJLDMPIDMEC.CIENNEBFEHB.IOFEFLCDKNN == 102 && PAPJDGEPNMB != KLFLCLAAAAC.eBeacon)
		{
			HKCLCDGGJGH = new BIKFOMBGOAC(this);
		}
		GameObject gameObject = EHNKLLOKPBM(KJLDMPIDMEC, PAPJDGEPNMB);
		if (!(gameObject == null))
		{
			if (KJLDMPIDMEC.DILOAJEMLCP)
			{
				JJIHCAPFEHO.DNLNIPPENFN(gameObject);
			}
			ReplaceableModel component = gameObject.GetComponent<ReplaceableModel>();
			if (component != null)
			{
				component.GCOIBHGFMOC();
				component.MPAKJOFPDHC();
			}
			gameObject.SetActive(value: true);
			DNOKEFJFPGD(KJLDMPIDMEC.CIENNEBFEHB, PAPJDGEPNMB, gameObject, OBKPJFDACDL: true, FHADDEDEOGD, EHPOKFBPGMB);
			if (OJCMHBFMPAM.x == 0f || OJCMHBFMPAM.y == 0f || OJCMHBFMPAM.z == 0f)
			{
				Debug.LogError(string.Format("模型{0}  ModelConfig id = {1} 缩放值异常 {2} {3} = {4}", gameObject.name, KJLDMPIDMEC.CIENNEBFEHB.BJHIGAPDGBP, OJCMHBFMPAM, "ModelScale", KJLDMPIDMEC.CIENNEBFEHB.IMLIPDGHFHP), gameObject);
			}
			gameObject.transform.localScale = OJCMHBFMPAM;
			DGLONCGNBNA = gameObject.GetComponentInChildren<RandomEmotionCtrl>();
		}
	}

	public void BOFCADAPIDH(bool OLNJLCGMCGL, float JELGPKFKGMN)
	{
		GameObject gameObject = FGHIOHCPJCF?.JILALONNJLE?.JLJJLHALGAD as GameObject;
		if ((bool)gameObject)
		{
			DitherSetting ditherSetting = gameObject.GGIKAPJFCNL<DitherSetting>();
			if (OLNJLCGMCGL)
			{
				ditherSetting.shouldHolographic = true;
				ditherSetting.holographicIntensity = 0.33f;
				ditherSetting.holographicIntensity = JELGPKFKGMN;
				ditherSetting.holographicWidth = 10f;
			}
			else
			{
				ditherSetting.shouldHolographic = false;
				ditherSetting.holographicIntensity = 0f;
				ditherSetting.holographicWidth = 10f;
			}
			ditherSetting.APNGOKOPEDD();
		}
	}

	public override void Update()
	{
		base.Update();
		foreach (OMHLKPAOINB item in CBLEMEMIFNI)
		{
			item.Update();
		}
		if (HKCLCDGGJGH != null)
		{
			HKCLCDGGJGH?.IAOOLHKJEIM();
		}
	}

	protected void CODPONIKPAG(Animator JODIKCJCEIP, OHMJJOBIMHE KJLDMPIDMEC)
	{
		if (JODIKCJCEIP.runtimeAnimatorController != null)
		{
			return;
		}
		bool hMGCGPEGJNL = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.BDAKCEJPGGK.FMHDOCKNKHF;
		bool gKBBIJKAJJF = FGHIOHCPJCF.BNFMIPDHKBK > 0;
		RuntimeAnimatorController runtimeAnimatorController = CIPKFDOPJPM(KJLDMPIDMEC, hMGCGPEGJNL, gKBBIJKAJJF, out var AIAFJJENNMK, out var DJILECOCMMF);
		if (!(runtimeAnimatorController == null))
		{
			ELEKJLNKPAN = runtimeAnimatorController;
			MBGGIBKDDBJ = JODIKCJCEIP;
			JODIKCJCEIP.runtimeAnimatorController = runtimeAnimatorController;
			if (!DJILECOCMMF)
			{
				Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.BDAKCEJPGGK.AHDDONHNGMP(JODIKCJCEIP, AIAFJJENNMK, INAIKEAGFEP: false);
			}
		}
	}

	private RuntimeAnimatorController CPHDGBPDNHH(OHMJJOBIMHE KJLDMPIDMEC, bool HMGCGPEGJNL, bool GKBBIJKAJJF, out string AIAFJJENNMK)
	{
		AIAFJJENNMK = Singleton<JIHMNDGPNMF>.Instance.OKLEOMICCGO(KJLDMPIDMEC.CIENNEBFEHB, KJLDMPIDMEC.KAALBFPOOKC, HMGCGPEGJNL, GKBBIJKAJJF);
		if (string.IsNullOrEmpty(AIAFJJENNMK))
		{
			return null;
		}
		RuntimeAnimatorController runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(AIAFJJENNMK);
		if (runtimeAnimatorController != null)
		{
			return runtimeAnimatorController;
		}
		string text = Singleton<JIHMNDGPNMF>.Instance.OKLEOMICCGO(KJLDMPIDMEC.CIENNEBFEHB, KJLDMPIDMEC.KAALBFPOOKC, HMGCGPEGJNL, GKBBIJKAJJF, JCBBEFCBIGO: true);
		if (string.IsNullOrEmpty(text) || text == AIAFJJENNMK)
		{
			return null;
		}
		runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(text);
		if (runtimeAnimatorController != null)
		{
			LoggerHelper.Error($"Low-quality animator controller not found. ModelId: {KJLDMPIDMEC.CIENNEBFEHB.BJHIGAPDGBP}, path: {AIAFJJENNMK}; loaded normal controller: {text}.");
			AIAFJJENNMK = text;
		}
		return runtimeAnimatorController;
	}

	public virtual void ACEIALCAGCA(float FFABEPFMOEI)
	{
	}

	protected override void HGNLOOCFFKE(Transform BBLMDLANAKJ)
	{
		base.HGNLOOCFFKE(BBLMDLANAKJ);
		if (APHJFHFCLKM != null)
		{
			GJBBAIJOELD = FNBPEMFDKOM.transform.Find("summond");
		}
	}
}
