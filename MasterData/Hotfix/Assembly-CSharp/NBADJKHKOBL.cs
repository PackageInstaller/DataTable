using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class NBADJKHKOBL : BOKNLBMHDEO
{
	public interface DPJAEIGNDKN
	{
		void GCOIBHGFMOC();

		void FPNPPHIPMGF(bool ECACABAAFDJ);

		void IKFEKJOELCN(Vector3 OPADFCOKLIM);

		void LDDAGPILMGO(Quaternion LLKOLAIIBDB);

		void KCEDLOPMKFF(bool ABNNCEIBMHB);
	}

	public interface MMNDKOCGKFL
	{
		void CAKBEDDDAKG(uint KKLLNAOJDIL);

		void DNBBCHIDMBF(FOBNIENIKIH PAPJDGEPNMB);

		void JANPNHLNOEB(uint DHGMFPJDFNG);

		void CAKBEDDDAKG(uint KCHHHDKKHIA, uint CIAEDNKDLPG);

		void FHOHKHLGAMM(uint MDLJCPCEJCM, uint DMDHHKAKIGL);
	}

	private interface GDELMHNOCKK
	{
		void EFNODPDPDBH(float DEFOAMHMDLH);

		void ODCNFLOPNOL();

		void PEEIDOMACAJ(float GMLNMKJCLGK);
	}

	private interface IMEAABIHLMP
	{
		void MJHLNCEJIFA(bool CBLCPHHPHAH);
	}

	private class JBAJNENGAEL : DPJAEIGNDKN, IMEAABIHLMP, MMNDKOCGKFL
	{
		private readonly GameObject MPKNKOHEBDC;

		private string AHPBGOPAPEE;

		private Material EPPIGOPPKEB;

		private Mesh GFODHDLNLKL;

		private FOBNIENIKIH OMEEPOMHDLJ;

		private LOINPGLKPAB CEAIAGAALLI;

		private uint[] BACABDKMDBB;

		private bool FDGEBPEIKAM = true;

		private bool BBKDHKFAGHI;

		public void CAKBEDDDAKG(uint KKLLNAOJDIL)
		{
			if (GFODHDLNLKL == null)
			{
				return;
			}
			if (CEAIAGAALLI is BHEJLNELOHA bHEJLNELOHA)
			{
				if (BACABDKMDBB == null || BACABDKMDBB.Length == 0 || BACABDKMDBB[0] != KKLLNAOJDIL)
				{
					if (BACABDKMDBB == null)
					{
						BACABDKMDBB = new uint[1] { KKLLNAOJDIL };
					}
					else
					{
						BACABDKMDBB[0] = KKLLNAOJDIL;
					}
					bHEJLNELOHA.FEFCMDCNIAL((float)KKLLNAOJDIL / 100f, 72);
					ELBIEBKNEJL();
				}
			}
			else if (OMEEPOMHDLJ == FOBNIENIKIH.Annular || OMEEPOMHDLJ == FOBNIENIKIH.AnnularSector)
			{
				CAKBEDDDAKG(KKLLNAOJDIL - 100, KKLLNAOJDIL + 100);
			}
		}

		public void DNBBCHIDMBF(FOBNIENIKIH PAPJDGEPNMB)
		{
			OMEEPOMHDLJ = PAPJDGEPNMB;
		}

		public void LDDAGPILMGO(Quaternion LLKOLAIIBDB)
		{
			MPKNKOHEBDC.transform.rotation = LLKOLAIIBDB;
		}

		public void KCEDLOPMKFF(bool ABNNCEIBMHB)
		{
			BBKDHKFAGHI = ABNNCEIBMHB;
			FPNPPHIPMGF(FDGEBPEIKAM);
		}

		public void FHOHKHLGAMM(uint MDLJCPCEJCM, uint DMDHHKAKIGL)
		{
			if (!(GFODHDLNLKL == null) && CEAIAGAALLI is EIONPFCMKGJ eIONPFCMKGJ && (BACABDKMDBB == null || BACABDKMDBB.Length <= 1 || BACABDKMDBB[0] != MDLJCPCEJCM || BACABDKMDBB[1] != DMDHHKAKIGL))
			{
				if (BACABDKMDBB == null || BACABDKMDBB.Length < 2)
				{
					BACABDKMDBB = new uint[2] { MDLJCPCEJCM, DMDHHKAKIGL };
				}
				else
				{
					BACABDKMDBB[0] = MDLJCPCEJCM;
					BACABDKMDBB[1] = DMDHHKAKIGL;
				}
				eIONPFCMKGJ.FEFCMDCNIAL((float)MDLJCPCEJCM / 100f, (float)DMDHHKAKIGL / 100f);
				ELBIEBKNEJL();
			}
		}

		public JBAJNENGAEL(string LOFOELMBDBM, string GCCCBHHKFIM, Transform NMMILDIJDLE)
		{
			MPKNKOHEBDC = new GameObject(LOFOELMBDBM);
			MPKNKOHEBDC.transform.SetParent(NMMILDIJDLE);
			MPKNKOHEBDC.transform.localPosition = Vector3.zero;
			MPKNKOHEBDC.transform.localRotation = Quaternion.identity;
			MPKNKOHEBDC.transform.localScale = Vector3.one;
			MNEKCHKEIJP(GCCCBHHKFIM);
		}

		public void IKFEKJOELCN(Vector3 OPADFCOKLIM)
		{
			MPKNKOHEBDC.transform.position = OPADFCOKLIM;
		}

		public void MJHLNCEJIFA(bool CBLCPHHPHAH)
		{
		}

		public void FPNPPHIPMGF(bool ECACABAAFDJ)
		{
			FDGEBPEIKAM = ECACABAAFDJ;
			MPKNKOHEBDC?.SetActive(ECACABAAFDJ && !BBKDHKFAGHI);
		}

		public void CAKBEDDDAKG(uint KCHHHDKKHIA, uint CIAEDNKDLPG)
		{
			if (GFODHDLNLKL == null)
			{
				return;
			}
			if (CEAIAGAALLI is BJJIDMBCGMO bJJIDMBCGMO)
			{
				if (BACABDKMDBB == null || BACABDKMDBB.Length <= 1 || BACABDKMDBB[0] != KCHHHDKKHIA || BACABDKMDBB[1] != CIAEDNKDLPG)
				{
					if (BACABDKMDBB == null || BACABDKMDBB.Length < 2)
					{
						BACABDKMDBB = new uint[2] { KCHHHDKKHIA, CIAEDNKDLPG };
					}
					else
					{
						BACABDKMDBB[0] = KCHHHDKKHIA;
						BACABDKMDBB[1] = CIAEDNKDLPG;
					}
					bJJIDMBCGMO.FEFCMDCNIAL((float)KCHHHDKKHIA / 100f, (float)CIAEDNKDLPG / 100f, 72);
					ELBIEBKNEJL();
				}
			}
			else if (CEAIAGAALLI is DDBMIGHKCOJ dDBMIGHKCOJ && (BACABDKMDBB == null || BACABDKMDBB.Length <= 1 || BACABDKMDBB[0] != KCHHHDKKHIA || BACABDKMDBB[1] != CIAEDNKDLPG))
			{
				if (BACABDKMDBB == null || BACABDKMDBB.Length < 2)
				{
					BACABDKMDBB = new uint[2] { KCHHHDKKHIA, CIAEDNKDLPG };
				}
				else
				{
					BACABDKMDBB[0] = KCHHHDKKHIA;
					BACABDKMDBB[1] = CIAEDNKDLPG;
				}
				dDBMIGHKCOJ.FEFCMDCNIAL((float)KCHHHDKKHIA / 100f, (float)CIAEDNKDLPG / 100f, 60f, 72);
				ELBIEBKNEJL();
			}
		}

		public void MNEKCHKEIJP(string GCCCBHHKFIM)
		{
			AHPBGOPAPEE = Singleton<JIHMNDGPNMF>.Instance.HPDMLGGGKNB(GCCCBHHKFIM);
			EPPIGOPPKEB = DMAIBPDOCDD.OMONKOHHOCG.EOOJPPCBNLE<Material>(AHPBGOPAPEE);
		}

		public void DNBBCHIDMBF(FOBNIENIKIH PAPJDGEPNMB, params uint[] FJOHFBDLKDH)
		{
			OMEEPOMHDLJ = PAPJDGEPNMB;
			BACABDKMDBB = FJOHFBDLKDH;
			float[] array = new float[FJOHFBDLKDH.Length];
			for (int i = 0; i < FJOHFBDLKDH.Length; i++)
			{
				array[i] = (float)FJOHFBDLKDH[i] / 100f;
			}
			CEAIAGAALLI = LAPNMCKOFOK.LOHCPJMDIFG(PAPJDGEPNMB, array, ref GFODHDLNLKL, 72);
			MPKNKOHEBDC.AddComponent<MeshFilter>().mesh = GFODHDLNLKL;
			MPKNKOHEBDC.AddComponent<MeshRenderer>().material = EPPIGOPPKEB;
		}

		public void GCOIBHGFMOC()
		{
			EPPIGOPPKEB = null;
			DMAIBPDOCDD.OMONKOHHOCG.DEAGFOOGAHP(AHPBGOPAPEE);
			Object.Destroy(MPKNKOHEBDC);
		}

		public void JANPNHLNOEB(uint DHGMFPJDFNG)
		{
		}

		private void ELBIEBKNEJL()
		{
			GFODHDLNLKL.Clear();
			GFODHDLNLKL.SetVertices(CEAIAGAALLI.JDEPPHKMMHG);
			GFODHDLNLKL.SetTriangles(CEAIAGAALLI.IGAIOFCCAMM, 0);
			GFODHDLNLKL.SetUVs(0, CEAIAGAALLI.KBNNPDPJIGB);
			GFODHDLNLKL.SetUVs(1, CEAIAGAALLI.KBNNPDPJIGB);
			GFODHDLNLKL.SetUVs(2, CEAIAGAALLI.KBNNPDPJIGB);
			GFODHDLNLKL.RecalculateNormals();
			GFODHDLNLKL.RecalculateBounds();
			GFODHDLNLKL.UploadMeshData(markNoLongerReadable: false);
		}
	}

	private class CAGBKFANIIP : DPJAEIGNDKN, IMEAABIHLMP
	{
		private const int BOOKNONNOKG = 24;

		private readonly string ADLEADDLAFD;

		private readonly string OOICCJJLPPF;

		private readonly string HBDMIMCFLMD;

		private readonly string DBAIJPFIMAP;

		private GameObject JKGCGJEILDL;

		private GameObject JNFCBEDMDFN;

		private LineRenderer MFKFOFGANOO;

		private GameObject EFJKALEIIMA;

		private LineRenderer FJPACPNLPGM;

		private GameObject DJHPHAHIKOE;

		private GameObject GLAHJFEDPPK;

		private List<Vector3> IFJJCFMFHBH = new List<Vector3>(48);

		[CompilerGenerated]
		private Vector3 MFEDOOILKJO__BackingField;

		private bool FDGEBPEIKAM = true;

		private bool BBKDHKFAGHI;

		public Vector3 DJAFLFCLCHF
		{
			[CompilerGenerated]
			get
			{
				return MFEDOOILKJO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				MFEDOOILKJO__BackingField = value;
			}
		}

		public void LDDAGPILMGO(Quaternion LLKOLAIIBDB)
		{
			JKGCGJEILDL.transform.rotation = LLKOLAIIBDB;
		}

		public void IKFEKJOELCN(Vector3 OPADFCOKLIM)
		{
			JKGCGJEILDL.transform.position = OPADFCOKLIM;
		}

		public void MJHLNCEJIFA(bool CBLCPHHPHAH)
		{
			if (EFJKALEIIMA != null)
			{
				JNFCBEDMDFN.SetActive(!CBLCPHHPHAH);
				EFJKALEIIMA.SetActive(CBLCPHHPHAH);
			}
			if (GLAHJFEDPPK != null)
			{
				DJHPHAHIKOE.SetActive(!CBLCPHHPHAH);
				GLAHJFEDPPK.SetActive(CBLCPHHPHAH);
			}
		}

		private void KHHAIAPMDAF()
		{
			int count = IFJJCFMFHBH.Count;
			MFKFOFGANOO.positionCount = count;
			if (FJPACPNLPGM != null)
			{
				FJPACPNLPGM.positionCount = count;
			}
			for (int i = 0; i < count; i++)
			{
				MFKFOFGANOO.SetPosition(i, IFJJCFMFHBH.get_Item(i));
				if (FJPACPNLPGM != null)
				{
					FJPACPNLPGM.SetPosition(i, IFJJCFMFHBH.get_Item(i));
				}
			}
		}

		public void FJCKNDEFDKB(PLNLHHONEDP PAPJDGEPNMB, Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, float GFJOBMNOCDM, bool PFMIKDBGKNN, NOIBENINIII IMJEPJKHLDA)
		{
			NOPECNBKLGJ nOPECNBKLGJ = NOPECNBKLGJ.IMEHFOJFKKB;
			switch (PAPJDGEPNMB)
			{
			case PLNLHHONEDP.GeometricArc:
				DJAFLFCLCHF = ENCAHCDECGJ.NPDCGEFDDAD(FEJNILNCPEL, BHPNAHLMIHE, nOPECNBKLGJ.GOPIDLJLKKK, nOPECNBKLGJ.HKMJKEEAFEM, IMJEPJKHLDA, IFJJCFMFHBH);
				break;
			case PLNLHHONEDP.PhysicsParabola:
				ENCAHCDECGJ.LAFIMCLNGND(FEJNILNCPEL, BHPNAHLMIHE, nOPECNBKLGJ.PEBDIKPOPJN, GFJOBMNOCDM, ref IFJJCFMFHBH, nOPECNBKLGJ.NGCGKBEBLIJ, nOPECNBKLGJ.IKPKONPILKN, PFMIKDBGKNN, 24u, IMJEPJKHLDA);
				DJAFLFCLCHF = IFJJCFMFHBH.get_Item(IFJJCFMFHBH.Count - 1);
				break;
			}
			KHHAIAPMDAF();
			IKFEKJOELCN(DJAFLFCLCHF);
		}

		public void FPNPPHIPMGF(bool ECACABAAFDJ)
		{
			FDGEBPEIKAM = ECACABAAFDJ;
			JKGCGJEILDL.SetActive(ECACABAAFDJ && !BBKDHKFAGHI);
		}

		public void FJCKNDEFDKB(List<Vector3> LJOKKHADJFE)
		{
			IFJJCFMFHBH.Clear();
			IFJJCFMFHBH.AddRange(LJOKKHADJFE);
			DJAFLFCLCHF = IFJJCFMFHBH.get_Item(IFJJCFMFHBH.Count - 1);
			KHHAIAPMDAF();
			IKFEKJOELCN(DJAFLFCLCHF);
		}

		public CAGBKFANIIP(string KJBCGCDBAOP, string PKCADDEHEHO, string MBCHHLFAJGL, string CHGMHFGNPLI, Transform NMMILDIJDLE)
		{
			JKGCGJEILDL = new GameObject("WarningLine");
			JKGCGJEILDL.transform.SetParent(NMMILDIJDLE);
			JKGCGJEILDL.transform.localPosition = Vector3.zero;
			JKGCGJEILDL.transform.localRotation = Quaternion.identity;
			JKGCGJEILDL.transform.localScale = Vector3.one;
			ADLEADDLAFD = Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(KJBCGCDBAOP);
			JNFCBEDMDFN = DMAIBPDOCDD.JPOHKHIBACO.HNGMIPAOACC(ADLEADDLAFD, JKGCGJEILDL.transform);
			MFKFOFGANOO = JNFCBEDMDFN.GetComponentInChildren<LineRenderer>();
			OOICCJJLPPF = Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(PKCADDEHEHO);
			if (!string.IsNullOrEmpty(OOICCJJLPPF))
			{
				EFJKALEIIMA = DMAIBPDOCDD.JPOHKHIBACO.HNGMIPAOACC(OOICCJJLPPF, JKGCGJEILDL.transform);
			}
			if (EFJKALEIIMA != null)
			{
				EFJKALEIIMA.transform.localPosition = Vector3.zero;
				EFJKALEIIMA.transform.localRotation = Quaternion.identity;
				EFJKALEIIMA.transform.localScale = Vector3.one;
				EFJKALEIIMA.SetActive(value: false);
				FJPACPNLPGM = EFJKALEIIMA.GetComponentInChildren<LineRenderer>();
			}
			HBDMIMCFLMD = Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(MBCHHLFAJGL);
			if (!string.IsNullOrEmpty(HBDMIMCFLMD))
			{
				DJHPHAHIKOE = DMAIBPDOCDD.JPOHKHIBACO.HNGMIPAOACC(HBDMIMCFLMD, JKGCGJEILDL.transform);
				if (DJHPHAHIKOE != null)
				{
					DJHPHAHIKOE.transform.localPosition = Vector3.zero;
					DJHPHAHIKOE.transform.localRotation = Quaternion.identity;
					DJHPHAHIKOE.transform.localScale = Vector3.one;
				}
			}
			DBAIJPFIMAP = Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(CHGMHFGNPLI);
			if (!string.IsNullOrEmpty(DBAIJPFIMAP))
			{
				GLAHJFEDPPK = DMAIBPDOCDD.JPOHKHIBACO.HNGMIPAOACC(DBAIJPFIMAP, JKGCGJEILDL.transform);
			}
			if (GLAHJFEDPPK != null)
			{
				GLAHJFEDPPK.transform.localPosition = Vector3.zero;
				GLAHJFEDPPK.transform.localRotation = Quaternion.identity;
				GLAHJFEDPPK.transform.localScale = Vector3.one;
				GLAHJFEDPPK.SetActive(value: false);
			}
		}

		public void KCEDLOPMKFF(bool ABNNCEIBMHB)
		{
			BBKDHKFAGHI = ABNNCEIBMHB;
			FPNPPHIPMGF(FDGEBPEIKAM);
		}

		public void GCOIBHGFMOC()
		{
			if (JNFCBEDMDFN != null)
			{
				DMAIBPDOCDD.JPOHKHIBACO.HDELDOOIKHG(JNFCBEDMDFN, ADLEADDLAFD);
				JNFCBEDMDFN = null;
				MFKFOFGANOO = null;
			}
			if (EFJKALEIIMA != null)
			{
				DMAIBPDOCDD.JPOHKHIBACO.HDELDOOIKHG(EFJKALEIIMA, ADLEADDLAFD);
				EFJKALEIIMA = null;
				FJPACPNLPGM = null;
			}
			if (DJHPHAHIKOE != null)
			{
				DMAIBPDOCDD.JPOHKHIBACO.HDELDOOIKHG(DJHPHAHIKOE, HBDMIMCFLMD);
				DJHPHAHIKOE = null;
			}
			if (GLAHJFEDPPK != null)
			{
				DMAIBPDOCDD.JPOHKHIBACO.HDELDOOIKHG(GLAHJFEDPPK, HBDMIMCFLMD);
				GLAHJFEDPPK = null;
			}
		}
	}

	private class DGPKDFGEFDA : DPJAEIGNDKN, IMEAABIHLMP, GDELMHNOCKK, MMNDKOCGKFL
	{
		private GameObject JKGCGJEILDL;

		private readonly string PKLENEOPMCN;

		private GameObject MPKNKOHEBDC;

		private readonly string GPMLIJODJDJ;

		private GameObject JFHMJMHBLDJ;

		private bool FDGEBPEIKAM = true;

		private bool BBKDHKFAGHI;

		public void LDDAGPILMGO(Quaternion LLKOLAIIBDB)
		{
			JKGCGJEILDL.transform.rotation = LLKOLAIIBDB;
		}

		public void PEEIDOMACAJ(float GMLNMKJCLGK)
		{
			if (!(MPKNKOHEBDC == null))
			{
				MPKNKOHEBDC.GetComponentInChildren<EffectAnimSpeedCtrl>()?.BOCLKFPEKMF(GMLNMKJCLGK);
			}
		}

		public void CAKBEDDDAKG(uint KCHHHDKKHIA, uint CIAEDNKDLPG)
		{
		}

		public void MJHLNCEJIFA(bool CBLCPHHPHAH)
		{
			if (!(JFHMJMHBLDJ == null))
			{
				JFHMJMHBLDJ.SetActive(CBLCPHHPHAH);
				MPKNKOHEBDC.SetActive(!CBLCPHHPHAH);
			}
		}

		public void FHOHKHLGAMM(uint MDLJCPCEJCM, uint DMDHHKAKIGL)
		{
			if (JKGCGJEILDL == null)
			{
				return;
			}
			if (MPKNKOHEBDC != null)
			{
				SimpleViewConeController componentInChildren = MPKNKOHEBDC.GetComponentInChildren<SimpleViewConeController>();
				if (componentInChildren != null)
				{
					MPKNKOHEBDC.transform.localPosition = new Vector3(0f, 0f, (float)(0L - (long)DMDHHKAKIGL) / 100f / 2f);
					componentInChildren.rectWidth = (float)MDLJCPCEJCM / 100f;
					componentInChildren.rectLength = (float)DMDHHKAKIGL / 100f;
					return;
				}
			}
			JKGCGJEILDL.transform.localScale = new Vector3((float)MDLJCPCEJCM / 100f, 1f, (float)DMDHHKAKIGL / 100f);
		}

		public void EFNODPDPDBH(float DEFOAMHMDLH)
		{
			if (!(MPKNKOHEBDC == null))
			{
				SimpleViewConeController componentInChildren = MPKNKOHEBDC.GetComponentInChildren<SimpleViewConeController>();
				if (!(componentInChildren == null))
				{
					componentInChildren.alert = Mathf.Clamp01(DEFOAMHMDLH);
				}
			}
		}

		public void ODCNFLOPNOL()
		{
			if (MPKNKOHEBDC == null)
			{
				return;
			}
			Animator componentInChildren = MPKNKOHEBDC.GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				componentInChildren.Rebind();
				componentInChildren.Play(0, 0, 0f);
				return;
			}
			Animation component = MPKNKOHEBDC.GetComponent<Animation>();
			if (component != null)
			{
				component.Play();
			}
		}

		public void DNBBCHIDMBF(FOBNIENIKIH PAPJDGEPNMB)
		{
			if (!(MPKNKOHEBDC != null))
			{
				return;
			}
			SimpleViewConeController componentInChildren = MPKNKOHEBDC.GetComponentInChildren<SimpleViewConeController>();
			if (componentInChildren != null)
			{
				switch (PAPJDGEPNMB)
				{
				case FOBNIENIKIH.Rectangle:
					componentInChildren.shapeMode = SimpleViewConeController.PFNBFKFEECP.Rectangle;
					break;
				case FOBNIENIKIH.Circle:
					componentInChildren.shapeMode = SimpleViewConeController.PFNBFKFEECP.Circle;
					break;
				case FOBNIENIKIH.Sector:
					componentInChildren.shapeMode = SimpleViewConeController.PFNBFKFEECP.Sector;
					break;
				}
			}
		}

		public void KCEDLOPMKFF(bool ABNNCEIBMHB)
		{
			BBKDHKFAGHI = ABNNCEIBMHB;
			FPNPPHIPMGF(FDGEBPEIKAM);
		}

		public void CAKBEDDDAKG(uint KKLLNAOJDIL)
		{
			if (JKGCGJEILDL == null)
			{
				return;
			}
			if (MPKNKOHEBDC != null)
			{
				SimpleViewConeController componentInChildren = MPKNKOHEBDC.GetComponentInChildren<SimpleViewConeController>();
				if (componentInChildren != null)
				{
					switch (componentInChildren.shapeMode)
					{
					case SimpleViewConeController.PFNBFKFEECP.Circle:
						componentInChildren.circleInnerRadius = 0f;
						componentInChildren.circleRadius = (float)KKLLNAOJDIL / 100f;
						break;
					case SimpleViewConeController.PFNBFKFEECP.Sector:
						componentInChildren.innerRadius = 0f;
						componentInChildren.radius = (float)KKLLNAOJDIL / 100f;
						break;
					}
					componentInChildren.FDCHEKJPFDJ();
					componentInChildren.alert = 0f;
					return;
				}
			}
			float num = (float)KKLLNAOJDIL / 100f * 2f;
			Transform transform = JKGCGJEILDL.transform;
			Vector3 localScale = transform.localScale;
			localScale.x = num;
			localScale.y = num;
			localScale.z = num;
			transform.localScale = localScale;
		}

		public void IKFEKJOELCN(Vector3 OPADFCOKLIM)
		{
			JKGCGJEILDL.transform.position = OPADFCOKLIM;
		}

		public DGPKDFGEFDA(string AIAFJJENNMK, string MOOGAEPJADF, Transform NMMILDIJDLE)
		{
			JKGCGJEILDL = new GameObject("WarningObject");
			JKGCGJEILDL.transform.SetParent(NMMILDIJDLE);
			JKGCGJEILDL.transform.localPosition = Vector3.zero;
			JKGCGJEILDL.transform.localRotation = Quaternion.identity;
			JKGCGJEILDL.transform.localScale = Vector3.one;
			PKLENEOPMCN = Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(AIAFJJENNMK);
			MPKNKOHEBDC = DMAIBPDOCDD.JPOHKHIBACO.HNGMIPAOACC(PKLENEOPMCN, JKGCGJEILDL.transform);
			if (MPKNKOHEBDC != null)
			{
				MPKNKOHEBDC.transform.localPosition = Vector3.zero;
				MPKNKOHEBDC.transform.localRotation = Quaternion.identity;
				MPKNKOHEBDC.transform.localScale = Vector3.one;
				MPKNKOHEBDC.SetActive(value: true);
			}
			GPMLIJODJDJ = Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(MOOGAEPJADF);
			if (!string.IsNullOrEmpty(MOOGAEPJADF))
			{
				JFHMJMHBLDJ = DMAIBPDOCDD.JPOHKHIBACO.HNGMIPAOACC(GPMLIJODJDJ, JKGCGJEILDL.transform);
				if (JFHMJMHBLDJ != null)
				{
					JFHMJMHBLDJ.transform.localPosition = Vector3.zero;
					JFHMJMHBLDJ.transform.localRotation = Quaternion.identity;
					JFHMJMHBLDJ.transform.localScale = Vector3.one;
					JFHMJMHBLDJ.SetActive(value: false);
				}
			}
		}

		public void GCOIBHGFMOC()
		{
			if (MPKNKOHEBDC != null)
			{
				DMAIBPDOCDD.JPOHKHIBACO.HDELDOOIKHG(MPKNKOHEBDC, PKLENEOPMCN);
				MPKNKOHEBDC = null;
			}
			if (JFHMJMHBLDJ != null)
			{
				DMAIBPDOCDD.JPOHKHIBACO.HDELDOOIKHG(JFHMJMHBLDJ, GPMLIJODJDJ);
				JFHMJMHBLDJ = null;
			}
			if (JKGCGJEILDL != null)
			{
				Object.Destroy(JKGCGJEILDL);
			}
			JKGCGJEILDL = null;
		}

		public void FPNPPHIPMGF(bool ECACABAAFDJ)
		{
			FDGEBPEIKAM = ECACABAAFDJ;
			JKGCGJEILDL.SetActive(ECACABAAFDJ && !BBKDHKFAGHI);
		}

		public void JANPNHLNOEB(uint DHGMFPJDFNG)
		{
			if (!(MPKNKOHEBDC == null))
			{
				SimpleViewConeController componentInChildren = MPKNKOHEBDC.GetComponentInChildren<SimpleViewConeController>();
				if (!(componentInChildren == null))
				{
					componentInChildren.angle = DHGMFPJDFNG;
				}
			}
		}
	}

	public class MLPNBJLECIC
	{
		public string LPKNPCOLKDJ;

		private DPJAEIGNDKN MPKNKOHEBDC;

		public void KCEDLOPMKFF(bool ABNNCEIBMHB)
		{
			MPKNKOHEBDC?.KCEDLOPMKFF(ABNNCEIBMHB);
		}

		public void GCOIBHGFMOC()
		{
			MPKNKOHEBDC?.GCOIBHGFMOC();
		}

		public void IKFEKJOELCN(Vector3 OPADFCOKLIM)
		{
			MPKNKOHEBDC?.IKFEKJOELCN(OPADFCOKLIM);
		}

		public void BOCLKFPEKMF(float GMLNMKJCLGK)
		{
			if (MPKNKOHEBDC != null && MPKNKOHEBDC is GDELMHNOCKK gDELMHNOCKK)
			{
				gDELMHNOCKK.PEEIDOMACAJ(GMLNMKJCLGK);
			}
		}

		public MLPNBJLECIC(string LJOKKHADJFE, DPJAEIGNDKN BPNAMLNEDMJ)
		{
			LPKNPCOLKDJ = LJOKKHADJFE;
			MPKNKOHEBDC = BPNAMLNEDMJ;
		}

		public void EFNODPDPDBH(float DEFOAMHMDLH)
		{
			if (MPKNKOHEBDC != null && MPKNKOHEBDC is GDELMHNOCKK gDELMHNOCKK)
			{
				gDELMHNOCKK.EFNODPDPDBH(DEFOAMHMDLH);
			}
		}

		public void ODCNFLOPNOL()
		{
			if (MPKNKOHEBDC != null && MPKNKOHEBDC is GDELMHNOCKK gDELMHNOCKK)
			{
				gDELMHNOCKK?.ODCNFLOPNOL();
			}
		}

		public void DNBBCHIDMBF(JJHIGFGHGMP FJGNLLKNIHD, uint[] MICLJJNHJEA)
		{
			if (MPKNKOHEBDC == null || !(MPKNKOHEBDC is MMNDKOCGKFL mMNDKOCGKFL))
			{
				return;
			}
			if (MICLJJNHJEA == null)
			{
				Debug.LogError($"[SkillWaringComp] SetShape size 为空,shape={FJGNLLKNIHD}");
				return;
			}
			switch (FJGNLLKNIHD)
			{
			case JJHIGFGHGMP.Sphere:
			case JJHIGFGHGMP.Cylinder:
				mMNDKOCGKFL.DNBBCHIDMBF(FOBNIENIKIH.Circle);
				if (MICLJJNHJEA.Length < 1)
				{
					Debug.LogError($"[SkillWaringComp] SetShape shape={FJGNLLKNIHD} 需要 size 长度>=1,实际={MICLJJNHJEA.Length}");
				}
				else
				{
					mMNDKOCGKFL.CAKBEDDDAKG(MICLJJNHJEA[0]);
				}
				break;
			case JJHIGFGHGMP.Cube:
				mMNDKOCGKFL.DNBBCHIDMBF(FOBNIENIKIH.Rectangle);
				if (MICLJJNHJEA.Length < 3)
				{
					Debug.LogError($"[SkillWaringComp] SetShape shape={FJGNLLKNIHD} 需要 size 长度>=3,实际={MICLJJNHJEA.Length}");
				}
				else
				{
					mMNDKOCGKFL.FHOHKHLGAMM(MICLJJNHJEA[0], MICLJJNHJEA[2]);
				}
				break;
			case JJHIGFGHGMP.Sector:
				mMNDKOCGKFL.DNBBCHIDMBF(FOBNIENIKIH.Sector);
				if (MICLJJNHJEA.Length < 3)
				{
					Debug.LogError($"[SkillWaringComp] SetShape shape={FJGNLLKNIHD} 需要 size 长度>=3,实际={MICLJJNHJEA.Length}");
					break;
				}
				mMNDKOCGKFL.CAKBEDDDAKG(MICLJJNHJEA[0]);
				mMNDKOCGKFL.JANPNHLNOEB(MICLJJNHJEA[2]);
				break;
			default:
				Debug.LogWarning($"[SkillWaringComp] SetShape 未处理的 shape={FJGNLLKNIHD}");
				break;
			}
		}
	}

	private const int PMMLALJJHCH = 72;

	private const int CHDDNOCBFKL = 100;

	private const int GMCPKOBAJAI = 6000;

	private JBAJNENGAEL BPPMCHNGPAF;

	private JBAJNENGAEL KNCFCJJNDBF;

	private DGPKDFGEFDA LPEMPDBIFNI;

	private DGPKDFGEFDA LEPBGIOEHCE;

	private CAGBKFANIIP FFGOONKPOJE;

	private readonly List<MLPNBJLECIC> FFOALIBIPNH = new List<MLPNBJLECIC>();

	public void LNOMDBNECEG(bool CBLCPHHPHAH)
	{
		FFGOONKPOJE?.MJHLNCEJIFA(CBLCPHHPHAH);
		LPEMPDBIFNI?.MJHLNCEJIFA(CBLCPHHPHAH);
		LEPBGIOEHCE?.MJHLNCEJIFA(CBLCPHHPHAH);
		BPPMCHNGPAF?.MJHLNCEJIFA(CBLCPHHPHAH);
	}

	public void ELKFEDPELII()
	{
		bool aBNNCEIBMHB = JOKEEIFCBEA.LEGGPMNJFIM(DNCPDCJEAIG.MAOHHLJACDI);
		BPPMCHNGPAF?.KCEDLOPMKFF(aBNNCEIBMHB);
		KNCFCJJNDBF?.KCEDLOPMKFF(aBNNCEIBMHB);
		LPEMPDBIFNI?.KCEDLOPMKFF(aBNNCEIBMHB);
		LEPBGIOEHCE?.KCEDLOPMKFF(aBNNCEIBMHB);
		FFGOONKPOJE?.KCEDLOPMKFF(aBNNCEIBMHB);
		foreach (MLPNBJLECIC item in FFOALIBIPNH)
		{
			item.KCEDLOPMKFF(aBNNCEIBMHB);
		}
	}

	public void EKKIOKDLELO(uint KKLLNAOJDIL)
	{
		if (BPPMCHNGPAF == null)
		{
			BAAGNOHEJBK(KKLLNAOJDIL);
		}
		else
		{
			BPPMCHNGPAF.CAKBEDDDAKG(KKLLNAOJDIL);
			KNCFCJJNDBF.CAKBEDDDAKG(KKLLNAOJDIL);
		}
		BPPMCHNGPAF.FPNPPHIPMGF(ECACABAAFDJ: true);
		ELKFEDPELII();
	}

	public void EGFDNOOKMMF()
	{
		FFGOONKPOJE?.FPNPPHIPMGF(ECACABAAFDJ: false);
		FFGOONKPOJE?.MJHLNCEJIFA(CBLCPHHPHAH: false);
		LPEMPDBIFNI?.FPNPPHIPMGF(ECACABAAFDJ: false);
		LPEMPDBIFNI?.MJHLNCEJIFA(CBLCPHHPHAH: false);
	}

	public void MEDFPIJOALI(Vector3 PLBJLNMMDCI, uint KKLLNAOJDIL, bool COEAAJOBEHI = false)
	{
		if (LPEMPDBIFNI == null)
		{
			HAKKNJGEHEJ(KKLLNAOJDIL);
		}
		else
		{
			LPEMPDBIFNI.CAKBEDDDAKG(KKLLNAOJDIL);
		}
		LPEMPDBIFNI.FPNPPHIPMGF(ECACABAAFDJ: true);
		LPEMPDBIFNI.IKFEKJOELCN(PLBJLNMMDCI);
		if (COEAAJOBEHI)
		{
			Vector3 mAFGBGEHLBJ = PLBJLNMMDCI - DNCPDCJEAIG.FMFKPIGFEJD.position;
			mAFGBGEHLBJ.y = 0f;
			mAFGBGEHLBJ.Normalize();
			KNCFCJJNDBF?.FPNPPHIPMGF(ECACABAAFDJ: true);
			KNCFCJJNDBF?.LDDAGPILMGO(mAFGBGEHLBJ.CCFDLODIKPD());
		}
		else
		{
			KNCFCJJNDBF?.FPNPPHIPMGF(ECACABAAFDJ: false);
		}
		ELKFEDPELII();
	}

	public void NLOPPIKPEAA(MLPNBJLECIC BKAAJALFCPE)
	{
		if (BKAAJALFCPE != null)
		{
			BKAAJALFCPE.GCOIBHGFMOC();
			FFOALIBIPNH.Remove(BKAAJALFCPE);
		}
	}

	public void NLKFLDNECCG()
	{
		if (LEPBGIOEHCE == null)
		{
			LEPBGIOEHCE = new DGPKDFGEFDA(LKPKEOCIFAI.PBKDJDIEMAG.ACAEDJJCGGN, LKPKEOCIFAI.PBKDJDIEMAG.CKAEOHMGEDI, DNCPDCJEAIG.FMFKPIGFEJD);
		}
		LEPBGIOEHCE.FPNPPHIPMGF(ECACABAAFDJ: true);
		ELKFEDPELII();
	}

	private void HAKKNJGEHEJ(uint KKLLNAOJDIL)
	{
		if (LPEMPDBIFNI == null)
		{
			LPEMPDBIFNI = new DGPKDFGEFDA(LKPKEOCIFAI.PBKDJDIEMAG.FMLILIENDGL, LKPKEOCIFAI.PBKDJDIEMAG.PODKNCKDIGC, DNCPDCJEAIG.FMFKPIGFEJD);
			LPEMPDBIFNI.CAKBEDDDAKG(KKLLNAOJDIL);
		}
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		if (BPPMCHNGPAF != null)
		{
			BPPMCHNGPAF.GCOIBHGFMOC();
			BPPMCHNGPAF = null;
		}
		if (KNCFCJJNDBF != null)
		{
			KNCFCJJNDBF.GCOIBHGFMOC();
			KNCFCJJNDBF = null;
		}
		if (LPEMPDBIFNI != null)
		{
			LPEMPDBIFNI.GCOIBHGFMOC();
			LPEMPDBIFNI = null;
		}
		if (FFGOONKPOJE != null)
		{
			FFGOONKPOJE.GCOIBHGFMOC();
			FFGOONKPOJE = null;
		}
		for (int i = 0; i < FFOALIBIPNH.Count; i++)
		{
			FFOALIBIPNH.get_Item(i).GCOIBHGFMOC();
		}
		FFOALIBIPNH.Clear();
	}

	public void PLGIFOACGKE()
	{
		BPPMCHNGPAF?.FPNPPHIPMGF(ECACABAAFDJ: false);
		BPPMCHNGPAF?.MJHLNCEJIFA(CBLCPHHPHAH: false);
		KNCFCJJNDBF?.FPNPPHIPMGF(ECACABAAFDJ: false);
		KNCFCJJNDBF?.MJHLNCEJIFA(CBLCPHHPHAH: false);
	}

	private void GCPDMJMGIGJ()
	{
		if (FFGOONKPOJE == null)
		{
			FFGOONKPOJE = new CAGBKFANIIP(LKPKEOCIFAI.PBKDJDIEMAG.MPPEHIIEJHO, LKPKEOCIFAI.PBKDJDIEMAG.JHEGDNPAGPH, LKPKEOCIFAI.PBKDJDIEMAG.GONMJCHPIEM, LKPKEOCIFAI.PBKDJDIEMAG.HMGNLAMAJBK, DNCPDCJEAIG.FMFKPIGFEJD);
		}
	}

	public void AJHIEDGCGNP()
	{
		LPEMPDBIFNI?.FPNPPHIPMGF(ECACABAAFDJ: false);
		LPEMPDBIFNI?.MJHLNCEJIFA(CBLCPHHPHAH: false);
		LEPBGIOEHCE?.FPNPPHIPMGF(ECACABAAFDJ: false);
		LEPBGIOEHCE?.MJHLNCEJIFA(CBLCPHHPHAH: false);
	}

	public void COGLINOMGKM(PLNLHHONEDP PAPJDGEPNMB, Vector3 BHPNAHLMIHE, uint IJPHKGDGDFK, float GFJOBMNOCDM = 0f, bool PFMIKDBGKNN = false, bool COEAAJOBEHI = false)
	{
		Vector3 fEJNILNCPEL = DNCPDCJEAIG.MAOHHLJACDI.MNBPAODDDJG.HIEPCEDGLJI(DNCPDCJEAIG.MAOHHLJACDI);
		COGLINOMGKM(PAPJDGEPNMB, fEJNILNCPEL, BHPNAHLMIHE, IJPHKGDGDFK, GFJOBMNOCDM, PFMIKDBGKNN, COEAAJOBEHI);
	}

	public void COGLINOMGKM(List<Vector3> LJOKKHADJFE, uint IJPHKGDGDFK, bool COEAAJOBEHI = false)
	{
		if (LJOKKHADJFE == null || LJOKKHADJFE.Count < 2)
		{
			EGFDNOOKMMF();
			return;
		}
		GCPDMJMGIGJ();
		FFGOONKPOJE.FJCKNDEFDKB(LJOKKHADJFE);
		FFGOONKPOJE.FPNPPHIPMGF(ECACABAAFDJ: true);
		MEDFPIJOALI(FFGOONKPOJE.DJAFLFCLCHF, IJPHKGDGDFK, COEAAJOBEHI);
		ELKFEDPELII();
	}

	private void BAAGNOHEJBK(uint KKLLNAOJDIL)
	{
		if (BPPMCHNGPAF == null)
		{
			BPPMCHNGPAF = new JBAJNENGAEL("ReleaseRange", LKPKEOCIFAI.PBKDJDIEMAG.BMOHBIIBDCC, DNCPDCJEAIG.FMFKPIGFEJD);
			BPPMCHNGPAF.DNBBCHIDMBF(FOBNIENIKIH.Annular, KKLLNAOJDIL - 100, KKLLNAOJDIL + 100);
			KNCFCJJNDBF = new JBAJNENGAEL("RangeLimit", LKPKEOCIFAI.PBKDJDIEMAG.DPBGPKNDBBO, DNCPDCJEAIG.FMFKPIGFEJD);
			KNCFCJJNDBF.DNBBCHIDMBF(FOBNIENIKIH.AnnularSector, KKLLNAOJDIL - 100, KKLLNAOJDIL + 100, 6000u);
		}
	}

	public void COGLINOMGKM(PLNLHHONEDP PAPJDGEPNMB, Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, uint IJPHKGDGDFK, float GFJOBMNOCDM = 0f, bool PFMIKDBGKNN = false, bool COEAAJOBEHI = false)
	{
		GCPDMJMGIGJ();
		FFGOONKPOJE.FJCKNDEFDKB(PAPJDGEPNMB, FEJNILNCPEL, BHPNAHLMIHE, GFJOBMNOCDM, PFMIKDBGKNN, DNCPDCJEAIG.MAOHHLJACDI);
		FFGOONKPOJE.FPNPPHIPMGF(ECACABAAFDJ: true);
		MEDFPIJOALI(BHPNAHLMIHE, IJPHKGDGDFK, COEAAJOBEHI);
		LPEMPDBIFNI.IKFEKJOELCN(FFGOONKPOJE.DJAFLFCLCHF);
		ELKFEDPELII();
	}

	public MLPNBJLECIC EANIDNFOHMA(string IPHKEPIABKB, bool LFLOHMENOJN = false)
	{
		if (string.IsNullOrEmpty(IPHKEPIABKB))
		{
			return null;
		}
		for (int i = 0; i < FFOALIBIPNH.Count; i++)
		{
			if (FFOALIBIPNH.get_Item(i).LPKNPCOLKDJ == IPHKEPIABKB)
			{
				FFOALIBIPNH.get_Item(i).ODCNFLOPNOL();
				return FFOALIBIPNH.get_Item(i);
			}
		}
		DGPKDFGEFDA dGPKDFGEFDA = new DGPKDFGEFDA(IPHKEPIABKB, null, LFLOHMENOJN ? null : DNCPDCJEAIG.FMFKPIGFEJD);
		dGPKDFGEFDA.FPNPPHIPMGF(ECACABAAFDJ: true);
		MLPNBJLECIC mLPNBJLECIC = new MLPNBJLECIC(IPHKEPIABKB, dGPKDFGEFDA);
		FFOALIBIPNH.Add(mLPNBJLECIC);
		ELKFEDPELII();
		return mLPNBJLECIC;
	}
}
