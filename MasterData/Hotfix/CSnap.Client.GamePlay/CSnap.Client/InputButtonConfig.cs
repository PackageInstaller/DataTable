using cfg.common;

namespace CSnap.Client;

public class InputButtonConfig
{
	public PlayerInputType id;

	public float xSize;

	public float ySize;

	public EBtnShapeType type;

	public bool isFixed;

	public InputButtonConfig(PlayerInputType id, float xSize, float ySize, EBtnShapeType type, bool isFixed)
	{
		this.id = id;
		this.xSize = xSize;
		this.ySize = ySize;
		this.type = type;
		this.isFixed = isFixed;
	}
}
