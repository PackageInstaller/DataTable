using UnityEngine;

public class Process2DBlockEffect : HotBehaviour
{
	private Transform _cameraTransform;

	private void Start()
	{
		_cameraTransform = GameCamera.inst.transform;
		Common.ChangeLayer(transform, LayerDefine.LayerEffect);
		Renderer componentInChildren = gameObject.GetComponentInChildren<Renderer>();
		if (componentInChildren != null)
		{
			Material material = componentInChildren.material;
			material.renderQueue = 2999;
		}
	}

	public override void Update()
	{
		if (!(_cameraTransform == null))
		{
			transform.localEulerAngles = _cameraTransform.localEulerAngles;
		}
	}
}
