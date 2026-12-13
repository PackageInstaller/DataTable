using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class HomeTravelStartNetTask : NetWorkTaskBase
{
	public int CityId { get; private set; }

	public List<int> CharacterIds { get; private set; }

	public List<int> FoodIds { get; private set; }

	public int[] CharacterRawIds { get; private set; }

	public int[] FoodRawIds { get; private set; }

	public HomeTravelStartNetTask(int _1, List<int> _1, List<int> _1)
	{
		CityId = _1;
		CharacterIds = _1;
		FoodIds = _1;
		SetRawData(null, null);
	}

	public HomeTravelStartNetTask(int _1, List<int> _1, List<int> _1, List<int> _1, List<int> _1)
	{
		CityId = _1;
		CharacterIds = _1;
		FoodIds = _1;
		SetRawData(_1, _1);
	}

	public void SetRawData(List<int> _1, List<int> _1)
	{
		if (_1 != null)
		{
			CharacterRawIds = _1.ToArray();
		}
		else
		{
			CharacterRawIds = new int[0];
		}
		if (_1 != null)
		{
			FoodRawIds = _1.ToArray();
		}
		else
		{
			FoodRawIds = new int[0];
		}
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnHomeTravelStartAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeTravelStartAck -= OnAck;
		}
	}

	protected void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendHomeTravelStartReq(CityId, CharacterIds, FoodIds);
	}
}
