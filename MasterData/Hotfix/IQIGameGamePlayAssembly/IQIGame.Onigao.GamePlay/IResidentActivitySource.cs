using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public interface IResidentActivitySource
{
	event Action<TrialResidentActivityData> OnActivityAdded;

	event Action<int> OnActivityRemoved;

	List<TrialResidentActivityData> FetchCurrentActivities();
}
