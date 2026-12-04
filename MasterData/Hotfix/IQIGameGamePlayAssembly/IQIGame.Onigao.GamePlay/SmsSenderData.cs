using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class SmsSenderData : IReusableClass
{
	public int npcId;

	public bool care;

	public Dictionary<int, SMSPOD> smsPods = new Dictionary<int, SMSPOD>();

	public uint MaxStore => 16u;

	public void OnReset()
	{
		npcId = 0;
		care = false;
		smsPods.Clear();
	}
}
