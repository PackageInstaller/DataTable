using System;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public class ReverberationInfo
{
	public int flagSize = 20;

	public float space;

	public float offset;

	public MyColor downFlagColorTop = new MyColor(1f, 0f, 0f, 1f);

	public MyColor downFlagColorBot = new MyColor(1f, 0.3f, 0.3f, 1f);

	public MyColor upFlagColorTop = new MyColor(0f, 0f, 1f, 1f);

	public MyColor upFlagColorBot = new MyColor(0.3f, 0.3f, 1f, 1f);
}
