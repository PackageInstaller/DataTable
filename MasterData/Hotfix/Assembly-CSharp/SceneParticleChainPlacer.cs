using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[ExecuteAlways]
public class SceneParticleChainPlacer : MonoBehaviour
{
	public enum PHJNAHMJDOM
	{
		X,
		Y,
		Z
	}

	private const float FOAMGPNLHAE = 0.0001f;

	private const float CHAFPBHADKM = 9.999999E-09f;

	private const float IHLKPJPEJPL = 1E-08f;

	private const float GCINFOAEMNC = 0.0001f;

	[Tooltip("起点跟随的 Transform；不为空时起点从它读取（支持运行时跟随移动）")]
	[Header("端点")]
	public Transform startTransform;

	[Tooltip("链起点（世界坐标）；仅在未指定 startTransform 时使用")]
	[HideInInspector]
	public Vector3 startPoint;

	[HideInInspector]
	[Tooltip("链终点（世界坐标）；仅在未指定 endTransform 时使用")]
	public Vector3 endPoint;

	[Tooltip("终点跟随的 Transform；不为空时终点从它读取（支持运行时跟随移动）")]
	public Transform endTransform;

	[Tooltip("挂载要发射的粒子系统。警告：每个 SceneParticleChainPlacer 应独占一个 ParticleSystem，一个 Placer 可挂载多个 PS，但多个 Placer 共享同一个 PS 会导致相互清除和粒子错位。所有 PS 的长轴尺寸按第一个有效 Mesh 计算，其它轴请由美术分别配置对齐。PS 建议作为本节点的子物体且局部变换归零。")]
	[Header("粒子资源")]
	public ParticleSystem[] chainParticles = new ParticleSystem[0];

	[Tooltip("每世界单位生成的粒子数；例如 1 表示每个世界单位 1 颗")]
	[Min(0.01f)]
	[Header("排布")]
	public float particlesPerUnit = 1f;

	[Tooltip("相邻粒子的接缝量（世界单位）：正值重叠，0 刚好相接，负值留缝")]
	public float seamOffset = 0.05f;

	[Min(1f)]
	[Tooltip("单条链允许生成的最大粒子数")]
	public int maxParticleCount = 128;

	[Tooltip("粒子网格用于连接两端的长轴；组件会沿此轴拉伸整颗粒子")]
	public PHJNAHMJDOM longAxis;

	[Min(0f)]
	[Tooltip("总播放次数：0 表示无限循环，1 表示仅播放一次，N 表示播放 N 次后停止")]
	[Header("播放")]
	public int loopCount;

	[Tooltip("发射周期（秒），不应大于粒子生命周期以保证链连续")]
	public float emitPeriod = 1f;

	private readonly List<ParticleSystem.EmitParams> BACPCPBHBGL = new List<ParticleSystem.EmitParams>();

	private ParticleSystem.Particle[] BOBHILKAOEM = new ParticleSystem.Particle[0];

	private float IGGJIGCDGHA;

	private int LNEHOEJFEFA;

	private Vector3 BINDICOPDAP;

	private Vector3 NPEEKDFAILG;

	private float JNHOAEGJMHN = 1f;

	private float OFOCFCPMMGG = 0.5f;

	private float JPILLNHBBEN = 1f;

	private readonly HashSet<ParticleSystem> LPIHCCPIECE = new HashSet<ParticleSystem>();

