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

	public void ShowView(ConfigDataOldRegionLevelInfo _1)
	{
		ConfRegionLevelInfo = _1;
		m_bigBossImage.sprite = AssetUtility.GetSprite(_1.Icon);
		int _2 = 0;
		OldRegionUtils.GetBattleAchCount(_1.BattleSceneId, out var _3, out _2);
		IsPass = GameStaticVar.gamePlayer._0024Nae(_1.ID);
		CanIn = OldRegionUtils.CanSinlgeLevelIn(_1);
		if (CanIn)
		{
			m_panelState.SetToUIStateExtra("Normal");
			m_stamp.SetActiveSafely(_3 == _2 && IsPass);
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
