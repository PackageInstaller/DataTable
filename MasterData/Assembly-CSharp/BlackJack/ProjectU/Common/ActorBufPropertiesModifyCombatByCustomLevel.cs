using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByCustomLevel(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufPropertiesModify(_1, _1, _1, _1)
{
	private Fix64 _0024tI = Fix64.Zero;

	protected override Fix64 _0024mgC(int _1)
	{
		if (_0024tI == Fix64.Zero)
		{
			_0024AQ();
		}
		return _0024tI;
	}

	private void _0024AQ()
	{
		int num = _0024El()._0024TAd(null, PlayerEnvExtType.JiuRuPro_Level);
		_0024tI = new Fix64(num);
	}
}
