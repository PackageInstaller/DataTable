using UnityEngine;

namespace BlackJack.ProjectU.UI;

public interface IRollScrollView
{
	void OnDragScrollViewBegin();

	void OnDragScrollViewMove(Vector2 p1);

	void OnDragScrollViewEnd();
}
