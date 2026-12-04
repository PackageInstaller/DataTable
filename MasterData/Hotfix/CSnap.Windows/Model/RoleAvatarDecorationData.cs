using CSnap.Core;

namespace Model;

public class RoleAvatarDecorationData : TrialCardItem, IRecycle
{
	public int id;

	public bool isNew;

	public bool isShow;

	public void OnDestroy()
	{
	}

	public void OnGet()
	{
		id = 0;
		isNew = false;
	}

	public void OnRelease()
	{
		id = 0;
		isNew = false;
	}
}
