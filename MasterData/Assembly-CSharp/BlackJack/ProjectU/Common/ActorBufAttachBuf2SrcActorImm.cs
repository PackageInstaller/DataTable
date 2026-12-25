using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf2SrcActorImm : ActorBufAttachBuf2SrcActor
{
	public ActorBufAttachBuf2SrcActorImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	public override void _0024jlC()
	{
		if (_0024zJ())
		{
			_0024ZJ();
		}
		base._0024jlC();
	}

	protected override bool _0024mlC()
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
		List<ActorBufBase> list = battleActorChar._0024LhC();
		List<ActorBufBase> list2 = new List<ActorBufBase>();
		foreach (ActorBufBase item in list)
		{
			if (item._0024wK() == _0024llC() && item._0024Cl() == this)
			{
				list2.Add(item);
			}
		}
		foreach (ActorBufBase item2 in list2)
		{
			battleActorChar._0024bHC(item2);
		}
	}
}
