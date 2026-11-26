using Lens.Gameplay.Modules.Azur.WorldHud;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudCatchRejectComponent : HudSubBaseComponent
{
	public CatchRejectView catchRejectView;

	public override void Refresh()
	{
		base.Refresh();
		MonsterEntity monsterEntity = ((IHudSysViewToken)m_UserToken)?.owner.entity as MonsterEntity;
		bool visible = false;
		if (monsterEntity != null && monsterEntity.data != null && PetCatchManager.TryGetAimedRejectReason(monsterEntity.data, out var reason))
		{
			visible = true;
			catchRejectView?.SetReason(reason, monsterEntity.data);
		}
		else
		{
			catchRejectView?.Hide();
		}
		m_View?.SetVisible(visible, WorldHudDefine.EHudHideReason.CanCatchMonster);
	}
}
