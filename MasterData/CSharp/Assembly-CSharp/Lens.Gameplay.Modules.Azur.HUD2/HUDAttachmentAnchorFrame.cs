using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

public readonly struct HUDAttachmentAnchorFrame(bool _valid, Vector3 _basePosition, Quaternion _rotation)
{
	public readonly bool valid = _valid;

	public readonly Vector3 position = _basePosition;

	public readonly Quaternion rotation = _rotation;

	public static readonly HUDAttachmentAnchorFrame kInvalid = new HUDAttachmentAnchorFrame(_valid: false, Vector3.zero, Quaternion.identity);
}
