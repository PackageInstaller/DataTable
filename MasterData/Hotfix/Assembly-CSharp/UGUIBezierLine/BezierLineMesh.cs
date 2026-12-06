using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UGUIBezierLine;

[RequireComponent(typeof(CanvasRenderer))]
public class BezierLineMesh : MaskableGraphic
{
	[SerializeField]
	[Header("节点数据")]
	private List<BezierNode> bezierNodes = new List<BezierNode>();

	[Header("外观设置 (Sprite的WrapMode必须为 Repeat)")]
	[SerializeField]
	private Sprite lineSprite;

	[SerializeField]
	private Material lineMaterial;

	[Range(0.01f, 2f)]
	[SerializeField]
	private float lineSpriteWidthScale = 1f;

	[SerializeField]
	[Min(0.1f)]
	private float lineWidth = 8f;

	[SerializeField]
	private Gradient lineGradient;

	[Range(2f, 32f)]
	[Header("曲线平滑段数")]
	[SerializeField]
	[Tooltip("每个曲线段被细分的网格面数，数值越大曲线越平滑，但性能开销也越大")]
	private int resolutionPerSegment = 8;

	[SerializeField]
	private bool closed;

	[Header("端帽设置")]
	[SerializeField]
	public bool useCaps;

	public BezierPointFollower startCap;

	public BezierPointFollower endCap;

	[SerializeField]
	[Header("UV 设置")]
	private Vector2 uvScale = new Vector2(1f, 1f);

	[SerializeField]
	private Vector2 uvOffset = new Vector2(0f, 0f);

	[HideInInspector]
	[SerializeField]
	private List<UIVertex> linesVertices = new List<UIVertex>();

	[SerializeField]
	[HideInInspector]
	private List<int> linesIndices = new List<int>();

	private const int GCEGBEEFKHP = 64;

	private Vector2[] OGGEFJMHHAI = new Vector2[0];

	private Vector2[] GOCNDCPADKD = new Vector2[0];

	private readonly List<Vector2> CKOFCGGPPJG = new List<Vector2>(64);

	private readonly List<Vector2> DAPCDEDNBCC = new List<Vector2>(64);

	private readonly List<Vector2> DCMMELAFINE = new List<Vector2>(64);

	private readonly List<float> GOONEHLKDFA = new List<float>(64);

	private bool IECLCHBFKMG;

	private Gradient JGDEMIFHBOJ;

	private Material KHNEIONPNGP;

	private float HLGOKMPBCBC;

	private static readonly int KKDPCAENODH = Shader.PropertyToID("_MainTexFillX");

	private static readonly int KEHCFDNANHK = Shader.PropertyToID("_MainTexFillXReverse");

	[SerializeField]
	[Range(0f, 1f)]
	private float _progress;

	[SerializeField]
	private bool _reverseProgress;

	public override Texture KNKENEMLPFD
	{
		get
		{
			if (lineSprite != null && lineSprite.texture != null)
			{
				return lineSprite.texture;
			}
			return base.mainTexture;
		}
	}

