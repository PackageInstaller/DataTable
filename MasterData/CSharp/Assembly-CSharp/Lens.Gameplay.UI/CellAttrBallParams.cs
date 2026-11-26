using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellAttrBallParams : UIOptions
{
	public int index;

	public string imgBall;

	public string imgIcon;

	public string attrName;

	public string attrInfo;

	public bool isSelected;

	public UnityAction<int> onClickCallback;

	public override void OnReset()
	{
		base.OnReset();
		index = 0;
		imgBall = "";
		imgIcon = "";
		attrName = "";
		attrInfo = "";
		isSelected = false;
		onClickCallback = null;
	}
}
