using Azur.Gameplay.UI;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class ChatBackgroundInfo : IClass
{
	public int info_ConfigId;

	public BubbleShowType info_Type;

	public BubbleBackGroundStatus info_Status;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		info_ConfigId = 0;
		info_Type = BubbleShowType.None;
		info_Status = BubbleBackGroundStatus.None;
	}
}
