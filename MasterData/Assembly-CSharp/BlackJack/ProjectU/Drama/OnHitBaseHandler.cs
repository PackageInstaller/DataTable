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

	public OnHitBaseHandler(DramaBase _1)
	{
		m_dramaBase = _1;
	}

	public virtual void OnStart()
	{
	}

	protected void InitDramaMorph(DramaTimeline _1, SceneActorBase _1, string _1)
	{
		foreach (DramaPlayMorphAnimation item in _1.FindDramas<DramaPlayMorphAnimation>())
		{
			if (item.Tag == _1)
			{
				item.SetActor(_1);
				item.Set("mute", _1: false);
			}
			else
			{
				item.Set("mute", _1: true);
			}
			item.ParseData();
		}
	}

	protected void MuteUnrelatedDrama(DramaTimeline _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (DramaBase item in _1.FindAllDramas())
		{
			if (!string.IsNullOrEmpty(item.Tag) && !item.Tag.StartsWith(DramaTag))
			{
				item.Set("mute", _1: true);
				item.ParseData();
			}
		}
	}

	protected int GetRandonIndex(int _1)
	{
		if (_1 <= 1)
		{
			return 0;
		}
		int num;
		if (m_lastRandonIndex < 0)
		{
			num = Random.Range(0, _1);
		}
		else
		{
			num = Random.Range(0, _1 - 1);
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

	protected void HandleBloodChange(BloodChangeWrap _1)
	{
		BattleActorInfoManager.Instance.UpdateActorHp(_1.ActorId, _1.BloodChange, _1.ShieldChange);
		if (_1.IsScenePerformance)
		{
			ActorDamageParam actorDamageParam = new ActorDamageParam
			{
				m_actorId = _1.ActorId,
				m_value = _1.ShowBloodChange + _1.ShowShieldChange,
				m_isDamage = _1.IsDamage,
				m_restraint = _1.Restraint,
				m_isCritical = _1.IsCritical,
				m_disableDamageNum = disableDamage,
				m_isDodge = _1.IsDodge,
				m_shieldRestore = _1.ShieldRestoreFlag,
				m_grid = _1.TargetGrid
			};
			Singleton<EventManager>.Instance._0024VNb(EventID.SceneBloodValueChange, actorDamageParam);
		}
		else if (BattleStaticVar.isInMainBattleState)
		{
			if (_1.BloodChange != 0 || _1.ShieldChange != 0)
			{
				Singleton<EventManager>.Instance._0024VNb(EventID.UpdateSceneActorBloodValue, _1.ActorId);
			}
			Singleton<EventManager>.Instance._0024wNb(EventID.CombatMultipleBloodChange, _1, disableDamage);
		}
	}
}
