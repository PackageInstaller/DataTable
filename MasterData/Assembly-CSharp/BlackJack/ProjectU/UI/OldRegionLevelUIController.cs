using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class OldRegionLevelUIController : UIControllerBase
{
	public Action<OldRegionLevelUIController> onSelect;

	public ConfigDataOldRegionCopyInfo mCfg;

	public bool mbLocked = true;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./Locked", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goLocked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickButton.AddClickListener(OnSelect);
		m_goLocked.SetActiveSafely(_1: false);
	}

	public void InitDefault()
	{
		mbLocked = true;
		mCfg = null;
		m_txtName.text = "";
		SetGrayState();
	}

	public void Show(ConfigDataOldRegionCopyInfo _1)
	{
		mCfg = _1;
		m_uiState.SetToUIStateExtra("Normal");
		IGamePlayerCompConditionBase gamePlayerCompConditionBase = ((GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer as IGamePlayerCompOwner)._0024ikD<IGamePlayerCompConditionBase>("Condition");
		mbLocked = !gamePlayerCompConditionBase._0024kkD(_1.OpenCondition, out var _);
		m_txtName.text = ConfigDataUtils._0024kGb(_1.NameDescStrKey);
	}

	public void OnSelect()
	{
		if (onSelect != null)
		{
			onSelect(this);
		}
	}

	public void SetSelected(bool _1)
	{
		m_uiState.SetToUIStateExtra(_1 ? "Selected" : "Normal");
	}

	public void SetGrayState()
	{
		m_uiState.SetToUIStateExtra("Gray");
	}
}
