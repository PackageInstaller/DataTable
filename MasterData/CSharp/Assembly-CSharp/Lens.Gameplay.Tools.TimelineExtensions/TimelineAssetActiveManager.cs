using System.Collections.Generic;
using System.Text;
using Lens.Framework.Extension;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools.TimelineExtensions;

[ExecuteAlways]
[RequireComponent(typeof(PlayableDirector))]
public class TimelineAssetActiveManager : MonoBehaviour, ITImelineRetarget, ITImelineRetarget<MonoBehaviour>
{
	private bool m_initialzied;

	private HashSet<SyncAssetActive> m_children = new HashSet<SyncAssetActive>();

	private Dictionary<GameObject, int> m_activeReference = new Dictionary<GameObject, int>();

	private HashSet<GameObject> m_activeShots = new HashSet<GameObject>();

	private static readonly HashSet<SyncAssetActive> s_tempChildrenCache = new HashSet<SyncAssetActive>();

	public bool IsTimelineMainCharacter
	{
		get
		{
			foreach (SyncAssetActive child in m_children)
			{
				int count = child.syncAssetList.Count;
				for (int i = 0; i < count; i++)
				{
					if (!(child.syncAssetList.get_Item(i) == null) && StoryRuntimeHelper.CheckIsMainPlayer(child.syncAssetList.get_Item(i).transform))
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	public GameObject GetCharacterRoot()
	{
		foreach (SyncAssetActive child in m_children)
		{
			int count = child.syncAssetList.Count;
			for (int i = 0; i < count; i++)
			{
				if (!(child.syncAssetList.get_Item(i) == null) && StoryRuntimeHelper.CheckIsMainPlayer(child.syncAssetList.get_Item(i).transform))
				{
					return child.syncAssetList.get_Item(i);
				}
			}
		}
		return null;
	}

	public void ReTarget(GameObject newTarget)
	{
		bool flag = false;
		foreach (SyncAssetActive child in m_children)
		{
			int count = child.syncAssetList.Count;
			for (int i = 0; i < count; i++)
			{
				if (!(child.syncAssetList.get_Item(i) == null) && StoryRuntimeHelper.CheckIsMainPlayer(child.syncAssetList.get_Item(i).transform))
				{
					child.syncAssetList.set_Item(i, newTarget);
					flag = true;
				}
			}
		}
		newTarget.SetActive(value: false);
		if (flag)
		{
			RefreshActiveReference();
		}
	}

	public bool ReTarget(GameObject oldTarget, GameObject newTarget)
	{
		if (oldTarget == null || newTarget == null)
		{
			return false;
		}
		bool flag = false;
		foreach (SyncAssetActive child in m_children)
		{
			int count = child.syncAssetList.Count;
			for (int i = 0; i < count; i++)
			{
				if (!(child.syncAssetList.get_Item(i) != oldTarget))
				{
					child.syncAssetList.set_Item(i, newTarget);
					flag = true;
				}
			}
		}
		newTarget.SetActive(value: false);
		if (flag)
		{
			RefreshActiveReference(oldTarget);
		}
		return flag;
	}

	private void OnEnable()
	{
		Initialize();
	}

	private void OnDisable()
	{
		m_initialzied = false;
	}

	private void AddChild(SyncAssetActive child)
	{
		if ((bool)child)
		{
			m_children.Add(child);
			child.manager = this;
		}
	}

	private void RemoveChild(SyncAssetActive child)
	{
		if ((bool)child)
		{
			m_children.Remove(child);
			child.manager = null;
		}
	}

	private int GetActiveCount(GameObject go)
	{
		if (m_activeReference.ContainsKey(go))
		{
			return m_activeReference.get_Item(go);
		}
		return 0;
	}

	private void IncreaseActiveCount(GameObject go)
	{
		if (m_activeReference.ContainsKey(go))
		{
			m_activeReference.get_Item(go)++;
		}
		else
		{
			m_activeReference.Add(go, 1);
		}
	}

	private void DecreaseActiveCount(GameObject go)
	{
		if (m_activeReference.ContainsKey(go))
		{
			m_activeReference.get_Item(go)--;
			if (m_activeReference.get_Item(go) <= 0)
			{
				m_activeReference.Remove(go);
			}
		}
	}

	public void Initialize()
	{
		if (m_initialzied)
		{
			return;
		}
		m_children.Clear();
		m_activeReference.Clear();
		m_activeShots.Clear();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if ((bool)child.GetComponent<PlayableDirector>())
			{
				SyncAssetActive orAddComponent = child.gameObject.GetOrAddComponent<SyncAssetActive>();
				AddChild(orAddComponent);
			}
		}
		s_tempChildrenCache.Clear();
		foreach (SyncAssetActive child2 in m_children)
		{
			if (child2.EnabledMark)
			{
				s_tempChildrenCache.Add(child2);
				continue;
			}
			List<GameObject> syncAssetList = child2.syncAssetList;
			if (syncAssetList == null)
			{
				continue;
			}
			foreach (GameObject item in syncAssetList)
			{
				if (!(item == null))
				{
					SetActiveIfNeeded(item, isActive: false);
				}
			}
		}
		foreach (SyncAssetActive item2 in s_tempChildrenCache)
		{
			OnChildActiveChange(item2, force: true);
		}
		s_tempChildrenCache.Clear();
		m_initialzied = true;
	}

	public void Uninitialize()
	{
		if (!m_initialzied)
		{
			return;
		}
		foreach (SyncAssetActive child in m_children)
		{
			if ((bool)child)
			{
				child.manager = null;
			}
		}
		m_children.Clear();
		m_activeReference.Clear();
		m_activeShots.Clear();
		m_initialzied = false;
	}

	public void OnChildActiveChange(SyncAssetActive child, bool force = false)
	{
		if ((!force && !m_initialzied) || child == null)
		{
			return;
		}
		List<GameObject> syncAssetList = child.syncAssetList;
		if (syncAssetList == null)
		{
			return;
		}
		bool enabledMark = child.EnabledMark;
		foreach (GameObject item in syncAssetList)
		{
			if (!(item == null))
			{
				if (enabledMark)
				{
					IncreaseActiveCount(item);
				}
				else
				{
					DecreaseActiveCount(item);
				}
				SetActiveIfNeeded(item, GetActiveCount(item) > 0);
			}
		}
	}

	private void RefreshActiveReference(GameObject extraInactiveTarget = null)
	{
		List<GameObject> list = new List<GameObject>(m_activeReference.Keys);
		m_activeReference.Clear();
		foreach (SyncAssetActive child in m_children)
		{
			if (child == null || !child.EnabledMark)
			{
				continue;
			}
			List<GameObject> syncAssetList = child.syncAssetList;
			if (syncAssetList == null)
			{
				continue;
			}
			foreach (GameObject item in syncAssetList)
			{
				if (!(item == null))
				{
					IncreaseActiveCount(item);
				}
			}
		}
		foreach (GameObject item2 in list)
		{
			if (!(item2 == null))
			{
				SetActiveIfNeeded(item2, GetActiveCount(item2) > 0);
			}
		}
		if (extraInactiveTarget != null && GetActiveCount(extraInactiveTarget) <= 0)
		{
			SetActiveIfNeeded(extraInactiveTarget, isActive: false);
		}
		foreach (GameObject item3 in new List<GameObject>(m_activeReference.Keys))
		{
			SetActiveIfNeeded(item3, isActive: true);
		}
	}

	private static void SetActiveIfNeeded(GameObject go, bool isActive)
	{
		if ((bool)go && go.activeSelf != isActive)
		{
			go.SetActive(isActive);
		}
	}

	[ContextMenu("Print Ref Info")]
	private void Debug_PrintRefInfo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Active Reference Info:");
		foreach (KeyValuePair<GameObject, int> item in m_activeReference)
		{
			stringBuilder.AppendLine($"{item.Key.name}: {item.Value}");
		}
		Debug.Log(stringBuilder.ToString());
	}

	public void AutoCollection()
	{
	}

	public void RefreshActiveState(GameObject target)
	{
		if (m_initialzied && (bool)target)
		{
			RefreshActiveReference(target);
		}
	}
}
