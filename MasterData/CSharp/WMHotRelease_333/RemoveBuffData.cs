using UnityEngine;

public class RemoveBuffData : BattlePerformData
{
	public int StatusID = -1;

	public BaseUnitCtrl StatusTarget;

	public MapGridItemCtrl StatusGridTarget;

	private BaseSkillStatus _removeBuff;

	public override void PreExcute()
	{
		BaseBuffContainer buffContainer;
		if (StatusTarget != null)
		{
			buffContainer = StatusTarget.BuffContainer;
			_removeBuff = buffContainer.GetStatus(StatusID);
		}
		else
		{
			if (StatusGridTarget == null)
			{
				Debug.LogError("_statusTarget或者_statusGridTarget赋值错误");
				return;
			}
			buffContainer = StatusGridTarget.BuffContainer;
			_removeBuff = buffContainer.GetStatus(StatusID);
		}
		buffContainer.OnlyRemoveBuff(_removeBuff.GetBuffUniqueId());
	}

	public override void Undo()
	{
		base.Undo();
		BaseBuffContainer buffContainer;
		if (StatusTarget != null)
		{
			buffContainer = StatusTarget.BuffContainer;
		}
		else
		{
			if (StatusGridTarget == null)
			{
				return;
			}
			buffContainer = StatusGridTarget.BuffContainer;
		}
		buffContainer.OnlyAddBuff(_removeBuff);
	}

	public override void OnPerform()
	{
		if (StatusTarget != null)
		{
			if ((object)StatusTarget != null)
			{
				StatusTarget.view.bottomBar?.AddOrDelStatusCount(_removeBuff.GetStatusInfo().IsPositive, 1, UnitBottomBarCtrl.StatusCountType.Del);
			}
			_removeBuff.HideBuffEffect();
			_removeBuff.Destroy();
		}
		else if (StatusGridTarget != null)
		{
			_removeBuff.HideBuffEffect();
			_removeBuff.Destroy();
		}
	}

	public override void Clear()
	{
		base.Clear();
		StatusID = -1;
		StatusTarget = null;
		StatusGridTarget = null;
		_removeBuff = null;
	}
}
