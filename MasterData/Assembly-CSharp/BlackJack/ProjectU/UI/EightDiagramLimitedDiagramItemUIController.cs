using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EightDiagramLimitedDiagramItemUIController : UIControllerBase
{
	private List<BattleAssistConditionBaseItemUIController> m_itemCtrlList = new List<BattleAssistConditionBaseItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./AssistName", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_assistNameText;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_assistHeroNameText;

	[AutoBind("./AssistIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_assistIconImage;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < m_itemGroup.transform.childCount; i++)
		{
			Transform child = m_itemGroup.transform.GetChild(i);
			m_itemCtrlList.Add(GameObjectUtility.AddControllerToGameObject<BattleAssistConditionBaseItemUIController>(child.gameObject));
		}
	}

	public void UpdateView(int _1, bool _1)
	{
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
		if (configDataBattleAssistInfo != null)
		{
			m_assistNameText.text = ConfigDataUtils._0024MGb(configDataBattleAssistInfo.SceneNameStrKey);
			m_assistHeroNameText.text = ConfigDataUtils._0024MGb(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataBattleAssistInfo.EyeCharacter).NameStrKey);
			string icon = configDataBattleAssistInfo.Icon;
			if (!string.IsNullOrEmpty(icon))
			{
				m_assistIconImage.sprite = AssetUtility.GetSprite(icon);
			}
			if (_1)
			{
				m_mainUIStateController.SetToUIStateExtra("Lock");
			}
			else
			{
				m_mainUIStateController.SetToUIStateExtra("Normal");
			}
			UpdateAssistItem(configDataBattleAssistInfo);
		}
	}

	private void UpdateAssistItem(ConfigDataBattleAssistInfo _1)
	{
		BattleAssistConditionBaseItemUIController battleAssistConditionBaseItemUIController = m_itemCtrlList.get_Item(0);
		battleAssistConditionBaseItemUIController.UpdateInfo(_1.EyeCharacter);
		Button btn = battleAssistConditionBaseItemUIController.gameObject.GetOrAddComponent<Button>();
		btn.onClick.RemoveAllListeners();
		btn.onClick.AddListener(() =>
		{
			CharacterAssistTipUITask.StartTask(btn.gameObject, _1.EyeCharacter, null);
		});
		BattleAssistConditionBaseItemUIController battleAssistConditionBaseItemUIController2 = m_itemCtrlList.get_Item(1);
		ConfigDataBattleAssistActiveCondGroupInfo configDataBattleAssistActiveCondGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondGroupInfo(_1.AssistActiveCondGroup);
		ConfigDataBattleAssistActiveCondInfo condInfo1 = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(configDataBattleAssistActiveCondGroupInfo.ActiveCondList.get_Item(0));
		battleAssistConditionBaseItemUIController2.UpdateInfo(condInfo1);
		btn = battleAssistConditionBaseItemUIController2.gameObject.GetOrAddComponent<Button>();
		btn.onClick.RemoveAllListeners();
		btn.onClick.AddListener(() =>
		{
			CharacterAssistTipUITask.StartTask(btn.gameObject, 0, condInfo1);
		});
		BattleAssistConditionBaseItemUIController battleAssistConditionBaseItemUIController3 = m_itemCtrlList.get_Item(2);
		ConfigDataBattleAssistActiveCondInfo condInfo2 = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(configDataBattleAssistActiveCondGroupInfo.ActiveCondList.get_Item(1));
		battleAssistConditionBaseItemUIController3.UpdateInfo(condInfo2);
		btn = battleAssistConditionBaseItemUIController3.gameObject.GetOrAddComponent<Button>();
		btn.onClick.RemoveAllListeners();
		btn.onClick.AddListener(() =>
		{
			CharacterAssistTipUITask.StartTask(btn.gameObject, 0, condInfo2);
		});
	}
}
