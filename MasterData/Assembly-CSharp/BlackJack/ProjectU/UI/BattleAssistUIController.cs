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
		m_root.SetActiveSafely(_1: false);
		ShowOrHideAssistsPanel(false, true);
	}

	public void ShowOrHideAssistsPanel()
	{
		ShowOrHideAssistsPanel(!m_isShowAssistItems);
	}

	public void ShowOrHideAssistsPanel(bool _1, bool _1 = false)
	{
		m_isShowAssistItems = _1;
		m_contentUIState.SetToUIStateExtra(_1 ? "Show" : "Close", _1, false);
		m_assistItems.ForEach((BattleAssistItemUIController battleAssistItemUIController) =>
		{
			battleAssistItemUIController.ShowOrHide(_1);
		});
		m_tipGroup.SetActiveSafely(_1 && BattleStaticVar.battleType == BattleType.BattleType_EightDiagram);
	}

	public void UpdateInfo(List<int> _1, int _1, bool _1, List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			m_currentSelectAssistId = -1;
			m_root.SetActiveSafely(_1: false);
			return;
		}
		m_assistItems.ForEach((BattleAssistItemUIController battleAssistItemUIController2) =>
		{
			battleAssistItemUIController2.Hide();
		});
		int num = 0;
		foreach (int item2 in _1)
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
			foreach (int item3 in _1)
			{
				list.Add(new CharAssistUint
				{
					m_charId = item3
				});
			}
			bool flag = BattleAssistHelper._0024XDb(item2, list, out var _);
			battleAssistItemUIController.UpdateInfo(configDataBattleAssistInfo, OnAssistItemButtonClick, m_isShowAssistItems, flag);
			num++;
		}
		m_conditionItems.ForEach((BattleAssistConditionItemUIController battleAssistConditionItemUIController2) =>
		{
			battleAssistConditionItemUIController2.Hide();
		});
		ConfigDataBattleAssistInfo configDataBattleAssistInfo2 = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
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
				m_conditionItems.get_Item(0).Gray(_1: false);
				m_conditionItems.get_Item(0).SetConditionActiveState(_1: true, m_currentSelectAssistId != _1);
				if (!_1 && _1.Contains(configDataBattleAssistInfo2.EyeCharacter))
				{
					_1.Remove(configDataBattleAssistInfo2.EyeCharacter);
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
						bool flag2 = true;
						battleAssistConditionItemUIController.Gray(!_1 && (flag2 = FormationHelper.CheckIsGray(ref _1, configDataBattleAssistActiveCondInfo, out var _)));
						battleAssistConditionItemUIController.SetConditionActiveState(_1 || !flag2, m_currentSelectAssistId != _1);
						num++;
					}
				}
			}
		}
		if (_1)
		{
			bool flag3 = m_currentSelectAssistId != _1;
			m_battleAssistUIState.SetToUIStateExtra(flag3 ? "ReplaceAndActive" : "Active");
		}
		else
		{
			m_battleAssistUIState.SetToUIStateExtra("Deactive");
		}
		m_currentSelectAssistId = _1;
		m_root.SetActiveSafely(_1: true);
		m_emptyState.SetToUIStateExtra((_1 == 0) ? "Empty" : "Normal", true);
		m_targetButton.SetActiveSafely(_1: true);
	}

	private void OnAssistItemButtonClick(int _1)
	{
		if (EventOnBattleAssistSelect != null)
		{
			EventOnBattleAssistSelect(_1);
		}
	}
}
