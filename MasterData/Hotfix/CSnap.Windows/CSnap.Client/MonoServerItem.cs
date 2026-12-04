using TMPro;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoServerItem : UIMonoBase
{
	public Image imgstate;

	public TextMeshProUGUI txtserver;

	public Image imgnew;

	public Image imgcheckmark;

	public override void RegisterUI()
	{
		imgstate = GetUIObjectByIndex<Image>(0);
		txtserver = GetUIObjectByIndex<TextMeshProUGUI>(1);
		imgnew = GetUIObjectByIndex<Image>(2);
		imgcheckmark = GetUIObjectByIndex<Image>(3);
	}
}
