using UnityEngine;

namespace BlackJack.ProjectU.UI;

public interface IRollScrollView
{
	void OnDragScrollViewBegin();

	void OnDragScrollViewMove(Vector2 _1);

	void OnDragScrollViewEnd();
}
