using System.Collections.Generic;

namespace UnityEngine.AI;

[AddComponentMenu("Navigation/NavMeshModifier", 32)]
[HelpURL("https://github.com/Unity-Technologies/NavMeshComponents#documentation-draft")]
[ExecuteInEditMode]
public class NavMeshModifier : MonoBehaviour
{
	[SerializeField]
	private bool m_OverrideArea;

	[SerializeField]
	private int m_Area;

	[SerializeField]
	private bool m_IgnoreFromBuild;

	[SerializeField]
	private List<int> m_AffectedAgents = new List<int>(new int[1] { -1 });

	private static readonly List<NavMeshModifier> KPJMCFGOANO = new List<NavMeshModifier>();

	public bool LBECBPHEFIM
	{
		get
		{
			return m_OverrideArea;
		}
		set
		{
			m_OverrideArea = value;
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
		}
	}

	public bool FLEEJMGMJIG
	{
		get
		{
			return m_IgnoreFromBuild;
		}
		set
		{
			m_IgnoreFromBuild = value;
		}
	}

	public static List<NavMeshModifier> DAAFEOHBNFN => KPJMCFGOANO;

	private void OnEnable()
	{
		if (!KPJMCFGOANO.Contains(this))
		{
			KPJMCFGOANO.Add(this);
		}
	}

	private void OnDisable()
	{
		KPJMCFGOANO.Remove(this);
	}

	public bool NEBIFPIDDIM(int JBMKPLJNBDA)
	{
		if (m_AffectedAgents.Count == 0)
		{
			return false;
		}
		if (m_AffectedAgents.get_Item(0) == -1)
		{
			return true;
		}
		return m_AffectedAgents.IndexOf(JBMKPLJNBDA) != -1;
	}
}
