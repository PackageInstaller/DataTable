using Lens.Framework;

namespace Lens.Gameplay.UI;

public class SubmitItemDatas : IClass
{
	public int Id;

	public SubmitActState State;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Id = 0;
		State = SubmitActState.None;
	}
}