	public override Material GBHHJDCNCLH
	{
		get
		{
			if (KHNEIONPNGP != null)
			{
				return KHNEIONPNGP;
			}
			if (lineMaterial != null)
			{
				return lineMaterial;
			}
			return base.material;
		}
		set
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 42;
			/*Error near IL_0004: Read out of bounds.*/;
		}
	}

	private Material AKFENBCILBG
	{
		get
		{
			if (KHNEIONPNGP == null && lineMaterial != null)
			{
				KHNEIONPNGP = new Material(lineMaterial);
				material = KHNEIONPNGP;
			}
			return KHNEIONPNGP;
		}
	}

	public IReadOnlyList<BezierNode> CONMKNPOAPA => bezierNodes;

	public int PJIKAKFEBMO => linesVertices?.Count ?? 0;

	public int LNJJDMMDJDO
	{
		get
		{
			if (linesIndices == null)
			{
				return 0;
			}
			return linesIndices.Count / 3;
		}
	}

	public bool CICLOEKMCDE
	{
		get
		{
			return closed;
		}
		set
		{
			closed = value;
			BHPGFJMGJDI();
		}
	}

	protected override void OnPopulateMesh(VertexHelper IMKMEEMFBJP)
	{
		IMKMEEMFBJP.Clear();
		IKCMDDINDOG();
		if (linesVertices != null && linesVertices.Count > 0)
		{
			IMKMEEMFBJP.AddUIVertexStream(linesVertices, linesIndices);
		}
		OKLHCEELJCJ();
	}

	private float BDLBMCPHHGI(float JHPKKJFBGFG)
	{
		if (JHPKKJFBGFG <= Mathf.Epsilon)
		{
			return 0f;
		}
		float num = 0.35f;
		float num2 = 0.45f;
		float num3 = JHPKKJFBGFG * num2;
		float min = Mathf.Min(8f, num3);
		return Mathf.Clamp(JHPKKJFBGFG * num, min, num3);
	}

	private void OKLHCEELJCJ()
	{
		if (useCaps)
		{
			if (startCap != null)
			{
				startCap.BGICJNKDNEK(EJJFBLDDIJP: true);
			}
			if (endCap != null)
			{
				endCap.BGICJNKDNEK(EJJFBLDDIJP: false);
			}
		}
	}

	private Color CIBKPMPJGAG(float KDAAMAMAICA)
	{
		if (!IECLCHBFKMG)
		{
			return Color.white;
		}
		return lineGradient.Evaluate(KDAAMAMAICA);
	}

	private void MIFIALBCNAI(BezierNode NMHIDLMLBHE, int GAJPCGHJGAL)
	{
		Vector2 anchor = NMHIDLMLBHE.anchor;
		bool flag = (NMHIDLMLBHE.inHandle - anchor).sqrMagnitude < 0.0001f;
		bool flag2 = (NMHIDLMLBHE.outHandle - anchor).sqrMagnitude < 0.0001f;
		if (!flag && !flag2)
		{
			return;
		}
		if (bezierNodes == null || bezierNodes.Count < 2)
		{
			NMHIDLMLBHE.inHandle = anchor;
			NMHIDLMLBHE.outHandle = anchor;
			return;
		}
		if (flag)
		{
			Vector2 MAFGBGEHLBJ2;
			float MEEPBPJJGMN2;
			if (ANCMECGMGNN(GAJPCGHJGAL, -1, out var MAFGBGEHLBJ, out var MEEPBPJJGMN))
			{
				float num = BDLBMCPHHGI(MEEPBPJJGMN);
				if (num > 0f)
				{
					NMHIDLMLBHE.inHandle = anchor + MAFGBGEHLBJ * num;
				}
			}
			else if (ANCMECGMGNN(GAJPCGHJGAL, 1, out MAFGBGEHLBJ2, out MEEPBPJJGMN2))
			{
				float num2 = BDLBMCPHHGI(MEEPBPJJGMN2);
				if (num2 > 0f)
				{
					NMHIDLMLBHE.inHandle = anchor - MAFGBGEHLBJ2 * num2;
				}
			}
		}
		if (!flag2)
		{
			return;
		}
		Vector2 MAFGBGEHLBJ4;
		float MEEPBPJJGMN4;
		if (ANCMECGMGNN(GAJPCGHJGAL, 1, out var MAFGBGEHLBJ3, out var MEEPBPJJGMN3))
		{
			float num3 = BDLBMCPHHGI(MEEPBPJJGMN3);
			if (num3 > 0f)
			{
				NMHIDLMLBHE.outHandle = anchor + MAFGBGEHLBJ3 * num3;
			}
		}
		else if (ANCMECGMGNN(GAJPCGHJGAL, -1, out MAFGBGEHLBJ4, out MEEPBPJJGMN4))
		{
			float num4 = BDLBMCPHHGI(MEEPBPJJGMN4);
			if (num4 > 0f)
			{
				NMHIDLMLBHE.outHandle = anchor - MAFGBGEHLBJ4 * num4;
			}
		}
	}

	public void JBJEMGANCCO(float DEFOAMHMDLH, bool OIFIACEEPBO = false)
	{
		if (HLGOKMPBCBC <= 0f)
		{
			BHPGFJMGJDI();
		}
		float num = NLBIODKHMIP();
		float num2 = ((num < 1f) ? 1f : num);
		_progress = HLGOKMPBCBC * Mathf.Clamp01(DEFOAMHMDLH) * uvScale.x / num2 + uvOffset.x;
		_reverseProgress = OIFIACEEPBO;
		if (lineMaterial != null)
		{
			AKFENBCILBG.SetFloat(KKDPCAENODH, _progress);
			AKFENBCILBG.SetInt(KEHCFDNANHK, _reverseProgress ? 1 : 0);
		}
	}

	private void NAGIJDAPHJO(BezierNode EBGMGMNAKOL, BezierNode AMBPHLFDMAI, Vector2 EHOFKJJKFBI, Vector2 ENKHIFHFAPE, Vector2 ACJBEAHAGGB, Vector2 EENENNJHJAP, ref float IMCCCDCJAEJ, float GFJLMPOGPAJ, float GHLDIJIODJM, Color NAGGJLMAKLE, Color KMJOELIKHMO)
	{
		CKOFCGGPPJG.Clear();
		DAPCDEDNBCC.Clear();
		DCMMELAFINE.Clear();
		GOONEHLKDFA.Clear();
		CKOFCGGPPJG.Add(EBGMGMNAKOL.anchor);
		int num = resolutionPerSegment;
		float num2 = 0f;
		Vector2 a = EBGMGMNAKOL.anchor;
		for (int i = 1; i <= num; i++)
		{
			Vector2 vector = JFGFIGBDCPF((float)i / (float)num, EBGMGMNAKOL, AMBPHLFDMAI);
			float num3 = Vector2.Distance(a, vector);
			if (!(num3 < 0.01f))
			{
				CKOFCGGPPJG.Add(vector);
				num2 += num3;
				a = vector;
			}
		}
		if (CKOFCGGPPJG.Count < 2)
		{
			CKOFCGGPPJG.Add(AMBPHLFDMAI.anchor);
		}
		int count = CKOFCGGPPJG.Count;
		GOONEHLKDFA.Add(0f);
		for (int j = 1; j < count; j++)
		{
			float num4 = Vector2.Distance(CKOFCGGPPJG.get_Item(j - 1), CKOFCGGPPJG.get_Item(j));
			GOONEHLKDFA.Add(GOONEHLKDFA.get_Item(j - 1) + num4);
		}
		Color aCCGGGPIHAM = color;
		Color a2 = DGNPFNDDEKJ(aCCGGGPIHAM, NAGGJLMAKLE);
		Color b = DGNPFNDDEKJ(aCCGGGPIHAM, KMJOELIKHMO);
		for (int k = 0; k < count; k++)
		{
			Vector2 vector2;
			if (k != 0)
			{
				vector2 = ((k != count - 1) ? (CKOFCGGPPJG.get_Item(k + 1) - CKOFCGGPPJG.get_Item(k - 1)).normalized : (CKOFCGGPPJG.get_Item(count - 1) - CKOFCGGPPJG.get_Item(count - 2)).normalized);
			}
			else
			{
				vector2 = (CKOFCGGPPJG.get_Item(1) - CKOFCGGPPJG.get_Item(0)).normalized;
			}
			if (vector2 == Vector2.zero)
			{
				vector2 = Vector2.right;
			}
			Vector2 vector3 = new Vector2(0f - vector2.y, vector2.x);
			if (k == 0)
			{
				DAPCDEDNBCC.Add(CKOFCGGPPJG.get_Item(k) + EHOFKJJKFBI);
				DCMMELAFINE.Add(CKOFCGGPPJG.get_Item(k) + ENKHIFHFAPE);
			}
			else if (k == count - 1)
			{
				DAPCDEDNBCC.Add(CKOFCGGPPJG.get_Item(k) + ACJBEAHAGGB);
				DCMMELAFINE.Add(CKOFCGGPPJG.get_Item(k) + EENENNJHJAP);
			}
			else
			{
				DAPCDEDNBCC.Add(CKOFCGGPPJG.get_Item(k) + vector3 * GFJLMPOGPAJ);
				DCMMELAFINE.Add(CKOFCGGPPJG.get_Item(k) - vector3 * GFJLMPOGPAJ);
			}
		}
		for (int l = 0; l < count - 1; l++)
		{
			GOONEHLKDFA.get_Item(l + 1);
			GOONEHLKDFA.get_Item(l);
			float num5 = ((num2 < 0.0001f) ? 0f : (GOONEHLKDFA.get_Item(l) / num2));
			float num6 = ((num2 < 0.0001f) ? 1f : (GOONEHLKDFA.get_Item(l + 1) / num2));
			float kDAAMAMAICA = ((HLGOKMPBCBC > 0f) ? ((IMCCCDCJAEJ + GOONEHLKDFA.get_Item(l)) / HLGOKMPBCBC) : num5);
			float kDAAMAMAICA2 = ((HLGOKMPBCBC > 0f) ? ((IMCCCDCJAEJ + GOONEHLKDFA.get_Item(l + 1)) / HLGOKMPBCBC) : num6);
			Color fMDHHEJLPML = CIBKPMPJGAG(kDAAMAMAICA);
			Color fMDHHEJLPML2 = CIBKPMPJGAG(kDAAMAMAICA2);
			Color aCCGGGPIHAM2 = Color.Lerp(a2, b, num5);
			Color aCCGGGPIHAM3 = Color.Lerp(a2, b, num6);
			Color fENIEEMECKF = DGNPFNDDEKJ(aCCGGGPIHAM2, fMDHHEJLPML);
			Color cAFMBBBFEBD = DGNPFNDDEKJ(aCCGGGPIHAM3, fMDHHEJLPML2);
			float num7 = IMCCCDCJAEJ + GOONEHLKDFA.get_Item(l);
			float num8 = IMCCCDCJAEJ + GOONEHLKDFA.get_Item(l + 1);
			NKGEHPFKCKK(DAPCDEDNBCC.get_Item(l), DCMMELAFINE.get_Item(l), DCMMELAFINE.get_Item(l + 1), DAPCDEDNBCC.get_Item(l + 1), num7, num7, num8, num8, GHLDIJIODJM, fENIEEMECKF, cAFMBBBFEBD);
		}
		IMCCCDCJAEJ += num2;
	}

	private void NKMBCLJHELK()
	{
		if (JGDEMIFHBOJ != lineGradient || lineGradient == null)
		{
			JGDEMIFHBOJ = lineGradient;
			if (JGDEMIFHBOJ == null)
			{
				IECLCHBFKMG = false;
				return;
			}
			GradientColorKey[] colorKeys = JGDEMIFHBOJ.colorKeys;
			IECLCHBFKMG = colorKeys != null && colorKeys.Length != 0;
		}
	}

	private void HPMEAIDGPIL(Vector2 IDFFHLDMBCL, Vector2 DHJCDCCAMOA, Vector2 MMDAOCFNNBE, Vector2 GLNHIDAOGFN, Vector2 MDKFJJMAGIE, Vector2 GCPAGCMHBJC, Vector2 NIIGCJIMPPJ, Vector2 FCMGNAGKNPB, Color HKNMDPIDPPL, Color MCGOGKMMJCJ)
	{
		UIVertex simpleVert = UIVertex.simpleVert;
		simpleVert.position = IDFFHLDMBCL;
		simpleVert.color = HKNMDPIDPPL;
		simpleVert.uv0 = MDKFJJMAGIE;
		UIVertex simpleVert2 = UIVertex.simpleVert;
		simpleVert2.position = DHJCDCCAMOA;
		simpleVert2.color = HKNMDPIDPPL;
		simpleVert2.uv0 = GCPAGCMHBJC;
		UIVertex simpleVert3 = UIVertex.simpleVert;
		simpleVert3.position = MMDAOCFNNBE;
		simpleVert3.color = MCGOGKMMJCJ;
		simpleVert3.uv0 = NIIGCJIMPPJ;
		UIVertex simpleVert4 = UIVertex.simpleVert;
		simpleVert4.position = GLNHIDAOGFN;
		simpleVert4.color = MCGOGKMMJCJ;
		simpleVert4.uv0 = FCMGNAGKNPB;
		int count = linesVertices.Count;
		linesVertices.Add(simpleVert);
		linesVertices.Add(simpleVert2);
		linesVertices.Add(simpleVert3);
		linesVertices.Add(simpleVert4);
		linesIndices.Add(count);
		linesIndices.Add(count + 2);
		linesIndices.Add(count + 1);
		linesIndices.Add(count);
		linesIndices.Add(count + 3);
		linesIndices.Add(count + 2);
	}

	private float BJCNCKCMLGM()
	{
		float num = 0f;
		int count = bezierNodes.Count;
		int num2 = (closed ? count : (count - 1));
		for (int i = 0; i < num2; i++)
		{
			BezierNode bezierNode = bezierNodes.get_Item(i);
			BezierNode bezierNode2 = bezierNodes.get_Item((i + 1) % count);
			if (KOBFBKKEGAN(bezierNode, bezierNode2))
			{
				num += Vector2.Distance(bezierNode.anchor, bezierNode2.anchor);
				continue;
			}
			Vector2 a = bezierNode.anchor;
			for (int j = 1; j <= resolutionPerSegment; j++)
			{
				Vector2 vector = JFGFIGBDCPF((float)j / (float)resolutionPerSegment, bezierNode, bezierNode2);
				num += Vector2.Distance(a, vector);
				a = vector;
			}
		}
		return num;
	}

	public void KONHPMFKOPD()
	{
		if (bezierNodes.Count == 0)
		{
			return;
		}
		IKCMDDINDOG();
		if (linesVertices == null || linesVertices.Count == 0)
		{
			return;
		}
		Vector2 vector = linesVertices.get_Item(0).position;
		Vector2 vector2 = linesVertices.get_Item(0).position;
		for (int i = 1; i < linesVertices.Count; i++)
		{
			Vector2 vector3 = linesVertices.get_Item(i).position;
			if (vector3.x < vector.x)
			{
				vector.x = vector3.x;
			}
			if (vector3.y < vector.y)
			{
				vector.y = vector3.y;
			}
			if (vector3.x > vector2.x)
			{
				vector2.x = vector3.x;
			}
			if (vector3.y > vector2.y)
			{
				vector2.y = vector3.y;
			}
		}
		Vector2 vector4 = vector2 - vector;
		Vector2 vector5 = vector + vector4 * 0.5f;
		if (rectTransform != null)
		{
			Vector2 pivot = rectTransform.pivot;
			Vector2 vector6 = new Vector2(vector4.x * (0.5f - pivot.x), vector4.y * (0.5f - pivot.y));
			Vector2 vector7 = vector6 - vector5;
			Vector3 position = rectTransform.TransformPoint(vector5 - vector6);
			for (int j = 0; j < bezierNodes.Count; j++)
			{
				bezierNodes.get_Item(j).anchor += vector7;
				bezierNodes.get_Item(j).inHandle += vector7;
				bezierNodes.get_Item(j).outHandle += vector7;
			}
			rectTransform.sizeDelta = vector4;
			rectTransform.position = position;
		}
		BHPGFJMGJDI();
	}

	private void FHIODOKFPMI(float GFJLMPOGPAJ, Vector2[] KOEKFPAKNLB, Vector2[] PMGMPNEDEPC)
	{
		int count = bezierNodes.Count;
		for (int i = 0; i < count; i++)
		{
			Vector2 anchor = bezierNodes.get_Item(i).anchor;
			Vector2 vector;
			if (i != 0)
			{
				vector = bezierNodes.get_Item(i - 1).anchor;
			}
			else
			{
				vector = ((!closed) ? (anchor + (anchor - bezierNodes.get_Item(1).anchor)) : bezierNodes.get_Item(count - 1).anchor);
			}
			Vector2 vector2;
			if (i != count - 1)
			{
				vector2 = bezierNodes.get_Item(i + 1).anchor;
			}
			else
			{
				vector2 = ((!closed) ? (anchor + (anchor - bezierNodes.get_Item(count - 2).anchor)) : bezierNodes.get_Item(0).anchor);
			}
			Vector2 normalized = (anchor - ((bezierNodes.get_Item(i).inHandle != anchor) ? bezierNodes.get_Item(i).inHandle : vector)).normalized;
			if (normalized == Vector2.zero)
			{
				normalized = (anchor - vector).normalized;
			}
			Vector2 normalized2 = (((bezierNodes.get_Item(i).outHandle != anchor) ? bezierNodes.get_Item(i).outHandle : vector2) - anchor).normalized;
			if (normalized2 == Vector2.zero)
			{
				normalized2 = (vector2 - anchor).normalized;
			}
			Vector2 rhs = new Vector2(0f - normalized.y, normalized.x);
			Vector2 normalized3 = (normalized + normalized2).normalized;
			Vector2 vector3 = new Vector2(0f - normalized3.y, normalized3.x);
			float num = Vector2.Dot(vector3, rhs);
			if (Mathf.Abs(num) < 0.001f)
			{
				num = 1f;
			}
			float num2 = GFJLMPOGPAJ / num;
			if (Mathf.Abs(num2) > GFJLMPOGPAJ * 5f)
			{
				num2 = Mathf.Sign(num2) * GFJLMPOGPAJ * 5f;
			}
			KOEKFPAKNLB[i] = vector3 * num2;
			PMGMPNEDEPC[i] = -vector3 * num2;
		}
	}

	private void IKCMDDINDOG()
	{
		if (linesVertices == null)
		{
			linesVertices = new List<UIVertex>();
		}
		if (linesIndices == null)
		{
			linesIndices = new List<int>();
		}
		linesVertices.Clear();
		linesIndices.Clear();
		int count = bezierNodes.Count;
		if (count < 2)
		{
			return;
		}
		NKMBCLJHELK();
		float num = NLBIODKHMIP();
		float gFJLMPOGPAJ = num * 0.5f;
		float gHLDIJIODJM = ((num < 1f) ? 1f : num);
		IBFJMEBMCBF(ref OGGEFJMHHAI, count);
		IBFJMEBMCBF(ref GOCNDCPADKD, count);
		FHIODOKFPMI(gFJLMPOGPAJ, OGGEFJMHHAI, GOCNDCPADKD);
		HLGOKMPBCBC = BJCNCKCMLGM();
		float IMCCCDCJAEJ = 0f;
		int num2 = (closed ? count : (count - 1));
		for (int i = 0; i < num2; i++)
		{
			BezierNode bezierNode = bezierNodes.get_Item(i);
			BezierNode bezierNode2 = bezierNodes.get_Item((i + 1) % count);
			bool flag = KOBFBKKEGAN(bezierNode, bezierNode2);
			Vector2 eHOFKJJKFBI = OGGEFJMHHAI[i];
			Vector2 eNKHIFHFAPE = GOCNDCPADKD[i];
			Vector2 aCJBEAHAGGB = OGGEFJMHHAI[(i + 1) % count];
			Vector2 eENENNJHJAP = GOCNDCPADKD[(i + 1) % count];
			Color colorOut = bezierNode.colorOut;
			Color colorIn = bezierNode2.colorIn;
			if (flag)
			{
				CHAJAODILPD(bezierNode.anchor, bezierNode2.anchor, eHOFKJJKFBI, eNKHIFHFAPE, aCJBEAHAGGB, eENENNJHJAP, ref IMCCCDCJAEJ, num, gHLDIJIODJM, colorOut, colorIn);
			}
			else
			{
				NAGIJDAPHJO(bezierNode, bezierNode2, eHOFKJJKFBI, eNKHIFHFAPE, aCJBEAHAGGB, eENENNJHJAP, ref IMCCCDCJAEJ, gFJLMPOGPAJ, gHLDIJIODJM, colorOut, colorIn);
			}
		}
	}

	private static Color DGNPFNDDEKJ(Color ACCGGGPIHAM, Color FMDHHEJLPML)
	{
		return new Color(ACCGGGPIHAM.r * FMDHHEJLPML.r, ACCGGGPIHAM.g * FMDHHEJLPML.g, ACCGGGPIHAM.b * FMDHHEJLPML.b, ACCGGGPIHAM.a * FMDHHEJLPML.a);
	}

	private float FMMJKEGNJHL(float BGDMOFBLIMM)
	{
		if (!canvas)
		{
			return BGDMOFBLIMM;
		}
		float num = canvas.scaleFactor;
		if (num < 0.001f)
		{
			num = 1f;
		}
		return BGDMOFBLIMM / num;
	}

	public BezierNode NGNHMPOIACE(Vector2 JIHAKLJLEHM)
	{
		BezierNode bezierNode = new BezierNode(JIHAKLJLEHM);
		bezierNodes.Add(bezierNode);
		BHPGFJMGJDI();
		return bezierNode;
	}

	private void IBFJMEBMCBF<T>(ref T[] GNCIPBELLEF, int MICLJJNHJEA)
	{
		if (GNCIPBELLEF == null || GNCIPBELLEF.Length < MICLJJNHJEA)
		{
			GNCIPBELLEF = new T[Mathf.Max(MICLJJNHJEA, GNCIPBELLEF.Length * 2)];
		}
	}

	private void DHPJFDDPKPK(BezierNode NMHIDLMLBHE, BezierNode.OADKKMEABCG CFLBLMPLLMI)
	{
		bool flag = CFLBLMPLLMI == BezierNode.OADKKMEABCG.In;
		Vector2 zero = Vector2.zero;
		float magnitude = (NMHIDLMLBHE.anchor - NMHIDLMLBHE.inHandle).magnitude;
		float magnitude2 = (NMHIDLMLBHE.anchor - NMHIDLMLBHE.outHandle).magnitude;
		if (flag)
		{
			zero = (NMHIDLMLBHE.anchor - NMHIDLMLBHE.inHandle).normalized;
			if (zero == Vector2.zero)
			{
				zero = Vector2.right;
			}
			if (NMHIDLMLBHE.mode == BezierNode.GDGEBFFMNGP.Symmetric)
			{
				NMHIDLMLBHE.outHandle = NMHIDLMLBHE.anchor + zero * magnitude;
			}
			else if (NMHIDLMLBHE.mode == BezierNode.GDGEBFFMNGP.Smooth)
			{
				NMHIDLMLBHE.outHandle = NMHIDLMLBHE.anchor + zero * magnitude2;
			}
		}
		else
		{
			zero = (NMHIDLMLBHE.anchor - NMHIDLMLBHE.outHandle).normalized;
			if (zero == Vector2.zero)
			{
				zero = Vector2.left;
			}
			if (NMHIDLMLBHE.mode == BezierNode.GDGEBFFMNGP.Symmetric)
			{
				NMHIDLMLBHE.inHandle = NMHIDLMLBHE.anchor + zero * magnitude2;
			}
			else if (NMHIDLMLBHE.mode == BezierNode.GDGEBFFMNGP.Smooth)
			{
				NMHIDLMLBHE.inHandle = NMHIDLMLBHE.anchor + zero * magnitude;
			}
		}
	}

	public float NLBIODKHMIP()
	{
		if (lineSprite == null)
		{
			return FMMJKEGNJHL(lineWidth);
		}
		float height = lineSprite.rect.height;
		if (height <= 0.01f)
		{
			height = lineWidth;
		}
		return FMMJKEGNJHL(height * lineSpriteWidthScale);
	}

	private void ELKFAJADGKK(List<Vector2> CKPPCDPAGHJ, bool DKGJBHCCNCD, float MGJLCKIBPPG, bool HAHNJGOEIAN)
	{
		EKMOFCMGHCD();
		CICLOEKMCDE = HAHNJGOEIAN;
		if (CKPPCDPAGHJ == null || CKPPCDPAGHJ.Count < 2)
		{
			return;
		}
		if (DKGJBHCCNCD)
		{
			foreach (Vector2 item in CKPPCDPAGHJ)
			{
				BezierNode bezierNode = new BezierNode(item);
				bezierNode.mode = BezierNode.GDGEBFFMNGP.Smooth;
				bezierNodes.Add(bezierNode);
			}
			resolutionPerSegment = Mathf.Max(resolutionPerSegment, 12);
			MLPKGNMGJCF();
			return;
		}
		if (MGJLCKIBPPG <= 0.01f)
		{
			foreach (Vector2 item2 in CKPPCDPAGHJ)
			{
				BezierNode bezierNode2 = new BezierNode(item2);
				bezierNode2.mode = BezierNode.GDGEBFFMNGP.None;
				bezierNodes.Add(bezierNode2);
			}
			return;
		}
		FCJOBIIMKJK(CKPPCDPAGHJ, MGJLCKIBPPG, HAHNJGOEIAN);
	}

	public Vector2 JFGFIGBDCPF(float GIANBBJADPH, BezierNode ACCGGGPIHAM, BezierNode FMDHHEJLPML)
	{
		float num = 1f - GIANBBJADPH;
		float num2 = GIANBBJADPH * GIANBBJADPH;
		float num3 = num * num;
		float num4 = num3 * num;
		float num5 = num2 * GIANBBJADPH;
		return num4 * ACCGGGPIHAM.anchor + 3f * num3 * GIANBBJADPH * ACCGGGPIHAM.outHandle + 3f * num * num2 * FMDHHEJLPML.inHandle + num5 * FMDHHEJLPML.anchor;
	}

	public void BECMEEGCFFG(bool KDMNEBHMEGH = false)
	{
		if (lineSprite == null)
		{
			return;
		}
		float width = lineSprite.rect.width;
		float height = lineSprite.rect.height;
		if (!(width <= 0f) && !(height <= 0f))
		{
			uvScale = new Vector2(height / width, 1f);
			if (KDMNEBHMEGH)
			{
				BHPGFJMGJDI();
			}
		}
	}

	private void CHAJAODILPD(Vector2 ONFLELIFPOP, Vector2 PMKMCECLNEP, Vector2 EHOFKJJKFBI, Vector2 ENKHIFHFAPE, Vector2 ACJBEAHAGGB, Vector2 EENENNJHJAP, ref float IMCCCDCJAEJ, float FGCMPAFPBJP, float GHLDIJIODJM, Color NAGGJLMAKLE, Color KMJOELIKHMO)
	{
		float num = Vector2.Distance(ONFLELIFPOP, PMKMCECLNEP);
		float num2 = FGCMPAFPBJP * 1.5f;
		Vector2 normalized = (PMKMCECLNEP - ONFLELIFPOP).normalized;
		Vector2 vector = new Vector2(0f - normalized.y, normalized.x);
		Vector2 vector2 = vector * (FGCMPAFPBJP * 0.5f);
		Vector2 vector3 = -vector * (FGCMPAFPBJP * 0.5f);
		Color aCCGGGPIHAM = this.color;
		float kDAAMAMAICA = ((HLGOKMPBCBC > 0f) ? (IMCCCDCJAEJ / HLGOKMPBCBC) : 0f);
		float kDAAMAMAICA2 = ((HLGOKMPBCBC > 0f) ? ((IMCCCDCJAEJ + num) / HLGOKMPBCBC) : 1f);
		Color fMDHHEJLPML = CIBKPMPJGAG(kDAAMAMAICA);
		Color fMDHHEJLPML2 = CIBKPMPJGAG(kDAAMAMAICA2);
		Color color = DGNPFNDDEKJ(DGNPFNDDEKJ(aCCGGGPIHAM, NAGGJLMAKLE), fMDHHEJLPML);
		Color color2 = DGNPFNDDEKJ(DGNPFNDDEKJ(aCCGGGPIHAM, KMJOELIKHMO), fMDHHEJLPML2);
		if (num > num2 * 2.5f)
		{
			Vector2 vector4 = ONFLELIFPOP + normalized * num2;
			Vector2 vector5 = PMKMCECLNEP - normalized * num2;
			float t = num2 / num;
			float t2 = 1f - num2 / num;
			Color color3 = Color.Lerp(color, color2, t);
			Color color4 = Color.Lerp(color, color2, t2);
			float num3 = IMCCCDCJAEJ;
			float num4 = IMCCCDCJAEJ + num2;
			float num5 = IMCCCDCJAEJ + num - num2;
			float num6 = IMCCCDCJAEJ + num;
			float num7 = Vector2.Dot(EHOFKJJKFBI, normalized);
			float num8 = Vector2.Dot(ENKHIFHFAPE, normalized);
			float num9 = Vector2.Dot(ACJBEAHAGGB, normalized);
			float num10 = Vector2.Dot(EENENNJHJAP, normalized);
			NKGEHPFKCKK(ONFLELIFPOP + EHOFKJJKFBI, ONFLELIFPOP + ENKHIFHFAPE, vector4 + vector3, vector4 + vector2, num3 + num7, num3 + num8, num4, num4, GHLDIJIODJM, color, color3);
			NKGEHPFKCKK(vector4 + vector2, vector4 + vector3, vector5 + vector3, vector5 + vector2, num4, num4, num5, num5, GHLDIJIODJM, color3, color4);
			NKGEHPFKCKK(vector5 + vector2, vector5 + vector3, PMKMCECLNEP + EENENNJHJAP, PMKMCECLNEP + ACJBEAHAGGB, num5, num5, num6 + num10, num6 + num9, GHLDIJIODJM, color4, color2);
		}
		else
		{
			float num11 = Vector2.Dot(EHOFKJJKFBI, normalized);
			float num12 = Vector2.Dot(ENKHIFHFAPE, normalized);
			float num13 = Vector2.Dot(ACJBEAHAGGB, normalized);
			float num14 = Vector2.Dot(EENENNJHJAP, normalized);
			NKGEHPFKCKK(ONFLELIFPOP + EHOFKJJKFBI, ONFLELIFPOP + ENKHIFHFAPE, PMKMCECLNEP + EENENNJHJAP, PMKMCECLNEP + ACJBEAHAGGB, IMCCCDCJAEJ + num11, IMCCCDCJAEJ + num12, IMCCCDCJAEJ + num + num14, IMCCCDCJAEJ + num + num13, GHLDIJIODJM, color, color2);
		}
		IMCCCDCJAEJ += num;
	}

	private void FCJOBIIMKJK(List<Vector2> MGGAMAAKFEI, float KKLLNAOJDIL, bool HAHNJGOEIAN)
	{
		int count = MGGAMAAKFEI.Count;
		for (int i = 0; i < count; i++)
		{
			if (!HAHNJGOEIAN && (i == 0 || i == count - 1))
			{
				BezierNode bezierNode = new BezierNode(MGGAMAAKFEI.get_Item(i));
				bezierNode.mode = BezierNode.GDGEBFFMNGP.None;
				bezierNodes.Add(bezierNode);
				continue;
			}
			Vector2 vector = MGGAMAAKFEI.get_Item(i);
			Vector2 vector2 = MGGAMAAKFEI.get_Item((i - 1 + count) % count);
			Vector2 vector3 = MGGAMAAKFEI.get_Item((i + 1) % count);
			Vector2 normalized = (vector2 - vector).normalized;
			Vector2 normalized2 = (vector3 - vector).normalized;
			float a = Vector2.Distance(vector, vector2);
			float b = Vector2.Distance(vector, vector3);
			float b2 = Mathf.Min(a, b) * 0.5f;
			float num = Mathf.Min(KKLLNAOJDIL, b2);
			float num2 = num * 0.5522848f;
			Vector2 vector4 = vector + normalized * num;
			Vector2 vector5 = vector + normalized2 * num;
			BezierNode bezierNode2 = new BezierNode(vector4);
			bezierNode2.mode = BezierNode.GDGEBFFMNGP.Free;
			bezierNode2.inHandle = vector4 + normalized * num2;
			bezierNode2.outHandle = vector4 - normalized * num2;
			BezierNode bezierNode3 = new BezierNode(vector5);
			bezierNode3.mode = BezierNode.GDGEBFFMNGP.Free;
			bezierNode3.inHandle = vector5 - normalized2 * num2;
			bezierNode3.outHandle = vector5 + normalized2 * num2;
			bezierNodes.Add(bezierNode2);
			bezierNodes.Add(bezierNode3);
		}
	}

	private void NKGEHPFKCKK(Vector2 INHIFBDKMHC, Vector2 CFDPKGJIPBC, Vector2 PGNJHIMMKIO, Vector2 GNHEODNJNEJ, float EJFBEMBHAOH, float OOIPDOMMJPJ, float OBNNPMPAJNL, float KPELFKMEFOI, float GHLDIJIODJM, Color FENIEEMECKF, Color CAFMBBBFEBD)
	{
		float num = uvScale.x / GHLDIJIODJM;
		float x = uvOffset.x;
		float y = uvScale.y;
		float y2 = uvOffset.y;
		float x2 = EJFBEMBHAOH * num + x;
		float x3 = OOIPDOMMJPJ * num + x;
		float x4 = OBNNPMPAJNL * num + x;
		float x5 = KPELFKMEFOI * num + x;
		float y3 = y2 + y;
		float y4 = y2;
		HPMEAIDGPIL(INHIFBDKMHC, CFDPKGJIPBC, PGNJHIMMKIO, GNHEODNJNEJ, new Vector2(x2, y3), new Vector2(x3, y4), new Vector2(x4, y4), new Vector2(x5, y3), FENIEEMECKF, CAFMBBBFEBD);
	}

	public void JOGLPDEFPEG(Vector2 IDFFHLDMBCL, Vector2 CFNDFBIBMJE, Vector2 MMDAOCFNNBE)
	{
		EKMOFCMGHCD();
		CICLOEKMCDE = false;
		Vector2 vector = CFNDFBIBMJE - IDFFHLDMBCL;
		Vector2 vector2 = MMDAOCFNNBE - IDFFHLDMBCL;
		if (Mathf.Abs(vector.x * vector2.y - vector.y * vector2.x) < 0.01f)
		{
			BezierNode item = new BezierNode(IDFFHLDMBCL)
			{
				mode = BezierNode.GDGEBFFMNGP.None
			};
			BezierNode item2 = new BezierNode(MMDAOCFNNBE)
			{
				mode = BezierNode.GDGEBFFMNGP.None
			};
			bezierNodes.Add(item);
			bezierNodes.Add(item2);
			resolutionPerSegment = Mathf.Max(resolutionPerSegment, 8);
			BHPGFJMGJDI();
			return;
		}
		Vector2 vector3 = 2f * CFNDFBIBMJE - 0.5f * (IDFFHLDMBCL + MMDAOCFNNBE);
		Vector2 vector4 = (IDFFHLDMBCL + vector3) * 0.5f;
		Vector2 vector5 = (MMDAOCFNNBE + vector3) * 0.5f;
		BezierNode bezierNode = new BezierNode(IDFFHLDMBCL)
		{
			mode = BezierNode.GDGEBFFMNGP.Symmetric
		};
		BezierNode bezierNode2 = new BezierNode(CFNDFBIBMJE)
		{
			mode = BezierNode.GDGEBFFMNGP.Free
		};
		BezierNode bezierNode3 = new BezierNode(MMDAOCFNNBE)
		{
			mode = BezierNode.GDGEBFFMNGP.Symmetric
		};
		bezierNode.outHandle = IDFFHLDMBCL + (vector4 - IDFFHLDMBCL) * (2f / 3f);
		bezierNode.inHandle = IDFFHLDMBCL;
		bezierNode2.inHandle = CFNDFBIBMJE + (vector4 - CFNDFBIBMJE) * (2f / 3f);
		bezierNode2.outHandle = CFNDFBIBMJE + (vector5 - CFNDFBIBMJE) * (2f / 3f);
		bezierNode3.inHandle = MMDAOCFNNBE + (vector5 - MMDAOCFNNBE) * (2f / 3f);
		bezierNode3.outHandle = MMDAOCFNNBE;
		bezierNodes.Add(bezierNode);
		bezierNodes.Add(bezierNode2);
		bezierNodes.Add(bezierNode3);
		KPKPHOOBOFG(bezierNode, BezierNode.OADKKMEABCG.Out);
		KPKPHOOBOFG(bezierNode3, BezierNode.OADKKMEABCG.In);
		resolutionPerSegment = Mathf.Max(resolutionPerSegment, 16);
		BHPGFJMGJDI();
	}

	public void BHPGFJMGJDI()
	{
		SetVerticesDirty();
	}

	private bool KOBFBKKEGAN(BezierNode ACCGGGPIHAM, BezierNode FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.inHandle == ACCGGGPIHAM.anchor && ACCGGGPIHAM.outHandle == ACCGGGPIHAM.anchor && FMDHHEJLPML.inHandle == FMDHHEJLPML.anchor)
		{
			return FMDHHEJLPML.outHandle == FMDHHEJLPML.anchor;
		}
		return false;
	}

	public void EKMOFCMGHCD()
	{
		bezierNodes.Clear();
		BHPGFJMGJDI();
	}

	private void MLPKGNMGJCF()
	{
		int count = bezierNodes.Count;
		if (count < 2)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			BezierNode bezierNode = bezierNodes.get_Item(i);
			if (bezierNode.mode != BezierNode.GDGEBFFMNGP.Smooth)
			{
				continue;
			}
			Vector2 vector = bezierNodes.get_Item((i - 1 + count) % count).anchor;
			Vector2 vector2 = bezierNodes.get_Item((i + 1) % count).anchor;
			Vector2 anchor = bezierNode.anchor;
			if (!closed)
			{
				if (i == 0)
				{
					vector = anchor + (anchor - vector2);
				}
				if (i == count - 1)
				{
					vector2 = anchor + (anchor - vector);
				}
			}
			Vector2 vector3 = (vector2 - vector).normalized;
			if (vector3 == Vector2.zero)
			{
				vector3 = Vector2.right;
			}
			float num = Vector2.Distance(anchor, vector);
			float num2 = Vector2.Distance(anchor, vector2);
			bezierNode.inHandle = anchor - vector3 * (num * 0.33f);
			bezierNode.outHandle = anchor + vector3 * (num2 * 0.33f);
		}
	}

	public void NHBLCCCGPOE(out Vector2 OPADFCOKLIM, out Vector2 OKNEOPAPHGO)
	{
		if (bezierNodes == null || bezierNodes.Count < 2)
		{
			OPADFCOKLIM = Vector2.zero;
			OKNEOPAPHGO = Vector2.right;
			return;
		}
		OPADFCOKLIM = bezierNodes.get_Item(0).anchor;
		BezierNode bezierNode = bezierNodes.get_Item(0);
		BezierNode bezierNode2 = bezierNodes.get_Item(1);
		Vector2 vector = bezierNode.outHandle - bezierNode.anchor;
		if (vector.sqrMagnitude < 1E-06f)
		{
			vector = bezierNode2.inHandle - bezierNode.anchor;
		}
		if (vector.sqrMagnitude < 1E-06f)
		{
			vector = bezierNode2.anchor - bezierNode.anchor;
		}
		OKNEOPAPHGO = vector.normalized;
	}

	public void AADKGALIGEP(List<Vector3> OBJHPBPDPCP, bool HAHNJGOEIAN = false)
	{
		List<Vector2> list = new List<Vector2>();
		if (OBJHPBPDPCP != null)
		{
			foreach (Vector3 item in OBJHPBPDPCP)
			{
				list.Add(transform.InverseTransformPoint(item));
			}
		}
		ELKFAJADGKK(list, DKGJBHCCNCD: true, 0f, HAHNJGOEIAN);
	}

	public void AKAECJEPGHL(List<Vector2> CKPPCDPAGHJ, float MGJLCKIBPPG = 0f, bool HAHNJGOEIAN = false)
	{
		ELKFAJADGKK((CKPPCDPAGHJ != null) ? new List<Vector2>(CKPPCDPAGHJ) : null, DKGJBHCCNCD: false, Mathf.Max(0f, MGJLCKIBPPG), HAHNJGOEIAN);
	}

	public void JIPMECLFKGD(List<Vector2> CKPPCDPAGHJ, bool HAHNJGOEIAN = false)
	{
		ELKFAJADGKK((CKPPCDPAGHJ != null) ? new List<Vector2>(CKPPCDPAGHJ) : null, DKGJBHCCNCD: true, 0f, HAHNJGOEIAN);
	}

	public void KPKPHOOBOFG(BezierNode NMHIDLMLBHE, BezierNode.OADKKMEABCG? CFLBLMPLLMI = null)
	{
		if (NMHIDLMLBHE == null)
		{
			return;
		}
		int num = ((bezierNodes != null) ? bezierNodes.IndexOf(NMHIDLMLBHE) : (-1));
		if (num < 0)
		{
			return;
		}
		if (NMHIDLMLBHE.mode == BezierNode.GDGEBFFMNGP.None)
		{
			NMHIDLMLBHE.inHandle = NMHIDLMLBHE.anchor;
			NMHIDLMLBHE.outHandle = NMHIDLMLBHE.anchor;
			return;
		}
		if (NMHIDLMLBHE.mode == BezierNode.GDGEBFFMNGP.Left)
		{
			NMHIDLMLBHE.outHandle = NMHIDLMLBHE.anchor;
			return;
		}
		if (NMHIDLMLBHE.mode == BezierNode.GDGEBFFMNGP.Right)
		{
			NMHIDLMLBHE.inHandle = NMHIDLMLBHE.anchor;
			return;
		}
		if (NMHIDLMLBHE.mode == BezierNode.GDGEBFFMNGP.Free)
		{
			MIFIALBCNAI(NMHIDLMLBHE, num);
			return;
		}
		if ((NMHIDLMLBHE.mode == BezierNode.GDGEBFFMNGP.Smooth || NMHIDLMLBHE.mode == BezierNode.GDGEBFFMNGP.Symmetric) && ((NMHIDLMLBHE.inHandle - NMHIDLMLBHE.anchor).sqrMagnitude < 0.0001f || (NMHIDLMLBHE.outHandle - NMHIDLMLBHE.anchor).sqrMagnitude < 0.0001f))
		{
			MIFIALBCNAI(NMHIDLMLBHE, num);
		}
		if (!CFLBLMPLLMI.HasValue)
		{
			DHPJFDDPKPK(NMHIDLMLBHE, BezierNode.OADKKMEABCG.In);
			DHPJFDDPKPK(NMHIDLMLBHE, BezierNode.OADKKMEABCG.Out);
		}
		else
		{
			DHPJFDDPKPK(NMHIDLMLBHE, CFLBLMPLLMI.Value);
		}
	}

	public void KBJKKHEJEBL(Vector3 AJKPBHJKMJK, Vector3 LMHEBGFIIEO, Vector3 LLCDJNDMGCK)
	{
		Vector2 iDFFHLDMBCL = transform.InverseTransformPoint(AJKPBHJKMJK);
		Vector2 cFNDFBIBMJE = transform.InverseTransformPoint(LMHEBGFIIEO);
		Vector2 mMDAOCFNNBE = transform.InverseTransformPoint(LLCDJNDMGCK);
		JOGLPDEFPEG(iDFFHLDMBCL, cFNDFBIBMJE, mMDAOCFNNBE);
	}

	public void JAJHBEIIDKH(out Vector2 OPADFCOKLIM, out Vector2 OKNEOPAPHGO)
	{
		if (bezierNodes == null || bezierNodes.Count < 2)
		{
			OPADFCOKLIM = Vector2.zero;
			OKNEOPAPHGO = Vector2.right;
			return;
		}
		BezierNode bezierNode = bezierNodes.get_Item(bezierNodes.Count - 1);
		OPADFCOKLIM = bezierNode.anchor;
		BezierNode bezierNode2 = bezierNodes.get_Item(bezierNodes.Count - 2);
		Vector2 vector = bezierNode.anchor - bezierNode.inHandle;
		if (vector.sqrMagnitude < 1E-06f)
		{
			vector = bezierNode.anchor - bezierNode2.outHandle;
		}
		if (vector.sqrMagnitude < 1E-06f)
		{
			vector = bezierNode.anchor - bezierNode2.anchor;
		}
		OKNEOPAPHGO = vector.normalized;
	}

	private bool ANCMECGMGNN(int GAJPCGHJGAL, int MKEMAJFGGCH, out Vector2 MAFGBGEHLBJ, out float MEEPBPJJGMN)
	{
		MAFGBGEHLBJ = Vector2.zero;
		MEEPBPJJGMN = 0f;
		if (bezierNodes == null || bezierNodes.Count < 2)
		{
			return false;
		}
		int count = bezierNodes.Count;
		int num = GAJPCGHJGAL + MKEMAJFGGCH;
		if (closed)
		{
			num = (num % count + count) % count;
		}
		else if (num < 0 || num >= count)
		{
			return false;
		}
		if (num == GAJPCGHJGAL)
		{
			return false;
		}
		Vector2 vector = bezierNodes.get_Item(num).anchor - bezierNodes.get_Item(GAJPCGHJGAL).anchor;
		MEEPBPJJGMN = vector.magnitude;
		if (MEEPBPJJGMN < 0.0001f)
		{
			return false;
		}
		MAFGBGEHLBJ = vector / MEEPBPJJGMN;
		return true;
	}
}
