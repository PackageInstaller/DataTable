using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

namespace UnityEngine.AI;

[HelpURL("https://github.com/Unity-Technologies/NavMeshComponents#documentation-draft")]
[AddComponentMenu("Navigation/NavMeshSurface", 30)]
[DefaultExecutionOrder(-102)]
[ExecuteAlways]
public class NavMeshSurface : MonoBehaviour
{
	public static Action<List<NavMeshBuildSource>> SourcePostProcess;

	[SerializeField]
	private int m_AgentTypeID;

	[SerializeField]
	private BEBKEJEFDPL m_CollectObjects;

	[SerializeField]
	private Vector3 m_Size = new Vector3(10f, 10f, 10f);

	[SerializeField]
	private Vector3 m_Center = new Vector3(0f, 2f, 0f);

	[SerializeField]
	private LayerMask m_LayerMask = -1;

	[SerializeField]
	private NavMeshCollectGeometry m_UseGeometry;

	[SerializeField]
	private int m_DefaultArea;

	[SerializeField]
	private bool m_IgnoreNavMeshAgent = true;

	[SerializeField]
	private bool m_IgnoreNavMeshObstacle = true;

	[SerializeField]
	private bool m_OverrideTileSize;

	[SerializeField]
	private int m_TileSize = 256;

	[SerializeField]
	private bool m_OverrideVoxelSize;

	[SerializeField]
	private float m_VoxelSize;

	[SerializeField]
	private bool m_OverrideAgentSettings;

	[SerializeField]
	private float m_AgentRadius = 0.5f;

	[SerializeField]
	private float m_AgentHeight = 2f;

	[SerializeField]
	private float m_AgentClimb = 0.4f;

	[SerializeField]
	private float m_AgentSlope = 45f;

	[SerializeField]
	private bool m_BuildHeightMesh;

	[FormerlySerializedAs("m_BakedNavMeshData")]
	[SerializeField]
	private NavMeshData m_NavMeshData;

	private NavMeshDataInstance OHENKEEFCPH;

	private Vector3 NIAKMLFMAPG = Vector3.zero;

	private Quaternion DMJGCODNJGF = Quaternion.identity;

	private static readonly List<NavMeshSurface> EMLFIGKEGAP = new List<NavMeshSurface>();

	public int JBMKPLJNBDA
	{
		get
		{
			return m_AgentTypeID;
		}
		set
		{
			m_AgentTypeID = value;
		}
	}

	public BEBKEJEFDPL HKFFBAGGKLP
	{
		get
		{
			return m_CollectObjects;
		}
		set
		{
			m_CollectObjects = value;
		}
	}

	public Vector3 MICLJJNHJEA
	{
		get
		{
			return m_Size;
		}
		set
		{
			m_Size = value;
		}
	}

	public Vector3 OEKBDIEELED
	{
		get
		{
			return m_Center;
		}
		set
		{
			m_Center = value;
		}
	}

	public LayerMask BJEEFAMCJLI
	{
		get
		{
			return m_LayerMask;
		}
		set
		{
			m_LayerMask = value;
		}
	}

	public NavMeshCollectGeometry DDKIHLNGBGA
	{
		get
		{
			return m_UseGeometry;
		}
		set
		{
			m_UseGeometry = value;
		}
	}

	public int CJJMFGAFDOH
	{
		get
		{
			return m_DefaultArea;
		}
		set
		{
			m_DefaultArea = value;
		}
	}

	public bool IHHDACBBOHF
	{
		get
		{
			return m_IgnoreNavMeshAgent;
		}
		set
		{
			m_IgnoreNavMeshAgent = value;
		}
	}

	public bool ABJIPAOJLDD
	{
		get
		{
			return m_IgnoreNavMeshObstacle;
		}
		set
		{
			m_IgnoreNavMeshObstacle = value;
		}
	}

	public bool PJIAGGAHPCF
	{
		get
		{
			return m_OverrideTileSize;
		}
		set
		{
			m_OverrideTileSize = value;
		}
	}

	public int BEELJIAEJDH
	{
		get
		{
			return m_TileSize;
		}
		set
		{
			m_TileSize = value;
		}
	}

	public bool NCNDPIKPFDB
	{
		get
		{
			return m_OverrideVoxelSize;
		}
		set
		{
			m_OverrideVoxelSize = value;
		}
	}

