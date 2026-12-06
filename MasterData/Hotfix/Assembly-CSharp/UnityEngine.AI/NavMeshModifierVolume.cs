using System.Collections.Generic;

namespace UnityEngine.AI;

[ExecuteInEditMode]
[AddComponentMenu("Navigation/NavMeshModifierVolume", 31)]
[HelpURL("https://github.com/Unity-Technologies/NavMeshComponents#documentation-draft")]
public class NavMeshModifierVolume : MonoBehaviour
{
	[SerializeField]
	private Vector3 m_Size = new Vector3(4f, 3f, 4f);

	[SerializeField]
	private Vector3 m_Center = new Vector3(0f, 1f, 0f);

	[SerializeField]
	private int m_Area;

	[SerializeField]
	private List<int> m_AffectedAgents = new List<int>(new int[1] { -1 });

	private static readonly List<NavMeshModifierVolume> KPJMCFGOANO = new List<NavMeshModifierVolume>();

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

	public static List<NavMeshModifierVolume> DAAFEOHBNFN => KPJMCFGOANO;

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

	private void OnDisable()
	{
		KPJMCFGOANO.Remove(this);
	}

	private void OnEnable()
	{
		if (!KPJMCFGOANO.Contains(this))
		{
			KPJMCFGOANO.Add(this);
		}
	}
}
