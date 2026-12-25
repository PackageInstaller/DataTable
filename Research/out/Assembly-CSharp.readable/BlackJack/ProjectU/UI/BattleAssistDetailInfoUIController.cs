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
		ShowOrHideAssistDetailPanel(p1: false);
	}

	public void ShowOrHideAssistDetailPanel(bool p1, bool p2 = false)
	{
		m_root.SetActiveSafely(p1);
		ShowReturnBgImage(p1);
		if (p2 && null != m_rootStateCtrl)
		{
			m_rootStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close");
		}
	}

	public void UpdateInfo(int p1, bool p2, List<int> p3)
	{
		m_curAssist = p1;
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p1);
		if (configDataBattleAssistInfo == null)
		{
			throw new NullReferenceException("策划配置表填错了，BattleAssistInfo id不存在 " + p1);
		}
		ShowOrHideAssistDetailPanel(p1: true);
		m_conditionItems.ForEach((BattleAssistConditionBaseItemUIController battleAssistConditionBaseItemUIController2) =>
		{
			battleAssistConditionBaseItemUIController2.Hide();
		});
		m_iconImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataBattleAssistInfo.Icon);
		m_assistName.text = ConfigDataUtils._0024Shb(configDataBattleAssistInfo.SceneNameStrKey);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataBattleAssistInfo.EyeCharacter);
		m_heroName.text = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
		m_descText.text = ConfigDataUtils._0024Shb(configDataBattleAssistInfo.AssistDescStrKey);
		ConfigDataBattleAssistActiveCondGroupInfo configDataBattleAssistActiveCondGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondGroupInfo(configDataBattleAssistInfo.AssistActiveCondGroup);
		if (configDataBattleAssistActiveCondGroupInfo != null)
		{
			List<int> p4 = new List<int>();
			p4.AddRange(p3);
			int num = 0;
			if (m_conditionItems.Count <= num)
			{
				BattleAssistConditionBaseItemUIController item = GameObjectUtility.AddControllerToGameObject<BattleAssistConditionBaseItemUIController>(GameObjectInstanteUtil.Instantiate(m_conditionItem, m_conditionContent));
				m_conditionItems.Add(item);
			}
			p4.Remove(configDataBattleAssistInfo.EyeCharacter);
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
					bool p5 = FormationHelper.CheckIsGray(ref p4, configDataBattleAssistActiveCondInfo, out var _);
					battleAssistConditionBaseItemUIController.Gray(p5);
					num++;
				}
			}
		}
		m_buttonGroup.SetActiveSafely(p2);
	}

	public void AddPointDescComponent()
	{
		if (!(null == gameObject) && !(gameObject.GetComponent<PointDescComponent>() != null))
		{
			m_descComponent = GameObjectUtility.AddControllerToGameObject<PointDescComponent>(gameObject);
			m_descComponent.SetGameObject(gameObject, p2: true, null, gameObject);
			m_descComponent.EventOnClose += () =>
			{
				ShowOrHideAssistDetailPanel(p1: false);
			};
			m_descComponent.ShowReturnBgImage(p1: false);
		}
	}

	public void ShowReturnBgImage(bool p1)
	{
		if (m_descComponent != null)
		{
			m_descComponent.ShowReturnBgImage(p1);
			m_descComponent.enabled = p1;
		}
	}

	private void OnReplaceButtonClick(UIControllerBase p1)
	{
		if (EventOnBattleAssistReplace != null)
		{
			EventOnBattleAssistReplace(m_curAssist);
		}
	}
}
