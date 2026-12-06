using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UiParticles;

[RequireComponent(typeof(ParticleSystem))]
public class UiParticles : MaskableGraphic
{
	[SerializeField]
	[FormerlySerializedAs("m_ParticleSystem")]
	private ParticleSystem m_ParticleSystem;

	[Tooltip("Render mode of particles")]
	[SerializeField]
	[FormerlySerializedAs("m_RenderMode")]
	private AKGIPCOPONF m_RenderMode;

	[Tooltip("Speed Scale for streched billboards")]
	[SerializeField]
	[FormerlySerializedAs("m_StretchedSpeedScale")]
	private float m_StretchedSpeedScale = 1f;

	[Tooltip("Speed Scale for streched billboards")]
	[FormerlySerializedAs("m_StretchedLenghScale")]
	[SerializeField]
	private float m_StretchedLenghScale = 1f;

	[SerializeField]
	[FormerlySerializedAs("m_IgnoreTimescale")]
	[Tooltip("If true, particles ignore timescale")]
	private bool m_IgnoreTimescale;

	[SerializeField]
	private Mesh m_RenderedMesh;

	private const string GEINEBCGBLB = "_MainTex";

	private const string KODLLLCPCNL = "_BaseMap";

	private int ABPNAMKCJEF = -1;

	private ParticleSystemRenderer BDFBFGLEJKB;

	private ParticleSystem.Particle[] CECADHGKNCD;

	private Mesh FCGLEFEICBK;

	private Vector3[] AKOCMHJGLOM;

	private int[] DJFDCIOGLKI;

	private Vector2[] HAMMBCEJMOG;

	private const int JLCCDHKEIPB = 50;

	public ParticleSystem LAKFEFBIOKC
	{
		get
		{
			return m_ParticleSystem;
		}
		set
		{
			if (ELIIHHFJKBD.LKNHJHABDEN(ref m_ParticleSystem, value))
			{
				SetAllDirty();
			}
		}
	}

	public override Texture KNKENEMLPFD
	{
		get
		{
			if (material != null)
			{
				if (ABPNAMKCJEF == -1)
				{
					if (material.HasProperty("_MainTex"))
					{
						ABPNAMKCJEF = Shader.PropertyToID("_MainTex");
					}
					else if (material.HasProperty("_BaseMap"))
					{
						ABPNAMKCJEF = Shader.PropertyToID("_BaseMap");
					}
				}
				return material.GetTexture(ABPNAMKCJEF);
			}
			return Graphic.s_WhiteTexture;
		}
	}

	public AKGIPCOPONF HELKBMPAPKP
	{
		get
		{
			return m_RenderMode;
		}
		set
		{
			if (ELIIHHFJKBD.EBIAJMPPMDE(ref m_RenderMode, value))
			{
				SetAllDirty();
			}
		}
	}

	public Mesh MEIHPGGNBAI
	{
		get
		{
			return m_RenderedMesh;
		}
		set
		{
			if (ELIIHHFJKBD.LKNHJHABDEN(ref m_RenderedMesh, value))
			{
				OKPAHHJBMLC();
				SetAllDirty();
			}
		}
	}

	protected override void OnPopulateMesh(VertexHelper NPPGMPBJDAF)
	{
		if (LAKFEFBIOKC == null)
		{
			base.OnPopulateMesh(NPPGMPBJDAF);
		}
		else
		{
			BCBNFGLOLJA(NPPGMPBJDAF);
		}
	}

	private void KCENLCLBBHJ(ParticleSystem.Particle FKCOPCFIADP, float PFNBMBHILAP, ref Vector3 KCMDPDAJBNO, out Quaternion LLKOLAIIBDB, ParticleSystem.MinMaxCurve MDLJCPCEJCM, ParticleSystem.MinMaxCurve JNMGEKPDOCF, ParticleSystem.MinMaxCurve DMDHHKAKIGL)
	{
		Vector3 zero = Vector3.zero;
		if (LAKFEFBIOKC.velocityOverLifetime.enabled)
		{
			zero.x = MDLJCPCEJCM.Evaluate(PFNBMBHILAP);
			zero.y = JNMGEKPDOCF.Evaluate(PFNBMBHILAP);
			zero.z = DMDHHKAKIGL.Evaluate(PFNBMBHILAP);
		}
		Vector3 vector = FKCOPCFIADP.velocity + zero;
		float num = Vector3.Angle(vector, Vector3.up);
		int num2 = ((vector.x < 0f) ? 1 : (-1));
		LLKOLAIIBDB = Quaternion.Euler(new Vector3(0f, 0f, num * (float)num2));
		KCMDPDAJBNO.y *= m_StretchedLenghScale;
		KCMDPDAJBNO += new Vector3(0f, m_StretchedSpeedScale * vector.magnitude);
	}

