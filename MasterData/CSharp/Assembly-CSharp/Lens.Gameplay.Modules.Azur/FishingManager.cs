using System;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public class FishingManager : BasePlay
{
	public int heroConfigId;

	public int fishingInteractiveEntityId;

	public bool isFishing;

	private FishingPlayerUnitAdapter m_UnitAdapter;

	private Action m_CallBack;

	protected PlayerManager m_PlayerMgr => AzurWorld.playerMgr;

	public FishingPlayerUnitAdapter unitAdapter => m_UnitAdapter;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		if (AzurWorld.playerMgr.myPlayerUnitAdapter != null)
		{
			AzurWorld.playerMgr.myPlayerUnitAdapter.pause = false;
		}
		DisposePlayerUnitAdapter();
		ReqFishingPlay(isEnter: false);
	}

	public void CreatePlayerUnitAdapter(Action callBack)
	{
		m_CallBack = callBack;
		if (m_UnitAdapter == null)
		{
			m_UnitAdapter = new FishingPlayerUnitAdapter();
			m_UnitAdapter.Create(m_PlayerMgr.myPlayerUnitAdapter.playerId);
		}
		AzurWorld.playerMgr.myPlayerUnitAdapter.pause = true;
		m_UnitAdapter.SwitchToFormationMainControl(m_CallBack);
	}

	public void DisposePlayerUnitAdapter()
	{
		if (m_UnitAdapter != null)
		{
			m_UnitAdapter.Dispose();
			m_UnitAdapter = null;
		}
		m_CallBack = null;
	}

	public void EnterOrLeaveFishing(bool isEnter, Action callback = null)
	{
		isFishing = isEnter;
		ReqFishingPlay(isEnter);
		callback?.Invoke();
	}

	private void ReqFishingPlay(bool isEnter, OnNetMsgCallback callback = null)
	{
		(EntityManager.MainPlayer?.GetEntity<PlayerEntity>())?.Transmit(ETransmitType.PlayableOperateIdleBehavior, null);
	}
}
