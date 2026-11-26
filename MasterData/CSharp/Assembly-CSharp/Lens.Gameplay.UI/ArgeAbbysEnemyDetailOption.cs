using System;
using Azur.Gameplay.UI;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class ArgeAbbysEnemyDetailOption : UIOptions
{
	public AbyssModeType abyssMode;

	public int m_levelId;

	public int teamIndex;

	public Action closeCallBack;

	public Action openCallBack;

	public override void OnReset()
	{
		base.OnReset();
		abyssMode = AbyssModeType.AbyssModeNull;
		m_levelId = -1;
		teamIndex = -1;
		closeCallBack = null;
		openCallBack = null;
	}
}
