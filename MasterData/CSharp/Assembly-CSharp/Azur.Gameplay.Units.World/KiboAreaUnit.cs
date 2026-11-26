using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Lens.Gameplay.KiboArea;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class KiboAreaUnit : WorldUnit
{
	private bool m_Init;

	private int m_StartTimerId;

	private int m_EndTimerId;

	private int m_RebornPosId;

	public override string ClassName => "KiboAreaUnit";

	private KiboAreaData m_Data => AzurWorld.KiboAreaManager.GetKiboAreaData(AzurWorld.Instance.CurWorldId, WorldMapId);

	public int kiboAreaConfigId => m_Data.kiboAreaConfigId;

	public float radius => m_Data.Radius;

	protected override void OnCreate(VarList varlist = null)
	{
		base.OnCreate(varlist);
		m_Init = false;
		m_RebornPosId = 0;
		AzurWorld.KiboAreaManager.OnCreateKiboAreaUnit(this);
	}

	public override bool AutoGenAOIObjectData()
	{
		return false;
	}

	public bool TryInit()
	{
		if (m_Init)
		{
			return false;
		}
		KiboAreaData data = m_Data;
		if (data == null)
		{
			return false;
		}
		m_RebornPosId = data.worldRebornPosConfigId;
		SetTimer();
		m_Init = true;
		return true;
	}

	private void SetTimer()
	{
		CancelTimer();
		double nowServer = TimeUtility.NowServer;
		float num = (float)((double)m_Data.EndTime - nowServer);
		if (!(num <= 0f))
		{
			m_EndTimerId = TimerMgr.instance.Once(OnEndTime, num, "KiboAreaEndTime");
			float num2 = (float)((double)m_Data.StartTime - nowServer);
			if (num2 > 0f)
			{
				m_StartTimerId = TimerMgr.instance.Once(OnStartTime, num2, "KiboAreaStartTime");
			}
			else
			{
				OnStartTime(0f);
			}
		}
	}

	protected override void OnDispose(VarList varlist = null)
	{
		SetUnInit();
		AzurWorld.KiboAreaManager.OnDisposeKiboAreaUnit(this);
		base.OnDispose(varlist);
	}

	public void SetUnInit()
	{
		_ = m_Init;
		CancelTimer();
		m_Init = false;
		VarList varList = VarList.Get() < WorldMapId < m_RebornPosId;
		EventAdapter<EKiboAreaEvent>.instance.Dispatch(EKiboAreaEvent.kiboAreaUnInit, varList);
	}

	private void CancelTimer()
	{
		CancelStartTimer();
		CancelEndTimer();
	}

	private void CancelStartTimer()
	{
		if (m_StartTimerId != 0)
		{
			TimerMgr.instance.Stop(m_StartTimerId);
			m_StartTimerId = 0;
		}
	}

	private void CancelEndTimer()
	{
		if (m_EndTimerId != 0)
		{
			TimerMgr.instance.Stop(m_EndTimerId);
			m_EndTimerId = 0;
		}
	}

	private void OnStartTime(float deltaTime)
	{
		CancelStartTimer();
		VarList varList = VarList.Get() < m_Data.WorldMapId;
		EventAdapter<EKiboAreaEvent>.instance.Dispatch(EKiboAreaEvent.kiboAreaDurationStart, varList);
	}

	private void OnEndTime(float deltaTime)
	{
		CancelEndTimer();
		VarList varList = VarList.Get() < m_Data.WorldMapId;
		EventAdapter<EKiboAreaEvent>.instance.Dispatch(EKiboAreaEvent.kiboAreaDurationEnd, varList);
	}
}
