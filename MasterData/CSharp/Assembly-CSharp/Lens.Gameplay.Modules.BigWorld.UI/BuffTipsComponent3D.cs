using Azur.Gameplay.Table;
using Lens.Framework.Tools.RuntimeInspectorNamespace;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class BuffTipsComponent3D : CommonBarComponent3D
{
	private enum TipsType
	{
		Gain = 1,
		Reducebene
	}

	public GameObject gainGo;

	public GameObject reducebeneGo;

	private AliveData m_data;

	private int m_monitorId = -1;

	private int m_gainCount;

	private int m_reducebeneCount;

	public override void Init(IHeadInfoComponent parent)
	{
		base.Init(parent);
		AliveEntity aliveEntity = m_aliveEntity.entity as AliveEntity;
		m_data = aliveEntity.data;
		m_gainCount = 0;
		m_reducebeneCount = 0;
		gainGo.SetActive(value: false);
		reducebeneGo.SetActive(value: false);
		if (m_data.elementProperty.existElements != null)
		{
			foreach (BaseElement existElement in m_data.elementProperty.existElements)
			{
				TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(existElement.elementConfigId);
				if (!(data == null))
				{
					if (data.type == 1)
					{
						m_gainCount++;
					}
					else if (data.type == 2)
					{
						m_reducebeneCount++;
					}
				}
			}
		}
		m_monitorId = ElementMonitorManager.RegisterCheck(m_data.entityId, OnElementCheck, OnElementAdded, OnElementRemoved);
		Refresh();
	}

	private bool OnElementCheck(ElementSnapshot snapshot)
	{
		TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(snapshot.elementId);
		if (data != null)
		{
			if (data.type != 1)
			{
				return data.type == 2;
			}
			return true;
		}
		return false;
	}

	private void OnElementAdded(ElementSnapshot snapshot)
	{
		TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(snapshot.elementId);
		if (!(data == null))
		{
			if (data.type == 1)
			{
				m_gainCount++;
			}
			else if (data.type == 2)
			{
				m_reducebeneCount++;
			}
			Refresh();
		}
	}

	private void OnElementRemoved(ElementSnapshot snapshot)
	{
		TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(snapshot.elementId);
		if (!(data == null))
		{
			if (data.type == 1)
			{
				m_gainCount--;
			}
			else if (data.type == 2)
			{
				m_reducebeneCount--;
			}
			Refresh();
		}
	}

	private void Refresh()
	{
		if (!gainGo.IsNull() && !reducebeneGo.IsNull())
		{
			if (gainGo.activeSelf != m_gainCount > 0)
			{
				gainGo.SetActive(m_gainCount > 0);
			}
			if (reducebeneGo.activeSelf != m_reducebeneCount > 0)
			{
				reducebeneGo.SetActive(m_reducebeneCount > 0);
			}
		}
	}

	public override void Release()
	{
		if (m_data != null && m_monitorId >= 0)
		{
			ElementMonitorManager.UnRegisterCheck(m_data.entityId, m_monitorId);
			m_monitorId = -1;
		}
		m_gainCount = 0;
		m_reducebeneCount = 0;
		m_data = null;
		base.Release();
	}
}