	public float HDBCABHPAEI
	{
		get
		{
			return m_VoxelSize;
		}
		set
		{
			m_VoxelSize = value;
		}
	}

	public bool GPBGBOLPFBM
	{
		get
		{
			return m_OverrideAgentSettings;
		}
		set
		{
			m_OverrideAgentSettings = value;
		}
	}

	public float NAGNPNOMGGA
	{
		get
		{
			return m_AgentRadius;
		}
		set
		{
			m_AgentRadius = value;
		}
	}

	public float LAAPEOILLMP
	{
		get
		{
			return m_AgentHeight;
		}
		set
		{
			m_AgentHeight = value;
		}
	}

	public float NCPCIDPBMPN
	{
		get
		{
			return m_AgentClimb;
		}
		set
		{
			m_AgentClimb = value;
		}
	}

	public float OMCEGPELHAG
	{
		get
		{
			return m_AgentSlope;
		}
		set
		{
			m_AgentSlope = value;
		}
	}

	public bool HGEEJKHAKKO
	{
		get
		{
			return m_BuildHeightMesh;
		}
		set
		{
			m_BuildHeightMesh = value;
		}
	}

	public NavMeshData AGOMJJPIGOP
	{
		get
		{
			return m_NavMeshData;
		}
		set
		{
			m_NavMeshData = value;
		}
	}

	public static List<NavMeshSurface> HNAOKEEMHHB => EMLFIGKEGAP;

	public NavMeshBuildSettings NKODOAGFFPL()
	{
		NavMeshBuildSettings settingsByID = NavMesh.GetSettingsByID(m_AgentTypeID);
		if (settingsByID.agentTypeID == -1)
		{
			Debug.LogWarning("No build settings for agent type ID " + JBMKPLJNBDA, this);
			settingsByID.agentTypeID = m_AgentTypeID;
		}
		if (PJIAGGAHPCF)
		{
			settingsByID.overrideTileSize = true;
			settingsByID.tileSize = BEELJIAEJDH;
		}
		if (NCNDPIKPFDB)
		{
			settingsByID.overrideVoxelSize = true;
			settingsByID.voxelSize = HDBCABHPAEI;
		}
		if (GPBGBOLPFBM)
		{
			settingsByID.agentRadius = NAGNPNOMGGA;
			settingsByID.agentHeight = LAAPEOILLMP;
			settingsByID.agentClimb = NCPCIDPBMPN;
			settingsByID.agentSlope = OMCEGPELHAG;
		}
		return settingsByID;
	}

	private static void HFCADOBBCKO()
	{
		for (int i = 0; i < EMLFIGKEGAP.Count; i++)
		{
			EMLFIGKEGAP.get_Item(i).BNCDHAEODDE();
		}
	}

	public void LOFLHAEAMNI()
	{
		List<NavMeshBuildSource> list = IOGFPEBGALC();
		Bounds localBounds = new Bounds(m_Center, GILFOBPFLDA(m_Size));
		if (m_CollectObjects == BEBKEJEFDPL.All || m_CollectObjects == BEBKEJEFDPL.Children)
		{
			localBounds = GBPCJEJFGCO(list);
		}
		NavMeshData navMeshData = NavMeshBuilder.BuildNavMeshData(NKODOAGFFPL(), list, localBounds, transform.position, transform.rotation);
		if (navMeshData != null)
		{
			navMeshData.name = gameObject.name;
			DAOJPPHNMNE();
			m_NavMeshData = navMeshData;
			if (isActiveAndEnabled)
			{
				AKHINCPIMIJ();
			}
		}
	}

	private bool ILAKFEJGGNK()
	{
		if (NIAKMLFMAPG != transform.position)
		{
			return true;
		}
		if (DMJGCODNJGF != transform.rotation)
		{
			return true;
		}
		return false;
	}

	private static Bounds DFPGHDCJFIL(Matrix4x4 DJJEAPHOLIM, Bounds DFADCJIPDON)
	{
		Vector3 vector = GILFOBPFLDA(DJJEAPHOLIM.MultiplyVector(Vector3.right));
		Vector3 vector2 = GILFOBPFLDA(DJJEAPHOLIM.MultiplyVector(Vector3.up));
		Vector3 vector3 = GILFOBPFLDA(DJJEAPHOLIM.MultiplyVector(Vector3.forward));
		Vector3 center = DJJEAPHOLIM.MultiplyPoint(DFADCJIPDON.center);
		Vector3 size = vector * DFADCJIPDON.size.x + vector2 * DFADCJIPDON.size.y + vector3 * DFADCJIPDON.size.z;
		return new Bounds(center, size);
	}

