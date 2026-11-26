using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class LeaveTipComponent : CommonBarComponent3D
{
	public enum ELeaveTipState
	{
		None,
		Nearing,
		ReturnBack
	}

	private EntityHandle _monsterEntity;

	public LTextMeshProUGUI leaveText;

	private EnemyGroupUnit _enemyGroup;

	private ELeaveTipState _leaveTipState;

	public override void Init(IHeadInfoComponent parent)
	{
		base.Init(parent);
		if (m_aliveEntity.entity.data.entityType != EEntityType.Monster)
		{
			gameObject.SetActive(value: false);
			return;
		}
		_monsterEntity = m_aliveEntity;
		if ((_monsterEntity.entity.data as MonsterData).BelongGroup == null)
		{
			gameObject.SetActive(value: false);
			return;
		}
		ResetText(ELeaveTipState.None);
		gameObject.SetActive(value: true);
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			(m_aliveEntity.entity as MonsterEntity).data.changePlayerNetworkStateHandler.Add(OnChangePlayerNetworkState);
		}
	}

	private void OnChangePlayerNetworkState()
	{
		ResetText(ELeaveTipState.None);
	}

	public override void MonoUpdate()
	{
		base.MonoUpdate();
		if (_monsterEntity == null || !_monsterEntity.IsValid())
		{
			ResetText(ELeaveTipState.None);
			return;
		}
		EnemyGroupUnit belongGroup = (_monsterEntity.entity.data as MonsterData).BelongGroup;
		if (belongGroup == null)
		{
			ResetText(ELeaveTipState.None);
		}
		else if (belongGroup.CurrentEnemyState == EWorldEnemyState.LosePatience)
		{
			ResetText(ELeaveTipState.ReturnBack);
		}
		else if (belongGroup.CurrentEnemyState == EWorldEnemyState.EnteringBattle)
		{
			ResetText(ELeaveTipState.None);
		}
		else if (BattleManager.IsInBattle(_monsterEntity))
		{
			Vector3 battleCenterPos = belongGroup.BattleContext.BattleCenterPos;
			float checkLeaveRadius = belongGroup.BattleContext.CheckLeaveRadius;
			if (checkLeaveRadius == 0f)
			{
				ResetText(ELeaveTipState.None);
				return;
			}
			checkLeaveRadius += BattleConfigManager.Data.forceLeaveBattleTipRadius;
			if (Vector3.Distance(battleCenterPos, _monsterEntity.entity.transform.position) > checkLeaveRadius)
			{
				ResetText(ELeaveTipState.Nearing);
			}
			else
			{
				ResetText(ELeaveTipState.None);
			}
		}
		else
		{
			ResetText(ELeaveTipState.None);
		}
	}

	public void ResetText(ELeaveTipState state)
	{
		if (_leaveTipState != state)
		{
			_leaveTipState = state;
			switch (state)
			{
			case ELeaveTipState.Nearing:
				leaveText.text = TDWordsTable.GetValue("ui_about_to_leave_the_battle");
				break;
			case ELeaveTipState.ReturnBack:
				leaveText.text = TDWordsTable.GetValue("ui_leaving_the_battle");
				break;
			default:
				leaveText.text = "";
				break;
			}
		}
	}

	public override void Release()
	{
		base.Release();
		_leaveTipState = ELeaveTipState.None;
		leaveText.text = "";
		_monsterEntity = null;
		_enemyGroup = null;
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			(m_aliveEntity?.entity as MonsterEntity)?.data.changePlayerNetworkStateHandler.Remove(OnChangePlayerNetworkState);
		}
	}
}
