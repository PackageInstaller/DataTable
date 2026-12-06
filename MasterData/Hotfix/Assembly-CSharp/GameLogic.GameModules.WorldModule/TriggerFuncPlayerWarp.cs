using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncPlayerWarp : TriggerFunc
{
	private CameraPath _pathCam;

	public override void Dispose()
	{
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		Character me = Singleton<CharacterManager>.Get().Target;
		if (me == null || me.ActiveModel == null)
		{
			return false;
		}
		DCombater dcPlayer = Singleton<DCombatManager>.Get().GetCombater(me.RemoteSerial);
		if (dcPlayer == null)
		{
			return false;
		}
		if (_trigger == null)
		{
			return false;
		}
		if (_param.GetGameObject(0) == null)
		{
			return false;
		}
		GameObject posPlayerTo = _param.GetGameObject(0);
		GameObject gameObject = _param.GetGameObject(1);
		GameObject newRouter = _param.GetGameObject(2);
		float time = _param.GetFloat(0);
		float num = _param.GetFloat(1);
		float num2 = _param.GetFloat(2);
		float num3 = _param.GetFloat(3);
		float time2 = _param.GetFloat(4);
		AssetPath assetPath = _param.GetAssetPath(0);
		AssetPath effectEnd = _param.GetAssetPath(1);
		int oriLayer = me.ActiveModel.gameObject.layer;
		if (oriLayer == 31)
		{
			return true;
		}
		dcPlayer.SetState(DCombatDefine.State.Move);
		me.Stop();
		Singleton<SignalManager>.Get().Find<Signal_Input__Enable>()?.Invoke(enable: false);
		if (gameObject != null)
		{
			MonoSingleton<WorldCameraCradle>.Get().ChangeBlendTime("MainVC", "VC_Patrol", num3);
			MonoSingleton<WorldCameraCradle>.Get().ChangeBlendTime("VC_Patrol", "MainVC", time2);
			MonoSingleton<WorldCameraCradle>.Get().SwitchVC(gameObject, "VC_Patrol");
		}
		if (!string.IsNullOrEmpty(assetPath))
		{
			CommonEffect commonEffect = MonoSingleton<EffectMgr>.Get().PlayEffect(assetPath, null);
			if (commonEffect != null && me != null)
			{
				commonEffect.transform.position = me.Position;
			}
		}
		GameTimer.Create(time, null, () =>
		{
			if (me != null && me.ActiveModel != null)
			{
				Misc.SetLayer(me.ActiveModel.ListNodeNeedChangelayer, 31);
				dcPlayer.SetEffectShow(in_show: false);
			}
		});
		GameTimer.Create(num3 + num, null, () =>
		{
			if (me != null && me.ActiveModel != null)
			{
				Misc.SetLayer(me.ActiveModel.ListNodeNeedChangelayer, oriLayer);
				dcPlayer.SetEffectShow(in_show: true);
			}
			Singleton<SignalManager>.Get().Find<Signal_Input__Enable>()?.Invoke(enable: true);
		});
		GameTimer.Create(num3, null, () =>
		{
			if (me != null && me.ActiveModel != null)
			{
				me.ActiveModel.Hop(posPlayerTo.transform.position, keepDir: true, rayCheck: false, me.ActiveModel.useMonsterBarrier);
			}
			if (newRouter != null)
			{
				MonoSingleton<WorldCameraCradle>.Get().SwitchVC(newRouter);
			}
		});
		GameTimer.Create(num3 + num2, null, () =>
		{
			if (me != null)
			{
				CommonEffect commonEffect2 = MonoSingleton<EffectMgr>.Get().PlayEffect(effectEnd, null);
				if (commonEffect2 != null)
				{
					commonEffect2.transform.position = me.Position;
				}
			}
		});
		return true;
	}

	public override void CharacterExit(Character character, Collider other)
	{
	}

	public override void ColliderEnter(Collider other)
	{
	}

	public override void ColliderExit(Collider other)
	{
	}
}
