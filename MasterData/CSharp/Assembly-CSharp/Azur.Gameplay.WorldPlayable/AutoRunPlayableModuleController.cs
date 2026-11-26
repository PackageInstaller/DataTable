using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public class AutoRunPlayableModuleController : PlayableUnitComponent
{
	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
	}

	public override void OnPlayableNodeInitialized()
	{
		CheckAndAddPlayableModule();
	}

	public override void OnPlayableStopped()
	{
		playableUnit.DestroyPlayableNode();
	}

	public void StartPlayable()
	{
		StartPlayableInternal();
	}

	private void StartPlayableInternal()
	{
		PlayableUnit playableUnit = base.playableUnit;
		if (playableUnit == null || !playableUnit.isDisableNodeAoiMode)
		{
			MJLog.LogError("玩法{0}的实例创建是aoi控制的,不允许走自动状态控制", base.playableUnit.id, ELogModule.Playable);
		}
		else if (base.playableUnit.node == null)
		{
			base.playableUnit.CreatePlayableNode();
		}
		else
		{
			CheckAndAddPlayableModule();
		}
	}

	private void CheckAndAddPlayableModule()
	{
		PlayableModuleComponent playableModuleComponent = playableUnit?.GetComponent<PlayableModuleComponent>();
		if (playableModuleComponent == null)
		{
			return;
		}
		EPlayableType id = (EPlayableType)playableUnit.playableTypeConfig.id;
		if (!PlayableModuleFactory.PlayableTypeModuleDic.TryGetValue(id, out var value))
		{
			MJLog.LogError("玩法类型:{0},尚不支持按照玩法类型添加模块,玩法id{1}", (EPlayableType)playableUnit.playableTypeConfig.id, playableUnit.id, ELogModule.Playable);
			return;
		}
		bool flag = false;
		if (!playableModuleComponent.TryGetPlayableModule(value, out var module))
		{
			if (!PlayableModuleFactory.TypeModuleProduceFuncDic.TryGetValue(id, out var value2))
			{
				MJLog.LogError("玩法类型:{0},尚不支持按照玩法类型添加模块,玩法id{1}", (EPlayableType)playableUnit.playableTypeConfig.id, playableUnit.id, ELogModule.Playable);
				return;
			}
			module = value2?.Invoke();
			if (module == null)
			{
				return;
			}
		}
		else
		{
			flag = true;
		}
		module.UnregisterOnStopEvent(OnPlayableModuleStop);
		module.RegisterOnStopEvent(OnPlayableModuleStop);
		if (!flag)
		{
			playableModuleComponent.AddPlayableModule(module);
		}
		if (module is ISelfInitFromParam { isInitialized: false } selfInitFromParam)
		{
			selfInitFromParam.InitializeFromParam();
		}
		if (!playableUnit.isRunning)
		{
			AzurWorld.PlayableUnitMgr.TryStartPlayable(playableUnit);
		}
	}

	private void OnPlayableModuleStop(IPlayableModule module, bool isSuccess)
	{
		if (playableUnit.isRunning)
		{
			if (isSuccess)
			{
				PlayableUnitHelper.SetPlayableUnitFinish(playableUnit);
			}
			else
			{
				AzurWorld.PlayableUnitMgr.TryStopPlayable(playableUnit);
			}
		}
	}
}
