using System.Collections.Generic;
using System.Linq;
using BlackJack.ProjectU.Common.PBTransformers;

namespace BlackJack.ProjectU.Common;

public class ClientGameSessionController : IClientGameSessionController
{
	private readonly GameSessionControllerInfo _0024tXA;

	private readonly IClientGameSession _0024TXA;

	private int _0024uXA;

	private Queue<IBattleCommand> _0024UXA = new Queue<IBattleCommand>();

	public ClientGameSessionController(IClientGameSession p1, GameSessionControllerInfo p2)
	{
		_0024TXA = p1;
		_0024tXA = p2;
	}

	public GameSessionControllerInfo _0024ekd()
	{
		return _0024tXA;
	}

	public void _0024Ekd()
	{
		DebugUtility._0024VDb("send sync");
	}

	public void _0024fkd(IRawBattleCommand p1)
	{
		_0024Pob(p1);
	}

	public int _0024Fkd()
	{
		return _0024uXA;
	}

	protected void _0024Pob(IRawBattleCommand p1)
	{
		PBTransformer._0024gWb(p1);
		DebugUtility._0024VDb("{0} send command2server commandType:{1}", _0024ekd().BasicInfo.ControllerId, p1._0024rId());
	}

	public void _0024gkd(IBattleCommand p1)
	{
		if (_0024uXA < p1._0024sId())
		{
			DebugUtility._0024VDb("try commit battleCommand stepNum : {0}", p1._0024sId());
			_0024uXA = p1._0024sId();
			_0024TXA._0024dkd(p1);
		}
	}

	public void _0024Gkd(IEnumerable<IBattleCommand> p1)
	{
		DebugUtility._0024VDb("receive battleCommand count : {0}", p1.Count());
		foreach (IBattleCommand item in p1)
		{
			_0024gkd(item);
		}
	}
}
