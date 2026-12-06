using System.Collections.Generic;
using CommonFrameWork;
using GPUGrass;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class MPAJDPDLEAA : JHAGPJPBLPJ
{
	private class IFDLNCBHOLE
	{
		public Mesh CEMFPDKCEDH;

		public Material GBHHJDCNCLH;

		public int MOOIAKONNFG;

		public readonly List<Bounds> BKBNPLGDMMP = new List<Bounds>();

		private readonly List<List<CCODIJLCHPD.BMDGNPPJDJK>> JJBPGJIMKHK = new List<List<CCODIJLCHPD.BMDGNPPJDJK>>();

		public List<Matrix4x4[]> KKMFJMMOGBG = new List<Matrix4x4[]>();

		public List<int> HEDEGFAFMGJ = new List<int>();

		public void OGAJPHOPEJG()
		{
			GBHHJDCNCLH?.DisableKeyword("_USE_GPU_GRASS_DRAW_INSTANCE_DISPLACEMENT");
			GBHHJDCNCLH?.DisableKeyword("_USE_GPU_GRASS_DRAW_INSTANCE");
		}

		public void GNGEJMMMMHG(int NFBGPDPNNKD, int CCFNJIAIHMB)
		{
			for (int i = HEDEGFAFMGJ.Count; i < NFBGPDPNNKD + 1; i++)
			{
				HEDEGFAFMGJ.Add(0);
			}
			HEDEGFAFMGJ.set_Item(NFBGPDPNNKD, CCFNJIAIHMB);
		}

		public CCODIJLCHPD.BMDGNPPJDJK LKPGNPFMEJE(int LPAGIJHHDCM, int NFBGPDPNNKD)
		{
			while (JJBPGJIMKHK.Count <= LPAGIJHHDCM)
			{
				JJBPGJIMKHK.Add(new List<CCODIJLCHPD.BMDGNPPJDJK>());
			}
			List<CCODIJLCHPD.BMDGNPPJDJK> list = JJBPGJIMKHK.get_Item(LPAGIJHHDCM);
			while (list.Count <= NFBGPDPNNKD)
			{
				list.Add(new CCODIJLCHPD.BMDGNPPJDJK());
			}
			return list.get_Item(NFBGPDPNNKD);
		}

		public IFDLNCBHOLE(GameObject PJIBLJBPEAO)
		{
			if (!(PJIBLJBPEAO != null))
			{
				return;
			}
			CEMFPDKCEDH = PJIBLJBPEAO.GetComponentInChildren<MeshFilter>().sharedMesh;
			GBHHJDCNCLH = PJIBLJBPEAO.GetComponentInChildren<MeshRenderer>().sharedMaterial;
			MOOIAKONNFG = PJIBLJBPEAO.GetComponentInChildren<MeshRenderer>().gameObject.layer;
			if (GBHHJDCNCLH != null)
			{
				if (PJIBLJBPEAO.CompareTag("Magical"))
				{
					GBHHJDCNCLH.DisableKeyword("_USE_GPU_GRASS_DRAW_INSTANCE");
					GBHHJDCNCLH.EnableKeyword("_USE_GPU_GRASS_DRAW_INSTANCE_DISPLACEMENT");
				}
				else
				{
					GBHHJDCNCLH.DisableKeyword("_USE_GPU_GRASS_DRAW_INSTANCE_DISPLACEMENT");
					GBHHJDCNCLH.EnableKeyword("_USE_GPU_GRASS_DRAW_INSTANCE");
				}
			}
		}
	}

	private Camera IGDNDKGPKKB;

	private CullingGroup NDCMCHBPNND;

	private BoundingSphere[] HEINEGMJKLO;

	private int[] CIFCBEAEJME;

	private List<DBJEJJDPFID> HDMMAKBFFKM = new List<DBJEJJDPFID>();

	private List<DBJEJJDPFID> LIPCENFKNPO = new List<DBJEJJDPFID>();

	private bool PPNNDDJHNGK;

	private bool ILINMMKMJFD;

	private bool FJBDABONFAO;

	private int KKNLBIHDLIM;

	private float JELFGMIKCNH;

	private List<Dictionary<int, GrassData>> PKJKABFACGP = new List<Dictionary<int, GrassData>>();

	private int HDBLELCPPLD;

	private int IOCINEMCNGF;

	private DBJEJJDPFID[] LLFLBCJLBAD;

	private Vector3 NJENJHNCEIB;

	private float PPIKDEDKKHP;

	private readonly CCODIJLCHPD DGNCAKMAJGF = new CCODIJLCHPD();

	public const int GDADJFHKNMC = 2000;

	public const int LKHDOOJPEKL = 1023;

	private List<Matrix4x4[]> KMBJJMJNLEM = new List<Matrix4x4[]>();

	private List<IFDLNCBHOLE> KPOLOJMIJOG = new List<IFDLNCBHOLE>();

	private GameObject[] BIILEKIODEP;

	private void ELBFIJFOIEN()
	{
		for (int i = 0; i < KKNLBIHDLIM; i++)
		{
			if (!NDCMCHBPNND.IsVisible(i))
			{
				continue;
			}
			GrassSphere grassSphere = IJNGMGGICDN(i);
			if (grassSphere == null)
			{
				continue;
			}
			int distance = NDCMCHBPNND.GetDistance(i);
			if (JLBJEKIOFIH(JELFGMIKCNH, distance, grassSphere))
			{
				Gizmos.color = Color.red;
			}
			else if (!EPBLAJOOPKJ(grassSphere))
			{
				Gizmos.color = Color.black;
			}
			else
			{
				switch (distance)
				{
				case 0:
					Gizmos.color = Color.green;
					break;
				case 1:
					Gizmos.color = Color.cyan;
					break;
				case 2:
					Gizmos.color = Color.blue;
					break;
				default:
					Gizmos.color = Color.grey;
					break;
				}
			}
			Gizmos.DrawWireSphere(grassSphere.position, PANICNLFIIM.sphereRadius);
		}
	}

	private void IDPEINHPEGD(Matrix4x4[] FKEBEAONKGO)
	{
		KMBJJMJNLEM.Add(FKEBEAONKGO);
	}

	private float JPIJNPCFCCG()
	{
		return 2f * PANICNLFIIM.sphereRadius / Mathf.Sqrt(2f);
	}

	private void OFIPKFCPAHJ()
	{
		NDCMCHBPNND = new CullingGroup();
		HEINEGMJKLO = new BoundingSphere[2000];
		CIFCBEAEJME = new int[2000];
		NDCMCHBPNND.SetBoundingSpheres(HEINEGMJKLO);
		NDCMCHBPNND.SetBoundingSphereCount(0);
		if (IGDNDKGPKKB != null)
		{
			NDCMCHBPNND.targetCamera = IGDNDKGPKKB;
			NDCMCHBPNND.SetDistanceReferencePoint(IGDNDKGPKKB.transform);
		}
		NDCMCHBPNND.SetBoundingDistances(GLFPGEIDAMP);
		JELFGMIKCNH = JPIJNPCFCCG();
	}

	private void MNOCNFJMJFF()
	{
		AJAMHJABEHC();
		string[] grassBrushes = PANICNLFIIM.grassBrushes;
		BIILEKIODEP = new GameObject[grassBrushes.Length];
		for (int i = 0; i < grassBrushes.Length; i++)
		{
			string text = grassBrushes[i];
			if (!JIGFEFMMCMJ.IMEHFOJFKKB.BNOPKDNNFDN)
			{
				BIILEKIODEP[i] = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(text);
				if (BIILEKIODEP[i] == null)
				{
					LoggerHelper.Error("Grass prefab not exist! Path:" + text);
				}
			}
		}
		GameObject[] bIILEKIODEP = BIILEKIODEP;
		foreach (GameObject pJIBLJBPEAO in bIILEKIODEP)
		{
			KPOLOJMIJOG.Add(new IFDLNCBHOLE(pJIBLJBPEAO));
			PKJKABFACGP.Add(new Dictionary<int, GrassData>());
		}
	}

	public override void DGFCIHCNDKP(CommandBuffer FJIJPJEHALB, ref LightData BDKODIABLEF, CommandBuffer IELOLPFABPD = null)
	{
		if (FJIJPJEHALB != null)
		{
			DGNCAKMAJGF.NKNEIOMHCII(ref BDKODIABLEF);
			for (int i = 0; i < GLFPGEIDAMP.Length; i++)
			{
				JMPKCHNIKJN(i);
				NGMCDNAGIOC();
				GLNEPPNBJFP(FJIJPJEHALB, IELOLPFABPD, 0, i);
			}
		}
	}

	private void KLAAKNGLDIK()
	{
		DBJEJJDPFID[] lLFLBCJLBAD = LLFLBCJLBAD;
		foreach (DBJEJJDPFID obj in lLFLBCJLBAD)
		{
			Gizmos.color = Color.white;
			Gizmos.DrawWireCube(obj.OPADFCOKLIM, new Vector3(40f, 40f, 40f));
		}
		foreach (DBJEJJDPFID item in HDMMAKBFFKM)
		{
			Gizmos.color = Color.cyan;
			Gizmos.DrawWireCube(item.OPADFCOKLIM, new Vector3(40f, 40f, 40f));
		}
	}

	public override void Update()
	{
		if (IGDNDKGPKKB == null)
		{
			IGDNDKGPKKB = NKKIJGDCLGA.NKAPEHMHMDB;
			if (IGDNDKGPKKB == null)
			{
				return;
			}
			if (NDCMCHBPNND != null)
			{
				NDCMCHBPNND.targetCamera = IGDNDKGPKKB;
				NDCMCHBPNND.SetDistanceReferencePoint(IGDNDKGPKKB.transform);
			}
		}
		GCJADGGHAKP();
		EPLNKHMIPPN();
	}

	private void GCJADGGHAKP()
	{
		DBJEJJDPFID dBJEJJDPFID = KOIMNMFAKBL();
		if (dBJEJJDPFID == null)
		{
			return;
		}
		LIPCENFKNPO.Clear();
		foreach (DBJEJJDPFID item in HDMMAKBFFKM)
		{
			LIPCENFKNPO.Add(item);
		}
		HDMMAKBFFKM.Clear();
		DBJEJJDPFID[] lLFLBCJLBAD = LLFLBCJLBAD;
		foreach (DBJEJJDPFID dBJEJJDPFID2 in lLFLBCJLBAD)
		{
			if (dBJEJJDPFID2 == dBJEJJDPFID || (dBJEJJDPFID2.MBGNAOPMGKG >= dBJEJJDPFID.MBGNAOPMGKG - 1 && dBJEJJDPFID2.MBGNAOPMGKG <= dBJEJJDPFID.MBGNAOPMGKG + 1 && dBJEJJDPFID2.EDKFLBJHOEB >= dBJEJJDPFID.EDKFLBJHOEB - 1 && dBJEJJDPFID2.EDKFLBJHOEB <= dBJEJJDPFID.EDKFLBJHOEB + 1 && ANOMCOHKCMP(dBJEJJDPFID2)))
			{
				HDMMAKBFFKM.Add(dBJEJJDPFID2);
			}
		}
		if (HDMMAKBFFKM.Count != LIPCENFKNPO.Count)
		{
			PPNNDDJHNGK = true;
			return;
		}
		for (int j = 0; j < HDMMAKBFFKM.Count; j++)
		{
			if (!LIPCENFKNPO.Contains(HDMMAKBFFKM.get_Item(j)))
			{
				PPNNDDJHNGK = true;
				break;
			}
		}
	}

	public override void NNDKGGNAOCK()
	{
		if (BPGFADAPGJD && PANICNLFIIM != null)
		{
			switch (CHAHDINNPII)
			{
			case IGMAPNPPCDK.AllCullingSphere:
				HGBDGLMILNK();
				break;
			case IGMAPNPPCDK.AllChunk:
				KLAAKNGLDIK();
				break;
			case IGMAPNPPCDK.DistanceBand:
				ELBFIJFOIEN();
				break;
			}
		}
	}

	private DBJEJJDPFID KOIMNMFAKBL()
	{
		float num = 40f;
		Vector3 vector = new Vector3((float)(-IOCINEMCNGF) / 2f * num + NJENJHNCEIB.x, 0f, (float)(-HDBLELCPPLD) / 2f * num + NJENJHNCEIB.z);
		Vector3 position = IGDNDKGPKKB.transform.position;
		int num2 = (int)((position.z - vector.z) / num);
		int num3 = (int)((position.x - vector.x) / num);
		if (num2 >= 0 && num2 < HDBLELCPPLD && num3 >= 0 && num3 < IOCINEMCNGF)
		{
			return LLFLBCJLBAD[num2 * IOCINEMCNGF + num3];
		}
		return null;
	}

	private void NGMCDNAGIOC()
	{
		if (!ILINMMKMJFD)
		{
			return;
		}
		ILINMMKMJFD = false;
		for (int i = 0; i < PKJKABFACGP.Count; i++)
		{
			Dictionary<int, GrassData> dictionary = PKJKABFACGP.get_Item(i);
			IFDLNCBHOLE iFDLNCBHOLE = KPOLOJMIJOG.get_Item(i);
			foreach (Matrix4x4[] item2 in iFDLNCBHOLE.KKMFJMMOGBG)
			{
				IDPEINHPEGD(item2);
			}
			iFDLNCBHOLE.KKMFJMMOGBG.Clear();
			iFDLNCBHOLE.HEDEGFAFMGJ.Clear();
			iFDLNCBHOLE.BKBNPLGDMMP.Clear();
			Matrix4x4[] array = AIAJHPJNPJO(1023);
			iFDLNCBHOLE.KKMFJMMOGBG.Add(array);
			int num = 0;
			int num2 = 0;
			Bounds item = default;
			foreach (KeyValuePair<int, GrassData> item3 in dictionary)
			{
				GrassData value = item3.Value;
				BoundingSphere boundingSphere = HEINEGMJKLO[item3.Key];
				Bounds bounds = new Bounds(boundingSphere.position, Vector3.one * (boundingSphere.radius * 2f));
				int num3 = value.localToWorldMatricies?.Length ?? 0;
				if (num3 <= 0)
				{
					continue;
				}
				for (int j = 0; j < num3; j++)
				{
					if (num >= 1023)
					{
						iFDLNCBHOLE.GNGEJMMMMHG(num2, num);
						iFDLNCBHOLE.BKBNPLGDMMP.Add(item);
						array = AIAJHPJNPJO(1023);
						iFDLNCBHOLE.KKMFJMMOGBG.Add(array);
						num2++;
						num = 0;
					}
					if (num == 0)
					{
						item = bounds;
					}
					else if (j == 0)
					{
						item.Encapsulate(bounds);
					}
					array[num++] = value.localToWorldMatricies[j];
				}
			}
			iFDLNCBHOLE.GNGEJMMMMHG(num2, num);
			iFDLNCBHOLE.BKBNPLGDMMP.Add(item);
		}
	}

	private void AJAMHJABEHC()
	{
		if (BIILEKIODEP == null)
		{
			return;
		}
		if (!JIGFEFMMCMJ.IMEHFOJFKKB.BNOPKDNNFDN)
		{
			GameObject[] bIILEKIODEP = BIILEKIODEP;
			foreach (GameObject gameObject in bIILEKIODEP)
			{
				if (gameObject != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(gameObject);
				}
			}
		}
		BIILEKIODEP = null;
	}

	public override void NKNEIOMHCII(Camera NKAPEHMHMDB)
	{
		if (PANICNLFIIM == null)
		{
			Debug.LogError("草地数据为空！");
			return;
		}
		IGDNDKGPKKB = NKAPEHMHMDB;
		if (NKAPEHMHMDB == null)
		{
			IGDNDKGPKKB = NKKIJGDCLGA.NKAPEHMHMDB;
		}
		MNOCNFJMJFF();
		CEJKKHMCKPJ();
		OFIPKFCPAHJ();
		ALDGLCAILIH(IMBDBDFDNLH: true);
	}

	private void JMPKCHNIKJN(int LPAGIJHHDCM)
	{
		ILINMMKMJFD = true;
		int num = NDCMCHBPNND.QueryIndices(visible: true, LPAGIJHHDCM, CIFCBEAEJME, 0);
		float mLJONMDIGMC = JPIJNPCFCCG();
		foreach (Dictionary<int, GrassData> item in PKJKABFACGP)
		{
			item.Clear();
		}
		for (int i = 0; i < num; i++)
		{
			int num2 = CIFCBEAEJME[i];
			GrassSphere grassSphere = IJNGMGGICDN(num2);
			if (grassSphere != null)
			{
				if (EPBLAJOOPKJ(grassSphere) && !JLBJEKIOFIH(mLJONMDIGMC, LPAGIJHHDCM, grassSphere))
				{
					for (int j = 0; j < grassSphere.grassDataList.Count; j++)
					{
						GrassData value = grassSphere.grassDataList.get_Item(j);
						PKJKABFACGP.get_Item(j).set_Item(num2, value);
					}
				}
			}
			else
			{
				Debug.LogError("包围盒不存在！Event Index：" + num2);
			}
		}
	}

	private GrassSphere IJNGMGGICDN(int JFDBEBMJNEE)
	{
		foreach (DBJEJJDPFID item in HDMMAKBFFKM)
		{
			List<GrassSphere> cAGMODHELEA = item.CAGMODHELEA;
			if (JFDBEBMJNEE < cAGMODHELEA.Count)
			{
				return cAGMODHELEA.get_Item(JFDBEBMJNEE);
			}
			JFDBEBMJNEE -= cAGMODHELEA.Count;
		}
		return null;
	}

	private Matrix4x4[] AIAJHPJNPJO(int HGBFLAPDKOG)
	{
		if (KMBJJMJNLEM.Count > 0)
		{
			Matrix4x4[] result = KMBJJMJNLEM.get_Item(KMBJJMJNLEM.Count - 1);
			KMBJJMJNLEM.RemoveAt(KMBJJMJNLEM.Count - 1);
			return result;
		}
		return new Matrix4x4[HGBFLAPDKOG];
	}

	private void EPLNKHMIPPN()
	{
		if (!PPNNDDJHNGK)
		{
			return;
		}
		PPNNDDJHNGK = false;
		int num = 0;
		float sphereRadius = PANICNLFIIM.sphereRadius;
		foreach (DBJEJJDPFID item in HDMMAKBFFKM)
		{
			foreach (GrassSphere item2 in item.CAGMODHELEA)
			{
				if (num >= HEINEGMJKLO.Length)
				{
					NDCMCHBPNND.SetBoundingSphereCount(num);
					return;
				}
				HEINEGMJKLO[num].position = item2.position;
				HEINEGMJKLO[num].radius = sphereRadius;
				num++;
			}
		}
		NDCMCHBPNND.SetBoundingSphereCount(num);
		KKNLBIHDLIM = num;
	}

	public override void GCOIBHGFMOC()
	{
		ALDGLCAILIH(IMBDBDFDNLH: false);
		NDCMCHBPNND?.Dispose();
		NDCMCHBPNND = null;
		LLFLBCJLBAD = null;
		HDBLELCPPLD = 0;
		IOCINEMCNGF = 0;
		AJAMHJABEHC();
		foreach (IFDLNCBHOLE item in KPOLOJMIJOG)
		{
			item.OGAJPHOPEJG();
		}
	}

	private void CEJKKHMCKPJ()
	{
		Bounds bounds = PANICNLFIIM.bounds;
		NJENJHNCEIB = bounds.center;
		PPIKDEDKKHP = Mathf.Max(bounds.size.x, bounds.size.z);
		float num = 40f;
		HDBLELCPPLD = 1 + Mathf.CeilToInt((PPIKDEDKKHP - num) / 2f / num) * 2;
		IOCINEMCNGF = HDBLELCPPLD;
		LLFLBCJLBAD = new DBJEJJDPFID[HDBLELCPPLD * IOCINEMCNGF];
		Vector3 vector = new Vector3((float)(-IOCINEMCNGF) / 2f * num + NJENJHNCEIB.x, 0f, (float)(-HDBLELCPPLD) / 2f * num + NJENJHNCEIB.z);
		for (int i = 0; i < HDBLELCPPLD; i++)
		{
			for (int j = 0; j < IOCINEMCNGF; j++)
			{
				DBJEJJDPFID dBJEJJDPFID = new DBJEJJDPFID
				{
					OPADFCOKLIM = new Vector3(vector.x + ((float)j + 0.5f) * num, 0f, vector.z + ((float)i + 0.5f) * num),
					MBGNAOPMGKG = i,
					EDKFLBJHOEB = j,
					CAGMODHELEA = new List<GrassSphere>()
				};
				int num2 = j + i * IOCINEMCNGF;
				LLFLBCJLBAD[num2] = dBJEJJDPFID;
			}
		}
		GrassSphere[] grassSpheres = PANICNLFIIM.grassSpheres;
		if (grassSpheres == null)
		{
			return;
		}
		foreach (GrassSphere grassSphere in grassSpheres)
		{
			int num3 = (int)((grassSphere.position.z - vector.z) / num);
			int num4 = (int)((grassSphere.position.x - vector.x) / num);
			int num5 = num3 * IOCINEMCNGF + num4;
			if (num5 < LLFLBCJLBAD.Length)
			{
				LLFLBCJLBAD[num5].CAGMODHELEA.Add(grassSphere);
			}
			else
			{
				LoggerHelper.Error($"草方块包围盒位置超出范围，Id:{grassSphere.guid} Pos:{grassSphere.position}");
			}
		}
	}

	private bool ANOMCOHKCMP(DBJEJJDPFID NMEDPJGNNGC)
	{
		Vector3 position = IGDNDKGPKKB.transform.position;
		Vector3 forward = IGDNDKGPKKB.transform.forward;
		forward.y = 0f;
		Vector3 vector = NMEDPJGNNGC.OPADFCOKLIM - position;
		vector.y = 0f;
		float num = Vector3.Dot(forward.normalized, vector.normalized);
		if (!(num > 0f))
		{
			return vector.magnitude <= 40f * (num + 1.5f);
		}
		return true;
	}

	private bool JLBJEKIOFIH(float MLJONMDIGMC, int LPAGIJHHDCM, GrassSphere ANFJOHIBABB)
	{
		if (!APJJLPGFMAG || LPAGIJHHDCM == 0)
		{
			return false;
		}
		int num = Mathf.FloorToInt(Mathf.Pow(2f, LPAGIJHHDCM));
		if (Mathf.FloorToInt(ANFJOHIBABB.position.x / MLJONMDIGMC) % num == 0)
		{
			return Mathf.FloorToInt(ANFJOHIBABB.position.z / MLJONMDIGMC) % num == 0;
		}
		return Mathf.FloorToInt(ANFJOHIBABB.position.z / MLJONMDIGMC) % num != 0;
	}

	private void GLNEPPNBJFP(CommandBuffer FJIJPJEHALB, CommandBuffer KOHBJNGOPDD, int HHNGLANGIGP, int LPAGIJHHDCM)
	{
		if (KOHBJNGOPDD != null)
		{
			for (int i = 0; i < KPOLOJMIJOG.Count; i++)
			{
				IFDLNCBHOLE iFDLNCBHOLE = KPOLOJMIJOG.get_Item(i);
				int count = iFDLNCBHOLE.KKMFJMMOGBG.Count;
				for (int j = 0; j < count; j++)
				{
					int num = iFDLNCBHOLE.HEDEGFAFMGJ.get_Item(j);
					if (num > 0 && iFDLNCBHOLE.CEMFPDKCEDH != null && iFDLNCBHOLE.GBHHJDCNCLH != null)
					{
						KOHBJNGOPDD.DrawMeshInstanced(iFDLNCBHOLE.CEMFPDKCEDH, HHNGLANGIGP, iFDLNCBHOLE.GBHHJDCNCLH, 1, iFDLNCBHOLE.KKMFJMMOGBG.get_Item(j), num);
					}
				}
			}
		}
		for (int k = 0; k < KPOLOJMIJOG.Count; k++)
		{
			IFDLNCBHOLE iFDLNCBHOLE2 = KPOLOJMIJOG.get_Item(k);
			int count2 = iFDLNCBHOLE2.KKMFJMMOGBG.Count;
			for (int l = 0; l < count2; l++)
			{
				int num2 = iFDLNCBHOLE2.HEDEGFAFMGJ.get_Item(l);
				if (num2 > 0 && iFDLNCBHOLE2.CEMFPDKCEDH != null && iFDLNCBHOLE2.GBHHJDCNCLH != null)
				{
					if (JIGFEFMMCMJ.IMEHFOJFKKB.PIGEEBOOFGM)
					{
						iFDLNCBHOLE2.GBHHJDCNCLH.SetInt("_ZTest", 3);
						iFDLNCBHOLE2.GBHHJDCNCLH.DisableKeyword("_ALPHATEST_ON");
					}
					else
					{
						iFDLNCBHOLE2.GBHHJDCNCLH.SetInt("_ZTest", 4);
						iFDLNCBHOLE2.GBHHJDCNCLH.EnableKeyword("_ALPHATEST_ON");
					}
					MaterialPropertyBlock properties = DGNCAKMAJGF.HHFDGJNCPNO(iFDLNCBHOLE2.LKPGNPFMEJE(LPAGIJHHDCM, l), iFDLNCBHOLE2.BKBNPLGDMMP.get_Item(l), iFDLNCBHOLE2.MOOIAKONNFG, Time.unscaledTime);
					FJIJPJEHALB.DrawMeshInstanced(iFDLNCBHOLE2.CEMFPDKCEDH, HHNGLANGIGP, iFDLNCBHOLE2.GBHHJDCNCLH, 0, iFDLNCBHOLE2.KKMFJMMOGBG.get_Item(l), num2, properties);
				}
			}
		}
	}

	private void HGBDGLMILNK()
	{
		foreach (DBJEJJDPFID item in HDMMAKBFFKM)
		{
			Gizmos.color = Color.cyan;
			Gizmos.DrawWireCube(item.OPADFCOKLIM, new Vector3(40f, 40f, 40f));
			foreach (GrassSphere item2 in item.CAGMODHELEA)
			{
				Gizmos.color = Color.green;
				Gizmos.DrawWireSphere(item2.position, PANICNLFIIM.sphereRadius);
			}
		}
	}

	private void ALDGLCAILIH(bool IMBDBDFDNLH)
	{
		foreach (ScriptableRendererFeature rendererFeature in ((UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset).scriptableRenderer.rendererFeatures)
		{
			if (rendererFeature.name == "DrawGrassRendererFeature")
			{
				rendererFeature.SetActive(IMBDBDFDNLH);
			}
		}
	}

	public override bool NPJJCGENOKO(Vector3 NMKNAJPAIIM, float OOHKOLFPJDB, float OLIMBPEFBFO, out bool AHFKBCLPINB)
	{
		AHFKBCLPINB = false;
		if (PANICNLFIIM == null || PANICNLFIIM.grassSpheres == null || LLFLBCJLBAD == null || HDBLELCPPLD <= 0 || IOCINEMCNGF <= 0)
		{
			return false;
		}
		OOHKOLFPJDB = Mathf.Max(0f, OOHKOLFPJDB);
		OLIMBPEFBFO = Mathf.Max(0f, OLIMBPEFBFO);
		float num = 40f;
		float num2 = (float)(-IOCINEMCNGF) / 2f * num + NJENJHNCEIB.x;
		float num3 = (float)(-HDBLELCPPLD) / 2f * num + NJENJHNCEIB.z;
		float sphereRadius = PANICNLFIIM.sphereRadius;
		float num4 = OOHKOLFPJDB + sphereRadius;
		int num5 = Mathf.FloorToInt((NMKNAJPAIIM.x - num4 - num2) / num);
		int num6 = Mathf.FloorToInt((NMKNAJPAIIM.x + num4 - num2) / num);
		int num7 = Mathf.FloorToInt((NMKNAJPAIIM.z - num4 - num3) / num);
		int num8 = Mathf.FloorToInt((NMKNAJPAIIM.z + num4 - num3) / num);
		if (num6 < 0 || num5 >= IOCINEMCNGF || num8 < 0 || num7 >= HDBLELCPPLD)
		{
			return true;
		}
		num5 = Mathf.Max(0, num5);
		num6 = Mathf.Min(IOCINEMCNGF - 1, num6);
		num7 = Mathf.Max(0, num7);
		num8 = Mathf.Min(HDBLELCPPLD - 1, num8);
		float num9 = sphereRadius + OOHKOLFPJDB;
		float num10 = num9 * num9;
		float num11 = sphereRadius + OLIMBPEFBFO;
		float num12 = OOHKOLFPJDB * OOHKOLFPJDB;
		for (int i = num7; i <= num8; i++)
		{
			for (int j = num5; j <= num6; j++)
			{
				DBJEJJDPFID dBJEJJDPFID = LLFLBCJLBAD[i * IOCINEMCNGF + j];
				if (dBJEJJDPFID == null)
				{
					continue;
				}
				List<GrassSphere> cAGMODHELEA = dBJEJJDPFID.CAGMODHELEA;
				for (int k = 0; k < cAGMODHELEA.Count; k++)
				{
					GrassSphere grassSphere = cAGMODHELEA.get_Item(k);
					if (grassSphere == null || !EPBLAJOOPKJ(grassSphere))
					{
						continue;
					}
					float num13 = grassSphere.position.x - NMKNAJPAIIM.x;
					float num14 = grassSphere.position.z - NMKNAJPAIIM.z;
					if (num13 * num13 + num14 * num14 > num10 || Mathf.Abs(grassSphere.position.y - NMKNAJPAIIM.y) > num11)
					{
						continue;
					}
					List<GrassData> grassDataList = grassSphere.grassDataList;
					if (grassDataList == null)
					{
						continue;
					}
					for (int l = 0; l < grassDataList.Count; l++)
					{
						Matrix4x4[] array = grassDataList.get_Item(l)?.localToWorldMatricies;
						if (array == null)
						{
							continue;
						}
						for (int m = 0; m < array.Length; m++)
						{
							Matrix4x4 matrix4x = array[m];
							if (!(Mathf.Abs(matrix4x.m13 - NMKNAJPAIIM.y) > OLIMBPEFBFO))
							{
								float num15 = matrix4x.m03 - NMKNAJPAIIM.x;
								float num16 = matrix4x.m23 - NMKNAJPAIIM.z;
								if (num15 * num15 + num16 * num16 <= num12)
								{
									AHFKBCLPINB = true;
									return true;
								}
							}
						}
					}
				}
			}
		}
		return true;
	}
}
