using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCharacterPopupUIController : UIControllerBase
{
	private readonly List<GameObject> m_descObjectList = new List<GameObject>(4);

	private readonly List<Text> m_descTextList = new List<Text>(4);

	private readonly List<string> m_descList = new List<string>(4);

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detailStateCtrl;

	[AutoBind("./DetailGroup/HeroGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroIcon;

	[AutoBind("./DetailGroup/TitleGroup/Root/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./DetailGroup/TitleGroup/Root/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_propertyDummy;

	[AutoBind("./DetailGroup/ConditionListGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_descContainer;

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < m_descContainer.childCount; i++)
		{
			Transform child = m_descContainer.GetChild(i);
			Transform transform = child.Find("Text");
			Text text = ((transform != null) ? transform.GetComponent<Text>() : null);
			if (text != null)
			{
				m_descObjectList.Add(child.gameObject);
				m_descTextList.Add(text);
			}
		}
	}

	public void UpdateView(int p1)
	{
		ConfigDataBattleCharacterPopupInfo configDataBattleCharacterPopupInfo = ConfigDataLoader.Instance.GetConfigDataBattleCharacterPopupInfo(p1);
		if (configDataBattleCharacterPopupInfo != null)
		{
			m_descList.Clear();
			string desc = configDataBattleCharacterPopupInfo.Desc1;
			if (!string.IsNullOrEmpty(desc))
			{
				m_descList.Add(desc);
			}
			desc = configDataBattleCharacterPopupInfo.Desc2;
			if (!string.IsNullOrEmpty(desc))
			{
				m_descList.Add(desc);
			}
			desc = configDataBattleCharacterPopupInfo.Desc3;
			if (!string.IsNullOrEmpty(desc))
			{
				m_descList.Add(desc);
			}
			for (int i = 0; i < m_descObjectList.Count; i++)
			{
				if (i < m_descList.Count)
				{
					m_descObjectList.get_Item(i).SetActiveSafely(p2: true);
					m_descTextList.get_Item(i).text = m_descList.get_Item(i);
				}
				else
				{
					m_descObjectList.get_Item(i).SetActiveSafely(p2: false);
				}
			}
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataBattleCharacterPopupInfo.CharacterId);
			if (configDataCharacterInfo != null)
			{
				m_nameText.text = configDataCharacterInfo.Name;
				m_heroIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath());
				ActorSignCareerCtrl.SetInfo(configDataBattleCharacterPopupInfo.CharacterId, m_propertyDummy);
				m_detailStateCtrl.SetToUIStateExtra("Normal", p2: true);
			}
			else
			{
				m_detailStateCtrl.SetToUIStateExtra("WithoutHero", p2: true);
			}
			return;
		}
		foreach (GameObject descObject in m_descObjectList)
		{
			descObject.SetActiveSafely(p2: false);
		}
		m_detailStateCtrl.SetToUIStateExtra("WithoutHero", p2: true);
	}
}
