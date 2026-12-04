using System.Collections;
using UnityEngine;

namespace CSnap.Client;

public interface ILoopCell
{
	void InitCell(ISelectScrollHandler handlder);

	void ReleaseCell();

	void UpdateCell(IList dataList, int index, bool playUpdateAnim = true);

	void RecycleCell();

	Vector2 GetItemSize();

	void PlayAudio();
}
