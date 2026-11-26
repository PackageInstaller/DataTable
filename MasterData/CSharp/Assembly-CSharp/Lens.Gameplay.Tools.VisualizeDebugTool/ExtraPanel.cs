using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class ExtraPanel : MonoBehaviour, IPanelProvider
{
	public Text content;

	public Text title;

	public void SetTitle(string msg)
	{
		title.text = msg;
	}

	public void SetText(string msg)
	{
		content.text = msg;
	}
}
