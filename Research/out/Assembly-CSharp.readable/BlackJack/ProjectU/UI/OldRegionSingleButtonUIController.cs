using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OldRegionSingleButtonUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./BossImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossImage;

	[AutoBind("./BigBossImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bigBossImage;

	[AutoBind("./Stamp", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_stamp;

	public ConfigDataOldRegionLevelInfo ConfRegionLevelInfo { get; private set; }

	public bool IsPass { get; private set; }

	public bool CanIn { get; private set; }

	public event Action<OldRegionSingleButtonUIController> EventClickAction;

	public void ShowView(ConfigDataOldRegionLevelInfo p1)
	{
		ConfRegionLevelInfo = p1;
		m_bigBossImage.sprite = AssetUtility.GetSprite(p1.Icon);
		int p2 = 0;
		OldRegionUtils.GetBattleAchCount(p1.BattleSceneId, out var p3, out p2);
		IsPass = GameStaticVar.gamePlayer._0024Pbe(p1.ID);
		CanIn = OldRegionUtils.CanSinlgeLevelIn(p1);
		if (CanIn)
		{
			m_panelState.SetToUIStateExtra("Normal");
			m_stamp.SetActiveSafely(p3 == p2 && IsPass);
		}
		else
		{
			m_panelState.SetToUIStateExtra("Disable");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void SetSelected()
	{
		m_panelState.SetToUIStateExtra("Activate");
	}

	private void OnButtonClick()
	{
		if (EventClickAction != null)
		{
			EventClickAction(this);
		}
	}
}
