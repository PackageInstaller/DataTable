using System;
using Unity.Mathematics;

namespace UnityEngine.UI;

[AddComponentMenu("UI/Dashed Bezier Curve")]
[RequireComponent(typeof(CanvasRenderer))]
public class DashedBezierCurve : MaskableGraphic
{
	private struct BJGLOCHPDBO
	{
		public float2 IDFFHLDMBCL;

		public float2 DHJCDCCAMOA;

		public float2 MMDAOCFNNBE;

		public float2 GLNHIDAOGFN;
	}

	[Space]
	[Header("Bezier Settings (每次修改这些会产生大量的计算)")]
	[Header("修改Rect Transform的pos不会产生大量的计算")]
	[Header("修改Rect Transform的width会产生大量的计算")]
	public bool horizontal = true;

	private bool APIAMDOLCFK = true;

	public bool flip;

	private bool MAHOOPNEPME;

	public int segmentCount = 10;

	private int HCKDBIGIIOB = 10;

	private float2 ENNHKPCNNMP = new float2(0f, 0f);

	[Range(0f, 1f)]
	public float curve = 0.5f;

	private float KPPHNADMJGO = 0.5f;

	[Header("Bezier Settings (修改这些则不会产生较大的计算)")]
	public float width = 2f;

	[Range(0f, 1f)]
	public float fillRate = 0.8f;

	private float2[] PGBKKLMLFAL;

	private float2[] MJGOOLCLMLO;

	private float[] BBDKDCDCMLD;

	private float LGMDIHGBOHG;

	public override Material GBHHJDCNCLH
	{
		get
		{
			if (m_Material != null)
			{
				return m_Material;
			}
			return defaultMaterial;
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

	private void CIOMCEJINPD()
	{
		OFOFPOEDJJD();
		EEHCLOIMLPC();
		HMIEHHLLGDC();
	}

	private static float2 FJLOBEDMJMG(BJGLOCHPDBO CLCKLEJADHD, float GIANBBJADPH)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return CLCKLEJADHD.IDFFHLDMBCL * (0f - num2 + 3f * num - 3f * GIANBBJADPH + 1f) + CLCKLEJADHD.DHJCDCCAMOA * (3f * num2 - 6f * num + 3f * GIANBBJADPH) + CLCKLEJADHD.MMDAOCFNNBE * (-3f * num2 + 3f * num) + CLCKLEJADHD.GLNHIDAOGFN * num2;
	}

	private void GEAJNOGKOLP()
	{
		bool flag = segmentCount != HCKDBIGIIOB;
		bool num = flag || horizontal != APIAMDOLCFK || flip != MAHOOPNEPME || curve != KPPHNADMJGO || (Vector2)ENNHKPCNNMP != rectTransform.rect.size;
		if (flag)
		{
			HCKDBIGIIOB = segmentCount;
			BFEGCJCPOND();
		}
		if (num)
		{
			APIAMDOLCFK = horizontal;
			MAHOOPNEPME = flip;
			KPPHNADMJGO = curve;
			ENNHKPCNNMP = rectTransform.rect.size;
			CIOMCEJINPD();
		}
	}

	private float2 FJLOBEDMJMG(float2 IDFFHLDMBCL, float2 DHJCDCCAMOA, float2 MMDAOCFNNBE, float2 GLNHIDAOGFN, float GIANBBJADPH)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return IDFFHLDMBCL * (0f - num2 + 3f * num - 3f * GIANBBJADPH + 1f) + DHJCDCCAMOA * (3f * num2 - 6f * num + 3f * GIANBBJADPH) + MMDAOCFNNBE * (-3f * num2 + 3f * num) + GLNHIDAOGFN * num2;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		BFEGCJCPOND();
		CIOMCEJINPD();
	}

	private void Update()
	{
		material.SetVector("_WidthAndFillrate", new Vector2(width, fillRate));
	}

	private BJGLOCHPDBO GNLPIGEJLAA(float2 IDFFHLDMBCL, float2 GLNHIDAOGFN, float PGOKBCDFBNF, bool HCBPJENGBJG, bool EBIJOMFBNKF)
	{
		float2 float5;
		float2 float6;
		if (HCBPJENGBJG)
		{
			float5 = new float2(IDFFHLDMBCL.x, GLNHIDAOGFN.y);
			float6 = new float2(GLNHIDAOGFN.x, IDFFHLDMBCL.y);
		}
		else
		{
			float5 = IDFFHLDMBCL;
			float6 = GLNHIDAOGFN;
		}
		float2 dHJCDCCAMOA;
		float2 mMDAOCFNNBE;
		if (EBIJOMFBNKF)
		{
			float num = float6.y - float5.y;
			dHJCDCCAMOA = float5 + new float2(0f, num * PGOKBCDFBNF);
			mMDAOCFNNBE = float6 - new float2(0f, num * PGOKBCDFBNF);
		}
		else
		{
			float num2 = float6.x - float5.x;
			dHJCDCCAMOA = float5 + new float2(num2 * PGOKBCDFBNF, 0f);
			mMDAOCFNNBE = float6 - new float2(num2 * PGOKBCDFBNF, 0f);
		}
		return new BJGLOCHPDBO
		{
			IDFFHLDMBCL = float5,
			DHJCDCCAMOA = dHJCDCCAMOA,
			MMDAOCFNNBE = mMDAOCFNNBE,
			GLNHIDAOGFN = float6
		};
	}

