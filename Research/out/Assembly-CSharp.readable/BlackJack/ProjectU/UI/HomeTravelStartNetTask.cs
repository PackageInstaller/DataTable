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

	public HomeTravelStartNetTask(int p1, List<int> p2, List<int> p3)
	{
		CityId = p1;
		CharacterIds = p2;
		FoodIds = p3;
		SetRawData(null, null);
	}

	public HomeTravelStartNetTask(int p1, List<int> p2, List<int> p3, List<int> p4, List<int> p5)
	{
		CityId = p1;
		CharacterIds = p2;
		FoodIds = p3;
		SetRawData(p4, p5);
	}

	public void SetRawData(List<int> p1, List<int> p2)
	{
		if (p1 != null)
		{
			CharacterRawIds = p1.ToArray();
		}
		else
		{
			CharacterRawIds = new int[0];
		}
		if (p2 != null)
		{
			FoodRawIds = p2.ToArray();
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

	protected void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendHomeTravelStartReq(CityId, CharacterIds, FoodIds);
	}
}
