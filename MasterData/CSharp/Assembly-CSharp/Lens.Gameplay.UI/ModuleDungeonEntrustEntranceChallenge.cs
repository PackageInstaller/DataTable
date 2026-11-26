using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleDungeonEntrustEntranceChallenge : ModuleDungeonEntrustEntranceBase
{
	private const string ACTIVE_ENTRANCE_ROOT = "active_entrance_root";

	private GameObjectBinderWrapBool m_activeEntranceRoot;

	private const string TRAN_ROGUE = "tran_rogue";

	private const string TRAN_ABYSS = "tran_abyss";

	private RectTransform m_tranRogue;

	private RectTransform m_tranAbyss;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tranRogue = bind.GetComponent<RectTransform>("tran_rogue");
		m_tranAbyss = bind.GetComponent<RectTransform>("tran_abyss");
		m_activeEntranceRoot = new GameObjectBinderWrapBool("active_entrance_root", bind);
	}

	public override void EnterOtherPage()
	{
		m_activeEntranceRoot.Value = false;
	}

	public override void ReturnToEntrancePage()
	{
		m_activeEntranceRoot.Value = true;
	}

	protected override void SetEntranceTranList()
	{
		entranceTranList.Clear();
		entranceTranList.Add(m_tranRogue);
		entranceTranList.Add(m_tranAbyss);
	}

	public override void PlayTabChange(bool isLeft)
	{
	}

	public override void PlayLifeCycle(EUIStatus status)
	{
	}

	public override void InitAnim()
	{
	}
}