	private void BCBNFGLOLJA(VertexHelper IMKMEEMFBJP)
	{
		ParticleSystem.MainModule main = LAKFEFBIOKC.main;
		ParticleSystem.TextureSheetAnimationModule textureSheetAnimation = LAKFEFBIOKC.textureSheetAnimation;
		HIIJFCBIIJO(main);
		int particles = LAKFEFBIOKC.GetParticles(CECADHGKNCD, main.maxParticles);
		IMKMEEMFBJP.Clear();
		ParticleSystem.MinMaxCurve frameOverTime = LAKFEFBIOKC.textureSheetAnimation.frameOverTime;
		ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = LAKFEFBIOKC.velocityOverLifetime;
		ParticleSystem.MinMaxCurve x = velocityOverLifetime.x;
		ParticleSystem.MinMaxCurve y = velocityOverLifetime.y;
		ParticleSystem.MinMaxCurve z = velocityOverLifetime.z;
		bool dBDMGFOINMP = main.simulationSpace == ParticleSystemSimulationSpace.World;
		if (HELKBMPAPKP == AKGIPCOPONF.Mesh)
		{
			if (MEIHPGGNBAI != null)
			{
				OKPAHHJBMLC();
				for (int i = 0; i < particles; i++)
				{
					MHMNJNAJOFM(CECADHGKNCD[i], IMKMEEMFBJP, frameOverTime, dBDMGFOINMP, textureSheetAnimation, AKOCMHJGLOM, DJFDCIOGLKI, HAMMBCEJMOG);
				}
			}
		}
		else
		{
			for (int j = 0; j < particles; j++)
			{
				FPLPBAOCOMP(CECADHGKNCD[j], IMKMEEMFBJP, frameOverTime, x, y, z, dBDMGFOINMP, textureSheetAnimation);
			}
		}
	}

	private void MHMNJNAJOFM(ParticleSystem.Particle FKCOPCFIADP, VertexHelper IMKMEEMFBJP, ParticleSystem.MinMaxCurve OAPOKLPIFCH, bool DBDMGFOINMP, ParticleSystem.TextureSheetAnimationModule FKCPMMCMICC, Vector3[] CAEJPILLHOL, int[] IGAIOFCCAMM, Vector2[] KBNNPDPJIGB)
	{
		Vector3 vector = FKCOPCFIADP.position;
		Quaternion quaternion = Quaternion.Euler(FKCOPCFIADP.rotation3D);
		if (DBDMGFOINMP)
		{
			vector = rectTransform.InverseTransformPoint(vector);
		}
		float gDHHICPKOLL = FKCOPCFIADP.startLifetime - FKCOPCFIADP.remainingLifetime;
		Vector3 currentSize3D = FKCOPCFIADP.GetCurrentSize3D(LAKFEFBIOKC);
		Color32 currentColor = FKCOPCFIADP.GetCurrentColor(LAKFEFBIOKC);
		LNEPGJJFDLJ(FKCOPCFIADP, OAPOKLPIFCH, FKCPMMCMICC, gDHHICPKOLL, out var MDKFJJMAGIE, out var _, out var NIIGCJIMPPJ, out var _);
		int currentVertCount = IMKMEEMFBJP.currentVertCount;
		for (int i = 0; i < CAEJPILLHOL.Length; i++)
		{
			Vector3 vector2 = CAEJPILLHOL[i];
			vector2.x *= currentSize3D.x;
			vector2.y *= currentSize3D.y;
			vector2.z *= currentSize3D.z;
			vector2 = quaternion * vector2 + vector;
			float x = KBNNPDPJIGB[i].x;
			float y = KBNNPDPJIGB[i].y;
			float x2 = Mathf.Lerp(MDKFJJMAGIE.x, NIIGCJIMPPJ.x, x);
			float y2 = Mathf.Lerp(MDKFJJMAGIE.y, NIIGCJIMPPJ.y, y);
			IMKMEEMFBJP.AddVert(vector2, currentColor, new Vector2(x2, y2));
		}
		for (int j = 0; j < IGAIOFCCAMM.Length; j += 3)
		{
			IMKMEEMFBJP.AddTriangle(currentVertCount + IGAIOFCCAMM[j], currentVertCount + IGAIOFCCAMM[j + 1], currentVertCount + IGAIOFCCAMM[j + 2]);
		}
	}

