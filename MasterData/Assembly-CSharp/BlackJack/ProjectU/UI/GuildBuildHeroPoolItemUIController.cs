using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBuildHeroPoolItemUIController : UIControllerBase
{
	public Action<GuildBuildHeroPoolItemUIController> EventOnHeroClick;

	public GuildBuildTeamUITask.GuildBuildTeamHeroUIData m_data;

	public int m_itemIndex;

	public int m_charId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heroItemButtonEx;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIStateController;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./HeadIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIconImage;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./BattleAsssitIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_battleAssitIconImage;

	[AutoBind("./LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValueText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_heroItemButtonEx", OnHeroItemClick);
	}

	public override void Clear()
	{
		base.Clear();
	}

	public void UpdateView(int _1, GuildBuildTeamUITask.GuildBuildTeamHeroUIData _1)
	{
		m_data = _1;
		m_itemIndex = _1;
		if (_1 == null || _1.sActor == null)
		{
			m_charId = 0;
			return;
		}
		m_charId = _1.sActor._0024QeC();
		UIUtility.SetSmallHeadIcon(m_headIconImage, m_qualityImage, m_charId);
		ActorSignCareerCtrl.SetInfo(m_data.sActor, m_propertyDummy);
		m_levelValueText.text = m_data.sActor._0024fbC().ToString();
		List<int> list = m_data.sActor._0024ZfC();
		if (m_data.sActor._0024aFC() && list.Count > 0)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(list.get_Item(0));
			m_battleAssitIconImage.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
			m_battleAssitIconImage.SetActiveSafely(_1: true);
		}
		else
		{
			m_battleAssitIconImage.SetActiveSafely(_1: false);
		}
		UpdateUIState();
	}

	public void UpdateUIState()
	{
		SetUIState(m_data.teamIndex);
	}

	private void SetUIState(int _1)
	{
		if (_1 < 0)
		{
			m_commonUIStateController.SetToUIStateExtra("Normal");
			return;
		}
		_1++;
		m_commonUIStateController.SetToUIStateExtra(_1.ToString());
	}

	private void OnHeroItemClick(UIControllerBase _1)
	{
		if (EventOnHeroClick != null)
		{
			EventOnHeroClick(this);
		}
	}
}
