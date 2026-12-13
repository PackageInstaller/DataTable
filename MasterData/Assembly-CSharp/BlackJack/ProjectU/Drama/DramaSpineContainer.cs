using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaSpineContainer : MonoBehaviour
{
	public int DramaSpineId;

	private SpineActor m_spineActor;

	public SpineActor SpineActor
	{
		get
		{
			if (!m_spineActor)
			{
				RefreshData();
			}
			return m_spineActor;
		}
	}

	private void Awake()
	{
		Singleton<DramaSpineManager>.Instance.AddContainer(this);
	}

	private void OnDestroy()
	{
		Singleton<DramaSpineManager>.Instance.RemoveContainer(this);
	}

	public void RefreshData()
	{
		if (transform.childCount == 0)
		{
			return;
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			SpineActor component = transform.GetChild(i).GetComponent<SpineActor>();
			if ((bool)component)
			{
				m_spineActor = component;
				return;
			}
		}
		Debug.LogError("找不到spineActor组件");
	}
}
