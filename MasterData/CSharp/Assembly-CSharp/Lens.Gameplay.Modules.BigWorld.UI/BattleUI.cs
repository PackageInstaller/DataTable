using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class BattleUI : MonoBehaviour
{
	public GameObject m_battleUIRoot;

	public GameObject m_outOfBattleUIRoot;

	public void ShowBattleUI()
	{
		m_battleUIRoot.SetActive(value: true);
	}

	public void ShowOutOfBattleUI()
	{
		m_outOfBattleUIRoot.SetActive(value: true);
	}
}
