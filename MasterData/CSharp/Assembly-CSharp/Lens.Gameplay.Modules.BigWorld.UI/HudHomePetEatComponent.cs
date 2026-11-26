using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur.WorldHud;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudHomePetEatComponent : HudSubBaseComponent
{
	public LImage icon;

	public LTextMeshProUGUI txt;

	public override void Reset2Cache()
	{
		base.Reset2Cache();
	}

	public override void Refresh()
	{
		HomePetEntity entity = ((PetEatToken)m_UserToken).owner.GetEntity<HomePetEntity>();
		if (entity == null)
		{
			m_View.SetVisible(visible: false);
			return;
		}
		bool visible = entity.homePetData.GetPetObject() != null;
		m_View.SetVisible(visible);
		if (!(m_UserToken is PetEatToken petEatToken))
		{
			return;
		}
		if (string.IsNullOrEmpty(petEatToken.text))
		{
			m_View.SetVisible(visible: false);
			return;
		}
		txt.text = petEatToken.text;
		if (!string.IsNullOrEmpty(petEatToken.icon))
		{
			icon.LoadSprite(petEatToken.icon);
			icon.gameObject.SetActive(value: true);
		}
		else
		{
			icon.gameObject.SetActive(value: false);
		}
	}
}
