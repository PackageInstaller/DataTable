using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class ObjectsVertexMotion : HotBehaviour
{
	private float progress;

	public float progressScale = 5f;

	public float duration = 1f;

	private Vector3 _center = Vector3.zero;

	private List<GameObject> _gameObjects = new List<GameObject>();

	private List<MaterialPropertyBlock> _blocks = new List<MaterialPropertyBlock>();

	private void Awake()
	{
		foreach (object item in base.transform)
		{
			Transform transform = item as Transform;
			_gameObjects.Add(transform.gameObject);
		}
		_center = base.transform.position;
		InitialMotion();
	}

	private void OnEnable()
	{
		ResetMotion();
		DOTween.To(() => progress, (float x) =>
		{
			progress = x;
		}, 1f, duration);
	}

	public override void Update()
	{
		if (progress >= 1f)
		{
			progress = 1f;
		}
		else
		{
			UpdateMotion();
		}
	}

	private void UpdateMotion()
	{
		for (int i = 0; i < _gameObjects.Count; i++)
		{
			MeshRenderer component = _gameObjects.get_Item(i).GetComponent<MeshRenderer>();
			MaterialPropertyBlock materialPropertyBlock = _blocks.get_Item(i);
			materialPropertyBlock.SetFloat("_Progress", progress);
			materialPropertyBlock.SetFloat("_ProgressScale", progressScale);
			materialPropertyBlock.SetVector("_Center", _center);
			component.SetPropertyBlock(materialPropertyBlock);
		}
	}

	private void InitialMotion()
	{
		foreach (GameObject gameObject in _gameObjects)
		{
			MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			component.GetPropertyBlock(materialPropertyBlock);
			_blocks.Add(materialPropertyBlock);
		}
	}

	private void ResetMotion()
	{
		progress = 0f;
	}
}