	private Bounds GBPCJEJFGCO(List<NavMeshBuildSource> NAIJCLKMPEF)
	{
		Matrix4x4 inverse = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one).inverse;
		Bounds result = default;
		foreach (NavMeshBuildSource item in NAIJCLKMPEF)
		{
			switch (item.shape)
			{
			case NavMeshBuildSourceShape.Mesh:
			{
				Mesh mesh = item.sourceObject as Mesh;
				result.Encapsulate(DFPGHDCJFIL(inverse * item.transform, mesh.bounds));
				break;
			}
			case NavMeshBuildSourceShape.Terrain:
			{
				TerrainData terrainData = item.sourceObject as TerrainData;
				result.Encapsulate(DFPGHDCJFIL(inverse * item.transform, new Bounds(0.5f * terrainData.size, terrainData.size)));
				break;
			}
			case NavMeshBuildSourceShape.Box:
			case NavMeshBuildSourceShape.Sphere:
			case NavMeshBuildSourceShape.Capsule:
			case NavMeshBuildSourceShape.ModifierBox:
				result.Encapsulate(DFPGHDCJFIL(inverse * item.transform, new Bounds(Vector3.zero, item.size)));
				break;
			}
		}
		result.Expand(0.1f);
		return result;
	}

	private static void HBADCEFODGB(NavMeshSurface AEBNHOBAMIG)
	{
		if (EMLFIGKEGAP.Count == 0)
		{
			NavMesh.onPreUpdate = (NavMesh.OnNavMeshPreUpdate)Delegate.Combine(NavMesh.onPreUpdate, new NavMesh.OnNavMeshPreUpdate(HFCADOBBCKO));
		}
		if (!EMLFIGKEGAP.Contains(AEBNHOBAMIG))
		{
			EMLFIGKEGAP.Add(AEBNHOBAMIG);
		}
	}

	private void OnEnable()
	{
		HBADCEFODGB(this);
		AKHINCPIMIJ();
	}

	public void DAOJPPHNMNE()
	{
		OHENKEEFCPH.Remove();
		OHENKEEFCPH = default;
	}

	public void DIIJLBHLPGC(ref List<NavMeshBuildSource> NAIJCLKMPEF)
	{
		List<NavMeshModifierVolume> list;
		if (m_CollectObjects == BEBKEJEFDPL.Children)
		{
			list = new List<NavMeshModifierVolume>(GetComponentsInChildren<NavMeshModifierVolume>());
			list.RemoveAll((NavMeshModifierVolume x) =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0005: Stack underflow*/ <= (int)((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0007: Unknown opcode: 0xC7*/;
			});
		}
		else
		{
			list = NavMeshModifierVolume.DAAFEOHBNFN;
		}
		foreach (NavMeshModifierVolume item2 in list)
		{
			if (((int)m_LayerMask & (1 << item2.gameObject.layer)) != 0 && item2.NEBIFPIDDIM(m_AgentTypeID))
			{
				Vector3 pos = item2.transform.TransformPoint(item2.OEKBDIEELED);
				Vector3 lossyScale = item2.transform.lossyScale;
				Vector3 size = new Vector3(item2.MICLJJNHJEA.x * Mathf.Abs(lossyScale.x), item2.MICLJJNHJEA.y * Mathf.Abs(lossyScale.y), item2.MICLJJNHJEA.z * Mathf.Abs(lossyScale.z));
				NavMeshBuildSource item = new NavMeshBuildSource
				{
					shape = NavMeshBuildSourceShape.ModifierBox,
					transform = Matrix4x4.TRS(pos, item2.transform.rotation, Vector3.one),
					size = size,
					area = item2.FHPEIBHNCNJ
				};
				NAIJCLKMPEF.Add(item);
			}
		}
	}

	private static Vector3 GILFOBPFLDA(Vector3 NECKPKCEBJM)
	{
		return new Vector3(Mathf.Abs(NECKPKCEBJM.x), Mathf.Abs(NECKPKCEBJM.y), Mathf.Abs(NECKPKCEBJM.z));
	}

	public AsyncOperation CKAOJPBOECF(NavMeshData DMLAAAJAFLL)
	{
		List<NavMeshBuildSource> list = IOGFPEBGALC();
		Bounds localBounds = new Bounds(m_Center, GILFOBPFLDA(m_Size));
		if (m_CollectObjects == BEBKEJEFDPL.All || m_CollectObjects == BEBKEJEFDPL.Children)
		{
			localBounds = GBPCJEJFGCO(list);
		}
		return NavMeshBuilder.UpdateNavMeshDataAsync(DMLAAAJAFLL, NKODOAGFFPL(), list, localBounds);
	}

	private List<NavMeshBuildSource> IOGFPEBGALC()
	{
		List<NavMeshBuildSource> NAIJCLKMPEF = new List<NavMeshBuildSource>();
		List<NavMeshBuildMarkup> list = new List<NavMeshBuildMarkup>();
		List<NavMeshModifier> list2;
		if (m_CollectObjects == BEBKEJEFDPL.Children)
		{
			list2 = new List<NavMeshModifier>(GetComponentsInChildren<NavMeshModifier>());
			list2.RemoveAll((NavMeshModifier x) =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0005: Stack underflow*/ <= (int)((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0007: Unknown opcode: 0xC7*/;
			});
		}
		else
		{
			list2 = NavMeshModifier.DAAFEOHBNFN;
		}
		foreach (NavMeshModifier item in list2)
		{
			if (((int)m_LayerMask & (1 << item.gameObject.layer)) != 0 && item.NEBIFPIDDIM(m_AgentTypeID))
			{
				list.Add(new NavMeshBuildMarkup
				{
					root = item.transform,
					overrideArea = item.LBECBPHEFIM,
					area = item.FHPEIBHNCNJ,
					ignoreFromBuild = item.FLEEJMGMJIG
				});
			}
		}
		if (m_CollectObjects == BEBKEJEFDPL.All)
		{
			NavMeshBuilder.CollectSources(null, m_LayerMask, m_UseGeometry, m_DefaultArea, list, NAIJCLKMPEF);
		}
		else if (m_CollectObjects == BEBKEJEFDPL.Children)
		{
			NavMeshBuilder.CollectSources(transform, m_LayerMask, m_UseGeometry, m_DefaultArea, list, NAIJCLKMPEF);
		}
		else if (m_CollectObjects == BEBKEJEFDPL.Volume)
		{
			NavMeshBuilder.CollectSources(DFPGHDCJFIL(Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one), new Bounds(m_Center, m_Size)), m_LayerMask, m_UseGeometry, m_DefaultArea, list, NAIJCLKMPEF);
		}
		if (m_IgnoreNavMeshAgent)
		{
			NAIJCLKMPEF.RemoveAll((NavMeshBuildSource x) => x.component != null && x.component.gameObject.GetComponent<NavMeshAgent>() != null);
		}
		if (m_IgnoreNavMeshObstacle)
		{
			NAIJCLKMPEF.RemoveAll((NavMeshBuildSource x) => x.component != null && x.component.gameObject.GetComponent<NavMeshObstacle>() != null);
		}
		DIIJLBHLPGC(ref NAIJCLKMPEF);
		if (SourcePostProcess != null)
		{
			SourcePostProcess(NAIJCLKMPEF);
		}
		return NAIJCLKMPEF;
	}

	public void AKHINCPIMIJ()
	{
		if (!OHENKEEFCPH.valid)
		{
			if (m_NavMeshData != null)
			{
				OHENKEEFCPH = NavMesh.AddNavMeshData(m_NavMeshData, transform.position, transform.rotation);
				OHENKEEFCPH.owner = this;
			}
			NIAKMLFMAPG = transform.position;
			DMJGCODNJGF = transform.rotation;
		}
	}

	private static void GNCHLMIOCBK(NavMeshSurface AEBNHOBAMIG)
	{
		EMLFIGKEGAP.Remove(AEBNHOBAMIG);
		if (EMLFIGKEGAP.Count == 0)
		{
			NavMesh.onPreUpdate = (NavMesh.OnNavMeshPreUpdate)Delegate.Remove(NavMesh.onPreUpdate, new NavMesh.OnNavMeshPreUpdate(HFCADOBBCKO));
		}
	}

	private void BNCDHAEODDE()
	{
		if (ILAKFEJGGNK())
		{
			DAOJPPHNMNE();
			AKHINCPIMIJ();
		}
	}

	private void OnDisable()
	{
		DAOJPPHNMNE();
		GNCHLMIOCBK(this);
	}
}
