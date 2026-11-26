using Lens.Framework;

namespace Lens.Gameplay.UI;

public class InteractItemData : IClass
{
	public string icon;

	public string txt_content;

	public bool bLock;

	public bool allowClickWhenLocked;

	public bool bSpecial;

	public bool noReddot;

	public string reddotKey;

	public bool isGray;

	public int interactType;

	public bool showDividingLineAfter;

	public bool bPress;

	public int lockSystemId;

	public bool CanClick
	{
		get
		{
			if (bLock)
			{
				return allowClickWhenLocked;
			}
			return true;
		}
	}

	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	void IClass.OnReset()
	{
		icon = null;
		txt_content = null;
		bLock = false;
		allowClickWhenLocked = false;
		bSpecial = false;
		noReddot = false;
		reddotKey = null;
		isGray = false;
		interactType = 0;
		showDividingLineAfter = false;
		bPress = false;
		lockSystemId = 0;
	}
}
