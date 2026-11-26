using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemPlayable : AOIItemBase, IExcludeDataAccessor
{
	private PlayableUnitNodeCreateData m_CreateData;

	private PlayableUnit m_Unit;

	private bool m_ConditionIsMeet = true;

	private int m_PlayableObjectId;

	public EAOIExcludeType excludeType => EAOIExcludeType.Playable;

	public int excludeId => GetPlayableId();

	public override void OnReset()
	{
		(m_Unit?.GetComponent<PlayableConditionComponent>())?.RemoveCallback(ConditionCanShow, ConditionNeedHide);
		base.OnReset();
		m_PlayableObjectId = 0;
		m_Unit = null;
		m_CreateData = default;
		m_ConditionIsMeet = true;
	}

	public void Init(AOIBaseInfo baseInfo, PlayableUnitNodeCreateData createData)
	{
		m_AOIBaseInfo = baseInfo;
		m_CreateData = createData;
		m_Unit = m_CreateData.unit;
		m_CreateSource = EAOIItemCreateSource.Playable;
		m_PlayableObjectId = createData.playableObjectId;
		if (m_Unit == null)
		{
			MJLog.LogError("创建玩法aoi item时对应PlayableUnit为null! playable id:{0}", m_CreateData.id, ELogModule.Playable);
			return;
		}
		PlayableConditionComponent component = createData.unit.GetComponent<PlayableConditionComponent>();
		if (component != null)
		{
			component.InitCallback(ConditionCanShow, ConditionNeedHide);
			if (component.TryGetCurrentAppearState(out var canAppear))
			{
				m_ConditionIsMeet = canAppear;
			}
		}
	}

	public override bool IsDynamic()
	{
		PlayableUnit unit = m_Unit;
		if (unit != null)
		{
			return unit.createReason == EPlayableCreateReason.Task;
		}
		return false;
	}

	public override bool IsEntityCreated()
	{
		if (m_Unit != null)
		{
			return m_Unit.IsAoiItemInRange(m_sID);
		}
		return false;
	}

	public int GetPlayableId()
	{
		if (m_Unit == null)
		{
			return 0;
		}
		return m_Unit.id;
	}

	private void ConditionCanShow()
	{
		if (!m_ConditionIsMeet)
		{
			m_ConditionIsMeet = true;
			ShowItemByBusiness(show: true, EAOIItemBusinessShowReason.Task, EAOIOutOfRangeReason.None);
		}
	}

	private void ConditionNeedHide()
	{
		if (m_ConditionIsMeet)
		{
			m_ConditionIsMeet = false;
			ShowItemByBusiness(show: false, EAOIItemBusinessShowReason.Task, EAOIOutOfRangeReason.DirectRemove);
		}
	}

	public override bool IsAppearCondFit()
	{
		return m_ConditionIsMeet;
	}

	protected override void OnItemInRange()
	{
		if (m_Unit != null)
		{
			m_CreateData.onItemInRange?.Invoke(m_sID);
		}
	}

	protected override void OnItemOutOfRange(EAOIOutOfRangeReason destroyType)
	{
		if (m_Unit != null)
		{
			m_CreateData.onItemOutOfRange?.Invoke(m_sID);
		}
	}
}
