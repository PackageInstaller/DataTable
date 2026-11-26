using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellPetCatchBonusIcon : UIModule
{
	private const string BIND_ACTIVE_NO = "active_no";

	private const string BIND_ACTIVE_COLORFUL = "active_colorful";

	private const string BIND_ACTIVE_GOLD = "active_gold";

	private const string BIND_ACTIVE_PURPLE = "active_purple";

	private const string BIND_ACTIVE_BLUE = "active_blue";

	private const string BIND_ACTIVE_GREY = "active_grey";

	public override void Created()
	{
	}

	public void SetRank(int rank)
	{
		HideAll();
		switch (rank)
		{
		case 1:
		case 2:
			bind.SetBool("active_grey", val: true);
			break;
		case 3:
			bind.SetBool("active_blue", val: true);
			break;
		case 4:
			bind.SetBool("active_purple", val: true);
			break;
		case 5:
			bind.SetBool("active_gold", val: true);
			break;
		case 6:
			bind.SetBool("active_colorful", val: true);
			break;
		default:
			bind.SetBool("active_no", val: true);
			break;
		}
	}

	private void HideAll()
	{
		bind.SetBool("active_no", val: false);
		bind.SetBool("active_colorful", val: false);
		bind.SetBool("active_gold", val: false);
		bind.SetBool("active_purple", val: false);
		bind.SetBool("active_blue", val: false);
		bind.SetBool("active_grey", val: false);
	}
}
