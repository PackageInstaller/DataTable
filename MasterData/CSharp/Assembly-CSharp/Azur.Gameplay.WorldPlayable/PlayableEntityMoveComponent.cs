using System;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableEntityMoveComponent : PlayableObjectComponent
{
	private ItemMoveConst.EMoveNavigatorType m_NavigatorType;

	private NavigateInitData m_NavigatorData;

	private ItemMoveConst.EItemMoveEngineType m_EngineType;

	private MoveEngineInitData m_EngineData;

	private bool m_IsExtra;

	private int m_MoveId = -1;

	private Action<bool> m_OnMoveDoneCb;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		m_MoveId = -1;
		m_NavigatorData = null;
		m_EngineData = null;
		m_IsExtra = false;
		m_OnMoveDoneCb = null;
	}

	public void SetNavigator(ItemMoveConst.EMoveNavigatorType navigatorType, NavigateInitData navigatorData)
	{
		m_NavigatorType = navigatorType;
		m_NavigatorData = navigatorData;
	}

	public void SetMoveEngine(ItemMoveConst.EItemMoveEngineType engineType, MoveEngineInitData engineData)
	{
		m_EngineType = engineType;
		m_EngineData = engineData;
	}

	public void SetIsExtra(bool isExtra)
	{
		m_IsExtra = isExtra;
	}

	public void StartItemMove(Action<bool> onMoveDoneCb = null)
	{
		m_OnMoveDoneCb = onMoveDoneCb;
		if (!playableObjectBase.TryGetWorldEntity(out var entityHandle))
		{
			MJLog.LogError("PlayableEntityMoveComponent StartItemMove: PlayableObjectBase TryGetWorldEntity failed");
			OnMoveDone(complete: false);
			return;
		}
		entityHandle.entity.GetAddSystem<WorldItemMoveSystem>();
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue(ItemMoveConst.IS_MAIN, !m_IsExtra);
		commonArgs.SetValue(ItemMoveConst.NAVIGATOR_TYPE, m_NavigatorType);
		commonArgs.SetValue(ItemMoveConst.NAVIGATOR_DATA, m_NavigatorData);
		commonArgs.SetValue(ItemMoveConst.ENGINE_TYPE, m_EngineType);
		commonArgs.SetValue(ItemMoveConst.ENGINE_DATA, m_EngineData);
		commonArgs.SetValue<Action<bool>>(ItemMoveConst.MOVE_DONE_CB, OnMoveDone);
		entityHandle.entity.Transmit(ETransmitType.WorldItemStartMove, commonArgs);
		m_MoveId = commonArgs.GetValue<int>(ItemMoveConst.MOVE_ID);
		commonArgs.Free();
	}

	private void OnMoveDone(bool complete)
	{
		m_OnMoveDoneCb?.Invoke(complete);
		m_OnMoveDoneCb = null;
	}
}
