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

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(GameObject p1, ConfigDataEightDiagramAssistInfo p2, bool p3)
	{
		if (p2 != null)
		{
			UpdateUIInfo(p2, p3);
			UpdatePanelPos(p1);
		}
	}

	private void UpdatePanelPos(GameObject p1)
	{
		if (!(p1 == null))
		{
			RectTransform component = m_diagramUIStateCtrl.GetComponent<RectTransform>();
			Vector3 position = p1.transform.position;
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

	private void UpdateUIInfo(ConfigDataEightDiagramAssistInfo p1, bool p2)
	{
		if (p1 == null)
		{
			return;
		}
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p1.ID);
		m_assistNameText.text = ConfigDataUtils._0024Shb(configDataBattleAssistInfo.SceneNameStrKey);
		if (p2)
		{
			m_diagramUIStateCtrl.SetToUIStateExtra("Lock", p2: true);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < p1.HardBufList.Count; i++)
			{
				int p3 = p1.HardBufList.get_Item(i);
				foreach (int param in ConfigDataLoader.Instance.GetConfigDataEightDiagramAssistBufInfo(p3).ParamList)
				{
					string value = ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(param).AssistDescStrKey);
					stringBuilder.AppendLine(value);
				}
				if (i != p1.HardBufList.Count - 1)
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
			m_diagramUIStateCtrl.SetToUIStateExtra("Normal", p2: true);
			string icon = configDataBattleAssistInfo.Icon;
			if (!string.IsNullOrEmpty(icon))
			{
				m_assistIconImage.sprite = AssetUtility.GetSprite(icon);
			}
			m_assistDescText.text = ConfigDataUtils._0024Shb(configDataBattleAssistInfo.AssistDescStrKey);
		}
		UpdateAssistItem(configDataBattleAssistInfo);
	}

	private void UpdateAssistItem(ConfigDataBattleAssistInfo p1)
	{
		m_itemCtrlList.get_Item(0).UpdateInfo(p1.EyeCharacter);
		ConfigDataBattleAssistActiveCondGroupInfo configDataBattleAssistActiveCondGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondGroupInfo(p1.AssistActiveCondGroup);
		ConfigDataBattleAssistActiveCondInfo configDataBattleAssistActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(configDataBattleAssistActiveCondGroupInfo.ActiveCondList.get_Item(0));
		m_itemCtrlList.get_Item(1).UpdateInfo(configDataBattleAssistActiveCondInfo);
		ConfigDataBattleAssistActiveCondInfo configDataBattleAssistActiveCondInfo2 = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(configDataBattleAssistActiveCondGroupInfo.ActiveCondList.get_Item(1));
		m_itemCtrlList.get_Item(2).UpdateInfo(configDataBattleAssistActiveCondInfo2);
	}
}
