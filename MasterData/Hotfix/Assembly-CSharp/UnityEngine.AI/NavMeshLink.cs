using System;
using System.Collections.Generic;

namespace UnityEngine.AI;

[HelpURL("https://github.com/Unity-Technologies/NavMeshComponents#documentation-draft")]
[AddComponentMenu("Navigation/NavMeshLink", 33)]
[DefaultExecutionOrder(-101)]
[ExecuteInEditMode]
public class NavMeshLink : MonoBehaviour
{
	[SerializeField]
	private int m_AgentTypeID;

	[SerializeField]
	private Vector3 m_StartPoint = new Vector3(0f, 0f, -2.5f);

	[SerializeField]
	private Vector3 m_EndPoint = new Vector3(0f, 0f, 2.5f);

	[SerializeField]
	private float m_Width;

	[SerializeField]
	private int m_CostModifier = -1;

	[SerializeField]
	private bool m_Bidirectional = true;

	[SerializeField]
	private bool m_AutoUpdatePosition;

	[SerializeField]
	private int m_Area;

	private NavMeshLinkInstance HDGJJLDCHFM;

	private Vector3 NIAKMLFMAPG = Vector3.zero;

	private Quaternion DMJGCODNJGF = Quaternion.identity;

	private static readonly List<NavMeshLink> OHHEMMFBMFG = new List<NavMeshLink>();

	public int JBMKPLJNBDA
	{
		get
		{
			return m_AgentTypeID;
		}
		set
		{
			m_AgentTypeID = value;
			KPONFOPDDAL();
		}
	}

	public Vector3 JNLDMJGCKEP
	{
		get
		{
			return m_StartPoint;
		}
		set
		{
			m_StartPoint = value;
			KPONFOPDDAL();
		}
	}

	public Vector3 EGOOMCHELHO
	{
		get
		{
			return m_EndPoint;
		}
		set
		{
			m_EndPoint = value;
			KPONFOPDDAL();
		}
	}

	public float FGCMPAFPBJP
	{
		get
		{
			return m_Width;
		}
		set
		{
			m_Width = value;
			KPONFOPDDAL();
		}
	}

	public int ANFACECIHNP
	{
		get
		{
			return m_CostModifier;
		}
		set
		{
			m_CostModifier = value;
			KPONFOPDDAL();
		}
	}

	public bool BMNKGJDAJAN
	{
		get
		{
			return m_Bidirectional;
		}
		set
		{
			m_Bidirectional = value;
			KPONFOPDDAL();
		}
	}

	public bool DEPMOMBNFMD
	{
		get
		{
			return m_AutoUpdatePosition;
		}
		set
		{
			LJBCFOBEHBE(value);
		}
	}

	public int FHPEIBHNCNJ
	{
		get
		{
			return m_Area;
		}
		set
		{
			m_Area = value;
			KPONFOPDDAL();
		}
	}

	private void OnEnable()
	{
		JAHBCNGJPJO();
		if (m_AutoUpdatePosition && HDGJJLDCHFM.valid)
		{
			IDFNJPKDKIL(this);
		}
	}

	public void KPONFOPDDAL()
	{
		HDGJJLDCHFM.Remove();
		JAHBCNGJPJO();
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

	private void HPLJGDBBCJP()
	{
		KPONFOPDDAL();
	}

	private void JAHBCNGJPJO()
	{
		HDGJJLDCHFM = NavMesh.AddLink(new NavMeshLinkData
		{
			startPosition = m_StartPoint,
			endPosition = m_EndPoint,
			width = m_Width,
			costModifier = m_CostModifier,
			bidirectional = m_Bidirectional,
			area = m_Area,
			agentTypeID = m_AgentTypeID
		}, transform.position, transform.rotation);
		if (HDGJJLDCHFM.valid)
		{
			HDGJJLDCHFM.owner = this;
		}
		NIAKMLFMAPG = transform.position;
		DMJGCODNJGF = transform.rotation;
	}

	private void LJBCFOBEHBE(bool IMBDBDFDNLH)
	{
		if (m_AutoUpdatePosition != IMBDBDFDNLH)
		{
			m_AutoUpdatePosition = IMBDBDFDNLH;
			if (IMBDBDFDNLH)
			{
				IDFNJPKDKIL(this);
			}
			else
			{
				AHCJEKFLFMI(this);
			}
		}
	}

	private static void IDFNJPKDKIL(NavMeshLink HDJGHIGNODI)
	{
		if (OHHEMMFBMFG.Count == 0)
		{
			NavMesh.onPreUpdate = (NavMesh.OnNavMeshPreUpdate)Delegate.Combine(NavMesh.onPreUpdate, new NavMesh.OnNavMeshPreUpdate(GLLFHNONEKB));
		}
		OHHEMMFBMFG.Add(HDJGHIGNODI);
	}

	private static void GLLFHNONEKB()
	{
		foreach (NavMeshLink item in OHHEMMFBMFG)
		{
			if (item.ILAKFEJGGNK())
			{
				item.KPONFOPDDAL();
			}
		}
	}

	private static void AHCJEKFLFMI(NavMeshLink HDJGHIGNODI)
	{
		OHHEMMFBMFG.Remove(HDJGHIGNODI);
		if (OHHEMMFBMFG.Count == 0)
		{
			NavMesh.onPreUpdate = (NavMesh.OnNavMeshPreUpdate)Delegate.Remove(NavMesh.onPreUpdate, new NavMesh.OnNavMeshPreUpdate(GLLFHNONEKB));
		}
	}

	private void OnDisable()
	{
		AHCJEKFLFMI(this);
		HDGJJLDCHFM.Remove();
	}
}
