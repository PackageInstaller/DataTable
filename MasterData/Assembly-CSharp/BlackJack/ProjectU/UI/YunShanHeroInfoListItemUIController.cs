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

	public void RefreshView(int _1, int _1, YunShanHeroInfoUIController.HeroUIData _1, bool _1)
	{
		m_itemIndex = _1;
		m_entryId = _1;
		m_data = _1;
		RefreshHero();
		RefreshEscorts(_1);
	}

	public void SetSelect(bool _1)
	{
		m_rootStateCtrl.SetToUIStateExtra(_1 ? "Selected" : "Unselected", false, false);
	}

	private void RefreshHero()
	{
		if (m_data != null && m_data.actor != null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_data.charId);
			if (configDataCharacterInfo != null)
			{
				m_heroImg.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath(m_data.actor._0024NIC()));
				m_heroNameTxt.text = configDataCharacterInfo.Name;
			}
			SetBg(m_data.actor._0024cFC());
		}
	}

	private void SetBg(ActorSign _1)
	{
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)_1);
		if (m_bgImg != null && configDataActorSignInfo != null)
		{
			m_bgImg.sprite = AssetUtility.GetSprite(configDataActorSignInfo.EscortBgRectIconPath);
		}
	}

	private void RefreshEscorts(bool _1)
	{
		m_escort1StateCtrl.SetActiveSafely(_1);
		m_escort2StateCtrl.SetActiveSafely(_1);
		if (_1)
		{
			if (m_data != null)
			{
				m_escort1StateCtrl.SetToUIStateExtra((m_data.guard1 != null) ? "Normal" : "Empty", true, false);
				m_escort2StateCtrl.SetToUIStateExtra((m_data.guard2 != null) ? "Normal" : "Empty", true, false);
			}
			else
			{
				m_escort1StateCtrl.SetToUIStateExtra("Empty", true, false);
				m_escort2StateCtrl.SetToUIStateExtra("Empty", true, false);
			}
		}
		m_redPointObj.SetActiveSafely(_1 && m_data != null && (m_data.guard1 == null || m_data.guard2 == null) && YunShanUIUtility.HasFreeEscort(m_entryId));
	}

	private void OnItemClick(UIControllerBase _1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}
}
