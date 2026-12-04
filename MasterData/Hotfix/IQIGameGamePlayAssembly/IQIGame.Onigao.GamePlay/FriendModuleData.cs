using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class FriendModuleData
{
	public List<Dictionary<long, FriendPOD>> dictionaries;

	public Dictionary<long, FriendPOD> dicCurrFriends { get; set; }

	public Dictionary<long, FriendPOD> dicCurrBlack { get; set; }

	public Dictionary<long, FriendPOD> dicCurrApply { get; set; }

	public Dictionary<long, FriendPOD> dicCurrMyApply { get; set; }

	public Dictionary<long, FriendPOD> dicSearchRes { get; set; }

	public FriendModuleData()
	{
		dicCurrFriends = new Dictionary<long, FriendPOD>();
		dicSearchRes = new Dictionary<long, FriendPOD>();
		dicCurrBlack = new Dictionary<long, FriendPOD>();
		dicCurrApply = new Dictionary<long, FriendPOD>();
		dicCurrMyApply = new Dictionary<long, FriendPOD>();
		dictionaries = new List<Dictionary<long, FriendPOD>> { dicCurrFriends, dicSearchRes, dicCurrBlack, dicCurrApply, dicCurrMyApply };
	}

	public void Clear()
	{
		foreach (Dictionary<long, FriendPOD> dictionary in dictionaries)
		{
			foreach (FriendPOD value in dictionary.Values)
			{
				PODPool<FriendPOD>.Put(value);
			}
			dictionary.Clear();
		}
	}
}
