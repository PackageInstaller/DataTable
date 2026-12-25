using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ChasmInformationUIController : ChasmNodeBaseUIController
{
	public CommonUIStateController m_ctrlState;

	public Image m_rewardIcon;

	public Text m_rewardNumTxt;

	public Text m_taskNumTxt;

	public void Awake()
	{
		m_ctrlState = GetComponent<CommonUIStateController>();
		m_rewardIcon = transform.Find("GetCoinGroup/IconImage").GetComponent<Image>();
		m_rewardNumTxt = transform.Find("GetCoinGroup/NumText ").GetComponent<Text>();
		m_taskNumTxt = transform.Find("Pattern /Text2").GetComponent<Text>();
	}

	public override void UpdateNode()
	{
		IChasmNodeBase nodeInfo = ChasmUIUtil.GetNodeInfo((m_nodeConfig != null) ? m_nodeConfig.ID : 0);
		m_ctrlState.SetToUIStateExtra("NotOpen");
		if (nodeInfo == null)
		{
			return;
		}
		RepeatedField<int> nodeParam = m_nodeConfig.NodeParam;
		int num = 0;
		int num2 = 0;
		int p = 0;
		for (int i = 0; i < nodeParam.Count; i++)
		{
			IChasmNodeBase nodeInfo2 = ChasmUIUtil.GetNodeInfo(nodeParam.get_Item(i));
			if (nodeInfo2 != null)
			{
				num += (nodeInfo2._0024Uid() ? 1 : 0);
				num2 = ((num2 <= 0 && ChasmUIUtil.CanNodeGetReward(nodeInfo2._0024uid(), out p)) ? nodeInfo2._0024uid() : num2);
			}
		}
		m_taskNumTxt.text = $"（{num}/{nodeParam.Count}）";
		CommonUIStateController ctrlState = m_ctrlState;
		string p2;
		if (num2 > 0)
		{
			p2 = "CanGet";
		}
		else
		{
			p2 = (nodeInfo._0024Uid() ? "Open" : "NotOpen");
		}
		ctrlState.SetToUIStateExtra(p2);
		ConfigDataChasmNodeInfo configDataChasmNodeInfo = ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(num2);
		if (configDataChasmNodeInfo != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataChasmNodeInfo.DropId, out var p3);
			if (p3 != null && p3.Count > 0)
			{
				m_rewardIcon.sprite = AssetUtility.GetSprite(p3.get_Item(0).ItemConfig.ItemIcon);
				m_rewardNumTxt.text = p3.get_Item(0).m_count.ToString();
			}
		}
	}
}
