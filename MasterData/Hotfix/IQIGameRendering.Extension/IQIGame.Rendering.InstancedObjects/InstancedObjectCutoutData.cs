using UnityEngine;

namespace IQIGame.Rendering.InstancedObjects;

[DisallowMultipleComponent]
[AddComponentMenu("IQIGame Rendering/Instanced Object Cutout Data")]
public sealed class InstancedObjectCutoutData : MonoBehaviour
{
	[SerializeField]
	[HideInInspector]
	private Texture2D _mask;

	[SerializeField]
	[HideInInspector]
	private Vector3 _localCenter;

	[SerializeField]
	[HideInInspector]
	private Vector3 _localAxisX = Vector3.right;

	[SerializeField]
	[HideInInspector]
	private Vector3 _localAxisY = Vector3.up;

	[SerializeField]
	[HideInInspector]
	private Vector3 _localNormal = Vector3.forward;

	[SerializeField]
	[HideInInspector]
	private Vector2 _size;

	[SerializeField]
	[HideInInspector]
	private float _halfDepth;

	[SerializeField]
	[HideInInspector]
	[Range(0f, 1f)]
	private float _maskThreshold = 0.5f;

	[SerializeField]
	[HideInInspector]
	private bool _isBaked;

	public Texture2D Mask => _mask;

	public Vector3 LocalCenter => _localCenter;

	public Vector3 LocalAxisX => _localAxisX;

	public Vector3 LocalAxisY => _localAxisY;

	public Vector3 LocalNormal => _localNormal;

	public Vector2 Size => _size;

	public float HalfDepth => _halfDepth;

	public float MaskThreshold => _maskThreshold;

	public bool IsBaked
	{
		get
		{
			if (_isBaked)
			{
				return _mask != null;
			}
			return false;
		}
	}
}
