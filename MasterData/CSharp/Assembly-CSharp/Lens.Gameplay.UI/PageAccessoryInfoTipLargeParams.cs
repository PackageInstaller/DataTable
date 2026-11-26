using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageAccessoryInfoTipLargeParams : UIOptions
{
	public int guid;

	public int itemId;

	public bool scrollToAccess;

	public bool isBlockJump;

	public override void OnReset()
	{
		guid = 0;
		itemId = 0;
		scrollToAccess = false;
		isBlockJump = false;
	}
}
