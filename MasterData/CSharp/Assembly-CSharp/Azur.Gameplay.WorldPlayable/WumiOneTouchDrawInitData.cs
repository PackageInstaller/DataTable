using System.Collections.Generic;
using Unity.Mathematics;

namespace Azur.Gameplay.WorldPlayable;

public struct WumiOneTouchDrawInitData
{
	public int boardWidth;

	public int boardHeight;

	public List<int2> hollowBoardPartList;

	public List<int2> wumiBodyStartPartList;
}
