using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;

public class Skidmarks : MonoBehaviour
{
	private class BJPPCJMFHNB
	{
		public GameObject LLJMDMEOLKJ;

		private int EABDENKIHEM = -1;

		private RaycastHit AOCCKNCCNHB;

		private Skidmarks BIPLCLBEBAN;

		private Transform PPJGFEAOAKE => LLJMDMEOLKJ.transform;

		public void OFCHJEBIIKP()
		{
			EABDENKIHEM = -1;
		}

		public BJPPCJMFHNB(Skidmarks BCGNDCKKIPH)
		{
			BIPLCLBEBAN = BCGNDCKKIPH;
		}

		public void Update(float BHCGKACPHII)
		{
			EABDENKIHEM = BIPLCLBEBAN.PDIBEDIHHPD(PPJGFEAOAKE.position + Vector3.down * BIPLCLBEBAN.Radius, Vector3.up, BHCGKACPHII, EABDENKIHEM);
		}
	}

	private class LBIIGNNCIBE
	{
		public Vector3 BEGGJMADLDC = Vector3.zero;

		public Vector3 FKEOEKIOIKN = Vector3.zero;

		public Vector4 MDLANMCBJOJ = Vector4.zero;

		public Vector3 GDIICJNGNBI = Vector3.zero;

		public Vector3 HPJDGLDDLDF = Vector3.zero;

		public byte LNGNJEGJOAA;

		public int EAFLHPHMLBF;
	}

	[DefaultMember("Item")]
	private class CELEEELOINO
	{
		public GameObject LLJMDMEOLKJ;

		public Mesh CEMFPDKCEDH;

		public MeshRenderer DILPHDJAIMG;

		public MeshFilter MODJLNFBHEH;

		public LBIIGNNCIBE[] OINNOEKACDI;

		public Vector3[] JDEPPHKMMHG;

		public Vector3[] OGNKOHDOJLK;

		public Vector4[] KADEMHEGEMI;

		public Color32[] FCCBAOGFLFI;

		public Vector2[] KBNNPDPJIGB;

		public int[] IGAIOFCCAMM;

		public int DFBAMJMDJBB;

		public int PFFIALABHCK;

		public bool DKPNOFMLNIO;

		public bool LLEIKBNPCOD;

		private Skidmarks BIPLCLBEBAN;

		public Transform PPJGFEAOAKE => LLJMDMEOLKJ.transform;

		// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
		public LBIIGNNCIBE JOKJKBCBJAG(int JFDBEBMJNEE)
		{
			return OINNOEKACDI[JFDBEBMJNEE];
		}

