using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByCustomLevel(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufPropertiesModify(p1, p2, p3, p4)
{
	private Fix64 _0024TI = Fix64.Zero;

	protected override Fix64 _0024gLC(int p1)
	{
		if (_0024TI == Fix64.Zero)
		{
			_0024bQ();
		}
		return _0024TI;
	}

	private void _0024bQ()
	{
		int p = _0024El()._0024Xgd(null, PlayerEnvExtType.JiuRuPro_Level);
		_0024TI = new Fix64(p);
	}
}
