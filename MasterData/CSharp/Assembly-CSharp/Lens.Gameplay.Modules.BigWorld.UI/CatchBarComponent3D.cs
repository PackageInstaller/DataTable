using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class CatchBarComponent3D : CommonBarComponent3D
{
	public RectTransform preCatchNode;

	public RectTransform preCatchLine;

	public LImage catchIcon;

	public LImage catchEffectImage;

	public Animation catchAnimation;

	public string anim_battle_HP_capture_ready = "anim_battle_HP_capture_ready";

	private bool m_PetCatchUnlock;

	private bool m_useCatch;

	private MonsterData m_monsterData;

	private float m_catchHp;

	private bool m_CatchAnimalPlay;

	public override void Init(IHeadInfoComponent parent)
	{
		base.Init(parent);
		AliveEntity entity = m_aliveEntity.GetEntity<AliveEntity>();
		bool flag = TDGameTable.QueryBool(ConstType.PET_CATCH_ICON_DISPALY);
		m_PetCatchUnlock = WorldAdapter.GetSystemUnlock(1006);
		m_monsterData = entity.data as MonsterData;
		m_useCatch = flag && m_monsterData != null && m_monsterData.catchProperty.IsCatchMonster && m_PetCatchUnlock;
		preCatchNode.gameObject.SetActive(m_useCatch);
		if (m_useCatch)
		{
			entity.data.aliveProperty.RegisterSpHpChangeEvent(OnPropertyChange);
			catchEffectImage.color = Color.white;
			m_catchHp = (float)m_monsterData.catchProperty.catchHP / 10000f * m_monsterData.aliveProperty.maxHp;
			m_CatchAnimalPlay = false;
			UpdateCatchLine();
		}
		else
		{
			SetCatchState(canCatch: false);
		}
	}

	public void SetCatchState(bool canCatch)
	{
		catchIcon.enabled = canCatch;
	}

	public override void MonoUpdate()
	{
		base.MonoUpdate();
		if (m_useCatch)
		{
			SetCatchState(m_monsterData.catchProperty.catchState == MonsterCatchProperty.ECatchState.CanCatch);
		}
		else
		{
			SetCatchState(canCatch: false);
		}
	}

	private void OnPropertyChange(EAliveSpHpChangeType arg1, int arg2)
	{
		if (arg1 == EAliveSpHpChangeType.MaxHpChange || arg1 == EAliveSpHpChangeType.HpChange)
		{
			UpdateCatchLine();
		}
	}

	private void UpdateCatchEffShow(int _curHp = 0)
	{
		if (m_catchHp != 0f && m_useCatch && (float)_curHp <= m_catchHp && catchAnimation != null && !m_CatchAnimalPlay)
		{
			catchAnimation.Play(anim_battle_HP_capture_ready);
			m_CatchAnimalPlay = true;
		}
	}

	public override void OnReceiveOtherComponentEvent(EBattleHeadInfoEventType type)
	{
		switch (type)
		{
		case EBattleHeadInfoEventType.HpToShield:
			gameObject.SetActive(value: false);
			break;
		case EBattleHeadInfoEventType.ShieldToHp:
			gameObject.SetActive(value: true);
			break;
		}
	}

	public override void Release()
	{
		base.Release();
		AliveEntity aliveEntity = m_aliveEntity?.GetEntity<AliveEntity>();
		if (m_useCatch)
		{
			aliveEntity?.data.aliveProperty.RemoveSpHpChangeEvent(OnPropertyChange);
		}
		m_useCatch = false;
		m_PetCatchUnlock = false;
		m_monsterData = null;
		m_CatchAnimalPlay = false;
	}

	private void UpdateCatchLine()
	{
		if (m_useCatch)
		{
			Vector2 vector = Vector2.one * 0.5f;
			vector.x = (float)m_monsterData.catchProperty.catchHP / 10000f;
			preCatchLine.anchorMin = vector;
			preCatchLine.anchorMax = vector;
			preCatchLine.anchoredPosition = Vector2.zero;
			AliveEntity entity = m_aliveEntity.GetEntity<AliveEntity>();
			UpdateCatchEffShow(Mathf.FloorToInt(entity.data.aliveProperty.hp));
		}
	}
}
