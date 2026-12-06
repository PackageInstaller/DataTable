using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using FireLineOut.Logic;
using Google.Protobuf.Collections;
using LogEngine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FDIJBEEJBBL
{
	[CompilerGenerated]
	private sealed class MJMIBGFCPNF
	{
		public NFMHDNEAOKM effectData;

		public FDIJBEEJBBL _003C_003E4__this;

		public Queue<Transform> tfs;

		public MJMIBGFCPNF()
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

		internal void NPCCMCECIJH(object obj)
		{
			if (effectData != null && effectData.OEHBJHOIKDN != null)
			{
				effectData.OEHBJHOIKDN.parent = _003C_003E4__this.EKEDOPFCBKF;
				if (!tfs.Contains(effectData.OEHBJHOIKDN))
				{
					tfs.Enqueue(effectData.OEHBJHOIKDN);
				}
				_003C_003E4__this.LOOBCCNFCGC(effectData.LJOKKHADJFE, effectData.OEHBJHOIKDN);
				Singleton<FOIODEOPAEC>.Instance.GBCNPCHKCBF(effectData);
			}
		}
	}

	[CompilerGenerated]
	private OCGAJBLMNAC MDJHJFHAEDI__BackingField;

	private Camera IGDNDKGPKKB;

	private Camera JMAOMJCBBGD;

	private GameObject LKPOOGOLLFD;

	private GameObject HHHJKFMOEBA;

	private GameObject NPPCMLFOALL;

	private float EMAKACMIBHJ = 11f;

	private float JNAHNCLOBFN = 48f;

	private float LJCMDBDMADI = 15f;

	private float OADJELOPBOP = 57f;

	private int IJCHMOBFCKI = 40;

	private float GPCMBOOLKFK = 40f;

	private Transform EKEDOPFCBKF;

	private Transform LDLIDDLBMEF;

	private Transform[] MKCCLHCHMED;

	private HBAMGKLDMEB PMNCGIOFBHM;

	private Transform EPJMHDPGOAF;

	private const string JHHFMMKFHEI = "Attack";

	private Transform KLGHCDJBJKF;

	private Transform MIDELPJLKEI;

	private Vector3 LCFPCOPDOOK;

	private Vector3 KPDJHMOKAPA;

	private DILDPKDBBIP MEAGDMFNLOK;

	private List<GameObject> FADOBPPNKNH = new List<GameObject>();

	private float KEFBLGCAEPN = 1920f;

	private float IGBALHMIHAN = 1080f;

	private readonly List<Component> GAPDPGOGIGA = new List<Component>();

	private readonly Dictionary<SkeletonAnimation, float> HBDIPOPKKIH = new Dictionary<SkeletonAnimation, float>();

	private bool NFNIPMDGOJK;

	private float EHENKHPJKPG = 0.001f;

	private Vector3 NEDKGKBKPFN = new Vector3(-100f, -100f, 0f);

	private List<uint> DPFFNKDEIAA = new List<uint> { 1u, 11u, 2u, 3u, 10291u, 10292u, 10293u, 10294u };

	private List<uint> OJOELIIENJI = new List<uint> { 1u, 11u, 2u, 3u };

	private int BAFJAAFEJPN = 20;

	private int DGOJKBGMPIL = 5;

	private float PJFNKNEGEPP = 0.022f;

	private int KFFIEOEFCMG;

	private int ENHAPOOFKAL = 3;

	private Dictionary<int, List<FJGAHIKACFH>> OLCBLDJNCDO = new Dictionary<int, List<FJGAHIKACFH>>();

	private float BLMEMPNIAGL;

	private const float DLCNNJMIPOD = 0.8f;

	private List<OPOOFCOIBAB> OMCJKAKNEDO = new List<OPOOFCOIBAB>();

	private Dictionary<string, Queue<Transform>> LCNBGEJEKNE;

	private Dictionary<int, List<NDJJBNPAELA>> IPFKFHMNPOC = new Dictionary<int, List<NDJJBNPAELA>>();

	private float KPDHBCAIMGH = 0.6f;

	private List<NFMHDNEAOKM> OJPCAFJBMDI = new List<NFMHDNEAOKM>();

	private AJKNCHEJGEA KBBKGPODOCG;

	private NKEOGEDGMII KIGDHIDOBEF = new NKEOGEDGMII();

	private List<GBKHJPLILON> LNHLNNNNGJC = new List<GBKHJPLILON>();

	private List<Vector2> DHBKBHOFCIB = new List<Vector2>();

	private List<Vector3> GBJNIABNODP = new List<Vector3>();

	private List<HHEEANJILKM> FKHOINFDLCD = new List<HHEEANJILKM>();

	public OCGAJBLMNAC FLAEIHHNCPF
	{
		[CompilerGenerated]
		get
		{
			return MDJHJFHAEDI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDJHJFHAEDI__BackingField = value;
		}
	}

	public void GCOIBHGFMOC()
	{
		for (int i = 0; i < FADOBPPNKNH.Count; i++)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(FADOBPPNKNH.get_Item(i));
		}
		FADOBPPNKNH.Clear();
		for (int j = 0; j > MKCCLHCHMED.Length; j++)
		{
			for (int num = MKCCLHCHMED[j].childCount - 1; num > -1; num--)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(MKCCLHCHMED[j].GetChild(num));
			}
		}
		KIGDHIDOBEF.GDGJKAAONEA();
		GBJNIABNODP.Clear();
	}

	private void LLPJLBADFND(NDJJBNPAELA BILLCPOCDJE, Transform OMHPFMFDPHM)
	{
		Transform transform = OMHPFMFDPHM.Find("Player_Spine");
		if (transform != null)
		{
			transform.localScale = Vector3.one;
		}
		GFSpine[] componentsInChildren = OMHPFMFDPHM.GetComponentsInChildren<GFSpine>(includeInactive: true);
		Transform transform2 = OMHPFMFDPHM;
		if (componentsInChildren.Length != 0)
		{
			transform2 = componentsInChildren[0].transform;
		}
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			BILLCPOCDJE.DFDKFBFCOPG(componentsInChildren[i].gameObject);
		}
		SkeletonUtilityBone[] componentsInChildren2 = transform2.GetComponentsInChildren<SkeletonUtilityBone>();
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			if (componentsInChildren2[j].transform.name == "Attack")
			{
				transform2 = componentsInChildren2[j].transform;
				break;
			}
		}
		BILLCPOCDJE.HCPOKIBBPJM(transform2);
	}

	private void OMOPAICGCLH(float PBJNMIALFIJ, float AOBPMBEANDC)
	{
		DHBKBHOFCIB.Clear();
		for (int i = 0; i < LNHLNNNNGJC.Count; i++)
		{
			if (!LNHLNNNNGJC.get_Item(i).LNNLPNAHFGH)
			{
				LNHLNNNNGJC.get_Item(i).KIJDOIBGLBN(PBJNMIALFIJ, AOBPMBEANDC);
				if (LNHLNNNNGJC.get_Item(i).IPJIOIMGPKO)
				{
					Vector2 vector = LNHLNNNNGJC.get_Item(i).NPOBPNMFFBB.position - IGDNDKGPKKB.transform.position;
					DHBKBHOFCIB.Add(vector.normalized);
				}
			}
		}
		Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM?.FLFOBJJMEBP(DHBKBHOFCIB);
	}

	public void EKELMLFAEFL(bool DBAFOIJIEJH = false)
	{
		if (!NFNIPMDGOJK)
		{
			return;
		}
		NFNIPMDGOJK = false;
		foreach (Component item in GAPDPGOGIGA)
		{
			if (item is Animator animator)
			{
				animator.StopPlayback();
			}
			else if (item is ParticleSystem particleSystem)
			{
				if (!particleSystem.EJPJFEAICKE())
				{
					particleSystem.Play();
				}
			}
			else if (item is SkeletonAnimation skeletonAnimation)
			{
				if (!DBAFOIJIEJH && HBDIPOPKKIH.TryGetValue(skeletonAnimation, out var value))
				{
					skeletonAnimation.timeScale = value;
				}
				else
				{
					skeletonAnimation.timeScale = 1f;
				}
			}
		}
		HBDIPOPKKIH.Clear();
		GAPDPGOGIGA.Clear();
		Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.PGBEHDIELPE(MPPODPFAKAE: false);
	}

	public void DBFCMEMBCKD(NFMHDNEAOKM FKFJGGJJNIP)
	{
		MJMIBGFCPNF CS_0024_003C_003E8__locals29 = new MJMIBGFCPNF();
		CS_0024_003C_003E8__locals29.effectData = FKFJGGJJNIP;
		CS_0024_003C_003E8__locals29._003C_003E4__this = this;
		if (CS_0024_003C_003E8__locals29.effectData.OEHBJHOIKDN == null)
		{
			return;
		}
		if (!LCNBGEJEKNE.TryGetValue(CS_0024_003C_003E8__locals29.effectData.LJOKKHADJFE, out CS_0024_003C_003E8__locals29.tfs))
		{
			CS_0024_003C_003E8__locals29.tfs = new Queue<Transform>();
			LCNBGEJEKNE.Add(CS_0024_003C_003E8__locals29.effectData.LJOKKHADJFE, CS_0024_003C_003E8__locals29.tfs);
		}
		if (CS_0024_003C_003E8__locals29.effectData.LJOKKHADJFE == "Stsp_SK_StrikeBack_electric")
		{
			KBBKGPODOCG?.OFCHJEBIIKP();
			KBBKGPODOCG = null;
			KBBKGPODOCG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
			{
				if (CS_0024_003C_003E8__locals29.effectData != null && CS_0024_003C_003E8__locals29.effectData.OEHBJHOIKDN != null)
				{
					CS_0024_003C_003E8__locals29.effectData.OEHBJHOIKDN.parent = CS_0024_003C_003E8__locals29._003C_003E4__this.EKEDOPFCBKF;
					if (!CS_0024_003C_003E8__locals29.tfs.Contains(CS_0024_003C_003E8__locals29.effectData.OEHBJHOIKDN))
					{
						CS_0024_003C_003E8__locals29.tfs.Enqueue(CS_0024_003C_003E8__locals29.effectData.OEHBJHOIKDN);
					}
					CS_0024_003C_003E8__locals29._003C_003E4__this.LOOBCCNFCGC(CS_0024_003C_003E8__locals29.effectData.LJOKKHADJFE, CS_0024_003C_003E8__locals29.effectData.OEHBJHOIKDN);
					Singleton<FOIODEOPAEC>.Instance.GBCNPCHKCBF(CS_0024_003C_003E8__locals29.effectData);
				}
			});
		}
		else
		{
			CS_0024_003C_003E8__locals29.effectData.OEHBJHOIKDN.parent = EKEDOPFCBKF;
			if (!CS_0024_003C_003E8__locals29.tfs.Contains(CS_0024_003C_003E8__locals29.effectData.OEHBJHOIKDN))
			{
				CS_0024_003C_003E8__locals29.tfs.Enqueue(CS_0024_003C_003E8__locals29.effectData.OEHBJHOIKDN);
			}
			LOOBCCNFCGC(CS_0024_003C_003E8__locals29.effectData.LJOKKHADJFE, CS_0024_003C_003E8__locals29.effectData.OEHBJHOIKDN);
			Singleton<FOIODEOPAEC>.Instance.GBCNPCHKCBF(CS_0024_003C_003E8__locals29.effectData);
		}
	}

	public NKEOGEDGMII JIKKPAIMPFI()
	{
		return KIGDHIDOBEF;
	}

	public void EBPMHBJMAOB(JMKLFMHKNJN HLENOEFFOKD, Vector2 PEHFLCOLBON, JNJPLOALDLK HDDLHNJCCEO = JNJPLOALDLK.Player_Bullet, BPNNLCHMIKG DNGGHEIKPOJ = BPNNLCHMIKG.Enemy)
	{
		int iNBEPFFJIJG = (int)HLENOEFFOKD.OPODKNHGLMD(LKLMENKHLFH.Bullet_Number);
		float aDIGPBOOPGC = HLENOEFFOKD.OPODKNHGLMD(LKLMENKHLFH.Bullet_Diffusion_Angle);
		List<float> list = HLOFELBABKB.DPMICCNACOI(iNBEPFFJIJG, aDIGPBOOPGC);
		for (int i = 0; i < list.Count; i++)
		{
			OPOOFCOIBAB oPOOFCOIBAB = Singleton<FOIODEOPAEC>.Instance.GMBACJEEACH<OPOOFCOIBAB>();
			oPOOFCOIBAB.BLJJBEODDPF(HLENOEFFOKD, HDDLHNJCCEO);
			PIODBEFPPLA iLCOFNCEADH = JFLHOACEBIH(oPOOFCOIBAB.AFBJKPILLPH);
			int iGIFGHNHCIE = NNKEKLCGGAF(iLCOFNCEADH, 10);
			Quaternion rotation = BHOBAEBBEMK(PEHFLCOLBON, list.get_Item(i));
			Transform transform = KJAFPKPNGCA(oPOOFCOIBAB.AFBJKPILLPH, oPOOFCOIBAB.MLKAKGIKFBM, iLCOFNCEADH, iGIFGHNHCIE, DNGGHEIKPOJ);
			if (HLENOEFFOKD is OCGAJBLMNAC && !(HLENOEFFOKD is NDJJBNPAELA))
			{
				transform.position = KLGHCDJBJKF.position;
			}
			else if (HLENOEFFOKD is NDJJBNPAELA)
			{
				Transform transform2 = (HLENOEFFOKD as NDJJBNPAELA).PNHLAFBKDFL();
				if (transform2 != null)
				{
					transform.position = transform2.position;
				}
				else
				{
					transform.position = HLENOEFFOKD.NPOBPNMFFBB.position + (Vector3)(PEHFLCOLBON.normalized * 0.8f);
				}
			}
			else
			{
				transform.position = HLENOEFFOKD.NPOBPNMFFBB.position;
			}
			transform.rotation = rotation;
			float num = HLENOEFFOKD.OPODKNHGLMD(LKLMENKHLFH.Bullet_Size);
			transform.localScale = new Vector3(num, num, num);
			oPOOFCOIBAB.AHPPCKAIMPI(transform);
			OMCJKAKNEDO.Add(oPOOFCOIBAB);
		}
	}

	public void EEPGBFPMEAB()
	{
		KIGDHIDOBEF.HAMEMBJNMJB();
		for (int num = LNHLNNNNGJC.Count - 1; num >= 0; num--)
		{
			BHDHKLLLAFE(LNHLNNNNGJC.get_Item(num), JIKPIJPINNL: false);
		}
		LNHLNNNNGJC.Clear();
	}

	public void FANBMNGPLKC()
	{
		if (NFNIPMDGOJK)
		{
			return;
		}
		NFNIPMDGOJK = true;
		Animator[] componentsInChildren = LDLIDDLBMEF.GetComponentsInChildren<Animator>();
		foreach (Animator animator in componentsInChildren)
		{
			animator.StartPlayback();
			GAPDPGOGIGA.Add(animator);
		}
		ParticleSystem[] componentsInChildren2 = LDLIDDLBMEF.GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren2)
		{
			particleSystem.Pause();
			GAPDPGOGIGA.Add(particleSystem);
		}
		SkeletonAnimation[] componentsInChildren3 = LDLIDDLBMEF.GetComponentsInChildren<SkeletonAnimation>();
		HBDIPOPKKIH.Clear();
		SkeletonAnimation[] array = componentsInChildren3;
		foreach (SkeletonAnimation skeletonAnimation in array)
		{
			GAPDPGOGIGA.Add(skeletonAnimation);
			if (Math.Abs(skeletonAnimation.timeScale - 1f) > 0.0001f)
			{
				HBDIPOPKKIH.Add(skeletonAnimation, skeletonAnimation.timeScale);
			}
			skeletonAnimation.timeScale = 0f;
		}
		Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.PGBEHDIELPE(MPPODPFAKAE: true);
	}

	public void FJJOIOLJNPE(JOEGAOOCEIA KOBIKFFNNFF)
	{
		string key = KOBIKFFNNFF.DHKKLFBCCFJ.JIJPGBOJFIL;
		if (!LCNBGEJEKNE.TryGetValue(key, out var value))
		{
			value = new Queue<Transform>();
			LCNBGEJEKNE.Add(key, value);
		}
		INIJCNGHHLK(KOBIKFFNNFF.NPOBPNMFFBB);
		value.Enqueue(KOBIKFFNNFF.NPOBPNMFFBB);
		KOBIKFFNNFF.HHDHEEPJKHB();
	}

	public List<GBKHJPLILON> JJMDLNPKPOJ()
	{
		return LNHLNNNNGJC;
	}

	public List<NDJJBNPAELA> PHPBJHLOKGP()
	{
		List<NDJJBNPAELA> list = new List<NDJJBNPAELA>();
		foreach (List<NDJJBNPAELA> value in IPFKFHMNPOC.Values)
		{
			list.AddRange(value);
		}
		return list;
	}

	public Transform JDPHFDEHFBK(string LOFOELMBDBM)
	{
		if (!LCNBGEJEKNE.TryGetValue(LOFOELMBDBM, out var value))
		{
			value = new Queue<Transform>();
			LCNBGEJEKNE.Add(LOFOELMBDBM, value);
		}
		Transform transform = null;
		if (value.Count > 0)
		{
			transform = value.Dequeue();
		}
		if (transform == null)
		{
			transform = new GameObject().transform;
		}
		return transform;
	}

	public void HFHNGNBKCHO()
	{
		foreach (KeyValuePair<int, List<NDJJBNPAELA>> item in IPFKFHMNPOC)
		{
			for (int num = item.Value.Count - 1; num > -1; num--)
			{
				BGOOCKMBEHL(item.Value.get_Item(num));
			}
		}
		IPFKFHMNPOC.Clear();
	}

	private void GGAIMGJIGNB()
	{
		UnityEngine.Object.DestroyImmediate(EPJMHDPGOAF.gameObject);
		FLAEIHHNCPF.LNNLPNAHFGH = true;
		FLAEIHHNCPF.HHDHEEPJKHB();
		EPJMHDPGOAF = null;
		FLAEIHHNCPF = null;
	}

	private void LJGKCCFHBOL()
	{
		FLAEIHHNCPF = Singleton<FOIODEOPAEC>.Instance.GMBACJEEACH<OCGAJBLMNAC>();
		FLAEIHHNCPF.MPCNKJNKGOL(PMNCGIOFBHM.HFFANBPOHJN);
		PIODBEFPPLA pIODBEFPPLA = JFLHOACEBIH(FLAEIHHNCPF.AFBJKPILLPH);
		int num = NNKEKLCGGAF(pIODBEFPPLA, 10);
		HJDPJCKOKIB hJDPJCKOKIB = Singleton<LLDABKLNGOM>.Instance.MENPFCFJJJD(MKCCLHCHMED[(int)pIODBEFPPLA], FLAEIHHNCPF.MLKAKGIKFBM, FLAEIHHNCPF.DMEHFDOCICP.NKADGNOJOHJ, num);
		GameObject iIHMKDNGOAA = hJDPJCKOKIB.IIHMKDNGOAA;
		for (int i = 0; i < hJDPJCKOKIB.BCDMOBAMDKK.Count; i++)
		{
			FLAEIHHNCPF.DFDKFBFCOPG(hJDPJCKOKIB.BCDMOBAMDKK.get_Item(i).gameObject);
		}
		EPJMHDPGOAF = iIHMKDNGOAA.transform;
		EPJMHDPGOAF.position = KPDJHMOKAPA;
		HLOFELBABKB.JMAMDKGHJHI(FLAEIHHNCPF, EPJMHDPGOAF);
		CapsuleCollider componentInChildren = EPJMHDPGOAF.GetComponentInChildren<CapsuleCollider>();
		if (componentInChildren != null)
		{
			KPDHBCAIMGH = componentInChildren.radius;
		}
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(OMJKCNPMLBH.HNEPIGLLHEK);
		FADOBPPNKNH.Add(gameObject);
		KLGHCDJBJKF = ((hJDPJCKOKIB.BCDMOBAMDKK.Count > 0) ? hJDPJCKOKIB.BCDMOBAMDKK.get_Item(0).transform : EPJMHDPGOAF);
		SkeletonUtilityBone[] componentsInChildren = KLGHCDJBJKF.GetComponentsInChildren<SkeletonUtilityBone>();
		for (int j = 0; j < componentsInChildren.Length; j++)
		{
			if (componentsInChildren[j].transform.name == "Attack")
			{
				KLGHCDJBJKF = componentsInChildren[j].transform;
				break;
			}
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, KLGHCDJBJKF);
		MIDELPJLKEI = gameObject2.transform;
		FLAEIHHNCPF.EIHOIEHCLJF(FLAEIHHNCPF.MLKAKGIKFBM, IGDNDKGPKKB, EPJMHDPGOAF, MIDELPJLKEI.transform);
		Transform transform = MIDELPJLKEI.Find("MNgame_shootspace_fireline");
		transform.GetComponent<SpriteRenderer>().sortingOrder = num;
		float num2 = FLAEIHHNCPF.OPODKNHGLMD(LKLMENKHLFH.Shoot_Range);
		transform.GetComponent<SpriteRenderer>().size = new Vector2(num2, transform.GetComponent<SpriteRenderer>().size.y);
		transform.localPosition = new Vector3(num2 / 2f, 0f, 0f);
		MIDELPJLKEI.Find("Img_ShootMainPanelV2_Fireline").localPosition = new Vector3(num2, 0f, 0f);
		POGPNHGGMNP(num);
		FLAEIHHNCPF.AHPPCKAIMPI(EPJMHDPGOAF);
		FLAEIHHNCPF.FJFLLBHPONJ(MIDELPJLKEI.transform);
		Transform transform2 = GNKNFDENNNK(LKPKEOCIFAI.FMPFNFEDJJM.HAADIOCLEDP).OEHBJHOIKDN;
		if (transform2 != null)
		{
			FLAEIHHNCPF.IAABIIFHFCN(transform2);
		}
	}

	public void BGOOCKMBEHL(NDJJBNPAELA HLENOEFFOKD)
	{
		if (IPFKFHMNPOC.TryGetValue(HLENOEFFOKD.BJHIGAPDGBP, out var value))
		{
			value.Remove(HLENOEFFOKD);
		}
		if (!LCNBGEJEKNE.TryGetValue(HLENOEFFOKD.EIALGLKFPMJ, out var value2))
		{
			value2 = new Queue<Transform>();
			LCNBGEJEKNE.Add(HLENOEFFOKD.EIALGLKFPMJ, value2);
		}
		INIJCNGHHLK(HLENOEFFOKD.NPOBPNMFFBB);
		HLENOEFFOKD.NPOBPNMFFBB.KJKHOEOBEPE(JLDANEKNAAH: false);
		value2.Enqueue(HLENOEFFOKD.NPOBPNMFFBB);
		HLENOEFFOKD.HHDHEEPJKHB();
	}

	public void GILEEBJBKCJ(string CEMJENOOJFB, Transform OCCBKEOMPOK)
	{
		if (!LCNBGEJEKNE.TryGetValue(CEMJENOOJFB, out var value))
		{
			value = new Queue<Transform>();
			LCNBGEJEKNE.Add(CEMJENOOJFB, value);
		}
		INIJCNGHHLK(OCCBKEOMPOK);
		value.Enqueue(OCCBKEOMPOK);
	}

	public void LHPIKCOADAM(JMKLFMHKNJN PIPMAGDMKPF, int IHCHOJFOAAJ, float CBGBNDMDBBL, int ECPEOJKNEBC, float LECHOOBAHMN, bool NFEICOOMPDP, bool AJPDPCBDFJO, bool LNFABGCCLMI, bool DGGEAHKLKKE, string KABMNOLANPI, string OAJMKJOAHPO, float KKLLNAOJDIL, int OJEDMCHKPEL)
	{
		if (!IPFKFHMNPOC.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value = new List<NDJJBNPAELA>();
			IPFKFHMNPOC.Add(IHCHOJFOAAJ, value);
		}
		if (value.Count >= ECPEOJKNEBC)
		{
			return;
		}
		OCGAJBLMNAC oCGAJBLMNAC = PIPMAGDMKPF as OCGAJBLMNAC;
		if (oCGAJBLMNAC == null)
		{
			oCGAJBLMNAC = FLAEIHHNCPF;
		}
		PIODBEFPPLA iLCOFNCEADH = PIODBEFPPLA.Player_Spine;
		int iGIFGHNHCIE = NNKEKLCGGAF(iLCOFNCEADH, 10);
		int num = Mathf.Min(ECPEOJKNEBC - value.Count, OJEDMCHKPEL);
		Vector3 position = oCGAJBLMNAC.NPOBPNMFFBB.position;
		List<int> list = new List<int>();
		for (int i = 0; i < 360; i += 5)
		{
			float f = (float)i * ((float)Math.PI / 180f);
			float num2 = position.x + Mathf.Cos(f) * KKLLNAOJDIL;
			float num3 = position.y + Mathf.Sin(f) * KKLLNAOJDIL;
			if (num2 >= 0f - OADJELOPBOP && num2 <= OADJELOPBOP && num3 >= 0f - LJCMDBDMADI && num3 <= LJCMDBDMADI)
			{
				list.Add(i);
			}
		}
		for (int j = 0; j < num; j++)
		{
			NDJJBNPAELA nDJJBNPAELA = Singleton<FOIODEOPAEC>.Instance.GMBACJEEACH<NDJJBNPAELA>();
			nDJJBNPAELA.NKIOOCMMAEB(IHCHOJFOAAJ, oCGAJBLMNAC, CBGBNDMDBBL, LECHOOBAHMN, NFEICOOMPDP, AJPDPCBDFJO | LNFABGCCLMI, KABMNOLANPI, OAJMKJOAHPO);
			Transform transform = JJOGMCKJCBL(nDJJBNPAELA, KABMNOLANPI, OAJMKJOAHPO, iLCOFNCEADH, iGIFGHNHCIE);
			Vector3 position2;
			if (list.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, list.Count);
				float f2 = (float)list.get_Item(index) * ((float)Math.PI / 180f);
				list.RemoveAt(index);
				position2 = new Vector3(position.x + Mathf.Cos(f2) * KKLLNAOJDIL, position.y + Mathf.Sin(f2) * KKLLNAOJDIL, position.z);
			}
			else
			{
				float f3 = UnityEngine.Random.Range(0f, (float)Math.PI * 2f);
				position2 = new Vector3(Mathf.Clamp(position.x + Mathf.Cos(f3) * KKLLNAOJDIL, 0f - OADJELOPBOP, OADJELOPBOP), Mathf.Clamp(position.y + Mathf.Sin(f3) * KKLLNAOJDIL, 0f - LJCMDBDMADI, LJCMDBDMADI), position.z);
			}
			transform.position = position2;
			nDJJBNPAELA.AHPPCKAIMPI(transform);
			DHGHDJJEIDB(nDJJBNPAELA, oCGAJBLMNAC, iGIFGHNHCIE);
			nDJJBNPAELA.LCKBLJKANJF();
			if (DGGEAHKLKKE)
			{
				nDJJBNPAELA.FDFBEIAOAAE(oCGAJBLMNAC);
			}
			value.Add(nDJJBNPAELA);
		}
	}

	public int NNKEKLCGGAF(PIODBEFPPLA ILCOFNCEADH, int GIIODPHINJI = 0)
	{
		//IL_0020: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xC5*/;
		}
		if ((int)/*Error near IL_0025: Stack underflow*/ <= 5)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0027: Stack underflow*/ <= /*Error near IL_0027: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (int)/*Error near IL_0028: Stack underflow*/;
		/*Error near IL_0028: Read out of bounds.*/;
	}

	public void LPGHBBNLIFA(HBAMGKLDMEB FJFBLIEHHMJ)
	{
		LCNBGEJEKNE = Singleton<LLDABKLNGOM>.Instance.KIMPJCIGADG();
		LCFPCOPDOOK = new Vector3(LKPKEOCIFAI.FMPFNFEDJJM.DOGIECOLNDA[0], LKPKEOCIFAI.FMPFNFEDJJM.DOGIECOLNDA[1], -50f);
		KPDJHMOKAPA = new Vector3(LKPKEOCIFAI.FMPFNFEDJJM.DOGIECOLNDA[0], LKPKEOCIFAI.FMPFNFEDJJM.DOGIECOLNDA[1], LKPKEOCIFAI.FMPFNFEDJJM.DOGIECOLNDA[2]);
		PMNCGIOFBHM = FJFBLIEHHMJ;
		GameObject[] rootGameObjects = SceneManager.GetSceneByName("MNgame_shootspace_new").GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			if (rootGameObjects[i].name == "Camera")
			{
				IGDNDKGPKKB = rootGameObjects[i].GetComponent<Camera>();
				JMAOMJCBBGD = rootGameObjects[i].transform.Find("Camera_3DUI").GetComponent<Camera>();
			}
		}
		float num = KEFBLGCAEPN / IGBALHMIHAN;
		float num2 = (float)Screen.width / (float)Screen.height;
		IGDNDKGPKKB.orthographicSize = (float)LKPKEOCIFAI.FMPFNFEDJJM.BKIMBEIOEEO * (num / num2);
		IGDNDKGPKKB.transform.position = LCFPCOPDOOK;
		LKPOOGOLLFD = GameObject.Find("Background/MNgame_shootspace_background_01");
		HHHJKFMOEBA = GameObject.Find("Background/MNgame_shootspace_background_02");
		NPPCMLFOALL = GameObject.Find("Background/MNgame_shootspace_background_03");
		FHNBEAJEFDG();
		IFIOFADABNH();
		LJGKCCFHBOL();
		LJLOBGKBOFK(EPJMHDPGOAF);
		OPCIJFCGMNL();
		for (int j = 0; j < 100; j++)
		{
			Vector3 item = new Vector3(UnityEngine.Random.Range(-0.5f, 0.5f), 0f, -10f);
			GBJNIABNODP.Add(item);
		}
	}

	public void EBNJLFAAEIF(bool HMGDPNIFNOI)
	{
		for (int i = 0; i < LNHLNNNNGJC.Count; i++)
		{
			LNHLNNNNGJC.get_Item(i).POADHODGPFC(ALOICNOIAHL.Pause, HMGDPNIFNOI, KJGLHFNLAGN: false);
		}
	}

	public void HBGHGKJEBNF()
	{
		KBBKGPODOCG?.OFCHJEBIIKP();
		KBBKGPODOCG = null;
		GGAIMGJIGNB();
		for (int i = 0; i < OMCJKAKNEDO.Count; i++)
		{
			LFDNDDDDPDP(OMCJKAKNEDO.get_Item(i));
		}
		OMCJKAKNEDO.Clear();
		EEPGBFPMEAB();
		HFHNGNBKCHO();
		Transform transform = MKCCLHCHMED[0];
		for (int num = transform.childCount - 1; num > -1; num--)
		{
			FLOCollisionMono componentInChildren = transform.GetChild(num).GetComponentInChildren<FLOCollisionMono>();
			if (componentInChildren != null && componentInChildren.PJOPLFMLOPC() is JOEGAOOCEIA jOEGAOOCEIA && jOEGAOOCEIA.NPOBPNMFFBB != null)
			{
				FJJOIOLJNPE(jOEGAOOCEIA);
			}
		}
		for (int j = 0; j < 7; j++)
		{
			if (j == 6)
			{
				continue;
			}
			Transform transform2 = MKCCLHCHMED[j];
			for (int num2 = transform2.childCount - 1; num2 > -1; num2--)
			{
				Transform child = transform2.GetChild(num2);
				FLOCollisionMono componentInChildren2 = child.GetComponentInChildren<FLOCollisionMono>();
				if (componentInChildren2 != null && componentInChildren2.PJOPLFMLOPC().NPOBPNMFFBB != null)
				{
					componentInChildren2.PJOPLFMLOPC().HHDHEEPJKHB();
				}
				INIJCNGHHLK(child.gameObject.transform);
			}
		}
		LJGKCCFHBOL();
		LJLOBGKBOFK(EPJMHDPGOAF);
		IGDNDKGPKKB.transform.position = LCFPCOPDOOK;
		OLCBLDJNCDO.Clear();
		CKBKCCEGKFB();
		BLMEMPNIAGL = 0f;
		AEDMMKOEPPN(EDNEFFPMJNJ.StartGame);
	}

	private void DHGHDJJEIDB(NDJJBNPAELA BILLCPOCDJE, OCGAJBLMNAC BFLIELGMLGI, int IGIFGHNHCIE)
	{
		Transform transform = BILLCPOCDJE.PNHLAFBKDFL();
		if (transform == null || BFLIELGMLGI.DMEHFDOCICP == null)
		{
			return;
		}
		GameObject gameObject = Singleton<LLDABKLNGOM>.Instance.IDOCLMMMDFD(BFLIELGMLGI.DMEHFDOCICP.JFMDPKDEFKH);
		if (gameObject == null)
		{
			return;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, transform);
		ParticleSystem[] componentsInChildren = gameObject2.GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Renderer component = componentsInChildren[i].GetComponent<Renderer>();
			if (component != null)
			{
				component.sortingOrder += IGIFGHNHCIE;
			}
			componentsInChildren[i].Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
		}
		BILLCPOCDJE.DHGHDJJEIDB(gameObject2);
	}

	public PIODBEFPPLA JFLHOACEBIH(JNJPLOALDLK HDDLHNJCCEO)
	{
		switch (HDDLHNJCCEO)
		{
		case JNJPLOALDLK.Drop:
			return PIODBEFPPLA.Drop;
		case JNJPLOALDLK.Monster:
			return PIODBEFPPLA.Monster_Spine;
		case JNJPLOALDLK.Monster_Bullet:
			return PIODBEFPPLA.Monster_Bullet;
		case JNJPLOALDLK.Player:
		case JNJPLOALDLK.Copy:
			return PIODBEFPPLA.Player_Spine;
		case JNJPLOALDLK.Player_Bullet:
		case JNJPLOALDLK.ResultProject:
			return PIODBEFPPLA.Player_Bullet;
		default:
			return PIODBEFPPLA.Monster_Spine;
		}
	}

	private void DJJADHHPKPO(Vector3 HIBJHKBGELE, uint IHCHOJFOAAJ, int INBEPFFJIJG)
	{
		for (int i = 0; i < INBEPFFJIJG; i++)
		{
			JOEGAOOCEIA jOEGAOOCEIA = Singleton<FOIODEOPAEC>.Instance.GMBACJEEACH<JOEGAOOCEIA>();
			jOEGAOOCEIA.MPCNKJNKGOL(IHCHOJFOAAJ);
			PIODBEFPPLA pIODBEFPPLA = JFLHOACEBIH(jOEGAOOCEIA.AFBJKPILLPH);
			int num = NNKEKLCGGAF(pIODBEFPPLA, 10);
			string text = jOEGAOOCEIA.DHKKLFBCCFJ.JIJPGBOJFIL;
			if (!LCNBGEJEKNE.TryGetValue(text, out var value))
			{
				value = new Queue<Transform>();
				LCNBGEJEKNE.Add(text, value);
			}
			Transform transform;
			if (value.Count > 0)
			{
				transform = value.Dequeue();
				transform.parent = MKCCLHCHMED[(int)pIODBEFPPLA];
			}
			else
			{
				GameObject gameObject = Singleton<LLDABKLNGOM>.Instance.EPJELCPHAHJ();
				FADOBPPNKNH.Add(gameObject);
				GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, MKCCLHCHMED[(int)pIODBEFPPLA]);
				UnityEngine.Object.Instantiate(Singleton<LLDABKLNGOM>.Instance.IDOCLMMMDFD(text), gameObject2.transform.Find("effect"));
				transform = gameObject2.transform;
				ParticleSystem[] componentsInChildren = transform.GetComponentsInChildren<ParticleSystem>();
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					Renderer component = componentsInChildren[j].GetComponent<Renderer>();
					if (component != null)
					{
						component.sortingOrder += num;
					}
				}
			}
			transform.position = new Vector3(HIBJHKBGELE.x + (float)((HLOFELBABKB.IKGGLHFGFJJ() > 50f) ? 1 : (-1)) * HLOFELBABKB.IKGGLHFGFJJ() * 0.01f, HIBJHKBGELE.y + (float)((HLOFELBABKB.IKGGLHFGFJJ() > 50f) ? 1 : (-1)) * HLOFELBABKB.IKGGLHFGFJJ() * 0.01f, 0f);
			jOEGAOOCEIA.AHPPCKAIMPI(transform);
			jOEGAOOCEIA.OKDHCEDJFPC(CONEILLICCH: true);
		}
	}

	private void LJLOBGKBOFK(Transform KNPPPMHCHIL)
	{
		KIGDHIDOBEF.LPGHBBNLIFA(LNHLNNNNGJC, KNPPPMHCHIL);
		KIGDHIDOBEF.HAMEMBJNMJB();
		KIGDHIDOBEF.HLHCCAOPBDN(PMNCGIOFBHM.GICFPAGICGE, EHEKIKMPKIP);
	}

	private void INIJCNGHHLK(Transform OCCBKEOMPOK)
	{
		OCCBKEOMPOK.parent = EKEDOPFCBKF;
	}

	public void AEDMMKOEPPN(EDNEFFPMJNJ CCEOBMDKIJJ, uint BLBAOLKJKLI = 0u)
	{
		uint hFFANBPOHJN = PMNCGIOFBHM.HFFANBPOHJN;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.CNMJGEEBLPG.GetDataById(hFFANBPOHJN, ignoreEmpty: true)?.BJHIGAPDGBP;
		List<uint> list = new List<uint>();
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				ENBCCNNONCK dataById = LKPKEOCIFAI.BCLEFFBMFBD.GetDataById(repeatedField[i]);
				if ((ulong)dataById.LHDBHFGNLEJ != (ulong)CCEOBMDKIJJ)
				{
					continue;
				}
				if (BLBAOLKJKLI != 0)
				{
					if ((dataById.LHDBHFGNLEJ == 2 || dataById.LHDBHFGNLEJ == 3) && dataById.DDFILLABJKL == BLBAOLKJKLI)
					{
						list.Add(repeatedField[i]);
					}
				}
				else
				{
					list.Add(repeatedField[i]);
				}
			}
		}
		if (list.Count > 0 && Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM != null)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.APEANPKCOJF((int)list.get_Item(index));
		}
	}

	public void NLBFEEAMELI(Vector3 HIBJHKBGELE, MapField<uint, int> CHLBOGGCHEM)
	{
		foreach (KeyValuePair<uint, int> item in CHLBOGGCHEM)
		{
			FDNAAIBDMFK dataById = LKPKEOCIFAI.FELJHGPEMLL.GetDataById(item.Key);
			if (dataById.LDDHHGFEBBI == 3)
			{
				if (Singleton<OMJKCNPMLBH>.Instance.AAENLLDDNON + item.Value * dataById.PKIPKFPKKEI > Singleton<OMJKCNPMLBH>.Instance.MNNBGECKPMN())
				{
					uint num = Singleton<OMJKCNPMLBH>.Instance.MNNBGECKPMN() - Singleton<OMJKCNPMLBH>.Instance.AAENLLDDNON;
					if (num != 0)
					{
						int num2 = (int)num / dataById.PKIPKFPKKEI;
						if (num2 > 0)
						{
							DJJADHHPKPO(HIBJHKBGELE, item.Key, num2);
							Singleton<OMJKCNPMLBH>.Instance.AAENLLDDNON += (uint)num2;
						}
					}
					continue;
				}
				Singleton<OMJKCNPMLBH>.Instance.AAENLLDDNON += (uint)item.Value;
			}
			DJJADHHPKPO(HIBJHKBGELE, item.Key, item.Value);
		}
	}

	public void FJFLLBHPONJ()
	{
		Transform transform = MIDELPJLKEI.Find("MNgame_shootspace_fireline");
		float num = FLAEIHHNCPF.OPODKNHGLMD(LKLMENKHLFH.Shoot_Range);
		transform.GetComponent<SpriteRenderer>().size = new Vector2(num, transform.GetComponent<SpriteRenderer>().size.y);
		transform.localPosition = new Vector3(num / 2f, 0f, 0f);
		MIDELPJLKEI.Find("Img_ShootMainPanelV2_Fireline").localPosition = new Vector3(num, 0f, 0f);
	}

	public void KHEFJPEIGFA(float PBJNMIALFIJ, float AOBPMBEANDC)
	{
		for (int num = FKHOINFDLCD.Count - 1; num >= 0; num--)
		{
			FKHOINFDLCD.get_Item(num).OKLKJLAPMGP(PBJNMIALFIJ);
		}
	}

	private void LFDNDDDDPDP(OPOOFCOIBAB OILBDNPEMKI)
	{
		JMKLFMHKNJN bAJPKLKHOBA = OILBDNPEMKI.BAJPKLKHOBA;
		HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.InitiativeBulletDestory, (bAJPKLKHOBA is OCGAJBLMNAC) ? bAJPKLKHOBA : FLAEIHHNCPF, OILBDNPEMKI);
		string key = OILBDNPEMKI.AFBJKPILLPH.ToString() + "-" + OILBDNPEMKI.MLKAKGIKFBM;
		if (!LCNBGEJEKNE.TryGetValue(key, out var value))
		{
			value = new Queue<Transform>();
			LCNBGEJEKNE.Add(key, value);
		}
		INIJCNGHHLK(OILBDNPEMKI.NPOBPNMFFBB);
		value.Enqueue(OILBDNPEMKI.NPOBPNMFFBB);
		OILBDNPEMKI.HHDHEEPJKHB();
	}

	public void BNLOPPKGNEM(HHEEANJILKM JLLAFONGBLG)
	{
		FKHOINFDLCD.Remove(JLLAFONGBLG);
		Singleton<FOIODEOPAEC>.Instance.GBCNPCHKCBF(JLLAFONGBLG);
	}

	private void FLJHCMEBDMK(PGGPCMNGCNA GHPPLLDMHCB, float PBJNMIALFIJ, float AOBPMBEANDC)
	{
		BLMEMPNIAGL += PBJNMIALFIJ;
		if (BLMEMPNIAGL >= FLAEIHHNCPF.DHKILABMCKI() && FLAEIHHNCPF.AJKNLFGKEND)
		{
			EBPMHBJMAOB(FLAEIHHNCPF, GHPPLLDMHCB.HJPJCHFCFBJ);
			FLAEIHHNCPF.GFFLHCKBFDE();
			FLAEIHHNCPF.BJCLEJHAHDB();
			BLMEMPNIAGL = 0f;
			FLAEIHHNCPF.FNIBIGFMLEK();
			HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.AfterFire, FLAEIHHNCPF, FLAEIHHNCPF);
		}
		for (int num = OMCJKAKNEDO.Count - 1; num > -1; num--)
		{
			if (OMCJKAKNEDO.get_Item(num).LNKGGAMBIDN(PBJNMIALFIJ))
			{
				LFDNDDDDPDP(OMCJKAKNEDO.get_Item(num));
				OMCJKAKNEDO.RemoveAt(num);
			}
		}
	}

	public Camera INFLLHBPEHE()
	{
		return IGDNDKGPKKB;
	}

	public void KDEAJEJKELG(OPOOFCOIBAB OILBDNPEMKI, Vector2 PEHFLCOLBON, float DHGMFPJDFNG, CHFHICGOMJD PMEFOGJJPCC, List<JMKLFMHKNJN> AACBPBBMNOJ)
	{
		PIODBEFPPLA iLCOFNCEADH = JFLHOACEBIH(OILBDNPEMKI.AFBJKPILLPH);
		int iGIFGHNHCIE = NNKEKLCGGAF(iLCOFNCEADH, 10);
		Quaternion rotation = BHOBAEBBEMK(PEHFLCOLBON, DHGMFPJDFNG);
		Transform transform = KJAFPKPNGCA(OILBDNPEMKI.AFBJKPILLPH, OILBDNPEMKI.MLKAKGIKFBM, iLCOFNCEADH, iGIFGHNHCIE, (BPNNLCHMIKG)PMEFOGJJPCC.KKGEHCPMFDC);
		JMKLFMHKNJN jMKLFMHKNJN = ((PMEFOGJJPCC.JIGEFNHJBBE != 0) ? OILBDNPEMKI.BAJPKLKHOBA : AACBPBBMNOJ.get_Item(0));
		Vector3 position = Vector3.zero;
		if (PMEFOGJJPCC.DPNHICMDKBI == 0)
		{
			position = jMKLFMHKNJN.NPOBPNMFFBB.position;
		}
		else if (jMKLFMHKNJN is OCGAJBLMNAC)
		{
			position = KLGHCDJBJKF.position;
		}
		else if (jMKLFMHKNJN is GBKHJPLILON)
		{
			position = (jMKLFMHKNJN as GBKHJPLILON).PNHLAFBKDFL().position;
		}
		transform.rotation = rotation;
		transform.position = position;
		float num = OILBDNPEMKI.OPODKNHGLMD(LKLMENKHLFH.Bullet_Size);
		transform.localScale = new Vector3(num, num, num);
		OILBDNPEMKI.AHPPCKAIMPI(transform);
		OMCJKAKNEDO.Add(OILBDNPEMKI);
		JMINGAJMBJK dataById = LKPKEOCIFAI.LAFFDIAKNKF.GetDataById(PMEFOGJJPCC.JOGBMKFGKOE);
		if (dataById.PINHJONICOA > 0)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(dataById.PINHJONICOA, transform.gameObject);
		}
	}

	private void IFIOFADABNH()
	{
		EKEDOPFCBKF = Singleton<LLDABKLNGOM>.Instance.FCPOBCCKNMM();
	}

	public NFMHDNEAOKM GNKNFDENNNK(string PMJNOBKECCA)
	{
		PIODBEFPPLA pIODBEFPPLA = PIODBEFPPLA.Effect;
		Transform transform = null;
		if (!LCNBGEJEKNE.TryGetValue(PMJNOBKECCA, out var value))
		{
			value = new Queue<Transform>();
			LCNBGEJEKNE.Add(PMJNOBKECCA, value);
		}
		if (value.Count > 0)
		{
			transform = value.Dequeue();
		}
		if (transform == null)
		{
			GameObject gameObject = Singleton<LLDABKLNGOM>.Instance.IDOCLMMMDFD(PMJNOBKECCA);
			if (gameObject != null)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, MKCCLHCHMED[(int)pIODBEFPPLA]);
				IAMGAKNPEMB(gameObject2.transform, pIODBEFPPLA);
				transform = gameObject2.transform;
			}
			else
			{
				LoggerHelper.Error("美术资源找不到了，更一下资源");
			}
		}
		if (transform != null)
		{
			transform.parent = MKCCLHCHMED[(int)pIODBEFPPLA];
		}
		NFMHDNEAOKM nFMHDNEAOKM = Singleton<FOIODEOPAEC>.Instance.GMBACJEEACH<NFMHDNEAOKM>();
		nFMHDNEAOKM.OEHBJHOIKDN = transform;
		nFMHDNEAOKM.LJOKKHADJFE = PMJNOBKECCA;
		OJPCAFJBMDI.Add(nFMHDNEAOKM);
		if ((object)transform != null)
		{
			transform.GGIKAPJFCNL<EffectFade>();
		}
		transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		return nFMHDNEAOKM;
	}

	public void FFEPMHOEBGL(PGGPCMNGCNA GHPPLLDMHCB, float PBJNMIALFIJ, float AOBPMBEANDC)
	{
		if (FLAEIHHNCPF.GHJAMLFPGLG)
		{
			float num = FLAEIHHNCPF.OPODKNHGLMD(LKLMENKHLFH.Speed);
			Vector2 normalized = GHPPLLDMHCB.JHHHDCHKCDI.normalized;
			float num2 = num * PBJNMIALFIJ;
			float num3 = normalized.x * num2;
			float num4 = normalized.y * num2;
			Vector3 position = EPJMHDPGOAF.position;
			float DICDPMKDPDN = Mathf.Clamp(position.y + num4, 0f - LJCMDBDMADI, LJCMDBDMADI);
			float PLMGEHDBGHL = Mathf.Clamp(position.x + num3, 0f - OADJELOPBOP, OADJELOPBOP);
			CABDIHLPDIB(ref PLMGEHDBGHL, ref DICDPMKDPDN);
			float num5 = Mathf.Abs(EPJMHDPGOAF.position.x - PLMGEHDBGHL);
			float num6 = Mathf.Abs(EPJMHDPGOAF.position.y - DICDPMKDPDN);
			if (num5 < EHENKHPJKPG)
			{
				if (num6 > EHENKHPJKPG)
				{
					Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().LPDJFDAAJIK.NMFCFAHDOHL += num6;
				}
			}
			else if (num6 < EHENKHPJKPG)
			{
				if (num5 > EHENKHPJKPG)
				{
					Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().LPDJFDAAJIK.NMFCFAHDOHL += num5;
				}
			}
			else
			{
				Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().LPDJFDAAJIK.NMFCFAHDOHL += num2;
			}
			EPJMHDPGOAF.position = new Vector3(PLMGEHDBGHL, DICDPMKDPDN, 0f);
			HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.AfterMoveDistance, FLAEIHHNCPF, FLAEIHHNCPF);
			float x = Mathf.Clamp(PLMGEHDBGHL, 0f - JNAHNCLOBFN, JNAHNCLOBFN);
			float y = Mathf.Clamp(DICDPMKDPDN, 0f - EMAKACMIBHJ, EMAKACMIBHJ);
			IGDNDKGPKKB.transform.position = new Vector3(x, y, IGDNDKGPKKB.transform.position.z);
		}
		HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.AfterStaticTime, FLAEIHHNCPF, FLAEIHHNCPF);
		HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.AfterStaticMove, FLAEIHHNCPF, FLAEIHHNCPF);
		List<NDJJBNPAELA> list = PHPBJHLOKGP();
		for (int i = 0; i < list.Count; i++)
		{
			HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.AfterStaticTime, list.get_Item(i), list.get_Item(i));
			HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.AfterStaticMove, list.get_Item(i), list.get_Item(i));
			HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.AfterMoveDistance, list.get_Item(i), list.get_Item(i));
		}
		FLAEIHHNCPF.EFEMCFBCEFD(GHPPLLDMHCB);
		FLJHCMEBDMK(GHPPLLDMHCB, PBJNMIALFIJ, AOBPMBEANDC);
		OMOPAICGCLH(PBJNMIALFIJ, AOBPMBEANDC);
		if (PBJNMIALFIJ <= PJFNKNEGEPP)
		{
			KFFIEOEFCMG++;
			if (KFFIEOEFCMG >= ENHAPOOFKAL)
			{
				KFFIEOEFCMG = 0;
				OPCIJFCGMNL();
			}
		}
		else
		{
			KFFIEOEFCMG = 0;
		}
	}

	private Transform KJAFPKPNGCA(JNJPLOALDLK HDDLHNJCCEO, string FMPHIGFLFIJ, PIODBEFPPLA ILCOFNCEADH, int IGIFGHNHCIE, BPNNLCHMIKG DNGGHEIKPOJ)
	{
		string text = "";
		text = ((DNGGHEIKPOJ != BPNNLCHMIKG.Enemy) ? OMJKCNPMLBH.BPPKAFPCHBO : OMJKCNPMLBH.HJNHHPHCHDA);
		string key = HDDLHNJCCEO.ToString() + "-" + FMPHIGFLFIJ;
		Transform transform = null;
		if (!LCNBGEJEKNE.TryGetValue(key, out var value))
		{
			value = new Queue<Transform>();
			LCNBGEJEKNE.Add(key, value);
		}
		if (value.Count > 0)
		{
			transform = value.Dequeue();
		}
		if (transform == null)
		{
			string lJOKKHADJFE = Singleton<JIHMNDGPNMF>.Instance.KCKEFIKIPOB(text);
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
			FADOBPPNKNH.Add(gameObject);
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, MKCCLHCHMED[(int)ILCOFNCEADH]);
			UnityEngine.Object.Instantiate(Singleton<LLDABKLNGOM>.Instance.IDOCLMMMDFD(FMPHIGFLFIJ), gameObject2.transform.Find("Bullet_effect"));
			transform = gameObject2.transform;
			ParticleSystem[] componentsInChildren = transform.GetComponentsInChildren<ParticleSystem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Renderer component = componentsInChildren[i].GetComponent<Renderer>();
				if (component != null)
				{
					component.sortingOrder += IGIFGHNHCIE;
				}
			}
		}
		transform.parent = MKCCLHCHMED[(int)ILCOFNCEADH];
		return transform;
	}

	public Transform BCELIMFBDAG(PIODBEFPPLA ILCOFNCEADH)
	{
		return MKCCLHCHMED[(int)ILCOFNCEADH];
	}

	private void IAMGAKNPEMB(Transform OEHBJHOIKDN, PIODBEFPPLA ILCOFNCEADH)
	{
		int num = NNKEKLCGGAF(ILCOFNCEADH, 10);
		ParticleSystem[] componentsInChildren = OEHBJHOIKDN.GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].GetComponent<Renderer>().sortingOrder += num;
		}
	}

	public void CKBKCCEGKFB()
	{
		uint hFFANBPOHJN = PMNCGIOFBHM.HFFANBPOHJN;
		uint mOKIPCALLAB = Singleton<OMJKCNPMLBH>.Instance.MOKIPCALLAB;
		uint lJNOBPMNHKL = (uint)LKPKEOCIFAI.NLLCGKOLKID.GetDataById(mOKIPCALLAB).PEPIMFCFBBO;
		int num = Singleton<OMJKCNPMLBH>.Instance.NNOLHHDCDNL(hFFANBPOHJN, lJNOBPMNHKL);
		if (num > 0 && Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM != null)
		{
			Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.NCFEEEMBEJM(num);
		}
	}

	private Transform EHEKIKMPKIP(string CHLDNALBNJM, string IPHKEPIABKB, string IJANCPEJPBA, PIODBEFPPLA ILCOFNCEADH = PIODBEFPPLA.Monster_Spine)
	{
		Transform transform = null;
		if (!LCNBGEJEKNE.TryGetValue(CHLDNALBNJM, out var value))
		{
			value = new Queue<Transform>();
			LCNBGEJEKNE.Add(CHLDNALBNJM, value);
		}
		if (value.Count > 0)
		{
			transform = value.Dequeue();
		}
		if (transform == null)
		{
			int gLCBMGPOPDH = NNKEKLCGGAF(ILCOFNCEADH, 10);
			transform = Singleton<LLDABKLNGOM>.Instance.HAEPNOFIONM(MKCCLHCHMED[(int)ILCOFNCEADH], CHLDNALBNJM, IPHKEPIABKB, IJANCPEJPBA, gLCBMGPOPDH).transform;
		}
		transform.parent = MKCCLHCHMED[(int)ILCOFNCEADH];
		transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		transform.Find("Spine/AutoGenerate_Scene(Clone)").GetComponent<GFSpine>().PBEDHJLFBHF(IJANCPEJPBA);
		return transform;
	}

	private Quaternion BHOBAEBBEMK(Vector2 KABIAPCDDHC, float DHGMFPJDFNG)
	{
		float num = Mathf.Atan2(KABIAPCDDHC.y, KABIAPCDDHC.x);
		return Quaternion.AngleAxis(DHGMFPJDFNG, Vector3.forward) * Quaternion.Euler(0f, 0f, num * 57.29578f);
	}

	public void DBFCMEMBCKD(DOEPHGHHFGM OEHBJHOIKDN)
	{
		DBFCMEMBCKD(OEHBJHOIKDN.GEKMPCCMJFK());
	}

	public void ABDOKEBKDLK(DILDPKDBBIP MFDJDMGHNPB, PIEGPGMPLMB KGLNMNDOJAM)
	{
		MEAGDMFNLOK = MFDJDMGHNPB;
		Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.JEACNGMKKCL(FLAEIHHNCPF.BJGCMDALLIH(), FLAEIHHNCPF.CBIOPCCOCMM());
	}

	public void HKFGPOFGBAB(string LJOKKHADJFE, Transform OFMMBJAKPIN)
	{
		if (!LCNBGEJEKNE.TryGetValue(LJOKKHADJFE, out var value))
		{
			value = new Queue<Transform>();
			LCNBGEJEKNE.Add(LJOKKHADJFE, value);
		}
		OFMMBJAKPIN.parent = EKEDOPFCBKF;
		if (!value.Contains(OFMMBJAKPIN))
		{
			value.Enqueue(OFMMBJAKPIN);
		}
		LOOBCCNFCGC(LJOKKHADJFE, OFMMBJAKPIN);
	}

	private Transform JJOGMCKJCBL(NDJJBNPAELA BILLCPOCDJE, string KABMNOLANPI, string OAJMKJOAHPO, PIODBEFPPLA ILCOFNCEADH, int IGIFGHNHCIE)
	{
		Transform transform = null;
		if (!LCNBGEJEKNE.TryGetValue(BILLCPOCDJE.EIALGLKFPMJ, out var value))
		{
			value = new Queue<Transform>();
			LCNBGEJEKNE.Add(BILLCPOCDJE.EIALGLKFPMJ, value);
		}
		if (value.Count > 0)
		{
			transform = value.Dequeue();
		}
		if (transform == null)
		{
			transform = Singleton<LLDABKLNGOM>.Instance.MENPFCFJJJD(MKCCLHCHMED[(int)ILCOFNCEADH], KABMNOLANPI, OAJMKJOAHPO, IGIFGHNHCIE).IIHMKDNGOAA.transform;
		}
		transform.parent = MKCCLHCHMED[(int)ILCOFNCEADH];
		transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one;
		LLPJLBADFND(BILLCPOCDJE, transform);
		return transform;
	}

	public void ILFEEADOHFE()
	{
		for (int num = OJPCAFJBMDI.Count - 1; num >= 0; num--)
		{
			LOOBCCNFCGC(OJPCAFJBMDI.get_Item(num).LJOKKHADJFE, OJPCAFJBMDI.get_Item(num).OEHBJHOIKDN);
		}
		OJPCAFJBMDI.Clear();
		KBBKGPODOCG?.OFCHJEBIIKP();
		KBBKGPODOCG = null;
	}

	private void OPCIJFCGMNL()
	{
		List<uint> list = null;
		list = ((FLAEIHHNCPF.DMEHFDOCICP.BJHIGAPDGBP != 1029) ? OJOELIIENJI : DPFFNKDEIAA);
		for (int i = 0; i < list.Count; i++)
		{
			string text = LKPKEOCIFAI.FELJHGPEMLL.GetDataById(list.get_Item(i)).JIJPGBOJFIL;
			if (!LCNBGEJEKNE.TryGetValue(text, out var value))
			{
				value = new Queue<Transform>();
				LCNBGEJEKNE.Add(text, value);
			}
			if (value.Count >= BAFJAAFEJPN)
			{
				continue;
			}
			int num = Mathf.Min(DGOJKBGMPIL, BAFJAAFEJPN - value.Count);
			for (int j = 0; j < num; j++)
			{
				PIODBEFPPLA pIODBEFPPLA = JFLHOACEBIH(JNJPLOALDLK.Drop);
				int num2 = NNKEKLCGGAF(pIODBEFPPLA, 10);
				GameObject gameObject = Singleton<LLDABKLNGOM>.Instance.EPJELCPHAHJ();
				FADOBPPNKNH.Add(gameObject);
				GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, MKCCLHCHMED[(int)pIODBEFPPLA]);
				UnityEngine.Object.Instantiate(Singleton<LLDABKLNGOM>.Instance.IDOCLMMMDFD(text), gameObject2.transform.Find("effect"));
				Transform transform = gameObject2.transform;
				ParticleSystem[] componentsInChildren = transform.GetComponentsInChildren<ParticleSystem>();
				for (int k = 0; k < componentsInChildren.Length; k++)
				{
					Renderer component = componentsInChildren[k].GetComponent<Renderer>();
					if (component != null)
					{
						component.sortingOrder += num2;
					}
				}
				INIJCNGHHLK(transform);
				value.Enqueue(transform);
			}
		}
	}

	public void AEEMPLIHBHA(FJGAHIKACFH HLENOEFFOKD)
	{
		int num = HLENOEFFOKD.BJHIGAPDGBP;
		if (!OLCBLDJNCDO.TryGetValue(num, out var value))
		{
			value = new List<FJGAHIKACFH>();
			OLCBLDJNCDO.Add(num, value);
		}
		int num2 = value.IndexOf(HLENOEFFOKD);
		if (num2 > -1)
		{
			value.RemoveAt(num2);
		}
		CHFHICGOMJD dataById = LKPKEOCIFAI.LBEIMDHOCAH.GetDataById(num);
		string key = LKPKEOCIFAI.LAFFDIAKNKF.GetDataById(dataById.JOGBMKFGKOE)?.BCOCAKLHABK;
		if (!LCNBGEJEKNE.TryGetValue(key, out var value2))
		{
			value2 = new Queue<Transform>();
			LCNBGEJEKNE.Add(key, value2);
		}
		INIJCNGHHLK(HLENOEFFOKD.NPOBPNMFFBB);
		value2.Enqueue(HLENOEFFOKD.NPOBPNMFFBB);
		for (int i = 0; i < dataById.OMMBBHCEIFH.Count; i++)
		{
			Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH(dataById.OMMBBHCEIFH[i], HLENOEFFOKD, 1, 0f, null, OGDPFDCCFDD: true);
		}
		for (int j = 0; j < dataById.HLKCPLKNOEF.Count; j++)
		{
			Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH((uint)dataById.HLKCPLKNOEF[j], HLENOEFFOKD, 1, 0f, null, OGDPFDCCFDD: true);
		}
		HLENOEFFOKD.HHDHEEPJKHB();
	}

	public OBECEFGNAAG GENNOAFBBIF()
	{
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			return new PHKHMIHMLAH(IGDNDKGPKKB, EPJMHDPGOAF);
		}
		return new JKLFHIJCBKE(IGDNDKGPKKB, EPJMHDPGOAF);
	}

	private void POGPNHGGMNP(int IGIFGHNHCIE)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Singleton<LLDABKLNGOM>.Instance.IDOCLMMMDFD(FLAEIHHNCPF.DMEHFDOCICP.JFMDPKDEFKH), KLGHCDJBJKF);
		ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Renderer component = componentsInChildren[i].GetComponent<Renderer>();
			if (component != null)
			{
				component.sortingOrder += IGIFGHNHCIE;
			}
		}
		FLAEIHHNCPF.PMMAOGAAIMH(gameObject);
	}

	public Camera KCBDDPJCMNE()
	{
		return JMAOMJCBBGD;
	}

	private void FHNBEAJEFDG()
	{
		LDLIDDLBMEF = Singleton<LLDABKLNGOM>.Instance.JILNDNMMGFK();
		MKCCLHCHMED = Singleton<LLDABKLNGOM>.Instance.NIPHDPGGOBM();
	}

	private void CABDIHLPDIB(ref float PLMGEHDBGHL, ref float DICDPMKDPDN)
	{
		if (IPFKFHMNPOC.Count == 0)
		{
			return;
		}
		foreach (List<NDJJBNPAELA> value in IPFKFHMNPOC.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				NDJJBNPAELA nDJJBNPAELA = value.get_Item(i);
				if (nDJJBNPAELA.FKHKELNJCKC && !nDJJBNPAELA.LNNLPNAHFGH && !(nDJJBNPAELA.NPOBPNMFFBB == null))
				{
					Vector3 position = nDJJBNPAELA.NPOBPNMFFBB.position;
					float num = nDJJBNPAELA.HIEHCHHOEMI + KPDHBCAIMGH;
					Vector2 vector = new Vector2(PLMGEHDBGHL - position.x, DICDPMKDPDN - position.y);
					float sqrMagnitude = vector.sqrMagnitude;
					if (sqrMagnitude < num * num)
					{
						Vector2 vector2 = ((sqrMagnitude > Mathf.Epsilon) ? vector.normalized : Vector2.up);
						PLMGEHDBGHL = position.x + vector2.x * num;
						DICDPMKDPDN = position.y + vector2.y * num;
					}
				}
			}
		}
	}

	private void LOOBCCNFCGC(string LJOKKHADJFE, Transform OFMMBJAKPIN)
	{
		for (int num = OJPCAFJBMDI.Count - 1; num >= 0; num--)
		{
			if (OJPCAFJBMDI.get_Item(num).LJOKKHADJFE == LJOKKHADJFE && OJPCAFJBMDI.get_Item(num).OEHBJHOIKDN == OFMMBJAKPIN)
			{
				OJPCAFJBMDI.RemoveAt(num);
			}
		}
	}

	public void BHDHKLLLAFE(GBKHJPLILON MKIINIINKBO, bool JIKPIJPINNL = true, bool KOIOGLNOFPH = false)
	{
		if (MKIINIINKBO.LNNLPNAHFGH)
		{
			return;
		}
		MKIINIINKBO.LNNLPNAHFGH = true;
		if (!LCNBGEJEKNE.TryGetValue(MKIINIINKBO.MLKAKGIKFBM, out var value))
		{
			value = new Queue<Transform>();
			LCNBGEJEKNE.Add(MKIINIINKBO.MLKAKGIKFBM, value);
		}
		if (JIKPIJPINNL && MKIINIINKBO.DHBLNIGEOCI != null && MKIINIINKBO.NPOBPNMFFBB != null)
		{
			NLBFEEAMELI(MKIINIINKBO.NPOBPNMFFBB.position, MKIINIINKBO.DHBLNIGEOCI.BGOBEEDFHOL);
			IKNOOOPANME iKNOOOPANME = Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().LPDJFDAAJIK;
			JMKLFMHKNJN jMKLFMHKNJN = MKIINIINKBO.BGCIFBDOKMH();
			OCGAJBLMNAC eBMBKEMFICN = ((jMKLFMHKNJN is OCGAJBLMNAC oCGAJBLMNAC) ? oCGAJBLMNAC : FLAEIHHNCPF);
			bool flag = !(jMKLFMHKNJN is NDJJBNPAELA);
			iKNOOOPANME.OOPCDMFNNIE += (int)((float)MKIINIINKBO.DHBLNIGEOCI.OOPCDMFNNIE * FLAEIHHNCPF.OPODKNHGLMD(LKLMENKHLFH.GetScore_mult));
			if (Singleton<OMJKCNPMLBH>.Instance.LIINLCJCKHI(iKNOOOPANME.OOPCDMFNNIE, out var GLMHFKJLMDP))
			{
				AEDMMKOEPPN(EDNEFFPMJNJ.ExceedGun, GLMHFKJLMDP);
			}
			if (Singleton<OMJKCNPMLBH>.Instance.CGGEADGBLHB(iKNOOOPANME.OOPCDMFNNIE, out var JENOFJIMMJG))
			{
				AEDMMKOEPPN(EDNEFFPMJNJ.EnoughScore, JENOFJIMMJG);
			}
			if (flag)
			{
				iKNOOOPANME.OOHIGDCLJMD++;
			}
			Singleton<LLDABKLNGOM>.Instance.NOLFPLKOHNM++;
			HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.KillFixedNum, eBMBKEMFICN, MKIINIINKBO);
			if (Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM != null)
			{
				Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.GOKEACMGECB(iKNOOOPANME.OOPCDMFNNIE);
				if (flag)
				{
					Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.IGMDIINADNO(iKNOOOPANME.OOHIGDCLJMD);
				}
			}
			if (flag)
			{
				List<int> aFLLCLIDPHL = FLAEIHHNCPF.AFLLCLIDPHL;
				for (int i = 0; i < aFLLCLIDPHL.Count; i++)
				{
					if (MKIINIINKBO.KLLDPAFPGPD(aFLLCLIDPHL.get_Item(i)) > 0)
					{
						iKNOOOPANME.KHDMLDOOKIF.TryGetValue(aFLLCLIDPHL.get_Item(i), out var value2);
						iKNOOOPANME.KHDMLDOOKIF.set_Item(aFLLCLIDPHL.get_Item(i), value2 + 1);
						Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.LJLJJPHGADA(aFLLCLIDPHL.get_Item(i), value2 + 1);
					}
				}
			}
			iKNOOOPANME.AFKGFPOKECN.TryGetValue(MKIINIINKBO.DHBLNIGEOCI.IHCHOJFOAAJ, out var value3);
			value3++;
			iKNOOOPANME.AFKGFPOKECN.set_Item(MKIINIINKBO.DHBLNIGEOCI.IHCHOJFOAAJ, value3);
			HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.KillNumWithBuffId, eBMBKEMFICN, MKIINIINKBO);
		}
		LNHLNNNNGJC.Remove(MKIINIINKBO);
		if (MKIINIINKBO.NPOBPNMFFBB != null)
		{
			INIJCNGHHLK(MKIINIINKBO.NPOBPNMFFBB);
			MKIINIINKBO.NPOBPNMFFBB.KJKHOEOBEPE(JLDANEKNAAH: false);
			value.Enqueue(MKIINIINKBO.NPOBPNMFFBB);
			MKIINIINKBO.HHDHEEPJKHB();
		}
	}

	public void KJBOEJCLANJ(JMKLFMHKNJN PIPMAGDMKPF, int IHCHOJFOAAJ, float NEBCDGGKCNO, int ECPEOJKNEBC, bool IMCKAAAMJDL, bool INOPOOOCBGL, bool IDJJOIBALHF, int OJEDMCHKPEL)
	{
		if (!OLCBLDJNCDO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value = new List<FJGAHIKACFH>();
			OLCBLDJNCDO.Add(IHCHOJFOAAJ, value);
		}
		if (value.Count >= ECPEOJKNEBC)
		{
			return;
		}
		CHFHICGOMJD dataById = LKPKEOCIFAI.LBEIMDHOCAH.GetDataById(IHCHOJFOAAJ);
		JMINGAJMBJK dataById2 = LKPKEOCIFAI.LAFFDIAKNKF.GetDataById(dataById.JOGBMKFGKOE);
		string text = dataById2.BCOCAKLHABK;
		int num = Mathf.Min(ECPEOJKNEBC - value.Count, OJEDMCHKPEL);
		for (int i = 0; i < num; i++)
		{
			FJGAHIKACFH fJGAHIKACFH = Singleton<FOIODEOPAEC>.Instance.GMBACJEEACH<FJGAHIKACFH>();
			PIODBEFPPLA pIODBEFPPLA = JFLHOACEBIH(fJGAHIKACFH.AFBJKPILLPH);
			int num2 = NNKEKLCGGAF(pIODBEFPPLA, 10);
			Transform transform = null;
			if (!LCNBGEJEKNE.TryGetValue(text, out var value2))
			{
				value2 = new Queue<Transform>();
				LCNBGEJEKNE.Add(text, value2);
			}
			if (value2.Count > 0)
			{
				transform = value2.Dequeue();
			}
			if (transform == null)
			{
				string lJOKKHADJFE = Singleton<JIHMNDGPNMF>.Instance.KCKEFIKIPOB(OMJKCNPMLBH.HBNNLMOEPCJ);
				GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
				FADOBPPNKNH.Add(gameObject);
				GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, MKCCLHCHMED[(int)pIODBEFPPLA]);
				UnityEngine.Object.Instantiate(Singleton<LLDABKLNGOM>.Instance.IDOCLMMMDFD(text), gameObject2.transform.Find("Bomb_Effect"));
				transform = gameObject2.transform;
				ParticleSystem[] componentsInChildren = transform.GetComponentsInChildren<ParticleSystem>();
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					Renderer component = componentsInChildren[j].GetComponent<Renderer>();
					if (component != null)
					{
						component.sortingOrder += num2;
					}
				}
			}
			transform.parent = MKCCLHCHMED[(int)pIODBEFPPLA];
			transform.Find("Bomb_Effect").localPosition = Vector3.zero;
			transform.position = FLAEIHHNCPF.NEOPJCLNDPC();
			fJGAHIKACFH.CIAEDPEJOJI(PIPMAGDMKPF, IHCHOJFOAAJ, NEBCDGGKCNO, IMCKAAAMJDL, INOPOOOCBGL, IDJJOIBALHF);
			fJGAHIKACFH.AHPPCKAIMPI(transform);
			value.Add(fJGAHIKACFH);
			if (dataById2.PINHJONICOA > 0)
			{
				CGBMGEDJEOK.GIHGGCIHBLK(dataById2.PINHJONICOA, transform.gameObject);
			}
		}
	}

	public void NAEHOKCDHHC(Vector3 OPADFCOKLIM, int GBLJEPILGAB, EIOGOAGEBBN ANHLKODNBDP, bool DFOHHLDOJHC = false)
	{
		if (GBLJEPILGAB > 0)
		{
			HHEEANJILKM hHEEANJILKM = Singleton<FOIODEOPAEC>.Instance.GMBACJEEACH<HHEEANJILKM>();
			if (hHEEANJILKM.PJAAFIACCHN() == null)
			{
				GameObject gameObject = Singleton<LLDABKLNGOM>.Instance.AGGOFMKAOHP();
				hHEEANJILKM.AHPPCKAIMPI(gameObject.transform);
			}
			int index = UnityEngine.Random.Range(0, GBJNIABNODP.Count);
			OPADFCOKLIM += GBJNIABNODP.get_Item(index);
			hHEEANJILKM.PKBKGFGNFBL(GBLJEPILGAB, OPADFCOKLIM, ANHLKODNBDP, DFOHHLDOJHC);
			FKHOINFDLCD.Add(hHEEANJILKM);
		}
	}
}
