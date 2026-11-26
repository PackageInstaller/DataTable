using UnityEngine;

namespace Lens.Gameplay.UI;

internal delegate bool MiniMapJudgeOutMaskDelegate(ModuleMainMiniMap.MapMarkAndTaskData nodeIcon, Vector3 entityPos, Vector3 markPos, Vector3 playerPos, Vector3 playerUIPos, out Vector2 result);
