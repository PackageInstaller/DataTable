using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YunShanHeroInfoListItemUIController : UIControllerBase
{
	private int m_itemIndex;

	private int m_entryId;

	private YunShanHeroInfoUIController.HeroUIData m_data;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./Root/BG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bgImg;

	[AutoBind("./Root/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./Root/HeroNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroNameTxt;

	[AutoBind("./Root/Escort1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_escort1StateCtrl;

	[AutoBind("./Root/Escort2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_escort2StateCtrl;

	[AutoBind("./Root/RedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPointObj;

	public int itemIndex => m_itemIndex;

	public YunShanHeroInfoUIController.HeroUIData Data => m_data;

	public event Action<YunShanHeroInfoListItemUIController> EventOnItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_itemBtn", OnItemClick);
	}

	public override void Clear()
	{
		base.Clear();
		Dispose();
		EventOnItemClick = null;
	}

	public void Dispose()
	{
		m_data = null;
	}

	public void RefreshView(int p1, int p2, YunShanHeroInfoUIController.HeroUIData p3, bool p4)
	{
		m_itemIndex = p1;
		m_entryId = p2;
		m_data = p3;
		RefreshHero();
		RefreshEscorts(p4);
	}

	public void SetSelect(bool p1)
	{
		m_rootStateCtrl.SetToUIStateExtra(p1 ? "Selected" : "Unselected", p2: false, p3: false);
	}

	private void RefreshHero()
	{
		if (m_data != null && m_data.actor != null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_data.charId);
			if (configDataCharacterInfo != null)
			{
				m_heroImg.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath(m_data.actor._0024JJC()));
				m_heroNameTxt.text = configDataCharacterInfo.Name;
			}
			SetBg(m_data.actor._0024XgC());
		}
	}

	private void SetBg(ActorSign p1)
	{
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)p1);
		if (m_bgImg != null && configDataActorSignInfo != null)
		{
			m_bgImg.sprite = AssetUtility.GetSprite(configDataActorSignInfo.EscortBgRectIconPath);
		}
	}

	private void RefreshEscorts(bool p1)
	{
		m_escort1StateCtrl.SetActiveSafely(p1);
		m_escort2StateCtrl.SetActiveSafely(p1);
		if (p1)
		{
			if (m_data != null)
			{
				m_escort1StateCtrl.SetToUIStateExtra((m_data.guard1 != null) ? "Normal" : "Empty", p2: true, p3: false);
				m_escort2StateCtrl.SetToUIStateExtra((m_data.guard2 != null) ? "Normal" : "Empty", p2: true, p3: false);
			}
			else
			{
				m_escort1StateCtrl.SetToUIStateExtra("Empty", p2: true, p3: false);
				m_escort2StateCtrl.SetToUIStateExtra("Empty", p2: true, p3: false);
			}
		}
		m_redPointObj.SetActiveSafely(p1 && m_data != null && (m_data.guard1 == null || m_data.guard2 == null) && YunShanUIUtility.HasFreeEscort(m_entryId));
	}

	private void OnItemClick(UIControllerBase p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}
}