	protected override void Awake()
	{
		ParticleSystem component = GetComponent<ParticleSystem>();
		ParticleSystemRenderer component2 = GetComponent<ParticleSystemRenderer>();
		if (m_Material == null)
		{
			m_Material = component2.sharedMaterial;
		}
		if (component2.renderMode == ParticleSystemRenderMode.Stretch)
		{
			HELKBMPAPKP = AKGIPCOPONF.StreachedBillboard;
		}
		base.Awake();
		LAKFEFBIOKC = component;
		BDFBFGLEJKB = component2;
		OKPAHHJBMLC();
	}

	private void HIIJFCBIIJO(ParticleSystem.MainModule MOCMOJLBHCI)
	{
		if (CECADHGKNCD == null)
		{
			CECADHGKNCD = new ParticleSystem.Particle[50];
		}
		if (MOCMOJLBHCI.maxParticles > 50)
		{
			MOCMOJLBHCI.maxParticles = 50;
		}
	}

	protected virtual void Update()
	{
		if (!m_IgnoreTimescale)
		{
			if (LAKFEFBIOKC != null && LAKFEFBIOKC.isPlaying)
			{
				SetVerticesDirty();
			}
		}
		else if (LAKFEFBIOKC != null)
		{
			LAKFEFBIOKC.Simulate(Time.unscaledDeltaTime, withChildren: true, restart: false);
			SetVerticesDirty();
		}
		if (BDFBFGLEJKB != null && BDFBFGLEJKB.enabled)
		{
			BDFBFGLEJKB.enabled = false;
		}
	}

	private void OKPAHHJBMLC()
	{
		if (MEIHPGGNBAI != null && MEIHPGGNBAI != FCGLEFEICBK)
		{
			AKOCMHJGLOM = MEIHPGGNBAI.vertices;
			DJFDCIOGLKI = MEIHPGGNBAI.triangles;
			HAMMBCEJMOG = MEIHPGGNBAI.uv;
			FCGLEFEICBK = MEIHPGGNBAI;
		}
	}

	private static void LNEPGJJFDLJ(ParticleSystem.Particle FKCOPCFIADP, ParticleSystem.MinMaxCurve OAPOKLPIFCH, ParticleSystem.TextureSheetAnimationModule FKCPMMCMICC, float GDHHICPKOLL, out Vector2 MDKFJJMAGIE, out Vector2 GCPAGCMHBJC, out Vector2 NIIGCJIMPPJ, out Vector2 FCMGNAGKNPB)
	{
		if (!FKCPMMCMICC.enabled)
		{
			MDKFJJMAGIE = new Vector2(0f, 0f);
			GCPAGCMHBJC = new Vector2(0f, 1f);
			NIIGCJIMPPJ = new Vector2(1f, 1f);
			FCMGNAGKNPB = new Vector2(1f, 0f);
			return;
		}
		float num = FKCOPCFIADP.startLifetime / (float)FKCPMMCMICC.cycleCount;
		float time = GDHHICPKOLL % num / num;
		int num2 = FKCPMMCMICC.numTilesY * FKCPMMCMICC.numTilesX;
		float num3 = OAPOKLPIFCH.Evaluate(time);
		float num4 = 0f;
		switch (FKCPMMCMICC.animation)
		{
		case ParticleSystemAnimationType.WholeSheet:
			num4 = Mathf.Clamp(Mathf.Floor(num3 * (float)num2), 0f, num2 - 1);
			break;
		case ParticleSystemAnimationType.SingleRow:
		{
			num4 = Mathf.Clamp(Mathf.Floor(num3 * (float)FKCPMMCMICC.numTilesX), 0f, FKCPMMCMICC.numTilesX - 1);
			int num5 = FKCPMMCMICC.rowIndex;
			if (FKCPMMCMICC.useRandomRow)
			{
				Random.InitState((int)FKCOPCFIADP.randomSeed);
				num5 = Random.Range(0, FKCPMMCMICC.numTilesY);
			}
			num4 += (float)(num5 * FKCPMMCMICC.numTilesX);
			break;
		}
		}
		int num6 = (int)num4 % FKCPMMCMICC.numTilesX;
		int num7 = (int)num4 / FKCPMMCMICC.numTilesX;
		float num8 = 1f / (float)FKCPMMCMICC.numTilesX;
		float num9 = 1f / (float)FKCPMMCMICC.numTilesY;
		num7 = FKCPMMCMICC.numTilesY - 1 - num7;
		float num10 = (float)num6 * num8;
		float num11 = (float)num7 * num9;
		float x = num10 + num8;
		float y = num11 + num9;
		MDKFJJMAGIE = new Vector2(num10, num11);
		GCPAGCMHBJC = new Vector2(num10, y);
		NIIGCJIMPPJ = new Vector2(x, y);
		FCMGNAGKNPB = new Vector2(x, num11);
	}

