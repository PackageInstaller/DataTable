using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[CreateAssetMenu(fileName = "ast_offsetAniIndexer.asset", menuName = "CreateCustomAsset/捏人/创建offsetAniIndexer")]
public class OffsetAniIndexer : ScriptableObject
{
	private static OffsetAniIndexer theIndexer = null;

	public static string assetPath = "Character/ast_offsetAniIndexer.asset";

	private static AssetOperation m_AssetHandler;

	public List<OffsetAniItem> offsetAniItems = new List<OffsetAniItem>();

	public static OffsetAniIndexer Instance
	{
		get
		{
			if (theIndexer == null)
			{
				if (Define.projectType == EProjectType.Bundle)
				{
					m_AssetHandler = AssetManager.Instance.LoadAssetSync<ScriptableObject>(assetPath, EAssetOperationModule.UI);
					if (m_AssetHandler.Success)
					{
						theIndexer = m_AssetHandler.GetAsset<OffsetAniIndexer>();
					}
					else
					{
						Debug.LogError("Dont has Character/ast_offsetAniIndexer.asset");
					}
				}
				if (theIndexer == null)
				{
					return null;
				}
			}
			return theIndexer;
		}
	}

	public bool HasOffsetByName(string wardrobeName)
	{
		foreach (OffsetAniItem offsetAniItem in offsetAniItems)
		{
			if (offsetAniItem.wardrobeName == wardrobeName)
			{
				return true;
			}
		}
		return false;
	}

	public OffsetAniItem GetOffsetByName(string wardrobeName)
	{
		foreach (OffsetAniItem offsetAniItem in offsetAniItems)
		{
			if (offsetAniItem.wardrobeName == wardrobeName)
			{
				return offsetAniItem;
			}
		}
		return null;
	}

	public void AddOffset(string wardrobeName, float offset, AnimationClip clip)
	{
		if (!HasOffsetByName(wardrobeName))
		{
			offsetAniItems.Add(new OffsetAniItem(wardrobeName, offset, clip));
		}
	}

	public void RemoveOffsetByName(string wardrobeName)
	{
		foreach (OffsetAniItem offsetAniItem in offsetAniItems)
		{
			offsetAniItem.Dispose();
			offsetAniItems.Remove(offsetAniItem);
		}
	}

	public void Clear()
	{
		offsetAniItems.Clear();
	}
}
