using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleAssistDetailInfoUIController : UIControllerBase
{
	private int m_curAssist;

	private readonly List<BattleAssistConditionBaseItemUIController> m_conditionItems = new List<BattleAssistConditionBaseItemUIController>();

	private PointDescComponent m_descComponent;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_root;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_rootStateCtrl;

	[AutoBind("./MainRoot/TopGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_iconImage;

	[AutoBind("./MainRoot/TopGroup/AssistName", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_assistName;

	[AutoBind("./MainRoot/TopGroup/HeroName", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_heroName;

	[AutoBind("./MainRoot/DescText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_descText;

	[AutoBind("./MainRoot/ConditionContent", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_conditionContent;

	[AutoBind("./MainRoot/Prafab/ConditionItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_conditionItem;

	[AutoBind("./MainRoot/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_buttonGroup;

	[AutoBind("./MainRoot/ButtonGroup/ReplaceButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_replaceButton;

	public event Action<int> EventOnBattleAssistReplace;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_replaceButton", OnReplaceButtonClick);
		ShowOrHideAssistDetailPanel(false, false);
	}

	public void ShowOrHideAssistDetailPanel(bool _1, bool _1 = false)
	{
		m_root.SetActiveSafely(_1);
		ShowReturnBgImage(_1);
		if (_1 && null != m_rootStateCtrl)
		{
			m_rootStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close");
		}
	}

	public void UpdateInfo(int _1, bool _1, List<int> _1)
	{
		m_curAssist = _1;
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
		if (configDataBattleAssistInfo == null)
		{
			throw new NullReferenceException("策划配置表填错了，BattleAssistInfo id不存在 " + _1);
		}
		ShowOrHideAssistDetailPanel(true, false);
		m_conditionItems.ForEach((BattleAssistConditionBaseItemUIController battleAssistConditionBaseItemUIController2) =>
		{
			battleAssistConditionBaseItemUIController2.Hide();
		});
		m_iconImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataBattleAssistInfo.Icon);
		m_assistName.text = ConfigDataUtils._0024kGb(configDataBattleAssistInfo.SceneNameStrKey);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataBattleAssistInfo.EyeCharacter);
		m_heroName.text = ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey);
		m_descText.text = ConfigDataUtils._0024kGb(configDataBattleAssistInfo.AssistDescStrKey);
		ConfigDataBattleAssistActiveCondGroupInfo configDataBattleAssistActiveCondGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondGroupInfo(configDataBattleAssistInfo.AssistActiveCondGroup);
		if (configDataBattleAssistActiveCondGroupInfo != null)
		{
			List<int> _2 = new List<int>();
			_2.AddRange(_1);
			int num = 0;
			if (m_conditionItems.Count <= num)
			{
				BattleAssistConditionBaseItemUIController item = GameObjectUtility.AddControllerToGameObject<BattleAssistConditionBaseItemUIController>(GameObjectInstanteUtil.Instantiate(m_conditionItem, m_conditionContent));
				m_conditionItems.Add(item);
			}
			_2.Remove(configDataBattleAssistInfo.EyeCharacter);
			m_conditionItems.get_Item(num).UpdateInfo(configDataBattleAssistInfo.EyeCharacter);
			num = 1;
			foreach (int activeCond in configDataBattleAssistActiveCondGroupInfo.ActiveCondList)
			{
				ConfigDataBattleAssistActiveCondInfo configDataBattleAssistActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(activeCond);
				if (configDataBattleAssistActiveCondInfo != null)
				{
					BattleAssistConditionBaseItemUIController battleAssistConditionBaseItemUIController;
					if (m_conditionItems.Count > num)
					{
						battleAssistConditionBaseItemUIController = m_conditionItems.get_Item(num);
					}
					else
					{
						battleAssistConditionBaseItemUIController = GameObjectUtility.AddControllerToGameObject<BattleAssistConditionBaseItemUIController>(GameObjectInstanteUtil.Instantiate(m_conditionItem, m_conditionContent));
						m_conditionItems.Add(battleAssistConditionBaseItemUIController);
					}
					battleAssistConditionBaseItemUIController.UpdateInfo(configDataBattleAssistActiveCondInfo);
					bool flag = FormationHelper.CheckIsGray(ref _2, configDataBattleAssistActiveCondInfo, out var _);
					battleAssistConditionBaseItemUIController.Gray(flag);
					num++;
				}
			}
		}
		m_buttonGroup.SetActiveSafely(_1);
	}

	public void AddPointDescComponent()
	{
		if (!(null == gameObject) && !(gameObject.GetComponent<PointDescComponent>() != null))
		{
			m_descComponent = GameObjectUtility.AddControllerToGameObject<PointDescComponent>(gameObject);
			m_descComponent.SetGameObject(gameObject, _1: true, null, gameObject);
			m_descComponent.EventOnClose += () =>
			{
				ShowOrHideAssistDetailPanel(false, false);
			};
			m_descComponent.ShowReturnBgImage(_1: false);
		}
	}

	public void ShowReturnBgImage(bool _1)
	{
		if (m_descComponent != null)
		{
			m_descComponent.ShowReturnBgImage(_1);
			m_descComponent.enabled = _1;
		}
	}

	private void OnReplaceButtonClick(UIControllerBase _1)
	{
		if (EventOnBattleAssistReplace != null)
		{
			EventOnBattleAssistReplace(m_curAssist);
		}
	}
}