	private void FPLPBAOCOMP(ParticleSystem.Particle FKCOPCFIADP, VertexHelper IMKMEEMFBJP, ParticleSystem.MinMaxCurve OAPOKLPIFCH, ParticleSystem.MinMaxCurve PBFHNLLNEMJ, ParticleSystem.MinMaxCurve MKHBNGELBDL, ParticleSystem.MinMaxCurve MMBLCIGGEGG, bool DBDMGFOINMP, ParticleSystem.TextureSheetAnimationModule FKCPMMCMICC)
	{
		Vector3 vector = FKCOPCFIADP.position;
		Quaternion LLKOLAIIBDB = Quaternion.Euler(FKCOPCFIADP.rotation3D);
		if (DBDMGFOINMP)
		{
			vector = rectTransform.InverseTransformPoint(vector);
		}
		float num = FKCOPCFIADP.startLifetime - FKCOPCFIADP.remainingLifetime;
		float pFNBMBHILAP = num / FKCOPCFIADP.startLifetime;
		Vector3 KCMDPDAJBNO = FKCOPCFIADP.GetCurrentSize3D(LAKFEFBIOKC);
		if (m_RenderMode == AKGIPCOPONF.StreachedBillboard)
		{
			KCENLCLBBHJ(FKCOPCFIADP, pFNBMBHILAP, ref KCMDPDAJBNO, out LLKOLAIIBDB, PBFHNLLNEMJ, MKHBNGELBDL, MMBLCIGGEGG);
		}
		Vector3 vector2 = new Vector3((0f - KCMDPDAJBNO.x) * 0.5f, KCMDPDAJBNO.y * 0.5f);
		Vector3 vector3 = new Vector3(KCMDPDAJBNO.x * 0.5f, KCMDPDAJBNO.y * 0.5f);
		Vector3 vector4 = new Vector3(KCMDPDAJBNO.x * 0.5f, (0f - KCMDPDAJBNO.y) * 0.5f);
		Vector3 vector5 = new Vector3((0f - KCMDPDAJBNO.x) * 0.5f, (0f - KCMDPDAJBNO.y) * 0.5f);
		vector2 = LLKOLAIIBDB * vector2 + vector;
		vector3 = LLKOLAIIBDB * vector3 + vector;
		vector4 = LLKOLAIIBDB * vector4 + vector;
		vector5 = LLKOLAIIBDB * vector5 + vector;
		Color32 currentColor = FKCOPCFIADP.GetCurrentColor(LAKFEFBIOKC);
		int currentVertCount = IMKMEEMFBJP.currentVertCount;
		LNEPGJJFDLJ(FKCOPCFIADP, OAPOKLPIFCH, FKCPMMCMICC, num, out var MDKFJJMAGIE, out var GCPAGCMHBJC, out var NIIGCJIMPPJ, out var FCMGNAGKNPB);
		IMKMEEMFBJP.AddVert(vector5, currentColor, MDKFJJMAGIE);
		IMKMEEMFBJP.AddVert(vector2, currentColor, GCPAGCMHBJC);
		IMKMEEMFBJP.AddVert(vector3, currentColor, NIIGCJIMPPJ);
		IMKMEEMFBJP.AddVert(vector4, currentColor, FCMGNAGKNPB);
		IMKMEEMFBJP.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
		IMKMEEMFBJP.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
	}

	public override void SetMaterialDirty()
	{
		base.SetMaterialDirty();
		if (BDFBFGLEJKB != null)
		{
			BDFBFGLEJKB.sharedMaterial = m_Material;
		}
	}
}
