using System;

namespace Azur.Gameplay.EEP;

public class EEPProcessFilterData : StartEEPProcessData
{
	public struct FilterResultData
	{
		public bool isSuccess;
	}

	public Action<FilterResultData> OnFilterResult;
}