		private void IMKICJMHBLD(int JFDBEBMJNEE, float GOECDMLFLCK)
		{
			FCCBAOGFLFI[JFDBEBMJNEE * 4] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)((float)(int)FCCBAOGFLFI[JFDBEBMJNEE * 4].a * GOECDMLFLCK));
			FCCBAOGFLFI[JFDBEBMJNEE * 4 + 1] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)((float)(int)FCCBAOGFLFI[JFDBEBMJNEE * 4 + 1].a * GOECDMLFLCK));
			FCCBAOGFLFI[JFDBEBMJNEE * 4 + 2] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)((float)(int)FCCBAOGFLFI[JFDBEBMJNEE * 4 + 2].a * GOECDMLFLCK));
			FCCBAOGFLFI[JFDBEBMJNEE * 4 + 3] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)((float)(int)FCCBAOGFLFI[JFDBEBMJNEE * 4 + 3].a * GOECDMLFLCK));
		}

		public void FLKFBNEPBNF()
		{
			LBIIGNNCIBE lBIIGNNCIBE = OINNOEKACDI[PFFIALABHCK];
			if (lBIIGNNCIBE.EAFLHPHMLBF != -1)
			{
				LBIIGNNCIBE lBIIGNNCIBE2 = OINNOEKACDI[lBIIGNNCIBE.EAFLHPHMLBF];
				Vector3 position = BIPLCLBEBAN.MarkRoot.transform.position;
				JDEPPHKMMHG[PFFIALABHCK * 4] = lBIIGNNCIBE2.GDIICJNGNBI - position;
				JDEPPHKMMHG[PFFIALABHCK * 4 + 1] = lBIIGNNCIBE2.HPJDGLDDLDF - position;
				JDEPPHKMMHG[PFFIALABHCK * 4 + 2] = lBIIGNNCIBE.GDIICJNGNBI - position;
				JDEPPHKMMHG[PFFIALABHCK * 4 + 3] = lBIIGNNCIBE.HPJDGLDDLDF - position;
				OGNKOHDOJLK[PFFIALABHCK * 4] = lBIIGNNCIBE2.FKEOEKIOIKN;
				OGNKOHDOJLK[PFFIALABHCK * 4 + 1] = lBIIGNNCIBE2.FKEOEKIOIKN;
				OGNKOHDOJLK[PFFIALABHCK * 4 + 2] = lBIIGNNCIBE.FKEOEKIOIKN;
				OGNKOHDOJLK[PFFIALABHCK * 4 + 3] = lBIIGNNCIBE.FKEOEKIOIKN;
				KADEMHEGEMI[PFFIALABHCK * 4] = lBIIGNNCIBE2.MDLANMCBJOJ;
				KADEMHEGEMI[PFFIALABHCK * 4 + 1] = lBIIGNNCIBE2.MDLANMCBJOJ;
				KADEMHEGEMI[PFFIALABHCK * 4 + 2] = lBIIGNNCIBE.MDLANMCBJOJ;
				KADEMHEGEMI[PFFIALABHCK * 4 + 3] = lBIIGNNCIBE.MDLANMCBJOJ;
				FCCBAOGFLFI[PFFIALABHCK * 4] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, lBIIGNNCIBE2.LNGNJEGJOAA);
				FCCBAOGFLFI[PFFIALABHCK * 4 + 1] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, lBIIGNNCIBE2.LNGNJEGJOAA);
				FCCBAOGFLFI[PFFIALABHCK * 4 + 2] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, lBIIGNNCIBE.LNGNJEGJOAA);
				FCCBAOGFLFI[PFFIALABHCK * 4 + 3] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, lBIIGNNCIBE.LNGNJEGJOAA);
				KBNNPDPJIGB[PFFIALABHCK * 4] = new Vector2(0f, 0f);
				KBNNPDPJIGB[PFFIALABHCK * 4 + 1] = new Vector2(0f, 1f);
				KBNNPDPJIGB[PFFIALABHCK * 4 + 2] = new Vector2(1f, 0f);
				KBNNPDPJIGB[PFFIALABHCK * 4 + 3] = new Vector2(1f, 1f);
				IGAIOFCCAMM[PFFIALABHCK * 6] = PFFIALABHCK * 4;
				IGAIOFCCAMM[PFFIALABHCK * 6 + 2] = PFFIALABHCK * 4 + 1;
				IGAIOFCCAMM[PFFIALABHCK * 6 + 1] = PFFIALABHCK * 4 + 2;
				IGAIOFCCAMM[PFFIALABHCK * 6 + 3] = PFFIALABHCK * 4 + 2;
				IGAIOFCCAMM[PFFIALABHCK * 6 + 5] = PFFIALABHCK * 4 + 1;
				IGAIOFCCAMM[PFFIALABHCK * 6 + 4] = PFFIALABHCK * 4 + 3;
				DKPNOFMLNIO = true;
			}
		}

		public void HBHDJBNNFFB()
		{
			for (int i = 0; i < OINNOEKACDI.Length; i++)
			{
				LBIIGNNCIBE lBIIGNNCIBE = OINNOEKACDI[i];
				if (lBIIGNNCIBE.EAFLHPHMLBF != -1)
				{
					LBIIGNNCIBE lBIIGNNCIBE2 = OINNOEKACDI[lBIIGNNCIBE.EAFLHPHMLBF];
					Vector3 position = BIPLCLBEBAN.transform.position;
					JDEPPHKMMHG[i * 4] = lBIIGNNCIBE2.GDIICJNGNBI - position;
					JDEPPHKMMHG[i * 4 + 1] = lBIIGNNCIBE2.HPJDGLDDLDF - position;
					JDEPPHKMMHG[i * 4 + 2] = lBIIGNNCIBE.GDIICJNGNBI - position;
					JDEPPHKMMHG[i * 4 + 3] = lBIIGNNCIBE.HPJDGLDDLDF - position;
				}
			}
			DKPNOFMLNIO = true;
			JCNGNDBPCGE();
		}

		public void BNMIMODLHDJ(float HNCOOLDLPDC)
		{
			float num = Mathf.Min(HNCOOLDLPDC, 1f);
			if (DFBAMJMDJBB > PFFIALABHCK)
			{
				for (int i = DFBAMJMDJBB; i < BIPLCLBEBAN.MaxMarks; i++)
				{
					IMKICJMHBLD(i, 1f - num);
				}
				for (int j = 0; j < PFFIALABHCK; j++)
				{
					IMKICJMHBLD(j, 1f - num);
				}
			}
			else
			{
				for (int k = DFBAMJMDJBB; k < PFFIALABHCK; k++)
				{
					IMKICJMHBLD(k, 1f - num);
				}
			}
			DKPNOFMLNIO = true;
			JCNGNDBPCGE();
		}

		private Vector4 DIHLONEEIDL(Vector3 NAFHJNMHMON, Vector3 JBMLGDMNKAH, Vector3 EDMLKCMJGCP)
		{
			Vector3 normalized = Vector3.Cross(NAFHJNMHMON - JBMLGDMNKAH, EDMLKCMJGCP).normalized;
			return new Vector4(normalized.x, normalized.y, normalized.z, 1f);
		}

		public CELEEELOINO(Skidmarks BCGNDCKKIPH)
		{
			BIPLCLBEBAN = BCGNDCKKIPH;
		}

		public void Start()
		{
			DFBAMJMDJBB = PFFIALABHCK;
		}

		public void JCNGNDBPCGE()
		{
			if (DKPNOFMLNIO)
			{
				DKPNOFMLNIO = false;
				CEMFPDKCEDH.vertices = JDEPPHKMMHG;
				CEMFPDKCEDH.normals = OGNKOHDOJLK;
				CEMFPDKCEDH.tangents = KADEMHEGEMI;
				CEMFPDKCEDH.triangles = IGAIOFCCAMM;
				CEMFPDKCEDH.colors32 = FCCBAOGFLFI;
				CEMFPDKCEDH.uv = KBNNPDPJIGB;
				MODJLNFBHEH.sharedMesh = CEMFPDKCEDH;
			}
		}
	}

	public GameObject[] Wheels;

	public Material SkidmarksMaterial;

	public int MaxMarks = 256;

	public float MarkWidth = 0.35f;

	public float GroundOffset = 0.02f;

	public float MinDistance = 0.25f;

	public float FadeInDuration = 1f;

	public float FadeOutDuration = 2f;

	public float FadeOutDurationDelay = 2f;

	public float Radius;

	[HideInInspector]
	public GameObject MarkRoot;

	private CELEEELOINO BELJCBKGEHJ;

	private CELEEELOINO LAAPAPOGPGI;

	private CELEEELOINO HEGLLLPAGDN;

	private BJPPCJMFHNB[] ECBCIFHOLHA;

	private bool DKPNOFMLNIO;

	private bool LLEIKBNPCOD;

	private Vector3 GELMEGEKPOD;

	public Vector3 mSceneCenter = Vector3.zero;

	private const float OFCHPPFNOBC = 0.01f;

	private float GBGLEBECBDH;

	private float LJIKJNABDGH;

	private float NODGNIHCMMJ;

	private bool AELANNIOBOP;

	protected void Start()
	{
		mSceneCenter = (GELMEGEKPOD = transform.position);
		CIGPONLEKIF();
	}

	private void CIGPONLEKIF()
	{
		_ = SkidmarksMaterial;
		ECBCIFHOLHA = new BJPPCJMFHNB[Wheels.Length];
		for (int i = 0; i < Wheels.Length; i++)
		{
			ECBCIFHOLHA[i] = new BJPPCJMFHNB(this)
			{
				LLJMDMEOLKJ = Wheels[i]
			};
		}
		MarkRoot = new GameObject(base.gameObject.name + "_SkidRoot");
		MarkRoot.transform.position = mSceneCenter;
		BELJCBKGEHJ = new CELEEELOINO(this)
		{
			LLJMDMEOLKJ = new GameObject("Middle")
		};
		BELJCBKGEHJ.PPJGFEAOAKE.SetParent(MarkRoot.transform, worldPositionStays: false);
		HBILJJMINFH(BELJCBKGEHJ, MaxMarks);
		GameObject gameObject = new GameObject("Start");
		gameObject.transform.SetParent(MarkRoot.transform);
		gameObject.transform.position = Vector3.zero;
		GameObject gameObject2 = new GameObject("End");
		gameObject2.transform.SetParent(MarkRoot.transform);
		gameObject2.transform.position = Vector3.zero;
	}

	public void HMAMMOJKOLO(Vector3 JCECOLIPJCB)
	{
		mSceneCenter = JCECOLIPJCB;
		MarkRoot.transform.position = mSceneCenter;
		BELJCBKGEHJ.HBHDJBNNFFB();
	}

	private void HBILJJMINFH(CELEEELOINO IEELGIJIDAL, int KEJAOLBHLEH)
	{
		IEELGIJIDAL.DILPHDJAIMG = IEELGIJIDAL.LLJMDMEOLKJ.AddComponent<MeshRenderer>();
		IEELGIJIDAL.CEMFPDKCEDH = new Mesh();
		IEELGIJIDAL.CEMFPDKCEDH.MarkDynamic();
		IEELGIJIDAL.MODJLNFBHEH = IEELGIJIDAL.LLJMDMEOLKJ.AddComponent<MeshFilter>();
		IEELGIJIDAL.MODJLNFBHEH.sharedMesh = IEELGIJIDAL.CEMFPDKCEDH;
		BLFJIGLJJEA(IEELGIJIDAL, KEJAOLBHLEH);
	}

	protected void Update()
	{
		MarkRoot.transform.rotation = Quaternion.identity;
		if ((transform.position - GELMEGEKPOD).normalized.magnitude > 0.01f)
		{
			if (!AELANNIOBOP)
			{
				BELJCBKGEHJ.Start();
				AELANNIOBOP = true;
			}
			NODGNIHCMMJ += Time.deltaTime;
			if (NODGNIHCMMJ >= FadeInDuration)
			{
				NODGNIHCMMJ = FadeInDuration;
			}
			BJPPCJMFHNB[] eCBCIFHOLHA = ECBCIFHOLHA;
			for (int i = 0; i < eCBCIFHOLHA.Length; i++)
			{
				eCBCIFHOLHA[i].Update(NODGNIHCMMJ / FadeInDuration);
			}
			GBGLEBECBDH = 0f;
			LJIKJNABDGH = 0f;
			BELJCBKGEHJ?.JCNGNDBPCGE();
			LAAPAPOGPGI?.JCNGNDBPCGE();
			HEGLLLPAGDN?.JCNGNDBPCGE();
		}
		else
		{
			AELANNIOBOP = false;
			if (LJIKJNABDGH <= FadeOutDurationDelay)
			{
				LJIKJNABDGH += Time.deltaTime;
			}
			else
			{
				LJIKJNABDGH = FadeOutDurationDelay;
				if (GBGLEBECBDH <= FadeOutDuration)
				{
					GBGLEBECBDH += Time.deltaTime;
					BJPPCJMFHNB[] eCBCIFHOLHA = ECBCIFHOLHA;
					for (int i = 0; i < eCBCIFHOLHA.Length; i++)
					{
						eCBCIFHOLHA[i].OFCHJEBIIKP();
					}
					BELJCBKGEHJ.BNMIMODLHDJ(GBGLEBECBDH / FadeOutDuration);
				}
				else
				{
					GBGLEBECBDH = FadeOutDuration;
				}
			}
			NODGNIHCMMJ = 0f;
		}
		GELMEGEKPOD = transform.position;
	}

	public int PDIBEDIHHPD(Vector3 HIBJHKBGELE, Vector3 EDMLKCMJGCP, float BHCGKACPHII, int EGFILAMMODB)
	{
		if (BHCGKACPHII > 1f)
		{
			BHCGKACPHII = 1f;
		}
		else if (BHCGKACPHII < 0f)
		{
			return -1;
		}
		if (EGFILAMMODB > 0 && (HIBJHKBGELE - BELJCBKGEHJ.JOKJKBCBJAG(EGFILAMMODB).BEGGJMADLDC).sqrMagnitude < Mathf.Pow(MinDistance, 2f))
		{
			return EGFILAMMODB;
		}
		LBIIGNNCIBE lBIIGNNCIBE = BELJCBKGEHJ.JOKJKBCBJAG(BELJCBKGEHJ.PFFIALABHCK);
		lBIIGNNCIBE.BEGGJMADLDC = HIBJHKBGELE + EDMLKCMJGCP * GroundOffset;
		lBIIGNNCIBE.FKEOEKIOIKN = EDMLKCMJGCP;
		lBIIGNNCIBE.LNGNJEGJOAA = (byte)(BHCGKACPHII * 255f);
		lBIIGNNCIBE.EAFLHPHMLBF = EGFILAMMODB;
		if (EGFILAMMODB != -1)
		{
			LBIIGNNCIBE lBIIGNNCIBE2 = BELJCBKGEHJ.JOKJKBCBJAG(EGFILAMMODB);
			Vector3 normalized = Vector3.Cross(lBIIGNNCIBE.BEGGJMADLDC - lBIIGNNCIBE2.BEGGJMADLDC, EDMLKCMJGCP).normalized;
			lBIIGNNCIBE.GDIICJNGNBI = lBIIGNNCIBE.BEGGJMADLDC + normalized * MarkWidth * 0.5f;
			lBIIGNNCIBE.HPJDGLDDLDF = lBIIGNNCIBE.BEGGJMADLDC - normalized * MarkWidth * 0.5f;
			lBIIGNNCIBE.MDLANMCBJOJ = new Vector4(normalized.x, normalized.y, normalized.z, 1f);
			if (lBIIGNNCIBE2.EAFLHPHMLBF == -1)
			{
				lBIIGNNCIBE2.MDLANMCBJOJ = lBIIGNNCIBE.MDLANMCBJOJ;
				lBIIGNNCIBE2.GDIICJNGNBI = lBIIGNNCIBE.BEGGJMADLDC + normalized * MarkWidth * 0.5f;
				lBIIGNNCIBE2.HPJDGLDDLDF = lBIIGNNCIBE.BEGGJMADLDC - normalized * MarkWidth * 0.5f;
			}
		}
		BELJCBKGEHJ.FLKFBNEPBNF();
		int pFFIALABHCK = BELJCBKGEHJ.PFFIALABHCK;
		BELJCBKGEHJ.PFFIALABHCK = ++BELJCBKGEHJ.PFFIALABHCK % MaxMarks;
		return pFFIALABHCK;
	}

	private void BLFJIGLJJEA(CELEEELOINO DCMKMAKLBDF, int CCFNJIAIHMB)
	{
		DCMKMAKLBDF.OINNOEKACDI = new LBIIGNNCIBE[CCFNJIAIHMB];
		for (int i = 0; i < CCFNJIAIHMB; i++)
		{
			DCMKMAKLBDF.OINNOEKACDI[i] = new LBIIGNNCIBE();
		}
		DCMKMAKLBDF.JDEPPHKMMHG = new Vector3[CCFNJIAIHMB * 4];
		DCMKMAKLBDF.OGNKOHDOJLK = new Vector3[CCFNJIAIHMB * 4];
		DCMKMAKLBDF.KADEMHEGEMI = new Vector4[CCFNJIAIHMB * 4];
		DCMKMAKLBDF.FCCBAOGFLFI = new Color32[CCFNJIAIHMB * 4];
		DCMKMAKLBDF.KBNNPDPJIGB = new Vector2[CCFNJIAIHMB * 4];
		DCMKMAKLBDF.IGAIOFCCAMM = new int[CCFNJIAIHMB * 6];
		DCMKMAKLBDF.DILPHDJAIMG.shadowCastingMode = ShadowCastingMode.Off;
		DCMKMAKLBDF.DILPHDJAIMG.receiveShadows = false;
		DCMKMAKLBDF.DILPHDJAIMG.material = SkidmarksMaterial;
		DCMKMAKLBDF.DILPHDJAIMG.lightProbeUsage = LightProbeUsage.Off;
	}
}
