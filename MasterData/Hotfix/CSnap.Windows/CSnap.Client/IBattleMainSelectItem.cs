using UnityEngine;

namespace CSnap.Client;

public interface IBattleMainSelectItem
{
	bool OnInit(int _id);

	int GetId();

	ulong GetItemNameId();

	Sprite GetItemIcon();
}
