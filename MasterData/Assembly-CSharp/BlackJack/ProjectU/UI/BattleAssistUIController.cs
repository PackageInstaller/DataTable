using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleAssistUIController : UIControllerBase
{
	private bool m_isShowAssistItems;

	private int m_currentSelectAssistId = -1;

	private readonly List<BattleAssistItemUIController> m_assistItems = new List<BattleAssistItemUIController>();

	private readonly List<BattleAssistConditionItemUIController> m_conditionItems = new List<BattleAssistConditionItemUIController>();

	[AutoBind("./Main", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_root;

	[AutoBind("./Main/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_contentUIState;

	[AutoBind("./Main/ScrollView/ViewPort/CharacterContent", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_conditionContent;

	[AutoBind("./Main/BattleAssistGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_battleAssistUIState;

	[AutoBind("./Main/BattleAssistGroup/TargetButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_targetButton;

	[AutoBind("./Main/BattleAssistGroup/TargetButton/Icon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_icon;

	[AutoBind("./Main/Prefabs/AssistItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_assistItem;

	[AutoBind("./Main/Prefabs/ConditionItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_conditionItem;

	[AutoBind("./Main/TipGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tipGroup;

	[AutoBind("./Main/BattleAssistGroup/EmptyState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_emptyState;

	public event Action<int> EventOnBattleAssistSelect;

	protected override void OnBindFiledsCompleted()
	{
		m_isShowAssistItems = false;
		base.OnBindFiledsCompleted();
		m_root.SetActiveSafely(p2: false);
		ShowOrHideAssistsPanel(p1: false, p2: true);
	}

	public void ShowOrHideAssistsPanel()
	{
		ShowOrHideAssistsPanel(!m_isShowAssistItems);
	}

	public void ShowOrHideAssistsPanel(bool p1, bool p2 = false)
	{
		m_isShowAssistItems = p1;
		m_contentUIState.SetToUIStateExtra(p1 ? "Show" : "Close", p2, p3: false);
		m_assistItems.ForEach((BattleAssistItemUIController battleAssistItemUIController) =>
		{
			battleAssistItemUIController.ShowOrHide(p1);
		});
		m_tipGroup.SetActiveSafely(p1 && BattleStaticVar.battleType == BattleType.BattleType_EightDiagram);
	}

	public void UpdateInfo(List<int> p1, int p2, bool p3, List<int> p4)
	{
		if (p1 == null || p1.Count == 0)
		{
			m_currentSelectAssistId = -1;
			m_root.SetActiveSafely(p2: false);
			return;
		}
		m_assistItems.ForEach((BattleAssistItemUIController battleAssistItemUIController2) =>
		{
			battleAssistItemUIController2.Hide();
		});
		int num = 0;
		foreach (int item2 in p1)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item2);
			if (configDataBattleAssistInfo == null)
			{
				continue;
			}
			BattleAssistItemUIController battleAssistItemUIController;
			if (m_assistItems.Count > num)
			{
				battleAssistItemUIController = m_assistItems.get_Item(num);
			}
			else
			{
				battleAssistItemUIController = GameObjectUtility.AddControllerToGameObject<BattleAssistItemUIController>(GameObjectInstanteUtil.Instantiate(m_assistItem, m_contentUIState.transform));
				m_assistItems.Add(battleAssistItemUIController);
			}
			List<CharAssistUint> list = new List<CharAssistUint>();
			foreach (int item3 in p4)
			{
				list.Add(new CharAssistUint
				{
					m_charId = item3
				});
			}
			bool p5 = BattleAssistHelper._0024dEb(item2, list, out var _);
			battleAssistItemUIController.UpdateInfo(configDataBattleAssistInfo, OnAssistItemButtonClick, m_isShowAssistItems, p5);
			num++;
		}
		m_conditionItems.ForEach((BattleAssistConditionItemUIController battleAssistConditionItemUIController2) =>
		{
			battleAssistConditionItemUIController2.Hide();
		});
		ConfigDataBattleAssistInfo configDataBattleAssistInfo2 = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p2);
		if (configDataBattleAssistInfo2 != null)
		{
			m_icon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataBattleAssistInfo2.Icon);
			ConfigDataBattleAssistActiveCondGroupInfo configDataBattleAssistActiveCondGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondGroupInfo(configDataBattleAssistInfo2.AssistActiveCondGroup);
			if (configDataBattleAssistActiveCondGroupInfo != null)
			{
				if (m_conditionItems.Count == 0)
				{
					BattleAssistConditionItemUIController item = GameObjectUtility.AddControllerToGameObject<BattleAssistConditionItemUIController>(GameObjectInstanteUtil.Instantiate(m_conditionItem, m_conditionContent));
					m_conditionItems.Add(item);
				}
				m_conditionItems.get_Item(0).UpdateInfo(configDataBattleAssistInfo2.EyeCharacter);
				m_conditionItems.get_Item(0).Gray(p1: false);
				m_conditionItems.get_Item(0).SetConditionActiveState(p1: true, m_currentSelectAssistId != p2);
				if (!p3 && p4.Contains(configDataBattleAssistInfo2.EyeCharacter))
				{
					p4.Remove(configDataBattleAssistInfo2.EyeCharacter);
				}
				num = 1;
				foreach (int activeCond in configDataBattleAssistActiveCondGroupInfo.ActiveCondList)
				{
					ConfigDataBattleAssistActiveCondInfo configDataBattleAssistActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(activeCond);
					if (configDataBattleAssistActiveCondInfo != null)
					{
						BattleAssistConditionItemUIController battleAssistConditionItemUIController;
						if (m_conditionItems.Count > num)
						{
							battleAssistConditionItemUIController = m_conditionItems.get_Item(num);
						}
						else
						{
							battleAssistConditionItemUIController = GameObjectUtility.AddControllerToGameObject<BattleAssistConditionItemUIController>(GameObjectInstanteUtil.Instantiate(m_conditionItem, m_conditionContent));
							m_conditionItems.Add(battleAssistConditionItemUIController);
						}
						battleAssistConditionItemUIController.UpdateInfo(configDataBattleAssistActiveCondInfo);
						bool flag = true;
						battleAssistConditionItemUIController.Gray(!p3 && (flag = FormationHelper.CheckIsGray(ref p4, configDataBattleAssistActiveCondInfo, out var _)));
						battleAssistConditionItemUIController.SetConditionActiveState(p3 || !flag, m_currentSelectAssistId != p2);
						num++;
					}
				}
			}
		}
		if (p3)
		{
			bool flag2 = m_currentSelectAssistId != p2;
			m_battleAssistUIState.SetToUIStateExtra(flag2 ? "ReplaceAndActive" : "Active");
		}
		else
		{
			m_battleAssistUIState.SetToUIStateExtra("Deactive");
		}
		m_currentSelectAssistId = p2;
		m_root.SetActiveSafely(p2: true);
		m_emptyState.SetToUIStateExtra((p2 == 0) ? "Empty" : "Normal", p2: true);
		m_targetButton.SetActiveSafely(p2: true);
	}

	private void OnAssistItemButtonClick(int p1)
	{
		if (EventOnBattleAssistSelect != null)
		{
			EventOnBattleAssistSelect(p1);
		}
	}
}
