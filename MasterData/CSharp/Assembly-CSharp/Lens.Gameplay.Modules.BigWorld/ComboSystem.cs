using Azur.Gameplay.Core.Net;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.Modules.BigWorld;

public class ComboSystem : IUpdate, ISystem, IClass, ITransmit
{
	private float cdTime = 3f;

	private float holdTime = 3f;

	private int comboCount;

	private float totalDamage;

	private bool isComboing;

	private float lastComboTime;

	private float disappearStarTime;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "ComboSystem";

	public bool isUpdateFrameAble { get; } = true;

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		using (new ProfilerScopeName("ComboSystem::OnUpdate"))
		{
			if (isComboing && TimeManager.globalTime - lastComboTime > cdTime)
			{
				ComboInterrupt();
			}
			if (disappearStarTime != 0f && TimeManager.globalTime - disappearStarTime > holdTime)
			{
				disappearStarTime = 0f;
				ExternalManager.DispatchEvent(EExternalEventType.ComboDisappear);
				AzurWorld.UIBattleDataMgr.SetComboEventArgs(null);
			}
		}
	}

	public void OnLateUpdate()
	{
	}

	public void OnReset()
	{
		cdTime = 3f;
		holdTime = 3f;
		comboCount = 0;
		totalDamage = 0f;
		isComboing = false;
		lastComboTime = 0f;
		disappearStarTime = 0f;
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		cdTime = BattleConfigManager.Data.comboTime;
		holdTime = BattleConfigManager.Data.comboHoldTime;
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.ComboAttack)
		{
			DamageRecordTransmitArgs damageRecordTransmitArgs = args as DamageRecordTransmitArgs;
			if (damageRecordTransmitArgs.damagedCamp == ECampType.Monster)
			{
				bool flag = false;
				if (!isComboing)
				{
					isComboing = true;
					CSComboStart data = ProtoFactory.Get<CSComboStart>();
					NetManager.SendMessage(CSProtoIDType.CSProtoComboStart, data);
				}
				comboCount++;
				flag = true;
				lastComboTime = TimeManager.globalTime;
				disappearStarTime = 0f;
				if (isComboing && disappearStarTime == 0f)
				{
					totalDamage += damageRecordTransmitArgs.damage;
					ComboEventArgs e = ClassManager.Get<ComboEventArgs>();
					e.comboCount = comboCount;
					e.totalDamange = totalDamage;
					ComboPlayVoice(comboCount);
					ExternalManager.DispatchEvent(EExternalEventType.RefreshCombo, e);
					AzurWorld.UIBattleDataMgr.SetComboEventArgs(e);
					ClassManager.Free(e);
					if (flag)
					{
						if (comboCount == 30)
						{
							MediaPackUtility.CustomMediaPackPlay(EntityManager.ControllingEntity, EMediaPackBattleEvent.Maximum30Combo);
						}
						if (comboCount == 100)
						{
							MediaPackUtility.CustomMediaPackPlay(EntityManager.ControllingEntity, EMediaPackBattleEvent.Maximum100Combo);
						}
					}
				}
			}
		}
		if (type == ETransmitType.ControllingEntityHited && isComboing)
		{
			ComboInterrupt();
		}
		if (type == ETransmitType.FightExit)
		{
			ComboInterrupt();
		}
	}

	private void ComboPlayVoice(int _count)
	{
		AliveVoiceManager.PlayOtherEntityVoice(ETransmitType.ComboNumChange, new GenericIntTransmitArgs
		{
			value = _count
		});
	}

	private void ComboInterrupt()
	{
		CSComboEnd cSComboEnd = ProtoFactory.Get<CSComboEnd>();
		cSComboEnd.comboNum = (uint)comboCount;
		cSComboEnd.comboDamage = (ulong)totalDamage;
		NetManager.SendMessage(CSProtoIDType.CSProtoComboEnd, cSComboEnd);
		isComboing = false;
		comboCount = 0;
		totalDamage = 0f;
		disappearStarTime = TimeManager.globalTime;
	}
}
