using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf2SrcActorImm : ActorBufAttachBuf2SrcActor
{
	public ActorBufAttachBuf2SrcActorImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
	}

	public override void _0024pFC()
	{
		if (_0024zJ())
		{
			_0024ZJ();
		}
		base._0024pFC();
	}

	protected override bool _0024sFC()
	{
		return _0024zJ();
	}

	private bool _0024zJ()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) == 1;
		}
		return false;
	}

	private void _0024ZJ()
	{
		BattleActorChar battleActorChar = _0024bl();
		if (battleActorChar == null)
		{
			return;
		}
		List<ActorBufBase> list = battleActorChar._0024uBC();
		List<ActorBufBase> list2 = new List<ActorBufBase>();
		foreach (ActorBufBase item in list)
		{
			if (item._0024wK() == _0024rFC() && item._0024Cl() == this)
			{
				list2.Add(item);
			}
		}
		foreach (ActorBufBase item2 in list2)
		{
			battleActorChar._0024JcC(item2);
		}
	}
}
