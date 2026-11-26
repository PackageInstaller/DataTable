using Lens.Gameplay.Tools.VisualizeDebugTool;

namespace Gameplay.Tools.VisualizeDebugTool.Panel;

public class OtherSetUI : BaseCaptureUI
{
	private void Start()
	{
	}

	public override void Open()
	{
		gameObject.SetActive(value: true);
	}

	public override void Close()
	{
		gameObject.SetActive(value: false);
	}
}
