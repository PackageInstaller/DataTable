using System;
using DG.Tweening;
using Lens.Framework.UI.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using XLua;

namespace Lens.Framework.UI;

public class LCenterOnChild : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IUnbindable
{
	[Serializable]
	public class EventInt : UnityEvent2<int>
	{
	}

	public float scrollDuration = 0.2f;

	public Transform container;

	public RectTransform itemPrefab;

	private RectTransform[] m_nodeList;

	private int[] m_itemIndexs;

	private float m_stepDistance;

	private int m_currIndex;

	private Vector2 m_currDragPos;

	private bool m_dragging;

	[SerializeField]
	private EventInt m_onIndexChange = new EventInt();

	private int goNum = 2;

	public LuaTable luaTable;

	public EventInt onIndexChange
	{
		get
		{
			return m_onIndexChange;
		}
		set
		{
			m_onIndexChange = value;
		}
	}

	private bool checkValid()
	{
		if (itemPrefab != null)
		{
			return container != null;
		}
		return false;
	}

	private void Awake()
	{
		if (itemPrefab == null)
		{
			Debug.LogError("CenterOnChild NO ITEM");
			return;
		}
		if (container == null)
		{
			Debug.LogError("CenterOnChild NO CONTAINER");
			return;
		}
		m_stepDistance = itemPrefab.rect.width;
		m_nodeList = new RectTransform[2];
		for (int i = 0; i < 2; i++)
		{
			RectTransform component = AzurAssets.Instantiate(itemPrefab.gameObject, isAsync: false, container).Result.GetComponent<RectTransform>();
			component.localPosition = new Vector3(m_stepDistance * (float)i, 0f, 0f);
			m_nodeList[i] = component;
		}
		m_itemIndexs = new int[2] { -1, -1 };
		container.localPosition = Vector3.zero;
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		m_dragging = true;
		m_currDragPos = eventData.position;
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (checkValid() && m_dragging)
		{
			Vector2 vector = m_currDragPos - eventData.position;
			if ((double)vector.x > 0.5 * (double)m_stepDistance)
			{
				m_currDragPos = eventData.position;
				StepToNext();
				m_dragging = false;
			}
			else if ((double)vector.x < -0.5 * (double)m_stepDistance)
			{
				m_currDragPos = eventData.position;
				StepToNext(reverse: true);
				m_dragging = false;
			}
		}
	}

	public void StepToNext(bool reverse = false)
	{
		if (checkValid() && luaTable.Length > 1)
		{
			if (!reverse)
			{
				m_currIndex++;
			}
			else
			{
				m_currIndex--;
			}
			int length = luaTable.Length;
			int num;
			int num2;
			if (m_currIndex >= 0)
			{
				num = m_currIndex % goNum;
				num2 = m_currIndex % length;
			}
			else
			{
				num = (goNum + m_currIndex % goNum) % goNum;
				num2 = (length + m_currIndex % length) % length;
			}
			UnuseIndex(num);
			m_itemIndexs[num] = num2;
			OnUseIndex(num);
			m_nodeList[num].localPosition = new Vector3((float)m_currIndex * m_stepDistance, 0f, 0f);
			container.DOLocalMoveX((float)(-m_currIndex) * m_stepDistance, scrollDuration);
			onIndexChange.Invoke(num2);
		}
	}

	public void ReloadData()
	{
		if (checkValid())
		{
			for (int i = 0; i < 2; i++)
			{
				m_nodeList[i].localPosition = new Vector3(m_stepDistance * (float)i, 0f, 0f);
				UnuseIndex(i);
			}
			container.localPosition = Vector3.zero;
			m_itemIndexs[0] = 0;
			OnUseIndex(0);
			m_currIndex = 0;
			onIndexChange.Invoke(0);
		}
	}

	private void OnUseIndex(int index)
	{
		UIBinding component = m_nodeList[index].gameObject.GetComponent<UIBinding>();
		LuaTable luaTable = this.luaTable.Get<LuaFunction>("getItemClsByMapId").Func<LuaTable, int, LuaTable>(this.luaTable, m_itemIndexs[index] + 1);
		luaTable?.Get<LuaFunction>("toBind").Action(luaTable, component);
	}

	private void UnuseIndex(int index)
	{
		if (m_itemIndexs[index] >= 0)
		{
			UIBinding component = m_nodeList[index].gameObject.GetComponent<UIBinding>();
			component.RemoveAllBindings();
			LuaTable luaTable = this.luaTable.Get<LuaFunction>("getItemClsByMapId").Func<LuaTable, int, LuaTable>(this.luaTable, m_itemIndexs[index] + 1);
			luaTable?.Get<LuaFunction>("unBind").Action(luaTable, component);
		}
	}

	private void OnDestroy()
	{
		ClearBindings();
	}

	public void ClearBindings()
	{
		m_onIndexChange?.RemoveAllListeners();
		luaTable?.Dispose();
		luaTable = null;
	}
}
