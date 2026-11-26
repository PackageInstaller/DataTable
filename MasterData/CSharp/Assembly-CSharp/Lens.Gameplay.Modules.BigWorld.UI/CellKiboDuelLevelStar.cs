using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class CellKiboDuelLevelStar : UIModule
{
	private const string IMG_ACTIVE = "imgActive";

	public LImage m_img_active;

	public override void Created()
	{
		m_img_active = bind.GetComponent<LImage>("imgActive");
	}

	public void SetStarActive(bool active)
	{
		m_img_active.gameObject.SetActive(active);
	}
}
