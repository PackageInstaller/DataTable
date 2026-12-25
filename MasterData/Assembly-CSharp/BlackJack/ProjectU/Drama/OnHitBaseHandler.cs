using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public abstract class OnHitBaseHandler
{
	protected DramaBase m_dramaBase;

	private static int m_lastRandonIndex = -1;

	public bool disableDamage;

	public bool disableEffect;

	public bool disableAnim;

	public bool disableDamageZero;

	public bool disableDamageZeroFriend;

	public int originAttackerId;

	public bool disableAllPerformance;

	public int targetId;

	public bool IsEnd { get; set; }

	protected virtual string DramaTag => "";

	public OnHitBaseHandler(DramaBase p1)
	{
		m_dramaBase = p1;
	}

	public virtual void OnStart()
	{
	}

	protected void InitDramaMorph(DramaTimeline p1, SceneActorBase p2, string p3)
	{
		foreach (DramaPlayMorphAnimation item in p1.FindDramas<DramaPlayMorphAnimation>())
		{
			if (item.Tag == p3)
			{
				item.SetActor(p2);
				item.Set("mute", p2: false);
			}
			else
			{
				item.Set("mute", p2: true);
			}
			item.ParseData();
		}
	}

	protected void MuteUnrelatedDrama(DramaTimeline p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (DramaBase item in p1.FindAllDramas())
		{
			if (!string.IsNullOrEmpty(item.Tag) && !item.Tag.StartsWith(DramaTag))
			{
				item.Set("mute", p2: true);
				item.ParseData();
			}
		}
	}

	protected int GetRandonIndex(int p1)
	{
		if (p1 <= 1)
		{
			return 0;
		}
		int num;
		if (m_lastRandonIndex < 0)
		{
			num = Random.Range(0, p1);
		}
		else
		{
			num = Random.Range(0, p1 - 1);
			if (num >= m_lastRandonIndex)
			{
				num++;
			}
		}
		m_lastRandonIndex = num;
		return num;
	}

	public virtual void Tick()
	{
	}

	protected void HandleBloodChange(BloodChangeWrap p1)
	{
		BattleActorInfoManager.Instance.UpdateActorHp(p1.ActorId, p1.BloodChange, p1.ShieldChange);
		if (p1.IsScenePerformance)
		{
			ActorDamageParam p2 = new ActorDamageParam
			{
				m_actorId = p1.ActorId,
				m_value = p1.ShowBloodChange + p1.ShowShieldChange,
				m_isDamage = p1.IsDamage,
				m_restraint = p1.Restraint,
				m_isCritical = p1.IsCritical,
				m_disableDamageNum = disableDamage,
				m_isDodge = p1.IsDodge,
				m_shieldRestore = p1.ShieldRestoreFlag,
				m_grid = p1.TargetGrid
			};
			Singleton<EventManager>.Instance._0024BOb(EventID.SceneBloodValueChange, p2);
		}
		else if (BattleStaticVar.isInMainBattleState)
		{
			if (p1.BloodChange != 0 || p1.ShieldChange != 0)
			{
				Singleton<EventManager>.Instance._0024BOb(EventID.UpdateSceneActorBloodValue, p1.ActorId);
			}
			Singleton<EventManager>.Instance._0024cOb(EventID.CombatMultipleBloodChange, p1, disableDamage);
		}
	}
}
