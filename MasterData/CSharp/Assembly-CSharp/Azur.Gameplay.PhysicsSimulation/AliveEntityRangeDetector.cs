using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public class AliveEntityRangeDetector : RangeDetectorBase
{
	public delegate bool EntityActiveCheckCallback(EntityHandle entity);

	private EntityActiveCheckCallback m_ActiveCheckCallback;

	public override bool isValid => entityHandle?.IsValid() ?? false;

	public override string typeName => "AliveEntityRangeDetector";

	public override Transform transform => entityHandle.entity.transform.GetRawTransform();

	public EntityHandle entityHandle { get; private set; }

	public override string ToString()
	{
		string text = $"{typeName}: sid:{sid}-active:{isActive}-detectorType:{detectorType}" + $"-Entity:{entityHandle.entity}-EnteredRanges:";
		if (m_InRangeItemSids != null && m_InRangeItemSids.Count > 0)
		{
			foreach (int inRangeItemSid in m_InRangeItemSids)
			{
				text += $"{inRangeItemSid},";
			}
		}
		else
		{
			text += "NONE";
		}
		return text;
	}

	public override void OnReset()
	{
		if (entityHandle != null)
		{
			entityHandle.GetEntity<AliveEntity>()?.handler?.RemoveOnLogicActiveChangeHandler(OnEntityLogicActiveChange);
			entityHandle = null;
		}
		m_ActiveCheckCallback = null;
		base.OnReset();
	}

	protected override bool OnInit(RangeDetectorInitDataBase data)
	{
		if (!(data is EntityDetectorInitData { entityHandle: not null } entityDetectorInitData) || !entityDetectorInitData.entityHandle.IsValid())
		{
			return false;
		}
		m_ActiveCheckCallback = entityDetectorInitData.activeCheckCallback;
		entityHandle = entityDetectorInitData.entityHandle;
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		entity?.handler?.RemoveOnLogicActiveChangeHandler(OnEntityLogicActiveChange);
		entity?.handler?.AddOnLogicActiveChangeHandler(OnEntityLogicActiveChange);
		return true;
	}

	private void OnEntityLogicActiveChange(bool isActive)
	{
		bool flag = m_ActiveCheckCallback?.Invoke(entityHandle) ?? true;
		base.isActive = flag & isActive;
	}
}