	private void EEHCLOIMLPC()
	{
		float num = 0f;
		BBDKDCDCMLD[0] = num;
		for (int i = 1; i < segmentCount + 1; i++)
		{
			float num2 = math.length(PGBKKLMLFAL[i] - PGBKKLMLFAL[i - 1]);
			num += num2;
			BBDKDCDCMLD[i] = num;
		}
		LGMDIHGBOHG = BBDKDCDCMLD[segmentCount];
	}

	private void BFEGCJCPOND()
	{
		PGBKKLMLFAL = new float2[segmentCount + 1];
		MJGOOLCLMLO = new float2[segmentCount + 1];
		BBDKDCDCMLD = new float[segmentCount + 1];
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		PGBKKLMLFAL = null;
		MJGOOLCLMLO = null;
		BBDKDCDCMLD = null;
	}

	private static float2 FOLGEJCHMED(float2[] LCOKDCMACCE, float[] BHGCLDKCHIJ, int MLHMKJBOMJJ, float LLJKAPBLKJJ, float HIEIONGJBHK)
	{
		float num = LLJKAPBLKJJ * HIEIONGJBHK;
		int num2 = Array.BinarySearch(BHGCLDKCHIJ, num);
		if (num2 < 0)
		{
			num2 = ~num2;
			if (num2 == 0)
			{
				return LCOKDCMACCE[0];
			}
			if (num2 == MLHMKJBOMJJ + 1)
			{
				return LCOKDCMACCE[MLHMKJBOMJJ];
			}
			float s = (num - BHGCLDKCHIJ[num2 - 1]) / (BHGCLDKCHIJ[num2] - BHGCLDKCHIJ[num2 - 1]);
			return math.lerp(LCOKDCMACCE[num2 - 1], LCOKDCMACCE[num2], s);
		}
		return LCOKDCMACCE[num2];
	}

	private void OFOFPOEDJJD()
	{
		BJGLOCHPDBO cLCKLEJADHD = GNLPIGEJLAA(float2.zero, rectTransform.rect.size, curve, flip, horizontal);
		PGBKKLMLFAL[0] = cLCKLEJADHD.IDFFHLDMBCL;
		PGBKKLMLFAL[segmentCount] = cLCKLEJADHD.GLNHIDAOGFN;
		for (int i = 1; i < segmentCount; i++)
		{
			float gIANBBJADPH = (float)i / (float)segmentCount;
			PGBKKLMLFAL[i] = FJLOBEDMJMG(cLCKLEJADHD, gIANBBJADPH);
		}
	}

	private void HMIEHHLLGDC()
	{
		MJGOOLCLMLO[0] = PGBKKLMLFAL[0];
		MJGOOLCLMLO[segmentCount] = PGBKKLMLFAL[segmentCount];
		for (int i = 1; i < segmentCount; i++)
		{
			float hIEIONGJBHK = (float)i / (float)segmentCount;
			MJGOOLCLMLO[i] = FOLGEJCHMED(PGBKKLMLFAL, BBDKDCDCMLD, segmentCount, LGMDIHGBOHG, hIEIONGJBHK);
		}
	}

	private void BIFNLHKOMMB(VertexHelper IMKMEEMFBJP)
	{
		IMKMEEMFBJP.Clear();
		for (int i = 0; i < segmentCount; i++)
		{
			float2 float5 = MJGOOLCLMLO[i] + (float2)rectTransform.rect.position;
			float2 float6 = MJGOOLCLMLO[i + 1] + (float2)rectTransform.rect.position;
			float num = math.length(float6 - float5);
			float2 float7 = math.normalize(float6 - float5);
			float num2 = width + 0.75f;
			float2 float8 = new float2(0f - float7.y, float7.x) * num2;
			float2 float9 = float5 + float7 * num * (0.5f - 0.5f * fillRate);
			float2 float10 = float6 - float7 * num * (0.5f - 0.5f * fillRate);
			Color color = this.color;
			IMKMEEMFBJP.AddVert(new Vector3(float9.x - float8.x, float9.y - float8.y), color, new Vector2(-1f, 0f - num2));
			IMKMEEMFBJP.AddVert(new Vector3(float9.x + float8.x, float9.y + float8.y), color, new Vector2(-1f, num2));
			IMKMEEMFBJP.AddVert(new Vector3(float10.x + float8.x, float10.y + float8.y), color, new Vector2(1f, num2));
			IMKMEEMFBJP.AddVert(new Vector3(float10.x - float8.x, float10.y - float8.y), color, new Vector2(1f, 0f - num2));
			int num3 = 4 * i;
			IMKMEEMFBJP.AddTriangle(num3, num3 + 1, num3 + 2);
			IMKMEEMFBJP.AddTriangle(num3 + 2, num3 + 3, num3);
		}
	}

	protected override void OnPopulateMesh(VertexHelper NPPGMPBJDAF)
	{
		GEAJNOGKOLP();
		BIFNLHKOMMB(NPPGMPBJDAF);
	}
}
