using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class cellScanPetGene : UIModule
{
	public class Const
	{
		public static string rarityIcon = "rarityIcon";
	}

	private List<int> rarityIndex = new List<int> { 5, 4, 4, 3, 2, 1, 6 };

	public override void Created()
	{
		bind.SetString(Const.rarityIcon, string.Empty);
	}

	public void Refresh(int rarity)
	{
		string val = $"UI/Atlas/PetScan/tex_starlink_lens_bg_yz0{rarityIndex.get_Item(rarity)}.png";
		bind.SetString(Const.rarityIcon, val);
	}
}
