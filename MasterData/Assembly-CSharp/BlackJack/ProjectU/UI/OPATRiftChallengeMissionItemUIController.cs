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
		m_itemCtrl = UIUtility.AttachCommonItemIconCtrl(m_itemDummy, false, false);
		m_clickBtn.onClick.AddListener(() =>
		{
			OnItemClick(this);
		});
	}

	public void UpdateInfo(ILBOperationalActivityBase _1, EmbedMissionInfoForClient _1, ActivityParam _1)
	{
		if (_1 == null || _1 == null || _1 == null)
		{
			Debug.LogError("UpdateInfo: info or missionCnf or missionInfo is null");
			return;
		}
		m_itemMissionCnf = _1;
		m_missionInfo = _1;
		int num = _1._0024QIe().OperationalActivityParms.IndexOf(_1);
		if (num < 0 || num >= _1._0024QIe().Reward.Count)
		{
			Debug.LogError("UpdateInfo: index out of range, index=" + num + ", count=" + _1._0024QIe().Reward.Count);
			return;
		}
		int num2 = _1._0024QIe().Reward.get_Item(num);
		CommonLogicUtil.ConvertDropIdToBagItemBase(num2, out var _2);
		if (_2 == null || _2.Count < 1)
		{
			Debug.LogError("UpdateInfo: bagItems is null or empty, dropId=" + num2);
			return;
		}
		m_bagItem = _2.get_Item(0);
		if (null != m_itemCtrl)
		{
			m_itemCtrl.SetItemInfo(m_bagItem, _1: false, CharacterDetailDataType.Normal);
		}
		m_rewardNumTxt.text = m_bagItem.m_count.ToString();
		m_progressTxt.text = _1.MaxProgress.ToString();
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (_1.Status == OperationalActivityMissionStatus.Completed)
		{
			text = "HighLight";
		}
		else
		{
			text = ((_1.Status == OperationalActivityMissionStatus.GetReward) ? "Got" : "Normal");
		}
		stateCtrl.SetToUIStateExtra(text);
	}

	private void OnItemClick(UIControllerBase _1)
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
