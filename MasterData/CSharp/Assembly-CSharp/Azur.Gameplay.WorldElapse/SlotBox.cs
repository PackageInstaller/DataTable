using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldElapse;

public class SlotBox
{
	private Dictionary<ETimePauseTypeFlag, ElapseSlotBase> m_SlotPool = new Dictionary<ETimePauseTypeFlag, ElapseSlotBase>(32);

	private ElapseBox m_Box;

	private TimeManager m_TimeManager;

	public void Create(ElapseBox box, TimeManager timeManager)
	{
		m_Box = box;
		m_TimeManager = timeManager;
	}

	public ElapseSlotBase CreateSlot(ETimePauseTypeFlag flag)
	{
		if (!m_SlotPool.ContainsKey(flag))
		{
			m_SlotPool.set_Item(flag, CreateSlotBase(flag));
		}
		ElapseSlotBase elapseSlotBase = m_SlotPool.get_Item(flag);
		elapseSlotBase.Destroy();
		elapseSlotBase.Create(flag);
		elapseSlotBase.Init(m_Box, m_TimeManager);
		return m_SlotPool.get_Item(flag);
	}

	public void DeleteSlot(ETimePauseTypeFlag flag)
	{
		if (m_SlotPool.ContainsKey(flag))
		{
			m_SlotPool.get_Item(flag).Destroy();
		}
	}

	public void Dispose()
	{
		foreach (ElapseSlotBase value in m_SlotPool.Values)
		{
			value.Destroy();
		}
		m_SlotPool.Clear();
	}

	private ElapseSlotBase CreateSlotBase(ETimePauseTypeFlag flag)
	{
		switch (flag)
		{
		case ETimePauseTypeFlag.EE3CMode:
		case ETimePauseTypeFlag.UIComp:
		case ETimePauseTypeFlag.HalfUI:
			return new ElapseSlotNone();
		case ETimePauseTypeFlag.All:
		case ETimePauseTypeFlag.UI:
		case ETimePauseTypeFlag.SpecialUI:
			return new ElapseSlotCommon();
		case ETimePauseTypeFlag.AllWithoutTimeChange:
			return new ElapseSlotAllWithoutTimeChange();
		case ETimePauseTypeFlag.Guild:
			return new ElapseSlotGuid();
		case ETimePauseTypeFlag.Task:
			return new ElapseSlotTask();
		case ETimePauseTypeFlag.Story:
			return new ElapseSlotStory();
		case ETimePauseTypeFlag.GetEgg:
			return new ElapseSlotCamera();
		case ETimePauseTypeFlag.PlayableCamera:
			return new ElapseSlotAI();
		case ETimePauseTypeFlag.CatchPet:
			return new ElapseSlotCatchPet();
		case ETimePauseTypeFlag.UltimateCutin:
		case ETimePauseTypeFlag.JointStrike:
			return new ElapseSlotNone();
		default:
			return new ElapseSlotCommon();
		}
	}
}
