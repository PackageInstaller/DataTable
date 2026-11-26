using System.Collections.Generic;
using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.ItemBehaviour;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class TornadoItem : ItemEntity
{
	private List<(int hitCount, int skillSlot)> m_hitSkills = new List<(int, int)>();

	private List<(float hpPercent, int skillSlot)> m_hpPercentSkills = new List<(float, int)>();

	private int m_hitCount;

	private int m_lastHpIndex = -1;

	private string m_hitFx = "12_500324_064";

	private string m_deadFx = "12_500324_065";

	public new bool isAlive
	{
		get
		{
			if (data.aliveState == EEntityAliveState.Alive)
			{
				return !data.summonProperty.summonAgent.dead;
			}
			return false;
		}
	}

	public override void OnBorn()
	{
		base.OnBorn();
		if (data.isMainControl)
		{
			handler.onCommonDamageRecordHandler.Add(OnCommonDamageRecord);
			if (BindHandle.GetEntity<AliveEntity>()?.data != null)
			{
				model.agentProxy.Get<RenderBevAgent>().ApplyLayerIndex(7, ERenderLayer.Default);
				m_hitCount = 0;
				m_lastHpIndex = -1;
				CastSkill(1);
			}
		}
	}

	public void CastSkill(int slot)
	{
		data.behaviourData.SetValue("skillSlot", slot);
		data.behaviourData.SetValue("skillCastPos", data.GetPosition());
		ItemBehaviourUtil.CastSkill(this);
	}

	public override void OnReset()
	{
		m_lastHpIndex = -1;
		m_hitSkills.Clear();
		m_hpPercentSkills.Clear();
		m_hitCount = 0;
		m_animator = null;
		handler.onCommonDamageRecordHandler.Remove(OnCommonDamageRecord);
		base.OnReset();
	}

	private void OnCommonDamageRecord(DamageRecord record)
	{
		MediaPackUtility.MediaPackPlay(m_hitFx, _bindHandle, 3f, EEffectBindType.Local);
		m_hitCount++;
		foreach (var (num, slot) in m_hitSkills)
		{
			if (m_hitCount == num)
			{
				CastSkill(slot);
				break;
			}
		}
		float num2 = data.aliveProperty.LocalHp / data.aliveProperty.maxHp * 100f;
		for (int i = m_lastHpIndex + 1; i < m_hpPercentSkills.Count; i++)
		{
			var (num3, slot2) = m_hpPercentSkills.get_Item(i);
			if (num2 <= num3)
			{
				m_lastHpIndex = i;
				CastSkill(slot2);
				break;
			}
		}
		if (data.aliveProperty.hp <= 0f && isAlive)
		{
			MediaPackUtility.MediaPackPlayOnPosition(m_deadFx, 3f, data.transform.position, data.transform.rotation);
			OnDead();
		}
	}

	protected override void LoadConfig()
	{
		base.LoadConfig();
		m_hitSkills.Clear();
		m_hpPercentSkills.Clear();
		m_hitFx = data.behaviourData.GetValue<string>("HitFx") ?? m_hitFx;
		m_deadFx = data.behaviourData.GetValue<string>("DeadFx") ?? m_deadFx;
		string[] array = data.behaviourData.GetValue<string>("HitCounts")?.Split('_');
		string[] array2 = data.behaviourData.GetValue<string>("HitCountSkills")?.Split('_');
		int num = Mathf.Min(array?.Length ?? 0, array2?.Length ?? 0);
		for (int i = 0; i < num; i++)
		{
			if (int.TryParse(array[i], out var result) && int.TryParse(array2[i], out var result2))
			{
				m_hitSkills.Add((result, result2));
			}
		}
		m_hitSkills.Sort(((int hitCount, int skillSlot) a, (int hitCount, int skillSlot) b) => a.hitCount.CompareTo(b.hitCount));
		string[] array3 = data.behaviourData.GetValue<string>("HpPercents")?.Split('_');
		string[] array4 = data.behaviourData.GetValue<string>("HpPercentSkills")?.Split('_');
		num = Mathf.Min(array3?.Length ?? 0, array4?.Length ?? 0);
		for (int num2 = 0; num2 < num; num2++)
		{
			if (float.TryParse(array3[num2], out var result3) && int.TryParse(array4[num2], out var result4))
			{
				m_hpPercentSkills.Add((result3, result4));
			}
		}
		m_hpPercentSkills.Sort(((float hpPercent, int skillSlot) a, (float hpPercent, int skillSlot) b) => b.hpPercent.CompareTo(a.hpPercent));
	}
}
