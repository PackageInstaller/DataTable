using System.Collections.Generic;
using System.Linq;
using BlackJack.ProjectU.Common.PBTransformers;

namespace BlackJack.ProjectU.Common;

public class ClientGameSessionController : IClientGameSessionController
{
	private readonly GameSessionControllerInfo _0024XxA;

	private readonly IClientGameSession _0024yxA;

	private int _0024YxA;

	private Queue<IBattleCommand> _0024zxA = new Queue<IBattleCommand>();

	public ClientGameSessionController(IClientGameSession _1, GameSessionControllerInfo _1)
	{
		_0024yxA = _1;
		_0024XxA = _1;
	}

	public GameSessionControllerInfo _0024cjd()
	{
		return _0024XxA;
	}

	public void _0024Cjd()
	{
		DebugUtility._0024qdb("send sync");
	}

	public void _0024djd(IRawBattleCommand _1)
	{
		_0024JNb(_1);
	}

	public int _0024Djd()
	{
		return _0024YxA;
	}

	protected void _0024JNb(IRawBattleCommand _1)
	{
		PBTransformer._0024YVb(_1);
		DebugUtility._0024qdb("{0} send command2server commandType:{1}", _0024cjd().BasicInfo.ControllerId, _1._0024pHd());
	}

	public void _0024ejd(IBattleCommand _1)
	{
		if (_0024YxA < _1._0024qHd())
		{
			DebugUtility._0024qdb("try commit battleCommand stepNum : {0}", _1._0024qHd());
			_0024YxA = _1._0024qHd();
			_0024yxA._0024bjd(_1);
		}
	}

	public void _0024Ejd(IEnumerable<IBattleCommand> _1)
	{
		DebugUtility._0024qdb("receive battleCommand count : {0}", _1.Count());
		foreach (IBattleCommand item in _1)
		{
			_0024ejd(item);
		}
	}
}