	private void ECHAFIPCBAJ()
	{
		BACPCPBHBGL.Clear();
		if (chainParticles == null || chainParticles.Length == 0)
		{
			return;
		}
		DICAAEPAKBN();
		Vector3 vector = KDFEHMIENEO();
		Vector3 vector2 = CCCFNNCLCBA() - vector;
		float magnitude = vector2.magnitude;
		if (!(magnitude <= 0.0001f))
		{
			Vector3 vector3 = vector2 / magnitude;
			Vector3 iNKPGHNGGJL = NPBKCLMKOOL();
			Quaternion lLKOLAIIBDB = NNDNFCFEKBJ(vector3, iNKPGHNGGJL);
			int num = Mathf.Clamp(Mathf.FloorToInt(magnitude * particlesPerUnit + 0.5f), 1, maxParticleCount);
			float num2;
			float num3;
			if (num == 1)
			{
				num2 = magnitude;
				num3 = 0f;
			}
			else
			{
				float min = (0f - magnitude + 0.0001f) / (float)(num - 1);
				float max = magnitude - 0.0001f;
				float num4 = Mathf.Clamp(seamOffset, min, max);
				num2 = (magnitude + (float)(num - 1) * num4) / (float)num;
				num3 = num2 - num4;
			}
			JPILLNHBBEN = num2 / JNHOAEGJMHN;
			for (int i = 0; i < num; i++)
			{
				float num5 = (float)i * num3 + OFOCFCPMMGG * num2;
				Vector3 oPADFCOKLIM = vector + vector3 * num5;
				BMANNFMKIIC(oPADFCOKLIM, lLKOLAIIBDB);
			}
		}
	}

	public void GGAEIHANBAG()
	{
		if (BACPCPBHBGL.Count == 0)
		{
			ECHAFIPCBAJ();
		}
		if (BACPCPBHBGL.Count > 0)
		{
			EDONKCAEGDF();
		}
	}

	private void EDONKCAEGDF()
	{
		if (BACPCPBHBGL.Count == 0 || chainParticles == null)
		{
			return;
		}
		for (int i = 0; i < chainParticles.Length; i++)
		{
			if (!(chainParticles[i] == null))
			{
				HINLHKIMCAO(chainParticles[i]);
			}
		}
	}

	private void AJMIAPPLBAD(ref Vector3 IMBDBDFDNLH, float POJHNNDPAJI)
	{
		switch (longAxis)
		{
		case PHJNAHMJDOM.X:
			IMBDBDFDNLH.x = POJHNNDPAJI;
			break;
		case PHJNAHMJDOM.Y:
			IMBDBDFDNLH.y = POJHNNDPAJI;
			break;
		default:
			IMBDBDFDNLH.z = POJHNNDPAJI;
			break;
		}
	}

	private bool BHGJBFIIKHB(Vector3 DNFJBNENLLO, Vector3 OPDOKAEPFLN)
	{
		if (!((DNFJBNENLLO - BINDICOPDAP).sqrMagnitude > 9.999999E-09f))
		{
			return (OPDOKAEPFLN - NPEEKDFAILG).sqrMagnitude > 9.999999E-09f;
		}
		return true;
	}

	private void BMANNFMKIIC(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
	{
		BACPCPBHBGL.Add(new ParticleSystem.EmitParams
		{
			position = OPADFCOKLIM,
			rotation3D = LLKOLAIIBDB.eulerAngles
		});
	}

	private void NDJJDOCEIKA(ParticleSystem.MainModule DAKLEAABHML, float JGHOBMMIONE)
	{
		switch (longAxis)
		{
		case PHJNAHMJDOM.X:
			DAKLEAABHML.startSizeX = JGHOBMMIONE;
			break;
		case PHJNAHMJDOM.Y:
			DAKLEAABHML.startSizeY = JGHOBMMIONE;
			break;
		default:
			DAKLEAABHML.startSizeZ = JGHOBMMIONE;
			break;
		}
	}

	public void OFCHJEBIIKP()
	{
		enabled = false;
	}

	private bool MCGNHLFPMNB()
	{
		if (chainParticles == null || chainParticles.Length == 0)
		{
			if (Application.isPlaying)
			{
				Debug.LogError("[" + gameObject.name + "] ParticleChainPlacer: chainParticles 为空", this);
			}
			return false;
		}
		OBJFLHENJOF();
		return true;
	}

	private float IMMHABCMKEK()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xB1*/;
	}

