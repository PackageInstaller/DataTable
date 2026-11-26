using System.Collections.Generic;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleTwo : ModuleBossHp
{
	private const string GO_ROOT = "goRoot";

	private const string MODULE_BOSS_HPA = "moduleBossHpA";

	private const string MODULE_BOSS_HPB = "moduleBossHpB";

	private GameObjectBinderWrapBool m_goRoot;

	private const string CELL_BATTLE_BOSS_HPA = "cellBattleBossHpA";

	private const string CELL_BATTLE_BOSS_HPB = "cellBattleBossHpB";

	private RectTransform m_cellBattleBossHpA;

	private RectTransform m_cellBattleBossHpB;

	private CellBattleBossHp m_battleBossHp_CellA;

	private CellBattleBossHp m_battleBossHp_CellB;

	private TableComponent<CellBattleBossHp> m_battleBossHpTable;

	private const int Boss_Num = 2;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellBattleBossHpA = bind.GetComponent<RectTransform>("cellBattleBossHpA");
		m_cellBattleBossHpB = bind.GetComponent<RectTransform>("cellBattleBossHpB");
		m_goRoot = new GameObjectBinderWrapBool("goRoot", bind);
	}

	public override void Created()
	{
		m_battleBossHpTable = AddComponent<TableComponent<CellBattleBossHp>>();
		m_battleBossHp_CellA = m_battleBossHpTable.Spawn(m_cellBattleBossHpA.gameObject, 0);
		m_battleBossHp_CellB = m_battleBossHpTable.Spawn(m_cellBattleBossHpB.gameObject, 1);
		m_battleBossHp_CellA.SetRefreshEnabled(enabled: false);
		m_battleBossHp_CellB.SetRefreshEnabled(enabled: false);
	}

	public override void InitBoss(List<int> entityIdLst)
	{
		m_battleBossHp_CellA?.InitBoss(entityIdLst.get_Item(0), 1);
		m_battleBossHp_CellB?.InitBoss(entityIdLst.get_Item(1), 2);
	}

	public override void SetVisible(int bossNum)
	{
		bool flag = bossNum == 2;
		m_battleBossHp_CellA?.SetRefreshEnabled(flag);
		m_battleBossHp_CellB?.SetRefreshEnabled(flag);
		m_goRoot.Value = flag;
	}
}
