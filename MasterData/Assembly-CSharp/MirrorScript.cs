using UnityEngine;

public class MirrorScript : MonoBehaviour
{
	[Tooltip("Maximum number of per pixel lights that will show in the mirrored image")]
	public int m_maximumPerPixelLights = 2;

	[Tooltip("Texture size for the mirror, depending on how close the player can get to the mirror, this will need to be larger")]
	public int m_textureSize = 768;

	[Tooltip("Subtracted from the near plane of the mirror")]
	public float m_clipPlaneOffset = 0.07f;

	[Tooltip("Far clip plane for mirro camera")]
	public float m_farClipPlane = 1000f;

	[Tooltip("What layers will be reflected?")]
	public LayerMask m_reflectLayers = -1;

	[Tooltip("Add a flare layer to the reflection camera?")]
	public bool m_addFlareLayer;

	[Tooltip("For quads, the normal points forward (true). For planes, the normal points up (false)")]
	public bool m_normalIsForward = true;

	[Tooltip("Aspect ratio (width / height). Set to 0 to use default.")]
	public float m_aspectRatio;

	[Tooltip("Set to true if you have multiple mirrors facing each other to get an infinite effect, otherwise leave as false for a more realistic mirror effect.")]
	public bool m_mirrorRecursion;
}
