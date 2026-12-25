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

public class ImmediateChooseItemUIController : UIControllerBase
{
	private StaticActor m_actor;

	private BagItem m_bagItem;

	private ConfigDataShenlinjindanInfo m_configDataSJInfo;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./ItemNameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./CurrentHaveText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currentHaveText;

	[AutoBind("./HeroName", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroName;

	[AutoBind("./HeroName/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroText;

	[AutoBind("./ButtonGroup/ShieldButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shieldButton;

	[AutoBind("./ButtonGroup/CheckButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_checkButton;

	public event Action<StaticActor, BagItem> EventOnLookAt;

	public void ShowItem(StaticActor p1, BagItem p2)
	{
		m_actor = p1;
		m_bagItem = p2;
		m_configDataSJInfo = ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(p2.m_itemId);
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_checkButton.onClick.AddListener(OnLookAtCb);
		m_shieldButton.onClick.AddListener(OnChooseCb);
	}

	private void ShowInternal()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = m_actor._0024Qmd();
		m_iconImage.sprite = AssetUtility.GetSprite(m_bagItem.ItemConfig.ItemIcon);
		m_text.text = ConfigDataUtils._0024Shb(m_bagItem.ItemConfig.ItemNameStrKey);
		m_currentHaveText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ShenlinTip9), m_bagItem.m_count);
		bool flag = m_configDataSJInfo.IsSpecificForCharacter(m_actor._0024IJC());
		bool flag2 = m_configDataSJInfo.IsSpecificForActorSign(m_actor._0024XgC());
		m_heroName.SetActiveSafely(flag | flag2);
		if (flag)
		{
			m_heroText.text = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
		}
		else if (flag2)
		{
			ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)m_actor._0024XgC());
			m_heroText.text = ConfigDataUtils._0024Shb(configDataActorSignInfo.NameStrKey) + ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildExpeditTypeSign);
		}
		m_shieldButton.SetActiveSafely(p2: false);
		m_checkButton.SetActiveSafely(p2: false);
		if (GameStaticVar.gamePlayer._0024cND(m_actor._0024IJC(), m_bagItem.m_itemId, out var p) || p == 3024)
		{
			m_checkButton.SetActiveSafely(m_bagItem.m_count == 0);
			m_shieldButton.SetActiveSafely(m_bagItem.m_count > 0);
		}
	}

	private void OnLookAtCb()
	{
		if (EventOnLookAt != null)
		{
			EventOnLookAt(m_actor, m_bagItem);
		}
	}

	private void OnChooseCb()
	{
		if (EventOnLookAt != null)
		{
			EventOnLookAt(m_actor, m_bagItem);
		}
	}
}
