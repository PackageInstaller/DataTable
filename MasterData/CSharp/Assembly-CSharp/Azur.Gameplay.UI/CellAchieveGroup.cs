using Lens.Framework.UI;

namespace Azur.Gameplay.UI;

[CSPage("CellAchieveGroup")]
public class CellAchieveGroup : UIModule
{
	private LImage imageIcon;

	private LText name;

	private LText value;

	private LButton button;

	public override void Created()
	{
		imageIcon = bind.GetComponent<LImage>("img_icon");
		name = bind.GetComponent<LText>("txt_name");
		value = bind.GetComponent<LText>("txt_achValue");
		button = bind.GetComponent<LButton>("button");
		button.onClick.AddListener(OnClick_btnAchieveDetail);
	}

	public override void OnClose()
	{
	}

	public override void OnOpen()
	{
	}

	public void OnUpdate(float time)
	{
	}

	public void OnClick_btnAchieveDetail()
	{
	}
}
