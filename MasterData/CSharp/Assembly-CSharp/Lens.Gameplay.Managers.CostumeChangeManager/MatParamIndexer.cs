using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[CreateAssetMenu(fileName = "ast_matParamIndexer.asset", menuName = "CreateCustomAsset/捏人/生成MatIndexer", order = 0)]
public class MatParamIndexer : ScriptableObject, ISerializationCallbackReceiver
{
	private static MatParamIndexer theIndexer = null;

	public static string addressablePath = "Assets/ResourcesAssets/Character/ast_matParamIndexer.asset";

	private static AssetOperation m_AssetHandler;

	public static string collectionBasePath = "Assets/ResourcesAssets/Character/MatParams/";

	[SerializeField]
	public List<MatParamAssetItem> matParamItems = new List<MatParamAssetItem>();

	private Dictionary<string, MatParamAssetItem> matParamDict = new Dictionary<string, MatParamAssetItem>();

	public static MatParamIndexer Instance
	{
		get
		{
			if (theIndexer == null)
			{
				if (Application.isPlaying && Define.projectType == EProjectType.Bundle)
				{
					m_AssetHandler = AssetManager.Instance.LoadAssetSync<MatParamIndexer>(addressablePath, EAssetOperationModule.Battle);
					if (m_AssetHandler.IsDone)
					{
						theIndexer = m_AssetHandler.GetAsset<MatParamIndexer>();
					}
					else
					{
						Debug.LogError("Dont has Character/ast_partIndexer.asset");
					}
				}
				if (theIndexer == null)
				{
					return null;
				}
				theIndexer.UpdateMatParamDict();
			}
			return theIndexer;
		}
	}

	public void AddMatParam(string name, MatParamAsset asset)
	{
		MatParamAssetItem value = new MatParamAssetItem(name, asset);
		matParamDict.set_Item(name, value);
	}

	public void RemoveMatParam(string name)
	{
		if (matParamDict.ContainsKey(name))
		{
			matParamDict.get_Item(name).Dispose();
			matParamDict.Remove(name);
		}
	}

	public MatParamAssetItem GetMatParamItem(string matParamName)
	{
		matParamDict.TryGetValue(matParamName, out var value);
		return value;
	}

	public string GetMatParamItemPath(string matParamName)
	{
		if (matParamDict.TryGetValue(matParamName, out var value))
		{
			return value.addressablePath;
		}
		return string.Empty;
	}

	private string UpperFirstChar(string str)
	{
		return char.ToUpper(str.get_Chars(0)) + str.Substring(1);
	}

	private void UpdateMatParamList()
	{
		matParamItems.Clear();
		foreach (MatParamAssetItem value in matParamDict.Values)
		{
			matParamItems.Add(value);
		}
	}

	public void ClearAll()
	{
		matParamDict.Clear();
		matParamItems.Clear();
	}

	private void UpdateMatParamDict()
	{
		matParamDict.Clear();
		for (int i = 0; i < matParamItems.Count; i++)
		{
			MatParamAssetItem matParamAssetItem = matParamItems.get_Item(i);
			matParamDict.Add(matParamAssetItem.name, matParamAssetItem);
		}
	}

	public void PathT2S()
	{
	}

	public void OnBeforeSerialize()
	{
		UpdateMatParamList();
	}

	public void OnAfterDeserialize()
	{
		UpdateMatParamDict();
	}
}
