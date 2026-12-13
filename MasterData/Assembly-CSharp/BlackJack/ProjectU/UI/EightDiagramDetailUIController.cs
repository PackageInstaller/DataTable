using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EightDiagramDetailUIController : UIControllerBase
{
	private List<BattleAssistConditionBaseItemUIController> m_itemCtrlList = new List<BattleAssistConditionBaseItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_diagramUIStateCtrl;

	[AutoBind("./MainRoot/TopGroup/AssistName", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_assistNameText;

	[AutoBind("./MainRoot/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_assistDescText;

	[AutoBind("./MainRoot/TopGroup/IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_assistIconImage;

	[AutoBind("./MainRoot/TopGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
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

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(GameObject _1, ConfigDataEightDiagramAssistInfo _1, bool _1)
	{
		if (_1 != null)
		{
			UpdateUIInfo(_1, _1);
			UpdatePanelPos(_1);
		}
	}

	private void UpdatePanelPos(GameObject _1)
	{
		if (!(_1 == null))
		{
			RectTransform component = m_diagramUIStateCtrl.GetComponent<RectTransform>();
			Vector3 position = _1.transform.position;
			if (position.x <= 0f && position.y >= 0f)
			{
				component.pivot = new Vector2(0f, 1f);
			}
			else if (position.x <= 0f && position.y <= 0f)
			{
				component.pivot = new Vector2(0f, 0f);
			}
			else if (position.x >= 0f && position.y >= 0f)
			{
				component.pivot = new Vector2(1f, 1f);
			}
			else if (position.x >= 0f && position.y <= 0f)
			{
				component.pivot = new Vector2(1f, 0f);
			}
			component.transform.position = position;
		}
	}

	private void UpdateUIInfo(ConfigDataEightDiagramAssistInfo _1, bool _1)
	{
		if (_1 == null)
		{
			return;
		}
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1.ID);
		m_assistNameText.text = ConfigDataUtils._0024MGb(configDataBattleAssistInfo.SceneNameStrKey);
		if (_1)
		{
			m_diagramUIStateCtrl.SetToUIStateExtra("Lock", true);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < _1.HardBufList.Count; i++)
			{
				int num = _1.HardBufList.get_Item(i);
				foreach (int param in ConfigDataLoader.Instance.GetConfigDataEightDiagramAssistBufInfo(num).ParamList)
				{
					string value = ConfigDataUtils._0024MGb(ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(param).AssistDescStrKey);
					stringBuilder.AppendLine(value);
				}
				if (i != _1.HardBufList.Count - 1)
				{
					stringBuilder.AppendLine();
				}
			}
			string text = stringBuilder.ToString();
			text = text.Substring(0, text.Length - 1);
			m_assistDescText.text = text;
		}
		else
		{
			m_diagramUIStateCtrl.SetToUIStateExtra("Normal", true);
			string icon = configDataBattleAssistInfo.Icon;
			if (!string.IsNullOrEmpty(icon))
			{
				m_assistIconImage.sprite = AssetUtility.GetSprite(icon);
			}
			m_assistDescText.text = ConfigDataUtils._0024MGb(configDataBattleAssistInfo.AssistDescStrKey);
		}
		UpdateAssistItem(configDataBattleAssistInfo);
	}

	private void UpdateAssistItem(ConfigDataBattleAssistInfo _1)
	{
		m_itemCtrlList.get_Item(0).UpdateInfo(_1.EyeCharacter);
		ConfigDataBattleAssistActiveCondGroupInfo configDataBattleAssistActiveCondGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondGroupInfo(_1.AssistActiveCondGroup);
		ConfigDataBattleAssistActiveCondInfo configDataBattleAssistActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(configDataBattleAssistActiveCondGroupInfo.ActiveCondList.get_Item(0));
		m_itemCtrlList.get_Item(1).UpdateInfo(configDataBattleAssistActiveCondInfo);
		ConfigDataBattleAssistActiveCondInfo configDataBattleAssistActiveCondInfo2 = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(configDataBattleAssistActiveCondGroupInfo.ActiveCondList.get_Item(1));
		m_itemCtrlList.get_Item(2).UpdateInfo(configDataBattleAssistActiveCondInfo2);
	}
}
