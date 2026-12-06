using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov;

public class DarKovSceneCameraBlocker : MonoBehaviour
{
	private const string DKABGJIMPCI = "预生成";

	private const string LOMCCHMMOLL = "P_";

	private const float KLDHKKDIGIB = 3f;

	private const float GEAIAPEDPJF = 1.5f;

	private const float FHJBDIOMDOB = 0.35f;

	[Tooltip("最后一个点自动连回第一个点;可见侧按环绕方向自动取环内(勾「反向」则取环外),不用管方向")]
	public bool closed = true;

	[Tooltip("不勾:画面被围在环内,靠近边界把镜头往里推。勾上:效果相反,环内是禁区,画面不许看进环内,靠近时把镜头往外推。看 Scene 视图里绿色短线指向的一侧就是可见侧")]
	public bool keepOutside;

	[Tooltip("不闭合时无法自动判定内外:沿点的顺序前进,可走区域在左手边就勾上;看 Scene 视图里绿色短线是否指向可走区域")]
	public bool insideOnLeft = true;

	[Tooltip("画面边缘离边界至少留这么多")]
	public float padding = 0.5f;

	[Tooltip("离开边界时镜头回中的指数时间常数;进入时不用,立刻挡")]
	public float releaseTime = 0.1f;

	[Tooltip("多层楼用:只在角色高度落在范围内时这组边界才生效")]
	public bool limitHeight;

	public Vector2 heightRange = new Vector2(-10f, 10f);

	[Tooltip("XZ 任一边超过此值的 Renderer(天空、远景)不参与预生成")]
	public float hugeMeshThreshold = 500f;

	[Tooltip("相邻两边夹角小于此值就合并,点越少越好调")]
	public float collinearMergeAngle = 5f;

	[NonSerialized]
	private readonly List<FHLMMNBGDOA.LFHAAFINGLK> PAHBGJGFLLF = new List<FHLMMNBGDOA.LFHAAFINGLK>(16);

	[NonSerialized]
	private readonly List<FHLMMNBGDOA.LFOJHOPGEMJ> PCGCBIFGDCF = new List<FHLMMNBGDOA.LFOJHOPGEMJ>(1);

	[NonSerialized]
	private readonly List<Vector2> LHGJAAAEAKC = new List<Vector2>(16);

	[NonSerialized]
	private bool FDJOONHHFDH;

