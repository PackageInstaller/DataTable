using Azur.Gameplay.WorldPlayable;

namespace Azur.Gameplay.UI;

public class ModuleWumiOneTouchDrawMainOptions : UIModuleOptions
{
	public WumiOneTouchDrawInitData controllerInitData;

	public CellWumiOneTouchBodyPartOptions bodyPartOptions;

	public float boardUiCellWidth;

	public float boardUiCellHeight;

	public override void OnReset()
	{
		controllerInitData = default;
		bodyPartOptions = null;
		boardUiCellWidth = 0f;
		boardUiCellHeight = 0f;
		base.OnReset();
	}
}
