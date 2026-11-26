using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class CellDungeonEntrustEntranceAbyss : CellDungeonEntrustEntrance
{
	private AbbysStore m_abyssStore;

	private string m_abyssTime;

	protected override void SetExtraInfo()
	{
		if (m_abyssStore == null)
		{
			m_abyssStore = StoreManager.GetStore<AbbysStore>();
		}
		if (m_abyssStore != null)
		{
			bool flag = !m_abyssStore.CheckRotationModeIsOpen();
			bool flag2 = !flag && !m_abyssStore.CheckModeIsUnlock(AbyssModeType.AbyssModeRotation);
			bool flag3 = flag | flag2;
			AbyssModeType abyssEntranceProgressMode = m_abyssStore.GetAbyssEntranceProgressMode(!flag3);
			progressDesc = m_abyssStore.GetAbyssModeName(abyssEntranceProgressMode);
			progressVal = StringTool.Format(TDWordsTable.Get("entrance_abbys_floor"), m_abyssStore.GetAbyssModePassedProgress(abyssEntranceProgressMode));
			timeRefreshInterval = 1f;
		}
	}

	protected override bool CountDownValid()
	{
		if (m_abyssStore == null)
		{
			m_abyssStore = StoreManager.GetStore<AbbysStore>();
		}
		if (m_abyssStore == null || !CheckRotationModeIsOpen())
		{
			return false;
		}
		m_abyssTime = m_abyssStore.GetRotateModeTimeStr();
		return !string.IsNullOrEmpty(m_abyssTime);
	}

	protected override string GetCountDownText()
	{
		return m_abyssTime;
	}

	protected override void Enter(Action<bool> onOpened)
	{
		PageAbbysMainOptions pageAbbysMainOptions = ClassManager.Get<PageAbbysMainOptions>();
		pageAbbysMainOptions.abbysMode = AbyssModeType.AbyssModeNull;
		pageAbbysMainOptions.playStar1Anim = true;
		UIManager.Open("pageAbbysMain", pageAbbysMainOptions, onOpened);
	}

	protected override void BindRed()
	{
		AzurWorld.RedDotMgr.RefreshRedDot("DungeonEntrustAbbys");
		AzurWorld.RedDotMgr.BindRedDotRenderer("DungeonEntrustAbbys", go_redDot);
	}

	public override void Created()
	{
		base.Created();
		AzurWorld.abbysManager.RegisterEvent(EAbbysEvents.RotationUpdate, OnRotationUpdate);
	}

	public override void OnClose()
	{
		AzurWorld.abbysManager.UnregisterEvent(EAbbysEvents.RotationUpdate, OnRotationUpdate);
		AzurWorld.RedDotMgr.UnBindRedDotRenderer("DungeonEntrustAbbys");
		base.OnClose();
	}

	private void OnRotationUpdate(EAbbysEvents id, VarList args)
	{
		if (bind != null && !(config == null))
		{
			if (m_abyssStore == null)
			{
				m_abyssStore = StoreManager.GetStore<AbbysStore>();
			}
			if (m_abyssStore != null)
			{
				m_abyssStore.ReqLevelData(_OnLevelDataRefreshed);
			}
		}
	}

	private void _OnLevelDataRefreshed()
	{
		if (bind != null && !(config == null))
		{
			_RefreshAll();
		}
	}

	private bool CheckRotationModeIsOpen()
	{
		return m_abyssStore.CheckRotationModeIsOpen();
	}
}
