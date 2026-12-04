using System;

namespace CustomGamePlay;

public class FBackPackItemListenInfo
{
	public int Id;

	public int Num;

	public int NextLogicFrame;

	public int NextLogicFrameInterval;

	public int CheckCount;

	public Action<uint, int, int>? Action;
}
