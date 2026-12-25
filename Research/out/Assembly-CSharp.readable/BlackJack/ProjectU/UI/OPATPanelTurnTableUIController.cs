using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelTurnTableUIController : OPATPanelBaseUIController
{
	public ButtonEx m_gotoBtn;

	public Transform m_itemParent;

	public Transform m_itemPrefab;

	public Text m_timeText;

	public override void OpenInfo(ILBOperationalActivityBase p1)
	{
		ulong activityInstanceId = ActivityInstanceId;
		base.OpenInfo(p1);
		m_timeText.text = OperateActivityUIUtil.GetTimeStr(p1);
		if (activityInstanceId == ActivityInstanceId || p1 == null)
		{
			return;
		}
		int p2 = ((p1 is LBTurntableOperationalActivityBase lBTurntableOperationalActivityBase) ? lBTurntableOperationalActivityBase._0024qke() : 0);
		ConfigDataFateTurntablePool configDataFateTurntablePool = ConfigDataLoader.Instance.GetConfigDataFateTurntablePool(p2);
		if (configDataFateTurntablePool == null)
		{
			return;
		}
		RepeatedField<int> poolConf = configDataFateTurntablePool.PoolConf;
		int p3 = 0;
		for (int num = poolConf.Count - 1; num >= 0; num--)
		{
			ConfigDataFateTurntableRewardInfo configDataFateTurntableRewardInfo = ConfigDataLoader.Instance.GetConfigDataFateTurntableRewardInfo(poolConf.get_Item(num));
			if (configDataFateTurntableRewardInfo != null)
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(configDataFateTurntableRewardInfo.Reward, out var p4);
				foreach (BagItem item in p4)
				{
					GetItemByIndex(p3++).ShowItemInfo(item, configDataFateTurntableRewardInfo.Title);
				}
			}
		}
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_itemParent.gameObject, p3);
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_gotoBtn = transform.Find("GotoButton").GetComponent<ButtonEx>();
		m_itemParent = transform.Find("ListScrollView/Viewport/Content");
		m_itemPrefab = m_itemParent.GetChild(0);
		m_itemPrefab.gameObject.AddComponent<OPATTurnTableItemUIController>();
		m_timeText = transform.Find("TimeText").GetComponent<Text>();
		m_gotoBtn.onClick.AddListener(OnGotoBtnClick);
	}

	private void OnGotoBtnClick()
	{
		if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, null);
		}
	}

	private OPATTurnTableItemUIController GetItemByIndex(int p1)
	{
		if (m_itemParent.childCount > p1)
		{
			return m_itemParent.GetChild(p1).GetComponent<OPATTurnTableItemUIController>();
		}
		return GameObjectInstanteUtil.Instantiate(m_itemPrefab, m_itemParent).GetComponent<OPATTurnTableItemUIController>();
	}
}
