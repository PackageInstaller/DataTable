using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
[RequireComponent(typeof(Collider))]
public class InteractiveWaterSurfacePetals : MonoBehaviour
{
	private struct PLPGLBKBCHL
	{
		public Vector3 OEKBDIEELED;

		public float BKAHDCCPEHL;
	}

	private struct BCKMNCGLOII
	{
		public Vector3 CABJFKNLFHD;

		public Vector3 CDICCPJGEOA;
	}

	[Header("粒子总数")]
	public int m_ParticleCount = 100;

	[Space(10f)]
	[Header("波纹扩散速度")]
	public float m_RippleSpeed = 2.5f;

	[Header("波纹强度")]
	public float m_RippleStrength = 0.05f;

	[Header("波纹径向推力(水平推力与垂直高度的比例)")]
	public float m_RippleHorizontalRatio = 2f;

	[Header("波纹宽度")]
	public float m_RippleWidth = 0.3f;

	[Header("波纹存活时间(秒)")]
	public float m_RippleLifetime = 2f;

	[Header("同时存在的最大波纹数")]
	public int m_MaxRipples = 8;

	[Space(10f)]
	[Header("碰撞触发层")]
	public LayerMask m_LayerMask = 8192;

	[Header("两次波纹最小间隔(秒)")]
	public float m_MinEmitInterval = 0.15f;

	[Header("目标静止判定（小于此距离视为未移动）")]
	public float m_TriggerMoveEpsilon = 0.01f;

	[Header("目标平滑吸附阈值")]
	public float m_TargetSnapEpsilon = 0.005f;

	[Header("Stay 丢失后的失效延迟(秒)")]
	public float m_TargetLostDelay = 0.15f;

	[Space(10f)]
	[Header("推开半径")]
	public float m_CharPushRadius = 1.5f;

	[Header("推开力度")]
	public float m_CharPushStrength = 0.8f;

	[Space(10f)]
	[Header("花瓣回归速度（越大越快回到原位）")]
	public float m_ReturnSpeed = 4f;

	[Header("最大水平漂移距离")]
	public float m_MaxDriftDistance = 0.35f;

	[Header("漂移静止阈值（低于此值会强制归零，防止残余微抖）")]
	public float m_DriftSleepThreshold = 0.0001f;

	[Space(10f)]
	[Header("基础微动振幅（建议 0.005 以下，过大易产生抖动）")]
	public float m_BaseWaveAmplitude = 0.008f;

	[Header("基础微动频率（越大波形越密）")]
	public float m_BaseWaveFrequency = 1f;

	[Header("基础微动相位速度")]
	public float m_BaseWaveSpeedX = 0.8f;

	public float m_BaseWaveSpeedZ = 0.96f;

	[Header("基础微动是否在原位采样（推荐开启，避免漂移反馈造成抖动）")]
	public bool m_SampleBaseWaveAtRest = true;

	private ParticleSystem OLEJDJPILLD;

	private ParticleSystem.MainModule ALCFLENACEN;

	private Collider ALGHKBGKLIB;

	private BCKMNCGLOII[] CGAGJDIHPJG;

	private ParticleSystem.Particle[] ALEHIPJKEPL;

	private readonly List<PLPGLBKBCHL> DNDJMHCMMCA = new List<PLPGLBKBCHL>();

	private Transform GIPCHBLHKMM;

	private Vector3 KCNBBGNDNMM;

	private Vector3 BIIFFCBILNC;

	private Vector3 FOGJNCEBMNJ;

	private bool PAGDFDNPMEJ;

	private bool JICDLBDODPE;

	private bool JLBFPNIOMLH;

	private bool PGMDICMOAEL;

	private bool MDFMGEFDPDB;

	private int PIKLHJNJEHB;

	private float PBIJNJLJEBI = -999f;

	private float AKLGIKAMGAH = -999f;

	private const float CNDBAPMIJCG = 1E-06f;

	private const float GEIEGNFGIPB = 0.01f;

	private const float CCPPIBJGOEP = 0.05f;

	private const float LCJFJDNLMMH = 20f;

	private const float CPEOBNGLIKB = 0.0001f;

	private bool AEKALDANJHK(Collider FAGMGGJEEDO)
	{
		return ((1 << FAGMGGJEEDO.gameObject.layer) & (int)m_LayerMask) != 0;
	}

