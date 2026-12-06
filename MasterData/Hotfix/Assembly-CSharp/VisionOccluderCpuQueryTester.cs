using System.Collections.Generic;
using GF.DarKov.FogOfWar.SDF;
using UnityEngine;

public sealed class VisionOccluderCpuQueryTester : MonoBehaviour
{
	private sealed class OCDFBIEFAAA
	{
		public Transform KKGEHCPMFDC;

		public DitherSetting ELHHMCMKLBA;

		public bool CIKPCHBFKFD;

		public bool FBBMILOCABB;

		public bool BHIHKDCOJBJ;

		public bool GHBBPPICJHA;

		public bool OAJDPAGBCIO;

		public int GHLNHNNLFDN;

		public int JOLODLOACFD;

		public Vector3 JIGEFNHJBBE;

		public Vector3 KHCFIGIJBHG;

		public Vector3 DABJBEEDHMK;

		public Vector3 JCENBNOEFCC;

		public readonly List<OKOIFJCENEH> FANBDCMPAEF = new List<OKOIFJCENEH>(512);
	}

	[Header("References")]
	public VisionOcclusionSystem visionSystem;

	public Transform viewer;

	public List<Transform> targets = new List<Transform>();

	[Header("View Shape")]
	public bool checkViewShape = true;

	public float alwaysRadius = 3f;

	public float spotRadius = 12f;

	[Range(1f, 360f)]
	public float spotAngleDeg = 90f;

	[Header("Query")]
	public bool useQueryBounds = true;

	public float queryBoundsXZPadding = 0.5f;

	public float queryBoundsYPadding = 10f;

	[Tooltip("每帧最多推进多少个目标。<= 0 表示每帧推进全部目标。")]
	public int maxTargetsPerFrame;

	[Tooltip("单个目标每帧最多检测多少个候选三角面。<= 0 表示该目标本次一次性检测完。")]
	public int maxTriangleTestsPerTargetPerFrame = 150;

	[Tooltip("分帧检测期间，如果玩家或目标移动超过该距离，则重启该目标检测任务。<= 0 表示不检查移动重启。")]
	public float queryRestartDistance = 0.25f;

	[Header("Eye Points")]
	public float viewerEyeHeight = 1.5f;

	public float targetEyeHeight = 1.2f;

	[Header("Debug Draw")]
	public bool drawGizmos = true;

	public Color visibleColor = Color.green;

	public Color blockedColor = Color.red;

	public Color outsideViewColor = Color.gray;

	public Color pendingColor = Color.yellow;

	private readonly Dictionary<Transform, OCDFBIEFAAA> NEKKIPPOBPN = new Dictionary<Transform, OCDFBIEFAAA>(128);

	private int KMNBBILCOPK;

	private void FJAONDBLOOI(OCDFBIEFAAA DCNCKLOKFJM)
	{
		int count = DCNCKLOKFJM.FANBDCMPAEF.Count;
		if (count == 0)
		{
			NFKLEHPHLJG(DCNCKLOKFJM, KBMCMMKGLBK: false);
			return;
		}
		int num = ((maxTriangleTestsPerTargetPerFrame > 0) ? maxTriangleTestsPerTargetPerFrame : count);
		int num2 = Mathf.Min(count, DCNCKLOKFJM.GHLNHNNLFDN + num);
		if (IFGDOADPANM.JDBDMKEIELM(NKKDHHJOMNL: new Vector2(DCNCKLOKFJM.JIGEFNHJBBE.x, DCNCKLOKFJM.JIGEFNHJBBE.z), BDPNLKCAKJO: new Vector2(DCNCKLOKFJM.KHCFIGIJBHG.x, DCNCKLOKFJM.KHCFIGIJBHG.z), FNKONFFJOBC: DCNCKLOKFJM.FANBDCMPAEF, ENDIMACDEPO: DCNCKLOKFJM.GHLNHNNLFDN, PFKLFDAIKID: num2, FIIMLPLPMEI: out var _, LCPOINLKCLD: out var _))
		{
			NFKLEHPHLJG(DCNCKLOKFJM, KBMCMMKGLBK: true);
			return;
		}
		DCNCKLOKFJM.GHLNHNNLFDN = num2;
		if (DCNCKLOKFJM.GHLNHNNLFDN >= count)
		{
			NFKLEHPHLJG(DCNCKLOKFJM, KBMCMMKGLBK: false);
		}
	}

