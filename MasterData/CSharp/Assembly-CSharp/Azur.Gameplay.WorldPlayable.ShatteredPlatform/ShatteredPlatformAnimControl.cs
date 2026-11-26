using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable.ShatteredPlatform;

public class ShatteredPlatformAnimControl
{
	private class CallbackWrapper
	{
		private readonly int m_PlayobjId;

		private readonly ShatteredPlatformAnimControl m_Owner;

		public CallbackWrapper(int playobjId, ShatteredPlatformAnimControl owner)
		{
			m_PlayobjId = playobjId;
			m_Owner = owner;
		}

		public void OnPlayEnd(string controllerName, string stateName)
		{
			m_Owner.OnVirtualStatePlaybackEnded(m_PlayobjId, stateName);
		}

		public void OnPlayCancel(string controllerName, string stateName)
		{
			m_Owner.OnVirtualStatePlaybackEnded(m_PlayobjId, stateName);
		}
	}

	private readonly Dictionary<int, ShatteredPlatformDirector> m_PlatformDirectors = new Dictionary<int, ShatteredPlatformDirector>();

	private readonly Dictionary<int, CallbackWrapper> m_CallbackWrappers = new Dictionary<int, CallbackWrapper>();

	private WorldItemVirtualStatesController m_FissureController;

	public void Init(Dictionary<int, PlayableObjectSpawner> playableObjPieces)
	{
		InitStateCb(playableObjPieces);
	}

	public void InitFissureController(WorldItemVirtualStatesController fissureController)
	{
		m_FissureController = fissureController;
	}

	public void SetAllSpAnimState(string initDataSpAnimIdle)
	{
		foreach (int key in m_PlatformDirectors.Keys)
		{
			SetSpAnimState(key, initDataSpAnimIdle);
		}
	}

	public void SetSpAnimState(int objId, string newState)
	{
		if (m_PlatformDirectors.TryGetValue(objId, out var value) && (bool)value)
		{
			if ((bool)value.Controller)
			{
				value.Controller.SetVirtualState(newState, forcePlay: true);
			}
			else
			{
				MJLog.LogError("【碎石平台动画】目标 {0} 未配置虚拟状态控制器", objId, ELogModule.Playable);
			}
		}
	}

	public void SetFissureAnimState(string stateName)
	{
		if ((bool)m_FissureController && !string.IsNullOrEmpty(stateName))
		{
			m_FissureController.SetVirtualState(stateName, forcePlay: true);
		}
	}

	private void InitStateCb(Dictionary<int, PlayableObjectSpawner> playableObjPieces)
	{
		if (playableObjPieces == null)
		{
			return;
		}
		foreach (KeyValuePair<int, PlayableObjectSpawner> playableObjPiece in playableObjPieces)
		{
			PlayableObjectSpawner value = playableObjPiece.Value;
			if (value != null)
			{
				InitEventCb(value);
				value.RegisterInstanceCreateCallback(OnSpObjectInstanceCreated, invokeCallbackIfCreated: true);
			}
		}
	}

	private void OnSpObjectInstanceCreated(AzurUnitInstanceComponentBase comp)
	{
		if (comp?.belongObject == null)
		{
			return;
		}
		int id = comp.belongObject.id;
		if (comp is WorldUnitInstanceComponent { entityHandle: not null } worldUnitInstanceComponent && worldUnitInstanceComponent.entityHandle.IsValid())
		{
			ShatteredPlatformDirector shatteredPlatformDirector = (worldUnitInstanceComponent.entityHandle.GetEntity<AliveEntity>()?.transform?.GetRawTransform())?.GetComponent<ShatteredPlatformDirector>();
			if (!shatteredPlatformDirector)
			{
				MJLog.LogError("【碎石平台】初始化中发现,射击目标找不到动画配置脚本: ShatteredPlatformDirector,请检查配置,子对象id:{0}", id, ELogModule.Playable);
			}
			else
			{
				m_PlatformDirectors.set_Item(id, shatteredPlatformDirector);
			}
		}
	}

	private void InitEventCb(PlayableObjectSpawner obj)
	{
		AzurUnit sealedUnit = obj.sealedUnit;
		if (sealedUnit != null)
		{
			WorldUnitVirtualStateComponent worldUnitVirtualStateComponent = sealedUnit.GetComponent<WorldUnitVirtualStateComponent>();
			if (worldUnitVirtualStateComponent == null)
			{
				worldUnitVirtualStateComponent = sealedUnit.AddComponent<WorldUnitVirtualStateComponent>();
			}
			if (!m_CallbackWrappers.TryGetValue(obj.id, out var value))
			{
				value = new CallbackWrapper(obj.id, this);
				m_CallbackWrappers.Add(obj.id, value);
			}
			worldUnitVirtualStateComponent.RegisterCallbacks(value.OnPlayEnd, value.OnPlayCancel);
		}
	}

	private void OnVirtualStatePlaybackEnded(int objId, string endedStateName)
	{
		if (m_PlatformDirectors.TryGetValue(objId, out var value))
		{
			string autoSwitchStateName = value.GetAutoSwitchStateName(endedStateName);
			if (!string.IsNullOrEmpty(autoSwitchStateName))
			{
				SetSpAnimState(objId, autoSwitchStateName);
			}
		}
	}
}