	private void Update()
	{
		if (MDFMGEFDPDB && Time.frameCount > PIKLHJNJEHB)
		{
			MDFMGEFDPDB = false;
			EDGGEBDMFKJ();
		}
		if (PGMDICMOAEL)
		{
			DJGGKKCBLLE();
			OJAPKIGICPM();
			CJHIBCHGLBH();
			NPKNOAFCCMD();
			if (!AMHJOPMOHCN())
			{
				PGMDICMOAEL = false;
			}
		}
	}

	private bool OFPFFDAHGOP()
	{
		if (CGAGJDIHPJG == null)
		{
			return false;
		}
		float num = m_DriftSleepThreshold * m_DriftSleepThreshold;
		for (int i = 0; i < CGAGJDIHPJG.Length; i++)
		{
			Vector3 cDICCPJGEOA = CGAGJDIHPJG[i].CDICCPJGEOA;
			if (cDICCPJGEOA.x * cDICCPJGEOA.x + cDICCPJGEOA.z * cDICCPJGEOA.z > num)
			{
				return true;
			}
		}
		return false;
	}

	private void EDGGEBDMFKJ()
	{
		ALEHIPJKEPL = new ParticleSystem.Particle[m_ParticleCount];
		CGAGJDIHPJG = new BCKMNCGLOII[m_ParticleCount];
		OLEJDJPILLD.Clear();
		OLEJDJPILLD.Play();
		OLEJDJPILLD.Simulate(0f, withChildren: false, restart: true);
		ParticleSystem.EmissionModule emission = OLEJDJPILLD.emission;
		emission.enabled = true;
		OLEJDJPILLD.Emit(m_ParticleCount);
		emission.enabled = false;
		int particles = OLEJDJPILLD.GetParticles(ALEHIPJKEPL);
		int num = Mathf.Min(m_ParticleCount, particles);
		for (int i = 0; i < m_ParticleCount; i++)
		{
			Vector3 vector = ((i >= num) ? transform.position : ALEHIPJKEPL[i].position);
			vector.y += Random.Range(-0.015f, 0.015f);
			ALEHIPJKEPL[i].position = vector;
			ALEHIPJKEPL[i].startLifetime = float.MaxValue;
			ALEHIPJKEPL[i].remainingLifetime = float.MaxValue;
			ALEHIPJKEPL[i].velocity = Vector3.zero;
			ALEHIPJKEPL[i].angularVelocity = 0f;
			CGAGJDIHPJG[i] = new BCKMNCGLOII
			{
				CABJFKNLFHD = vector,
				CDICCPJGEOA = Vector3.zero
			};
		}
		OLEJDJPILLD.SetParticles(ALEHIPJKEPL, m_ParticleCount);
		OLEJDJPILLD.Play();
	}

	private void DJGGKKCBLLE()
	{
		float time = Time.time;
		for (int num = DNDJMHCMMCA.Count - 1; num >= 0; num--)
		{
			if (time - DNDJMHCMMCA.get_Item(num).BKAHDCCPEHL > m_RippleLifetime)
			{
				DNDJMHCMMCA.RemoveAt(num);
			}
		}
	}

	private void KOLGJBJEHHL()
	{
		GIPCHBLHKMM = null;
		KCNBBGNDNMM = Vector3.zero;
		BIIFFCBILNC = Vector3.zero;
		FOGJNCEBMNJ = Vector3.zero;
		PAGDFDNPMEJ = false;
		JICDLBDODPE = false;
		JLBFPNIOMLH = false;
		PBIJNJLJEBI = -999f;
		AKLGIKAMGAH = -999f;
	}

	private void MFGBBJCNGBN()
	{
		if (ALEHIPJKEPL != null && CGAGJDIHPJG != null && !(OLEJDJPILLD == null))
		{
			int particles = OLEJDJPILLD.GetParticles(ALEHIPJKEPL);
			int num = Mathf.Min(m_ParticleCount, particles);
			for (int i = 0; i < num; i++)
			{
				ALEHIPJKEPL[i].position = CGAGJDIHPJG[i].CABJFKNLFHD;
				CGAGJDIHPJG[i].CDICCPJGEOA = Vector3.zero;
			}
			OLEJDJPILLD.SetParticles(ALEHIPJKEPL, particles);
		}
	}