	private void LateUpdate()
	{
		if (visionSystem == null || viewer == null || targets == null || targets.Count == 0)
		{
			return;
		}
		int num = ((maxTargetsPerFrame > 0) ? Mathf.Min(maxTargetsPerFrame, targets.Count) : targets.Count);
		for (int i = 0; i < num; i++)
		{
			int index = (KMNBBILCOPK + i) % targets.Count;
			Transform transform = targets.get_Item(index);
			if (!(transform == null))
			{
				OCDFBIEFAAA dCNCKLOKFJM = EFLNMFNCJEM(transform);
				CNAIGEMLAGP(dCNCKLOKFJM);
			}
		}
		KMNBBILCOPK += num;
		if (KMNBBILCOPK >= targets.Count)
		{
			KMNBBILCOPK %= targets.Count;
		}
	}

	private OCDFBIEFAAA EFLNMFNCJEM(Transform IEELGIJIDAL)
	{
		if (NEKKIPPOBPN.TryGetValue(IEELGIJIDAL, out var value))
		{
			return value;
		}
		value = new OCDFBIEFAAA();
		value.KKGEHCPMFDC = IEELGIJIDAL;
		value.ELHHMCMKLBA = IEELGIJIDAL.GetComponent<DitherSetting>();
		value.JOLODLOACFD = -1;
		NEKKIPPOBPN.Add(IEELGIJIDAL, value);
		return value;
	}

	private void CNAIGEMLAGP(OCDFBIEFAAA DCNCKLOKFJM)
	{
		Transform kKGEHCPMFDC = DCNCKLOKFJM.KKGEHCPMFDC;
		if (kKGEHCPMFDC == null)
		{
			return;
		}
		if (checkViewShape && !IFGDOADPANM.OLDBMGBLOHN(viewer.position, viewer.forward, kKGEHCPMFDC.position, alwaysRadius, spotRadius, spotAngleDeg))
		{
			DCNCKLOKFJM.CIKPCHBFKFD = true;
			DCNCKLOKFJM.FBBMILOCABB = false;
			DCNCKLOKFJM.BHIHKDCOJBJ = false;
			DCNCKLOKFJM.GHBBPPICJHA = false;
			DCNCKLOKFJM.OAJDPAGBCIO = false;
			DCNCKLOKFJM.GHLNHNNLFDN = 0;
			DCNCKLOKFJM.FANBDCMPAEF.Clear();
			LEHABMLEHDB(DCNCKLOKFJM);
		}
		else if (checkViewShape && IFGDOADPANM.HNOJNBDMFDD(viewer.position, kKGEHCPMFDC.position, Mathf.Max(0f, alwaysRadius)))
		{
			NFKLEHPHLJG(DCNCKLOKFJM, KBMCMMKGLBK: false);
		}
		else
		{
			int num = ((visionSystem != null) ? visionSystem.JOLODLOACFD : (-1));
			if (!DCNCKLOKFJM.OAJDPAGBCIO || DCNCKLOKFJM.JOLODLOACFD != num || AGPCHPJGEBD(DCNCKLOKFJM))
			{
				DLAKPCGHDHF(DCNCKLOKFJM, kKGEHCPMFDC, num);
			}
			FJAONDBLOOI(DCNCKLOKFJM);
		}
	}

	private void OnDrawGizmos()
	{
		if (!drawGizmos || viewer == null || targets == null)
		{
			return;
		}
		Vector3 vector = viewer.position + Vector3.up * viewerEyeHeight;
		for (int i = 0; i < targets.Count; i++)
		{
			Transform transform = targets.get_Item(i);
			if (!(transform == null) && NEKKIPPOBPN.TryGetValue(transform, out var value))
			{
				if (!value.CIKPCHBFKFD)
				{
					Gizmos.color = pendingColor;
				}
				else if (!value.FBBMILOCABB)
				{
					Gizmos.color = outsideViewColor;
				}
				else if (value.BHIHKDCOJBJ)
				{
					Gizmos.color = blockedColor;
				}
				else
				{
					Gizmos.color = visibleColor;
				}
				Vector3 vector2 = transform.position + Vector3.up * targetEyeHeight;
				Gizmos.DrawLine(vector, vector2);
				Gizmos.DrawSphere(vector2, 0.15f);
			}
		}
	}

