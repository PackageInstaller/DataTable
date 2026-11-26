using UnityEngine;

namespace Lens.Gameplay.UI;

public interface IModuleMenuBgChangeSlotDrag
{
	void OnHeroSoulSlotDragBegin(int slotIndex, Vector2 screenPos);

	void OnHeroSoulSlotDrag(int slotIndex, Vector2 screenPos);

	void OnHeroSoulSlotDragEnd(int slotIndex, Vector2 screenPos);
}
