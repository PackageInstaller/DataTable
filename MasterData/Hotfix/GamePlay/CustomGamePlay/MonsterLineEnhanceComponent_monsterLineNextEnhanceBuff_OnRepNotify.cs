using CSnap.Core;

namespace CustomGamePlay;

public class MonsterLineEnhanceComponent_monsterLineNextEnhanceBuff_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_monsterLineNextEnhanceBuff_WillModify(VersionList<MonsterLineNextEnhanceBuff> oldValue, VersionList<MonsterLineNextEnhanceBuff> newValue);

	public VersionList<MonsterLineNextEnhanceBuff> OldValue;

	public VersionList<MonsterLineNextEnhanceBuff> NewValue;

	public event ComponentFiled_monsterLineNextEnhanceBuff_WillModify monsterLineNextEnhanceBuffModifyEvent;

	public MonsterLineEnhanceComponent_monsterLineNextEnhanceBuff_OnRepNotify()
	{
		OldValue = new VersionList<MonsterLineNextEnhanceBuff>();
	}

	public void AddOnRepListener(ComponentFiled_monsterLineNextEnhanceBuff_WillModify listener)
	{
		monsterLineNextEnhanceBuffModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_monsterLineNextEnhanceBuff_WillModify listener)
	{
		monsterLineNextEnhanceBuffModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (monsterLineNextEnhanceBuffModifyEvent != null)
		{
			monsterLineNextEnhanceBuffModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(VersionList<MonsterLineNextEnhanceBuff> oldValue)
	{
		OldValue.Clear();
		foreach (MonsterLineNextEnhanceBuff item in oldValue)
		{
			OldValue.Add(item);
		}
		OldValue.Version = oldValue.Version;
	}

	public VersionList<MonsterLineNextEnhanceBuff> GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(VersionList<MonsterLineNextEnhanceBuff> newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		monsterLineNextEnhanceBuffModifyEvent = null;
	}
}
