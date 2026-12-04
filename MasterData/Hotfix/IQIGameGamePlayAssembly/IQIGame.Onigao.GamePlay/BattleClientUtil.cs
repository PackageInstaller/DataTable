using System;
using System.Collections.Generic;
using System.Threading;
using CfgTable;
using Cinemachine;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class BattleClientUtil
{
	public static bool IsEditorMode => false;

	public static GameObject CreateGameobject(GameObject rPrefab, Transform rParnet = null, string rName = null)
	{
		GameObject gameObject = null;
		gameObject = ((!rParnet) ? rPrefab.Instantiate() : UnityExtension.Instantiate(rPrefab, rParnet));
		if (!string.IsNullOrEmpty(rName))
		{
			gameObject.name = rName;
		}
		return gameObject;
	}

	public static void SafeDestroy(UnityEngine.Object rObj)
	{
		if ((bool)rObj)
		{
			UnityExtension.SafeDestroy(rObj);
		}
	}

	public static string GetHitEffectNameByDamageType(EDamageType rType)
	{
		string empty = string.Empty;
		return rType switch
		{
			EDamageType.Physical => "FX_Hit_Physics", 
			EDamageType.Magic => "FX_Hit_Magic", 
			EDamageType.Ice => "FX_Hit_Ice", 
			EDamageType.Electricity => "FX_Hit_Light", 
			EDamageType.Fire => "FX_Hit_Fire", 
			_ => "FX_Hit_Physics", 
		};
	}

	public static Vector3 ScreenDirToWorld(Quaternion cameraRot, Vector2 dir)
	{
		Vector3 result = Vector3.zero;
		if (dir != Vector2.zero)
		{
			result = cameraRot * Vector3.forward * dir.y + cameraRot * Vector3.right * dir.x;
			result.y = 0f;
		}
		return result;
	}

	public static void SetEntityDriverToUnitView(EntityDriver rDriver, UnitView rUnitView)
	{
		Singleton<BattleManager>.Instance.ctrl.data.SetDriverToUnit(rDriver, rUnitView);
	}

	public static UnitView GetUnitViewByEntityDriver(EntityDriver rDriver)
	{
		if (Singleton<BattleManager>.Instance.ctrl != null && Singleton<BattleManager>.Instance.ctrl.data.TryGetUnitByDriver(rDriver, out var unit))
		{
			return unit;
		}
		return null;
	}

	public static Vector3 Vector3Rotate(Vector3 v3, Vector3 rot)
	{
		rot.y = 0f;
		float num = Mathf.Acos(Vector3.Dot(rot.normalized, Vector3.forward)) * 180f / (float)Math.PI;
		if (rot.x < 0f)
		{
			num = 360f - num;
		}
		return Quaternion.AngleAxis(num, Vector3.up) * v3;
	}

	public static async UniTaskVoid DelayInvoke(int time, Action action)
	{
		try
		{
			await Singleton<TimerManager>.Instance.StartOneTimer((float)time / 1000f).AwaitTimer();
			action?.Invoke();
		}
		catch (OperationCanceledException)
		{
		}
	}

	public static void Throw(this CancellationTokenSource cancel)
	{
		try
		{
			throw new OperationCanceledException(cancel.Token);
		}
		catch (ObjectDisposedException)
		{
		}
	}

	public static async UniTaskVoid CameraShake(CinemachineVirtualCamera camera, string config, float duration)
	{
		CinemachineBasicMultiChannelPerlin noise = camera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
		if (noise == null)
		{
			noise = camera.AddCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
			noise.m_NoiseProfile = null;
		}
		NoiseSettings rShakeConfig = (noise.m_NoiseProfile = await BattleScriptableLoader.LoadNoiseConfig(config));
		await Singleton<TimerManager>.Instance.StartOneTimer(duration).AwaitTimer();
		if (camera != null && noise != null && rShakeConfig != null && noise.m_NoiseProfile == rShakeConfig)
		{
			noise.m_NoiseProfile = null;
		}
	}

	public static void GetSkillSlotData(List<SkillViewComponent.SkillView> skills, SkillViewComponent.SkillView[] slots)
	{
		for (int i = 0; i < slots.Length; i++)
		{
			slots[i] = null;
		}
		for (int j = 0; j < skills.Count; j++)
		{
			SkillViewComponent.SkillView skillView = skills.get_Item(j);
			CfgSkill cfgSkill = TableCenter.skill.Get(skillView.skillID);
			if (cfgSkill == null)
			{
				continue;
			}
			int num = cfgSkill.SkillSlot - 1;
			int skillSlotPriiority = cfgSkill.SkillSlotPriiority;
			if (num >= 0 && num < slots.Length)
			{
				SkillViewComponent.SkillView skillView2 = slots[num];
				int num2 = -1;
				if (skillView2 != null)
				{
					num2 = TableCenter.skill.Get(skillView2.skillID).SkillSlotPriiority;
				}
				if (num2 < skillSlotPriiority)
				{
					slots[num] = skillView;
				}
			}
		}
	}

	public static int GetBgmByMonsterTeam(BattleTeamViewPOD teamPod)
	{
		int result = 0;
		for (int i = 0; i < teamPod.unsafe_units.Count; i++)
		{
			BattleUnitViewPOD battleUnitViewPOD = teamPod.unsafe_units.get_Item(i);
			if (battleUnitViewPOD.unitType == 1)
			{
				CfgMonster cfgMonster = TableCenter.monster.Get(battleUnitViewPOD.configID);
				if (cfgMonster.BossBgm != 0)
				{
					return cfgMonster.BossBgm;
				}
			}
		}
		return result;
	}
}
