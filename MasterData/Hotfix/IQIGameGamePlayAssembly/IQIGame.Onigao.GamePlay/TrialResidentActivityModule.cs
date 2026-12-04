using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class TrialResidentActivityModule : Singleton<TrialResidentActivityModule>
{
	private Dictionary<int, TrialResidentActivityData> _trialActivities = new Dictionary<int, TrialResidentActivityData>();

	private List<IResidentActivitySource> _sources = new List<IResidentActivitySource>();

	public IReadOnlyDictionary<int, TrialResidentActivityData> trialActivities => _trialActivities;

	private TrialResidentActivityModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
	}

	public void RegisterSource(IResidentActivitySource source)
	{
		source.OnActivityAdded += OnActivityAdded;
		source.OnActivityRemoved += OnActivityRemoved;
		_sources.Add(source);
		foreach (TrialResidentActivityData item in source.FetchCurrentActivities())
		{
			_trialActivities.set_Item(item.activityID, item);
		}
	}

	private void OnActivityAdded(TrialResidentActivityData data)
	{
		_trialActivities.set_Item(data.activityID, data);
		MsgDispatcher.Broadcast(MsgEventType.UpdateResidentActivitiesEvent);
	}

	private void OnActivityRemoved(int activityId)
	{
		if (_trialActivities.TryGetValue(activityId, out var value))
		{
			_trialActivities.Remove(activityId);
			ClassPool<TrialResidentActivityData>.Put(value);
		}
		MsgDispatcher.Broadcast(MsgEventType.UpdateResidentActivitiesEvent);
	}

	public bool IsOpenTrialResidentActivity()
	{
		return trialActivities.Count > 0;
	}

	public void ClearModule()
	{
		foreach (IResidentActivitySource source in _sources)
		{
			source.OnActivityAdded -= OnActivityAdded;
			source.OnActivityRemoved -= OnActivityRemoved;
		}
		_sources.Clear();
		foreach (TrialResidentActivityData value in _trialActivities.Values)
		{
			ClassPool<TrialResidentActivityData>.Put(value);
		}
		_trialActivities.Clear();
	}
}
