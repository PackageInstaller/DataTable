using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.UI;

public interface IJadeRestoreScreenPosCheck
{
	List<RectTransform> pieceRects { get; }

	bool Check(Vector2 curPos, out int index);

	void SetNum(int count);
}
