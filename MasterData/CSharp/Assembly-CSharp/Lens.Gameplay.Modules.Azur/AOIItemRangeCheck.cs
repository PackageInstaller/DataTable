using System;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemRangeCheck : AOIItemBase, IAOIRangeCheck
{
	private AOIBaseInfo m_AOICreateData;

	private Action<int, bool> m_InRangeChange;

	private bool m_IgnorePlayerRange;

	private EAOICalcType m_CalcType;

	private bool m_IsCreated;

	public override void OnReset()
	{
		base.OnReset();
		m_IsCreated = false;
		m_AOICreateData = default;
		m_IgnorePlayerRange = false;
		m_CalcType = EAOICalcType.None;
	}

	public void Init(AOIBaseInfo data, Action<int, bool> inRangeChange, bool ignorePlayerRange, EAOICalcType calcType)
	{
		m_AOICreateData = data;
		m_CreateSource = data.createSource;
		m_InRangeChange = inRangeChange;
		m_IgnorePlayerRange = ignorePlayerRange;
		m_CalcType = calcType;
	}

	protected override void OnItemInRange()
	{
		m_InRangeChange?.Invoke(m_sID, arg2: true);
		m_IsCreated = true;
	}

	protected override void OnItemOutOfRange(EAOIOutOfRangeReason destroyType)
	{
		m_InRangeChange?.Invoke(m_sID, arg2: false);
		m_IsCreated = false;
	}

	public bool IsIgnorePlayerRange()
	{
		return m_IgnorePlayerRange;
	}

	public EAOICalcType GetCalcType()
	{
		return m_CalcType;
	}
}
