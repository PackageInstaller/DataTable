using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleOne : ModuleBossHp
{
	private const string GO_ROOT = "goRoot";

	private const string MODULE_BOSS_HP = "moduleBossHp";

	private GameObjectBinderWrapBool m_goRoot;

	private const string CELL_BATTLE_BOSS_HP = "cellBattleBossHp";

	private RectTransform m_cellBattleBossHp;

	private CellBattleBossHp m_battleBossHp_Cell;

	private const int Boss_Num = 1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellBattleBossHp = bind.GetComponent<RectTransform>("cellBattleBossHp");
		m_goRoot = new GameObjectBinderWrapBool("goRoot", bind);
	}

	public override void Created()
	{
		m_battleBossHp_Cell = AddModule<CellBattleBossHp, GameObject>(this, m_cellBattleBossHp.gameObject);
		m_battleBossHp_Cell.SetRefreshEnabled(enabled: false);
	}

	public override void InitBoss(List<int> entityIdLst)
	{
		m_battleBossHp_Cell?.InitBoss(entityIdLst.get_Item(0), 1);
	}

	public override void SetVisible(int bossNum)
	{
		bool flag = bossNum == 1;
		m_battleBossHp_Cell?.SetRefreshEnabled(flag);
		m_goRoot.Value = flag;
	}
}
