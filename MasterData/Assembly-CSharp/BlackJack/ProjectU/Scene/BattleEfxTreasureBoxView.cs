using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleEfxTreasureBoxView : BattleTreasureBoxView
{
	[SerializeField]
	protected GameObject m_openEfxObj;

	[SerializeField]
	protected GameObject m_closeEfxObj;

	protected override void OnInit()
	{
		m_closeEfxObj.SetActiveSafely(_1: true);
		m_openEfxObj.SetActiveSafely(_1: false);
	}

	protected override void OnOpen()
	{
		m_closeEfxObj.SetActiveSafely(_1: false);
		m_openEfxObj.SetActiveSafely(_1: true);
	}
}
