using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class BattleUpdateResultContrller : TController
{
	public List<BattleUpdatePOD> result = new List<BattleUpdatePOD>();

	public void Add(BattleUpdatePOD rPOD)
	{
		result.Add(rPOD);
	}

	public List<BattleUpdatePOD> GetResult()
	{
		List<BattleUpdatePOD> list = new List<BattleUpdatePOD>(result);
		result.Clear();
		return list;
	}

	protected override void OnDispose()
	{
		result.Clear();
	}
}
