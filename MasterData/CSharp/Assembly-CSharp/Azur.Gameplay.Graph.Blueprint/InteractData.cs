using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Entity触发交互", 0)]
[Description("自定义交互数据")]
public class InteractData
{
	public BBParameter<int> id;

	public BBParameter<string> btnName;

	public BBParameter<string> btnIcon;

	public BBParameter<float> range;

	public BBParameter<bool> playAnim;

	public List<List<string>> overrideParams;

	public InteractData()
	{
		id = 0;
		btnName = string.Empty;
		btnIcon = string.Empty;
		range = 0f;
		playAnim = false;
		overrideParams = new List<List<string>>();
	}
}
