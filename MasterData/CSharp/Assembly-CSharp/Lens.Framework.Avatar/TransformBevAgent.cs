using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Framework.Avatar;

public class TransformBevAgent : IBevAgent, IAvatarAgent, IClass
{
	public IAvatar avatar { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public Transform[] trams { get; private set; }

	public string[] tramsPath { get; private set; }

	public List<ModelControl.DefaultBoneData> defaultTrans { get; private set; }

	public Transform[] ikTargets { get; private set; }

	public void OnInit(IAvatar avatar)
	{
		this.avatar = avatar;
		if (avatar is ModelControl modelControl)
		{
			trams = modelControl.trams;
			tramsPath = modelControl.tramsPath;
			defaultTrans = modelControl.defaultTrans;
			ikTargets = modelControl.ikTargets;
		}
		else if (avatar is ModelControl2 modelControl2)
		{
			trams = modelControl2.trams;
			tramsPath = modelControl2.tramsPath;
		}
	}

	public void OnReset()
	{
		avatar = null;
		trams = null;
		tramsPath = null;
		defaultTrans = null;
		ikTargets = null;
	}

	public Transform Get(string name)
	{
		for (int i = 0; i < trams.Length; i++)
		{
			if (!trams[i])
			{
				trams[i] = avatar.transform.Find(tramsPath[i]);
			}
			if ((bool)trams[i] && trams[i].name == name)
			{
				return trams[i];
			}
		}
		if (!string.IsNullOrEmpty(name))
		{
			return avatar.transform.Find(name);
		}
		return avatar.transform;
	}

	public Transform GetTransform(string name, bool isDefault = true)
	{
		if (isDefault && defaultTrans != null)
		{
			for (int i = 0; i < defaultTrans.Count; i++)
			{
				if (defaultTrans.get_Item(i).key == name)
				{
					return defaultTrans.get_Item(i).defaultBone;
				}
			}
		}
		if (trams != null)
		{
			for (int j = 0; j < trams.Length; j++)
			{
				if ((bool)trams[j] && trams[j].name == name)
				{
					return trams[j];
				}
			}
		}
		return FindChild(avatar.transform, name);
	}

	public void SetLayer(int layer)
	{
		SetLayerRecursively(avatar.transform, layer);
	}

	public Transform FindChild(Transform root, string name)
	{
		if (root.name == name)
		{
			return root;
		}
		for (int i = 0; i < root.childCount; i++)
		{
			Transform transform = FindChild(root.GetChild(i), name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	private void SetLayerRecursively(Transform obj, int newLayer)
	{
		if (!obj)
		{
			return;
		}
		obj.gameObject.layer = newLayer;
		foreach (Transform item in obj.transform)
		{
			if ((bool)item)
			{
				SetLayerRecursively(item, newLayer);
			}
		}
	}

	public Transform GetIkTargets(int index)
	{
		if (ikTargets != null && ikTargets.Length > index)
		{
			return ikTargets[index];
		}
		return null;
	}
}
