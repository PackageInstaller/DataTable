using System;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class SurpriseTipData : IClass
{
	public string BossImg { get; set; }

	public string Content { get; set; }

	public uint LeftTime { get; set; }

	public Action OnClose { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		BossImg = string.Empty;
		Content = string.Empty;
		LeftTime = 0u;
		OnClose = null;
	}
}
