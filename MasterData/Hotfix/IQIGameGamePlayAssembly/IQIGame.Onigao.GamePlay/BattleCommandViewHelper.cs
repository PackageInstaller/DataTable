using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public static class BattleCommandViewHelper
{
	public static async UniTask Action(BattleRenderContrller ctrl, UnitView unit, ISerializeCustomPOD rData)
	{
		if (ctrl == null || rData == null)
		{
			return;
		}
		BattleData data = ctrl.data;
		if (!(rData is DamageResponse damageResponse))
		{
			if (!(rData is CureResponse cureResponse))
			{
				if (!(rData is TotemResponse rTotem))
				{
					if (rData is SummonResponse)
					{
						return;
					}
					if (!(rData is SkillEffectivePackageResponse rPackage))
					{
						if (!(rData is ImpactResponse rImpact))
						{
							if (rData is SkillCdResponse skillCdResponse && unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent).TryGetSkill(skillCdResponse.skillID, out var skill))
							{
								skill.cd = skillCdResponse.cd;
							}
						}
						else
						{
							if (rImpact.packageResp == null)
							{
								return;
							}
							for (int i = 0; i < rImpact.packageResp.packageResps.Count; i++)
							{
								ISerializeCustomPOD serializeCustomPOD = rImpact.packageResp.packageResps.get_Item(i)?.resp?.pod;
								if (serializeCustomPOD != null)
								{
									await Action(ctrl, unit, serializeCustomPOD);
								}
							}
						}
						return;
					}
					for (int i = 0; i < rPackage.packageResps.Count; i++)
					{
						ISerializeCustomPOD serializeCustomPOD2 = rPackage.packageResps.get_Item(i)?.resp?.pod;
						if (serializeCustomPOD2 != null)
						{
							await Action(ctrl, unit, serializeCustomPOD2);
						}
					}
				}
				else
				{
					if (rTotem.packageResp == null)
					{
						return;
					}
					for (int i = 0; i < rTotem.packageResp.Count; i++)
					{
						for (int j = 0; j < rTotem.packageResp.get_Item(i).packageResps.Count; j++)
						{
							ISerializeCustomPOD serializeCustomPOD3 = rTotem.packageResp.get_Item(i).packageResps.get_Item(j)?.resp?.pod;
							if (serializeCustomPOD3 != null)
							{
								await Action(ctrl, unit, serializeCustomPOD3);
							}
						}
					}
				}
			}
			else
			{
				UnitView unit2 = data.GetUnit(cureResponse.defender);
				string cureEffectBySkill = unit.GetComponent<EffectComponent>(ETComponentType.EffectComponent).GetCureEffectBySkill(cureResponse.configId);
				unit2.GetComponent<EffectComponent>(ETComponentType.EffectComponent).AddCureEffect(cureEffectBySkill);
				MsgDispatcher.Broadcast(MsgEventType.BattleView_TakeCure, cureResponse);
			}
		}
		else
		{
			UnitView unit3 = data.GetUnit(damageResponse.defender);
			OnHit(ctrl, damageResponse, unit, unit3);
		}
	}

	private static void OnHit(BattleRenderContrller ctrl, DamageResponse rDamage, UnitView rAttacker, UnitView rDefender)
	{
		if (!rDamage.dodge && rDefender != null && !rDamage.noHit)
		{
			int configID = rDamage.configID;
			CfgSkill cfgSkill = TableCenter.skill.Get(configID);
			if (cfgSkill == null)
			{
				return;
			}
			if (!rDamage.forbid)
			{
				rDefender.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).OnHit();
				if (cfgSkill.VibrationType > 0)
				{
					BattleClientUtil.CameraShake(ctrl.cameraCtrl.curVirtualCamera, (cfgSkill.VibrationType == 1) ? "Res/16_ScriptableConfig/Battle/CameraShake/BattleHit_1.asset" : "Res/16_ScriptableConfig/Battle/CameraShake/BattleHit_1.asset", 0.5f).Forget();
				}
			}
			string hitEffectBySkill = rAttacker.GetComponent<EffectComponent>(ETComponentType.EffectComponent).GetHitEffectBySkill(rDamage.damageType, configID);
			rDefender.GetComponent<EffectComponent>(ETComponentType.EffectComponent).AddHitEffect(hitEffectBySkill);
			int num = 0;
			if (cfgSkill.HitAudio > 0)
			{
				num = cfgSkill.HitAudio;
			}
			if (num > 0)
			{
				ManagerCenter.Audio.PlayAudioById(cfgSkill.HitAudio);
			}
		}
		MsgDispatcher.Broadcast(MsgEventType.BattleView_TakeDamage, rDamage);
	}
}