	private void OnTriggerStay(Collider FAGMGGJEEDO)
	{
		if (!AEKALDANJHK(FAGMGGJEEDO))
		{
			return;
		}
		Transform transform = (GIPCHBLHKMM = MDIFEKIFFIK(FAGMGGJEEDO));
		PBIJNJLJEBI = Time.time;
		PGMDICMOAEL = true;
		Vector3 position = transform.position;
		if (!PAGDFDNPMEJ)
		{
			KCNBBGNDNMM = position;
			BIIFFCBILNC = position;
			FOGJNCEBMNJ = position;
			PAGDFDNPMEJ = true;
			JICDLBDODPE = true;
			JLBFPNIOMLH = true;
		}
		else
		{
			Vector3 vector = position - KCNBBGNDNMM;
			vector.y = 0f;
			if (vector.sqrMagnitude >= m_TriggerMoveEpsilon * m_TriggerMoveEpsilon)
			{
				KCNBBGNDNMM = position;
			}
		}
	}

	private void NPKNOAFCCMD()
	{
		int particles = OLEJDJPILLD.GetParticles(ALEHIPJKEPL);
		if (particles <= 0)
		{
			return;
		}
		int num = Mathf.Min(m_ParticleCount, particles);
		float num2 = Mathf.Min(Time.deltaTime, 0.05f);
		float t = 1f - Mathf.Exp((0f - m_ReturnSpeed) * num2);
		float time = Time.time;
		bool flag = JLBFPNIOMLH || DNDJMHCMMCA.Count > 0;
		float num3 = m_DriftSleepThreshold * m_DriftSleepThreshold;
		float num4 = m_CharPushRadius * m_CharPushRadius;
		float num5 = m_MaxDriftDistance * m_MaxDriftDistance;
		for (int i = 0; i < num; i++)
		{
			BCKMNCGLOII bCKMNCGLOII = CGAGJDIHPJG[i];
			Vector3 position = ALEHIPJKEPL[i].position;
			Vector3 mJKKFAGFKPA = (m_SampleBaseWaveAtRest ? bCKMNCGLOII.CABJFKNLFHD : position);
			float num6 = HMKNHLPDLHF(mJKKFAGFKPA, time);
			EEBGNGNABLD(position, bCKMNCGLOII.CABJFKNLFHD, time, out var KLCPEBDGJAM, out var OIAODKAJCGJ);
			position.y = bCKMNCGLOII.CABJFKNLFHD.y + num6 + KLCPEBDGJAM;
			float num7 = bCKMNCGLOII.CDICCPJGEOA.x * bCKMNCGLOII.CDICCPJGEOA.x + bCKMNCGLOII.CDICCPJGEOA.z * bCKMNCGLOII.CDICCPJGEOA.z;
			if (num7 > num3)
			{
				bCKMNCGLOII.CDICCPJGEOA.x = Mathf.Lerp(bCKMNCGLOII.CDICCPJGEOA.x, 0f, t);
				bCKMNCGLOII.CDICCPJGEOA.z = Mathf.Lerp(bCKMNCGLOII.CDICCPJGEOA.z, 0f, t);
			}
			else if (!flag)
			{
				bCKMNCGLOII.CDICCPJGEOA = Vector3.zero;
			}
			bCKMNCGLOII.CDICCPJGEOA.x += OIAODKAJCGJ.x * num2;
			bCKMNCGLOII.CDICCPJGEOA.z += OIAODKAJCGJ.z * num2;
			if (JLBFPNIOMLH)
			{
				float num8 = bCKMNCGLOII.CABJFKNLFHD.x + bCKMNCGLOII.CDICCPJGEOA.x;
				float num9 = bCKMNCGLOII.CABJFKNLFHD.z + bCKMNCGLOII.CDICCPJGEOA.z;
				float num10 = num8 - BIIFFCBILNC.x;
				float num11 = num9 - BIIFFCBILNC.z;
				float num12 = num10 * num10 + num11 * num11;
				if (num12 < num4 && num12 > 1E-06f)
				{
					float num13 = Mathf.Sqrt(num12);
					float num14 = 1f - num13 / m_CharPushRadius;
					num14 = num14 * num14 * (3f - 2f * num14);
					float num15 = num14 * m_CharPushStrength * num2;
					bCKMNCGLOII.CDICCPJGEOA.x += num10 / num13 * num15;
					bCKMNCGLOII.CDICCPJGEOA.z += num11 / num13 * num15;
				}
			}
			num7 = bCKMNCGLOII.CDICCPJGEOA.x * bCKMNCGLOII.CDICCPJGEOA.x + bCKMNCGLOII.CDICCPJGEOA.z * bCKMNCGLOII.CDICCPJGEOA.z;
			if (num7 > num5)
			{
				float num16 = m_MaxDriftDistance / Mathf.Sqrt(num7);
				bCKMNCGLOII.CDICCPJGEOA.x *= num16;
				bCKMNCGLOII.CDICCPJGEOA.z *= num16;
			}
			position.x = bCKMNCGLOII.CABJFKNLFHD.x + bCKMNCGLOII.CDICCPJGEOA.x;
			position.z = bCKMNCGLOII.CABJFKNLFHD.z + bCKMNCGLOII.CDICCPJGEOA.z;
			ALEHIPJKEPL[i].position = position;
			CGAGJDIHPJG[i] = bCKMNCGLOII;
		}
		OLEJDJPILLD.SetParticles(ALEHIPJKEPL, particles);
	}

