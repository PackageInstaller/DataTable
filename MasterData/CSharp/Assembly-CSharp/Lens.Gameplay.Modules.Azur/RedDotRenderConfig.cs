using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public struct RedDotRenderConfig
{
	public string rootPath;

	public ERedDotRenderType type;

	public ERedDotPosition position;

	public GameObject externalGameObject;

	public Transform tranRedDotParent;

	public Vector2 customOffset;

	public Vector3 customScale;

	public string customPrefabPath;

	public bool IsExternalGameObject => externalGameObject != null;

	public bool IsRedDotParentTran => tranRedDotParent != null;

	public bool IsValid
	{
		get
		{
			if (string.IsNullOrEmpty(rootPath) && !(externalGameObject != null))
			{
				return tranRedDotParent != null;
			}
			return true;
		}
	}

	public RedDotRenderConfig(string path, ERedDotRenderType renderType = ERedDotRenderType.Normal, ERedDotPosition pos = ERedDotPosition.TopRight)
	{
		rootPath = path;
		type = renderType;
		position = pos;
		externalGameObject = null;
		tranRedDotParent = null;
		customOffset = Vector2.zero;
		customScale = Vector3.one;
		customPrefabPath = string.Empty;
	}

	public RedDotRenderConfig(GameObject go)
	{
		rootPath = null;
		type = ERedDotRenderType.Custom;
		position = ERedDotPosition.Custom;
		externalGameObject = go;
		tranRedDotParent = null;
		customOffset = Vector2.zero;
		customScale = Vector3.one;
		customPrefabPath = string.Empty;
	}

	public RedDotRenderConfig(Transform tran, Vector2 offset = default(Vector2), ERedDotRenderType renderType = ERedDotRenderType.Normal, ERedDotPosition pos = ERedDotPosition.TopRight)
	{
		rootPath = null;
		type = renderType;
		position = pos;
		externalGameObject = null;
		tranRedDotParent = tran;
		customOffset = ((offset == default(Vector2)) ? Vector2.zero : offset);
		customScale = Vector3.one;
		customPrefabPath = string.Empty;
	}
}
