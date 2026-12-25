using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATRiftChallengeMissionItemUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	private ActivityParam m_itemMissionCnf;

	private EmbedMissionInfoForClient m_missionInfo;

	private BagItem m_bagItem;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_clickBtn;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_itemDummy;

	[AutoBind("./NumberText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rewardNumTxt;

	[AutoBind("./Text1/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_progressTxt;

	public Action<ActivityParam> OnItemClickCb { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = UIUtility.AttachCommonItemIconCtrl(m_itemDummy, p2: false, p3: false);
		m_clickBtn.onClick.AddListener(() =>
		{
			OnItemClick(this);
		});
	}

	public void UpdateInfo(ILBOperationalActivityBase p1, EmbedMissionInfoForClient p2, ActivityParam p3)
	{
		if (p1 == null || p3 == null || p2 == null)
		{
			Debug.LogError("UpdateInfo: info or missionCnf or missionInfo is null");
			return;
		}
		m_itemMissionCnf = p3;
		m_missionInfo = p2;
		int num = p1._0024Fke().OperationalActivityParms.IndexOf(p3);
		if (num < 0 || num >= p1._0024Fke().Reward.Count)
		{
			Debug.LogError("UpdateInfo: index out of range, index=" + num + ", count=" + p1._0024Fke().Reward.Count);
			return;
		}
		int p4 = p1._0024Fke().Reward.get_Item(num);
		CommonLogicUtil.ConvertDropIdToBagItemBase(p4, out var p5);
		if (p5 == null || p5.Count < 1)
		{
			Debug.LogError("UpdateInfo: bagItems is null or empty, dropId=" + p4);
			return;
		}
		m_bagItem = p5.get_Item(0);
		if (null != m_itemCtrl)
		{
			m_itemCtrl.SetItemInfo(m_bagItem, p2: false);
		}
		m_rewardNumTxt.text = m_bagItem.m_count.ToString();
		m_progressTxt.text = p2.MaxProgress.ToString();
		CommonUIStateController stateCtrl = m_stateCtrl;
		string p6;
		if (p2.Status == OperationalActivityMissionStatus.Completed)
		{
			p6 = "HighLight";
		}
		else
		{
			p6 = ((p2.Status == OperationalActivityMissionStatus.GetReward) ? "Got" : "Normal");
		}
		stateCtrl.SetToUIStateExtra(p6);
	}

	private void OnItemClick(UIControllerBase p1)
	{
		if (m_missionInfo.Status == OperationalActivityMissionStatus.Completed)
		{
			if (OnItemClickCb != null)
			{
				OnItemClickCb(m_itemMissionCnf);
			}
		}
		else
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(m_bagItem.m_type, m_bagItem.m_itemId, m_itemDummy.gameObject);
		}
	}
}