	private void OnEnable()
	{
		MCGNHLFPMNB();
		ECHAFIPCBAJ();
		BINDICOPDAP = KDFEHMIENEO();
		NPEEKDFAILG = CCCFNNCLCBA();
		IGGJIGCDGHA = emitPeriod;
		LNEHOEJFEFA = 0;
		if (BACPCPBHBGL.Count > 0)
		{
			EDONKCAEGDF();
			LNEHOEJFEFA = 1;
		}
	}

	public void PADJHECFOCO()
	{
		enabled = true;
	}

	private float AGHJKENBAOA(Vector3 IMBDBDFDNLH)
	{
		return longAxis switch
		{
			PHJNAHMJDOM.X => IMBDBDFDNLH.x, 
			PHJNAHMJDOM.Y => IMBDBDFDNLH.y, 
			_ => IMBDBDFDNLH.z, 
		};
	}

	private bool NJJFBNCPLJI()
	{
		if (BACPCPBHBGL.Count == 0 || chainParticles == null)
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < chainParticles.Length; i++)
		{
			ParticleSystem particleSystem = chainParticles[i];
			if (!(particleSystem == null) && particleSystem.particleCount != 0)
			{
				int particleCount = particleSystem.particleCount;
				if (BOBHILKAOEM.Length < particleCount)
				{
					BOBHILKAOEM = new ParticleSystem.Particle[particleCount];
				}
				particleCount = particleSystem.GetParticles(BOBHILKAOEM);
				for (int j = 0; j < particleCount; j++)
				{
					ParticleSystem.EmitParams emitParams = BACPCPBHBGL.get_Item(j % BACPCPBHBGL.Count);
					BOBHILKAOEM[j].position = emitParams.position;
					BOBHILKAOEM[j].rotation3D = emitParams.rotation3D;
					Vector3 IMBDBDFDNLH = BOBHILKAOEM[j].startSize3D;
					AJMIAPPLBAD(ref IMBDBDFDNLH, JPILLNHBBEN);
					BOBHILKAOEM[j].startSize3D = IMBDBDFDNLH;
				}
				particleSystem.SetParticles(BOBHILKAOEM, particleCount);
				result = true;
			}
		}
		return result;
	}

	private Vector3 NPBKCLMKOOL()
	{
		return longAxis switch
		{
			PHJNAHMJDOM.X => Vector3.right, 
			PHJNAHMJDOM.Y => Vector3.up, 
			_ => Vector3.forward, 
		};
	}

	public void JMBFLGFDHDE(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB)
	{
		if (startTransform != null)
		{
			startTransform.position = CONEILLICCH;
		}
		else
		{
			startPoint = CONEILLICCH;
		}
		if (endTransform != null)
		{
			endTransform.position = JCECOLIPJCB;
		}
		else
		{
			endPoint = JCECOLIPJCB;
		}
		OOBMAFNFHCM();
	}

	private void OnDisable()
	{
		CCCDFDPEGKE();
	}

	private void JNMEIDEGPIO()
	{
		int count = BACPCPBHBGL.Count;
		ECHAFIPCBAJ();
		if (Application.isPlaying)
		{
			if (count == BACPCPBHBGL.Count && NJJFBNCPLJI())
			{
				return;
			}
			CCCDFDPEGKE();
		}
		IGGJIGCDGHA = 0f;
	}

	private void Update()
	{
		Vector3 vector = KDFEHMIENEO();
		Vector3 vector2 = CCCFNNCLCBA();
		if (BHGJBFIIKHB(vector, vector2))
		{
			BINDICOPDAP = vector;
			NPEEKDFAILG = vector2;
			JNMEIDEGPIO();
		}
		if (BACPCPBHBGL.Count == 0 || (loopCount > 0 && LNEHOEJFEFA >= loopCount))
		{
			return;
		}
		IGGJIGCDGHA -= IMMHABCMKEK();
		if (IGGJIGCDGHA <= 0f)
		{
			IGGJIGCDGHA = emitPeriod;
			if (!Application.isPlaying)
			{
				CCCDFDPEGKE();
			}
			EDONKCAEGDF();
			LNEHOEJFEFA++;
		}
	}

	public void OOBMAFNFHCM()
	{
		int count = BACPCPBHBGL.Count;
		ECHAFIPCBAJ();
		BINDICOPDAP = KDFEHMIENEO();
		NPEEKDFAILG = CCCFNNCLCBA();
		if (!Application.isPlaying || count != BACPCPBHBGL.Count || !NJJFBNCPLJI())
		{
			if (Application.isPlaying)
			{
				CCCDFDPEGKE();
			}
			IGGJIGCDGHA = 0f;
		}
	}

	private Vector3 CCCFNNCLCBA()
	{
		if (!(endTransform != null))
		{
			return endPoint;
		}
		return endTransform.position;
	}

	private ParticleSystem NMFPADAEGMG()
	{
		if (chainParticles == null)
		{
			return null;
		}
		for (int i = 0; i < chainParticles.Length; i++)
		{
			ParticleSystem particleSystem = chainParticles[i];
			if (particleSystem == null)
			{
				continue;
			}
			ParticleSystemRenderer component = particleSystem.GetComponent<ParticleSystemRenderer>();
			if (!(component == null) && component.renderMode == ParticleSystemRenderMode.Mesh && !(component.mesh == null))
			{
				Bounds bounds = component.mesh.bounds;
				if (!(AGHJKENBAOA(bounds.max) - AGHJKENBAOA(bounds.min) <= 0.0001f))
				{
					return particleSystem;
				}
			}
		}
		return null;
	}

	private void OnDrawGizmos()
	{
		if (BACPCPBHBGL.Count != 0)
		{
			float num = Mathf.Clamp(0.06f / Mathf.Max(particlesPerUnit, 0.01f), 0.025f, 0.12f);
			Vector3 vector = NPBKCLMKOOL();
			for (int i = 0; i < BACPCPBHBGL.Count; i++)
			{
				Vector3 position = BACPCPBHBGL.get_Item(i).position;
				Vector3 vector2 = Quaternion.Euler(BACPCPBHBGL.get_Item(i).rotation3D) * vector;
				float num2 = JNHOAEGJMHN * JPILLNHBBEN;
				Gizmos.color = new Color(1f, 0.72f, 0.12f, 0.85f);
				Vector3 vector3 = position - vector2 * (OFOCFCPMMGG * num2);
				Vector3 to = position + vector2 * ((1f - OFOCFCPMMGG) * num2);
				Gizmos.DrawLine(vector3, to);
				Gizmos.color = new Color(0.15f, 0.85f, 1f, 0.95f);
				Gizmos.DrawWireSphere(position, num * 0.5f);
			}
			Vector3 center = KDFEHMIENEO();
			Vector3 center2 = CCCFNNCLCBA();
			Gizmos.color = new Color(0.2f, 1f, 0.65f, 1f);
			Gizmos.DrawWireSphere(center, num * 1.2f);
			Gizmos.color = new Color(1f, 0.35f, 0.2f, 1f);
			Gizmos.DrawWireSphere(center2, num * 1.2f);
		}
	}

	private void CCCDFDPEGKE()
	{
		if (chainParticles == null)
		{
			return;
		}
		for (int i = 0; i < chainParticles.Length; i++)
		{
			if (chainParticles[i] != null)
			{
				chainParticles[i].Clear();
			}
		}
	}

	private void DICAAEPAKBN()
	{
		JNHOAEGJMHN = 1f;
		OFOCFCPMMGG = 0.5f;
		ParticleSystem particleSystem = NMFPADAEGMG();
		if (!(particleSystem == null))
		{
			Bounds bounds = particleSystem.GetComponent<ParticleSystemRenderer>().mesh.bounds;
			float num = AGHJKENBAOA(bounds.min);
			OFOCFCPMMGG = (0f - num) / (JNHOAEGJMHN = AGHJKENBAOA(bounds.max) - num);
		}
	}

	private void OnValidate()
	{
		MCGNHLFPMNB();
		particlesPerUnit = Mathf.Max(particlesPerUnit, 0.01f);
		maxParticleCount = Mathf.Max(maxParticleCount, 1);
		emitPeriod = Mathf.Max(emitPeriod, 0.0001f);
		if (isActiveAndEnabled && chainParticles != null && Application.isPlaying)
		{
			OOBMAFNFHCM();
		}
	}

	private void OBJFLHENJOF()
	{
		if (chainParticles == null)
		{
			return;
		}
		LPIHCCPIECE.Clear();
		ParticleSystem[] array = chainParticles;
		foreach (ParticleSystem particleSystem in array)
		{
			if (!(particleSystem == null) && !LPIHCCPIECE.Add(particleSystem))
			{
				Debug.LogWarning("[" + gameObject.name + "] ParticleChainPlacer: chainParticles 数组内存在对 " + particleSystem.name + " 的重复引用。", this);
			}
		}
	}

	private Quaternion NNDNFCFEKBJ(Vector3 KJHBGFCCFCE, Vector3 INKPGHNGGJL)
	{
		Quaternion quaternion = Quaternion.FromToRotation(INKPGHNGGJL, KJHBGFCCFCE);
		Vector3 vector = Vector3.up;
		if (Mathf.Abs(Vector3.Dot(KJHBGFCCFCE, vector)) > 0.9999f)
		{
			vector = Vector3.right;
		}
		Vector3 vector2 = ((longAxis == PHJNAHMJDOM.X) ? Vector3.up : Vector3.right);
		Vector3 vector3 = quaternion * vector2;
		Vector3 normalized = Vector3.ProjectOnPlane(vector, KJHBGFCCFCE).normalized;
		Vector3 normalized2 = Vector3.ProjectOnPlane(vector3, KJHBGFCCFCE).normalized;
		if (normalized.sqrMagnitude <= 1E-08f || normalized2.sqrMagnitude <= 1E-08f)
		{
			return quaternion;
		}
		return Quaternion.AngleAxis(Vector3.SignedAngle(normalized2, normalized, KJHBGFCCFCE), KJHBGFCCFCE) * quaternion;
	}

	private void HINLHKIMCAO(ParticleSystem ELLLMPMEFNP)
	{
		if (!ELLLMPMEFNP.isPlaying)
		{
			ELLLMPMEFNP.Play();
		}
		ParticleSystem.MainModule main = ELLLMPMEFNP.main;
		bool startSize3D = main.startSize3D;
		ParticleSystem.MinMaxCurve startSizeX = main.startSizeX;
		ParticleSystem.MinMaxCurve startSizeY = main.startSizeY;
		ParticleSystem.MinMaxCurve startSizeZ = main.startSizeZ;
		ParticleSystem.MinMaxCurve startSize = main.startSize;
		main.startSize3D = true;
		if (!startSize3D)
		{
			main.startSizeX = startSize;
			main.startSizeY = startSize;
			main.startSizeZ = startSize;
		}
		NDJJDOCEIKA(main, JPILLNHBBEN);
		for (int i = 0; i < BACPCPBHBGL.Count; i++)
		{
			ELLLMPMEFNP.Emit(BACPCPBHBGL.get_Item(i), 1);
		}
		if (startSize3D)
		{
			main.startSizeX = startSizeX;
			main.startSizeY = startSizeY;
			main.startSizeZ = startSizeZ;
		}
		else
		{
			main.startSize = startSize;
			main.startSize3D = false;
		}
	}

	private Vector3 KDFEHMIENEO()
	{
		if (!(startTransform != null))
		{
			return startPoint;
		}
		return startTransform.position;
	}
}
