using UnityEngine.UI;

namespace CSnap.Client;

public class MonoAIBuffItemView : UIMonoBase
{
	public Image imgicon;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgicon = GetUIObjectByIndex<Image>(0);
	}
}