	private void DLAKPCGHDHF(OCDFBIEFAAA DCNCKLOKFJM, Transform IEELGIJIDAL, int GBFPJCLHBPJ)
	{
		DCNCKLOKFJM.OAJDPAGBCIO = true;
		DCNCKLOKFJM.FBBMILOCABB = true;
		DCNCKLOKFJM.BHIHKDCOJBJ = false;
		DCNCKLOKFJM.GHBBPPICJHA = false;
		DCNCKLOKFJM.GHLNHNNLFDN = 0;
		DCNCKLOKFJM.JOLODLOACFD = GBFPJCLHBPJ;
		DCNCKLOKFJM.DABJBEEDHMK = viewer.position;
		DCNCKLOKFJM.JCENBNOEFCC = IEELGIJIDAL.position;
		DCNCKLOKFJM.JIGEFNHJBBE = viewer.position + Vector3.up * viewerEyeHeight;
		DCNCKLOKFJM.KHCFIGIJBHG = IEELGIJIDAL.position + Vector3.up * targetEyeHeight;
		DCNCKLOKFJM.FANBDCMPAEF.Clear();
		if (useQueryBounds)
		{
			Bounds aIKANJIDJAM = IFGDOADPANM.PNNNANMINEB(DCNCKLOKFJM.JIGEFNHJBBE, DCNCKLOKFJM.KHCFIGIJBHG, queryBoundsXZPadding, queryBoundsYPadding);
			visionSystem.PGHFFIHACLJ(aIKANJIDJAM, DCNCKLOKFJM.FANBDCMPAEF);
		}
		else
		{
			visionSystem.PGHFFIHACLJ(DCNCKLOKFJM.FANBDCMPAEF);
		}
	}

	private void LEHABMLEHDB(OCDFBIEFAAA DCNCKLOKFJM)
	{
		if (DCNCKLOKFJM != null && !(DCNCKLOKFJM.ELHHMCMKLBA == null))
		{
			bool flag = DCNCKLOKFJM.GHBBPPICJHA;
			if (!DCNCKLOKFJM.FBBMILOCABB || DCNCKLOKFJM.BHIHKDCOJBJ)
			{
				flag = false;
			}
			DCNCKLOKFJM.ELHHMCMKLBA.HFAMJKHDJDC(flag ? 0f : 1f, 0.2f);
		}
	}

	private void NFKLEHPHLJG(OCDFBIEFAAA DCNCKLOKFJM, bool KBMCMMKGLBK)
	{
		DCNCKLOKFJM.CIKPCHBFKFD = true;
		DCNCKLOKFJM.FBBMILOCABB = true;
		DCNCKLOKFJM.BHIHKDCOJBJ = KBMCMMKGLBK;
		DCNCKLOKFJM.GHBBPPICJHA = !KBMCMMKGLBK;
		DCNCKLOKFJM.OAJDPAGBCIO = false;
		DCNCKLOKFJM.GHLNHNNLFDN = 0;
		DCNCKLOKFJM.FANBDCMPAEF.Clear();
		LEHABMLEHDB(DCNCKLOKFJM);
	}

	private bool AGPCHPJGEBD(OCDFBIEFAAA DCNCKLOKFJM)
	{
		if (!DCNCKLOKFJM.OAJDPAGBCIO || queryRestartDistance <= 0f || viewer == null || DCNCKLOKFJM.KKGEHCPMFDC == null)
		{
			return false;
		}
		float num = queryRestartDistance * queryRestartDistance;
		if ((viewer.position - DCNCKLOKFJM.DABJBEEDHMK).sqrMagnitude > num)
		{
			return true;
		}
		return (DCNCKLOKFJM.KKGEHCPMFDC.position - DCNCKLOKFJM.JCENBNOEFCC).sqrMagnitude > num;
	}
}
