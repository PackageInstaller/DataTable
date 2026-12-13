using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATJiangHuRaceMissionItemUIController : UIControllerBase
{
	protected int m_missionId;

	protected int m_dropId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./BGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_numText;

	[AutoBind("./ProfTagImage01", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_redMask;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	public event Action<int> EventOnGetButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init()
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		EventOnGetButtonClick = null;
	}

	public void UpdateItem(int _1)
	{
		m_missionId = _1;
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024mxD(_1);
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(m_missionId);
		if (configDataMissionInfo == null)
		{
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		m_dropId = configDataMissionInfo.DropReward;
		gameObject.SetActiveSafely(_1: true);
		bool flag = iLBGamePlayerProcessingMissionBase == null;
		bool flag2 = iLBGamePlayerProcessingMissionBase?._0024tHe() ?? false;
		if (m_stateCtrl != null)
		{
			CommonUIStateController stateCtrl = m_stateCtrl;
			string text;
			if (flag)
			{
				text = "Grey";
			}
			else
			{
				text = (flag2 ? "Glow" : "Normal");
			}
			stateCtrl.SetToUIStateExtra(text);
		}
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(configDataMissionInfo.DropReward, list);
		ConfigDataItemInfo configDataItemInfo = ((list.Count > 0) ? ConfigDataLoader.Instance.GetConfigDataItemInfo(list.get_Item(0).ItemId) : null);
		m_redMask.SetActiveSafely(flag2);
		if (configDataItemInfo != null)
		{
			m_image.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			m_numText.SetTextSafely(list.get_Item(0).Count);
		}
		m_nameText.SetTextSafely(configDataMissionInfo.Title);
	}

	private void OnButtonClick()
	{
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024mxD(m_missionId);
		if (iLBGamePlayerProcessingMissionBase == null || !iLBGamePlayerProcessingMissionBase._0024tHe())
		{
			List<ItemInfo> list = new List<ItemInfo>();
			UIUtility.AddItemInfoToListByDropGroup(m_dropId, list);
			if (list.Count == 0)
			{
				return;
			}
			if (list.Count == 1)
			{
				CommonUITask.Instance.ShowItemDescView(list.get_Item(0).ItemType, list.get_Item(0).ItemId, m_image.gameObject);
				return;
			}
			List<BagItem> list2 = new List<BagItem>();
			foreach (ItemInfo item in list)
			{
				list2.Add(new BagItem(item.ItemType, item.ItemId, item.Count));
			}
			PreviewRewardUITask.StartUITask(null, list2);
		}
		else if (EventOnGetButtonClick != null)
		{
			EventOnGetButtonClick(m_missionId);
		}
	}
}
