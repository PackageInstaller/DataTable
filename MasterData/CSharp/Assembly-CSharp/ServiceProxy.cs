using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Gameplay.Modules.Service.BigWorld.AttributeService;
using Gameplay.Modules.Service.BigWorld.FsmService;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.Service.BigWorld.AnimatorService;
using Protocal.Cs;

public class ServiceProxy
{
	private sealed class TickState
	{
		public IServiceUpdate service;

		public float lastUpate;

		public float interval;
	}

	private static ServiceProxy _Instance;

	private Dictionary<Type, IService> m_ServiceData;

	private List<TickState> m_UpdateData;

	private bool m_IsClearPause;

	public static ServiceProxy Instance
	{
		get
		{
			if (_Instance == null)
			{
				_Instance = new ServiceProxy();
				_Instance.InitProxy();
			}
			return _Instance;
		}
	}

	private void InitProxy()
	{
		m_ServiceData = new Dictionary<Type, IService>();
		m_UpdateData = new List<TickState>();
	}

	public T Get<T>() where T : IService
	{
		if (!m_ServiceData.TryGetValue(typeof(T), out var value))
		{
			value = Init<T>();
		}
		return (T)value;
	}

	private T Init<T>() where T : IService
	{
		Type typeFromHandle = typeof(T);
		IService service = Activator.CreateInstance(typeFromHandle) as IService;
		if (service is BaseService baseService)
		{
			baseService.CorrelateWithAzurWorld();
		}
		service.InitService();
		if (service is IServiceUpdate update)
		{
			m_UpdateData.Add(InitTickState(update));
		}
		m_ServiceData.set_Item(typeFromHandle, service);
		return (T)service;
	}

	private TickState InitTickState(IServiceUpdate update)
	{
		float globalTime = TimeManager.globalTime;
		float num = update.updateFrequency;
		if (num > 30f)
		{
			num = 30f;
		}
		return new TickState
		{
			interval = ComputeInterval(num),
			lastUpate = globalTime,
			service = update
		};
	}

	private static float ComputeInterval(float frequency)
	{
		if (!(frequency > 0f))
		{
			return frequency;
		}
		return 1f / frequency;
	}

	public void OnFrequencyChange(IServiceUpdate update, float frequency)
	{
		for (int i = 0; i < m_UpdateData.Count; i++)
		{
			TickState tickState = m_UpdateData.get_Item(i);
			if (tickState.service == update)
			{
				tickState.interval = ComputeInterval(frequency);
				break;
			}
		}
	}

	private void OnUpdate()
	{
		if (Macro.IsBattleSimulator || !AzurWorld.Instance.inGame)
		{
			return;
		}
		if (TimeManager.pause)
		{
			ClearPauseData();
			return;
		}
		m_IsClearPause = false;
		int count = m_UpdateData.Count;
		if (count <= 0)
		{
			return;
		}
		float globalTime = TimeManager.globalTime;
		for (int i = 0; i < count; i++)
		{
			TickState tickState = m_UpdateData.get_Item(i);
			if (!(tickState.interval < 0f))
			{
				float num = globalTime - tickState.lastUpate;
				if (!(num < tickState.interval))
				{
					tickState.lastUpate = globalTime;
					tickState.service.OnUpdate(num);
				}
			}
		}
	}

	public void RequestUpdate(IServiceUpdate update)
	{
		if (Macro.IsBattleSimulator || TimeManager.pause)
		{
			return;
		}
		int count = m_UpdateData.Count;
		for (int i = 0; i < count; i++)
		{
			TickState tickState = m_UpdateData.get_Item(i);
			if (tickState.service == update)
			{
				float globalTime = TimeManager.globalTime;
				float deltaTime = globalTime - tickState.lastUpate;
				tickState.lastUpate = globalTime;
				tickState.service.OnUpdate(deltaTime);
				break;
			}
		}
	}

	public void InitService()
	{
		InitProtoPoolCap();
		UpdateSource.AddUpdateEventHandler(OnUpdate, "GameServiceProxy");
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnOnlineModeChange, OnOnlineModeChange);
		Get<AttributeService>();
		Get<FsmService>();
		Get<BigWorldService>();
		Get<BattleService>();
		Get<DamageService>();
		Get<BuffService>();
		Get<SkillService>();
		Get<MoveService>();
		Get<SummonService>();
		Get<PlayableObjectCreateVerifyService>();
		Get<BulletService>();
		Get<PresentationService>();
		Get<HitService>();
		Get<ThreatService>();
		Get<BlackboardService>();
		Get<KiBoVersusService>();
		Get<BattleVerifyService>();
		Get<AnimatorService>();
		Get<StateUpdateService>();
		Get<RecycleService>();
		Get<ItemStateService>();
		Get<KiBoVersusPvpBtService>();
	}

	public void InitProtoPoolCap()
	{
		ProtoFactory.SetTypeCap<FsmParamChange>(200);
	}

	private void ClearPauseData()
	{
		if (m_IsClearPause)
		{
			return;
		}
		int count = m_UpdateData.Count;
		if (count > 0)
		{
			float globalTime = TimeManager.globalTime;
			for (int i = 0; i < count; i++)
			{
				TickState tickState = m_UpdateData.get_Item(i);
				tickState.lastUpate = globalTime;
				tickState.service.ClearPauseData();
			}
		}
	}

	public void Dispose()
	{
		foreach (KeyValuePair<Type, IService> serviceDatum in m_ServiceData)
		{
			if (serviceDatum.Value is BaseService baseService)
			{
				baseService.DisCorrelateWithAzurWorld();
			}
			serviceDatum.Value.Dispose();
		}
		m_ServiceData.Clear();
		m_UpdateData.Clear();
		UpdateSource.RemoveUpdateEventHandler(OnUpdate);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnOnlineModeChange, OnOnlineModeChange);
	}

	private void OnOnlineModeChange(EWorldEvent eventType, VarList varList)
	{
		foreach (KeyValuePair<Type, IService> serviceDatum in m_ServiceData)
		{
			serviceDatum.Value.OnOnlineModeChange();
		}
	}
}
