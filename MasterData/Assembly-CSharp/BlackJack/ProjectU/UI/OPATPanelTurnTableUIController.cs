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

	public override void OpenInfo(ILBOperationalActivityBase _1)
	{
		ulong activityInstanceId = ActivityInstanceId;
		base.OpenInfo(_1);
		m_timeText.text = OperateActivityUIUtil.GetTimeStr(_1);
		if (activityInstanceId == ActivityInstanceId || _1 == null)
		{
			return;
		}
		int num = ((_1 is LBTurntableOperationalActivityBase lBTurntableOperationalActivityBase) ? lBTurntableOperationalActivityBase._0024pCe() : 0);
		ConfigDataFateTurntablePool configDataFateTurntablePool = ConfigDataLoader.Instance.GetConfigDataFateTurntablePool(num);
		if (configDataFateTurntablePool == null)
		{
			return;
		}
		RepeatedField<int> poolConf = configDataFateTurntablePool.PoolConf;
		int num2 = 0;
		for (int num3 = poolConf.Count - 1; num3 >= 0; num3--)
		{
			ConfigDataFateTurntableRewardInfo configDataFateTurntableRewardInfo = ConfigDataLoader.Instance.GetConfigDataFateTurntableRewardInfo(poolConf.get_Item(num3));
			if (configDataFateTurntableRewardInfo != null)
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(configDataFateTurntableRewardInfo.Reward, out var _2);
				foreach (BagItem item in _2)
				{
					GetItemByIndex(num2++).ShowItemInfo(item, configDataFateTurntableRewardInfo.Title);
				}
			}
		}
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_itemParent.gameObject, num2);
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

	private OPATTurnTableItemUIController GetItemByIndex(int _1)
	{
		if (m_itemParent.childCount > _1)
		{
			return m_itemParent.GetChild(_1).GetComponent<OPATTurnTableItemUIController>();
		}
		return GameObjectInstanteUtil.Instantiate(m_itemPrefab, m_itemParent).GetComponent<OPATTurnTableItemUIController>();
	}
}
