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
		m_closeEfxObj.SetActiveSafely(p2: true);
		m_openEfxObj.SetActiveSafely(p2: false);
	}

	protected override void OnOpen()
	{
		m_closeEfxObj.SetActiveSafely(p2: false);
		m_openEfxObj.SetActiveSafely(p2: true);
	}
}