	private bool BJJLDOEHCPI()
	{
		if (PAGDFDNPMEJ && GIPCHBLHKMM != null)
		{
			return Time.time - PBIJNJLJEBI <= m_TargetLostDelay;
		}
		return false;
	}

	private float HMKNHLPDLHF(Vector3 MJKKFAGFKPA, float GIANBBJADPH)
	{
		float baseWaveFrequency = m_BaseWaveFrequency;
		return 0f + Mathf.Sin(MJKKFAGFKPA.x * 0.5f * baseWaveFrequency + GIANBBJADPH * m_BaseWaveSpeedX) * m_BaseWaveAmplitude + Mathf.Cos(MJKKFAGFKPA.z * 0.35f * baseWaveFrequency + GIANBBJADPH * m_BaseWaveSpeedZ) * m_BaseWaveAmplitude * 0.5f;
	}

	private void MDGNDNOPPHD()
	{
		ALCFLENACEN.maxParticles = m_ParticleCount;
		ALCFLENACEN.simulationSpace = ParticleSystemSimulationSpace.World;
		ALCFLENACEN.startLifetime = float.MaxValue;
		ParticleSystem.EmissionModule emission = OLEJDJPILLD.emission;
		emission.enabled = false;
	}

	private void OJAPKIGICPM()
	{
		if (!BJJLDOEHCPI())
		{
			JLBFPNIOMLH = false;
			PAGDFDNPMEJ = false;
			JICDLBDODPE = false;
			GIPCHBLHKMM = null;
			return;
		}
		JLBFPNIOMLH = true;
		Vector3 position = GIPCHBLHKMM.position;
		Vector3 vector = position - KCNBBGNDNMM;
		vector.y = 0f;
		if (vector.sqrMagnitude >= m_TriggerMoveEpsilon * m_TriggerMoveEpsilon)
		{
			KCNBBGNDNMM = position;
		}
		Vector3 vector2 = KCNBBGNDNMM - BIIFFCBILNC;
		vector2.y = 0f;
		if (vector2.sqrMagnitude >= m_TargetSnapEpsilon * m_TargetSnapEpsilon)
		{
			float t = 1f - Mathf.Exp(-20f * Time.deltaTime);
			BIIFFCBILNC = Vector3.Lerp(BIIFFCBILNC, KCNBBGNDNMM, t);
		}
		else
		{
			BIIFFCBILNC = KCNBBGNDNMM;
		}
	}

	private void OnDisable()
	{
		DNDJMHCMMCA.Clear();
		MFGBBJCNGBN();
		KOLGJBJEHHL();
	}

	private void ODLLLAPNDOO()
	{
		ALGHKBGKLIB.isTrigger = true;
	}

