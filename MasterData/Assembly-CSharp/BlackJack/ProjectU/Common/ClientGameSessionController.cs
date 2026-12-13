using System.Collections.Generic;
using System.Linq;
using BlackJack.ProjectU.Common.PBTransformers;

namespace BlackJack.ProjectU.Common;

public class ClientGameSessionController : IClientGameSessionController
{
	private readonly GameSessionControllerInfo _0024GVA;

	private readonly IClientGameSession _0024hVA;

	private int _0024HVA;

	private Queue<IBattleCommand> _0024iVA = new Queue<IBattleCommand>();

	public ClientGameSessionController(IClientGameSession _1, GameSessionControllerInfo _1)
	{
		_0024hVA = _1;
		_0024GVA = _1;
	}

	public GameSessionControllerInfo _0024aEd()
	{
		return _0024GVA;
	}

	public void _0024AEd()
	{
		DebugUtility._0024Odb("send sync");
	}

	public void _0024bEd(IRawBattleCommand _1)
	{
		_0024gNb(_1);
	}

	public int _0024BEd()
	{
		return _0024HVA;
	}

	protected void _0024gNb(IRawBattleCommand _1)
	{
		PBTransformer._0024uVb(_1);
		DebugUtility._0024Odb("{0} send command2server commandType:{1}", _0024aEd().BasicInfo.ControllerId, _1._0024ndd());
	}

	public void _0024cEd(IBattleCommand _1)
	{
		if (_0024HVA < _1._0024odd())
		{
			DebugUtility._0024Odb("try commit battleCommand stepNum : {0}", _1._0024odd());
			_0024HVA = _1._0024odd();
			_0024hVA._0024zed(_1);
		}
	}

	public void _0024CEd(IEnumerable<IBattleCommand> _1)
	{
		DebugUtility._0024Odb("receive battleCommand count : {0}", _1.Count());
		foreach (IBattleCommand item in _1)
		{
			_0024cEd(item);
		}
	}
}
