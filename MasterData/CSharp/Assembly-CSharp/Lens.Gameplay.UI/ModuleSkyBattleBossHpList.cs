using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleSkyBattleBossHpList : UIModule
{
	private const string GO_CONTENT = "goContent";

	private GameObjectBinderWrapBool m_goContent;

	private const string RECT_CELL_BOSSHP = "rect_cell_bosshp";

	private RectTransform m_rectCellBossHp;

	private CellSkyBattleBossHp moduleBossHp;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goContent = new GameObjectBinderWrapBool("goContent", bind);
		m_rectCellBossHp = bind.GetComponent<RectTransform>("rect_cell_bosshp");
	}

	public override void Created()
	{
		moduleBossHp = AddModule<CellSkyBattleBossHp, GameObject>(this, m_rectCellBossHp.gameObject);
		SkyBattleUiOption skyBattleUiOption = options as SkyBattleUiOption;
		int enemyId = 0;
		float bossHp = 0f;
		if (skyBattleUiOption != null)
		{
			enemyId = skyBattleUiOption.bossEntityId;
			bossHp = skyBattleUiOption.bossHp;
		}
		moduleBossHp.InitBoss(enemyId, bossHp);
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void Destroy()
	{
		base.Destroy();
	}
}