	private void EEBGNGNABLD(Vector3 NKBCMODBAJG, Vector3 NHLFMLHCNNH, float GIANBBJADPH, out float KLCPEBDGJAM, out Vector3 OIAODKAJCGJ)
	{
		KLCPEBDGJAM = 0f;
		OIAODKAJCGJ = Vector3.zero;
		int count = DNDJMHCMMCA.Count;
		if (count == 0)
		{
			return;
		}
		float num = 1f / Mathf.Max(m_RippleWidth, 0.0001f);
		for (int i = 0; i < count; i++)
		{
			PLPGLBKBCHL pLPGLBKBCHL = DNDJMHCMMCA.get_Item(i);
			float num2 = GIANBBJADPH - pLPGLBKBCHL.BKAHDCCPEHL;
			if (!(num2 <= 0f))
			{
				float num3 = num2 * m_RippleSpeed;
				float num4 = Mathf.Clamp01(num2 / m_RippleLifetime);
				float num5 = 1f - num4 * num4 * num4;
				float num6 = NKBCMODBAJG.x - pLPGLBKBCHL.OEKBDIEELED.x;
				float num7 = NKBCMODBAJG.z - pLPGLBKBCHL.OEKBDIEELED.z;
				float num8 = Mathf.Sqrt(num6 * num6 + num7 * num7);
				float num9 = Mathf.Clamp01(1f - Mathf.Abs(num8 - num3) * num) * num5 * m_RippleStrength;
				KLCPEBDGJAM += num9;
				float num10 = NHLFMLHCNNH.x - pLPGLBKBCHL.OEKBDIEELED.x;
				float num11 = NHLFMLHCNNH.z - pLPGLBKBCHL.OEKBDIEELED.z;
				float num12 = Mathf.Sqrt(num10 * num10 + num11 * num11);
				if (num12 > 0.01f)
				{
					float num13 = Mathf.Clamp01(1f - Mathf.Abs(num12 - num3) * num) * num5 * m_RippleStrength * m_RippleHorizontalRatio;
					OIAODKAJCGJ.x += num10 / num12 * num13;
					OIAODKAJCGJ.z += num11 / num12 * num13;
				}
			}
		}
	}

	private void Awake()
	{
		OLEJDJPILLD = GetComponent<ParticleSystem>();
		ALCFLENACEN = OLEJDJPILLD.main;
		ALGHKBGKLIB = GetComponent<Collider>();
	}

	private void CJHIBCHGLBH()
	{
		if (!BJJLDOEHCPI())
		{
			return;
		}
		Vector3 position = GIPCHBLHKMM.position;
		position.y = 0f;
		if (!JICDLBDODPE)
		{
			FOGJNCEBMNJ = position;
			JICDLBDODPE = true;
			return;
		}
		Vector3 vector = position - FOGJNCEBMNJ;
		vector.y = 0f;
		if (!(vector.sqrMagnitude < m_TriggerMoveEpsilon * m_TriggerMoveEpsilon) && !(Time.time - AKLGIKAMGAH < m_MinEmitInterval))
		{
			HLOLALHBHNE(GIPCHBLHKMM.position);
			AKLGIKAMGAH = Time.time;
			FOGJNCEBMNJ = position;
		}
	}

	private Transform MDIFEKIFFIK(Collider FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO.attachedRigidbody != null)
		{
			return FAGMGGJEEDO.attachedRigidbody.transform;
		}
		return FAGMGGJEEDO.transform.root;
	}

	private void HLOLALHBHNE(Vector3 MJKKFAGFKPA)
	{
		while (DNDJMHCMMCA.Count >= m_MaxRipples)
		{
			DNDJMHCMMCA.RemoveAt(0);
		}
		DNDJMHCMMCA.Add(new PLPGLBKBCHL
		{
			OEKBDIEELED = MJKKFAGFKPA,
			BKAHDCCPEHL = Time.time
		});
	}

	private void OnEnable()
	{
		MDGNDNOPPHD();
		ODLLLAPNDOO();
		MDFMGEFDPDB = true;
		PIKLHJNJEHB = Time.frameCount;
		KOLGJBJEHHL();
		PGMDICMOAEL = false;
	}

	private bool AMHJOPMOHCN()
	{
		if (BJJLDOEHCPI())
		{
			return true;
		}
		if (DNDJMHCMMCA.Count > 0)
		{
			return true;
		}
		return OFPFFDAHGOP();
	}
}
