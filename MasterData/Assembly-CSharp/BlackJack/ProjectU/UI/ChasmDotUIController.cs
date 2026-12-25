using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ChasmDotUIController : ChasmNodeBaseUIController
{
	public Image m_icon;

	public CommonUIStateController m_stateCtrl;

	public void Awake()
	{
		m_icon = transform.Find("Icon").GetComponent<Image>();
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
	}

	public override void UpdateNode()
	{
		IChasmNodeBase nodeInfo = ChasmUIUtil.GetNodeInfo((m_nodeConfig != null) ? m_nodeConfig.ID : 0);
		m_stateCtrl.SetToUIStateExtra((nodeInfo != null && nodeInfo._0024Uid()) ? "Get" : "Normal", p2: false, p3: false);
		if (nodeInfo != null)
		{
			ConfigDataChasmNodeInfo nodeConfig = ChasmUIUtil.GetNodeConfig(m_nodeType, m_nodeIndex - 1);
			IChasmNodeBase chasmNodeBase = ((nodeConfig != null) ? ChasmUIUtil.GetNodeInfo(nodeConfig.ID) : null);
			m_icon.SetActiveSafely(!nodeInfo._0024Uid() && (chasmNodeBase?._0024Uid() ?? true));
			m_icon.sprite = AssetUtility.GetSprite(m_nodeConfig.ProgressIcon);
		}
	}

	public bool NeedPlayCompleteEffect()
	{
		return false;
	}
}
