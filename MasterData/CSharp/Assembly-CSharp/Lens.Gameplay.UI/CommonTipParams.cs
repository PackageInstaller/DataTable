using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CommonTipParams : UIOptions
{
	public string txtTitle;

	public string txtConfirm;

	public string txtCancel;

	public bool hideConfirm;

	public bool hideCancel;

	public string txtExtra;

	public bool hideExtra = true;

	public override void OnReset()
	{
		txtTitle = null;
		txtConfirm = null;
		txtCancel = null;
		hideConfirm = false;
		hideCancel = false;
		txtExtra = null;
		hideExtra = true;
	}
}
