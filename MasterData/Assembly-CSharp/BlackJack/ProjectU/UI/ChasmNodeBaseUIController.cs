using System;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ChasmNodeBaseUIController : MonoBehaviour
{
	public ConfigDataChasmNodeInfo m_nodeConfig;

	public ENChasmNodeType m_nodeType { get; protected set; }

	public int m_nodeIndex { get; protected set; }

	public event Action<ENChasmNodeType, ConfigDataChasmNodeInfo> EventOnBtnClick;

	public virtual void Init(ENChasmNodeType _1, int _1, Action<ENChasmNodeType, ConfigDataChasmNodeInfo> _1 = null)
	{
		m_nodeType = _1;
		m_nodeIndex = _1;
		m_nodeConfig = ChasmUIUtil.GetNodeConfig(_1, _1);
		EventOnBtnClick = _1;
		Button component = transform.GetComponent<Button>();
		if (null != component)
		{
			component.onClick.AddListener(OnBtnClick);
		}
	}

	public virtual void UpdateNode()
	{
	}

	protected void OnBtnClick()
	{
		if (EventOnBtnClick != null)
		{
			EventOnBtnClick(m_nodeType, m_nodeConfig);
		}
	}
}