	private void OnDisable()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_003F val = /*Error near IL_0003: Stack underflow*/& /*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ >= val)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void ANLOMKHPNDE(List<Vector2> MGGAMAAKFEI)
	{
		List<Vector2> list = AIAALBAIKIO(new List<Vector2>(MGGAMAAKFEI));
		if (list.Count >= 3)
		{
			Vector2 vector = list.get_Item(0);
			Vector2 vector2 = list.get_Item(0);
			for (int i = 1; i < list.Count; i++)
			{
				vector = Vector2.Min(vector, list.get_Item(i));
				vector2 = Vector2.Max(vector2, list.get_Item(i));
			}
			Vector2 vector3 = (vector + vector2) * 0.5f;
			float num = 0f;
			for (int j = 0; j < list.Count; j++)
			{
				num = Mathf.Max(num, (list.get_Item(j) - vector3).magnitude);
			}
			PCGCBIFGDCF.Add(new FHLMMNBGDOA.LFOJHOPGEMJ
			{
				IJKEAFKNBND = list.ToArray(),
				LLNFIDOBHCG = vector3,
				EAEOCKOMKAO = num,
				HHNFJCNFFPH = Mathf.Max(0f, padding),
				IPJEFBAEGJJ = limitHeight,
				ONPFKGBAJEE = Mathf.Min(heightRange.x, heightRange.y),
				NEFGIKJACNO = Mathf.Max(heightRange.x, heightRange.y)
			});
		}
	}

	private static float DNPPFGPGIGC(Vector2 BPHHALPPCME, Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML)
	{
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Invalid branch target*/;
	}

	private static List<Vector2> AIAALBAIKIO(List<Vector2> MGGAMAAKFEI)
	{
		MGGAMAAKFEI.Sort((Vector2 p, Vector2 q) => (p.x == q.x) ? p.y.CompareTo(q.y) : p.x.CompareTo(q.x));
		List<Vector2> list = new List<Vector2>(MGGAMAAKFEI.Count * 2);
		for (int num = 0; num < MGGAMAAKFEI.Count; num++)
		{
			while (list.Count >= 2 && DNPPFGPGIGC(list.get_Item(list.Count - 2), list.get_Item(list.Count - 1), MGGAMAAKFEI.get_Item(num)) <= 0f)
			{
				list.RemoveAt(list.Count - 1);
			}
			list.Add(MGGAMAAKFEI.get_Item(num));
		}
		int num2 = list.Count + 1;
		for (int num3 = MGGAMAAKFEI.Count - 2; num3 >= 0; num3--)
		{
			while (list.Count >= num2 && DNPPFGPGIGC(list.get_Item(list.Count - 2), list.get_Item(list.Count - 1), MGGAMAAKFEI.get_Item(num3)) <= 0f)
			{
				list.RemoveAt(list.Count - 1);
			}
			list.Add(MGGAMAAKFEI.get_Item(num3));
		}
		list.RemoveAt(list.Count - 1);
		return list;
	}

	private bool NHLKGKLIHBC(Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML, bool APKMMOJCMMF, out FHLMMNBGDOA.LFHAAFINGLK JDEPGPMNDLF)
	{
		JDEPGPMNDLF = default;
		Vector2 mDLANMCBJOJ = FMDHHEJLPML - ACCGGGPIHAM;
		float magnitude = mDLANMCBJOJ.magnitude;
		if (magnitude < 0.001f)
		{
			return false;
		}
		mDLANMCBJOJ /= magnitude;
		JDEPGPMNDLF.BPNGJFLNKEA = ACCGGGPIHAM;
		JDEPGPMNDLF.MDLANMCBJOJ = mDLANMCBJOJ;
		JDEPGPMNDLF.FKEOEKIOIKN = (APKMMOJCMMF ? new Vector2(0f - mDLANMCBJOJ.y, mDLANMCBJOJ.x) : new Vector2(mDLANMCBJOJ.y, 0f - mDLANMCBJOJ.x));
		JDEPGPMNDLF.LFBGOBBCKDE = magnitude;
		JDEPGPMNDLF.HHNFJCNFFPH = Mathf.Max(0f, padding);
		JDEPGPMNDLF.IPJEFBAEGJJ = limitHeight;
		JDEPGPMNDLF.ONPFKGBAJEE = Mathf.Min(heightRange.x, heightRange.y);
		JDEPGPMNDLF.NEFGIKJACNO = Mathf.Max(heightRange.x, heightRange.y);
		return true;
	}

	private void EEEIBOMBNPL()
	{
		IMMHIBFHAOP iMMHIBFHAOP = DMAIBPDOCDD.GOCAFCKIFMO;
		if (iMMHIBFHAOP != null)
		{
			iMMHIBFHAOP.KHJCLFPHIGL(GetInstanceID(), PAHBGJGFLLF, PCGCBIFGDCF, releaseTime);
			FDJOONHHFDH = true;
		}
	}

	private void Update()
	{
		if (!FDJOONHHFDH)
		{
			EEEIBOMBNPL();
		}
	}

	private bool KAIDLJJIHMM()
	{
		int childCount = transform.childCount;
		if (!closed || !keepOutside || childCount < 4)
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < childCount; i++)
		{
			Vector3 position = transform.GetChild(i).position;
			Vector3 position2 = transform.GetChild((i + 1) % childCount).position;
			Vector3 position3 = transform.GetChild((i + 2) % childCount).position;
			float num = DNPPFGPGIGC(new Vector2(position.x, position.z), new Vector2(position2.x, position2.z), new Vector2(position3.x, position3.z));
			if (num > 0.001f)
			{
				flag = true;
			}
			else if (num < -0.001f)
			{
				flag2 = true;
			}
		}
		return flag & flag2;
	}

	private static float IKKMMFAKCLL(List<Vector2> MGGAMAAKFEI)
	{
		float num = 0f;
		int count = MGGAMAAKFEI.Count;
		for (int i = 0; i < count; i++)
		{
			Vector2 vector = MGGAMAAKFEI.get_Item(i);
			Vector2 vector2 = MGGAMAAKFEI.get_Item((i + 1) % count);
			num += vector.x * vector2.y - vector2.x * vector.y;
		}
		return num * 0.5f;
	}

	private void GNCHLMIOCBK()
	{
		if (FDJOONHHFDH)
		{
			FDJOONHHFDH = false;
			DMAIBPDOCDD.GOCAFCKIFMO?.KAHPFOMNDCB(GetInstanceID());
		}
	}

	private void OnEnable()
	{
		CKPCOBCGDJK();
		EEEIBOMBNPL();
	}

	public void CKPCOBCGDJK()
	{
		PAHBGJGFLLF.Clear();
		PCGCBIFGDCF.Clear();
		LHGJAAAEAKC.Clear();
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Vector3 position = transform.GetChild(i).position;
			LHGJAAAEAKC.Add(new Vector2(position.x, position.z));
		}
		int num;
		bool flag;
		if (closed && keepOutside && childCount >= 3)
		{
			ANLOMKHPNDE(LHGJAAAEAKC);
		}
		else if (childCount >= 2)
		{
			if (closed)
			{
				num = ((childCount >= 3) ? 1 : 0);
				if (num != 0)
				{
					flag = IKKMMFAKCLL(LHGJAAAEAKC) > 0f;
					goto IL_00c2;
				}
			}
			else
			{
				num = 0;
			}
			flag = insideOnLeft;
			goto IL_00c2;
		}
		goto IL_0114;
		IL_0114:
		if (FDJOONHHFDH)
		{
			FDJOONHHFDH = false;
			EEEIBOMBNPL();
		}
		return;
		IL_00c2:
		bool aPKMMOJCMMF = flag;
		int num2 = ((num != 0) ? childCount : (childCount - 1));
		for (int j = 0; j < num2; j++)
		{
			if (NHLKGKLIHBC(LHGJAAAEAKC.get_Item(j), LHGJAAAEAKC.get_Item((j + 1) % childCount), aPKMMOJCMMF, out var JDEPGPMNDLF))
			{
				PAHBGJGFLLF.Add(JDEPGPMNDLF);
			}
		}
		goto IL_0114;
	}

	private void OnDestroy()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_003F val = /*Error near IL_0003: Stack underflow*/& /*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ >= val)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
