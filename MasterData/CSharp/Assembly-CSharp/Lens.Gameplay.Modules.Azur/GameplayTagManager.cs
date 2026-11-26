using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework;
using Lens.Framework.Core;

namespace Lens.Gameplay.Modules.Azur;

public class GameplayTagManager : Singleton<GameplayTagManager>, IGameplayTagManagerOperate
{
	public const string GAMEPLAY_TAG_SETTING_FILE_PATH = "Config/Gameplay/GameplayTagSetting.asset";

	public const string GAMEPLAY_TAG_CHANGE_LIST = "[AzurAmazingTool][GameplayTag]";

	private GameplayTagNode m_rootNode;

	private Dictionary<int, GameplayTagNode> m_hashCode2NodeDict;

	private Dictionary<string, GameplayTagNode> m_string2NodeDict;

	public new static GameplayTagManager Instance
	{
		get
		{
			if (Singleton<GameplayTagManager>.p_instance == null)
			{
				Singleton<GameplayTagManager>.GetInstance();
			}
			return Singleton<GameplayTagManager>.p_instance;
		}
	}

	public GameplayTagNode RootNode => m_rootNode;

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		LoadSetting();
	}

	public void LoadSetting()
	{
		if (m_rootNode != null)
		{
			ClassManager.Free(m_rootNode);
		}
		m_rootNode = ClassManager.Get<GameplayTagNode>();
		if (m_hashCode2NodeDict == null)
		{
			m_hashCode2NodeDict = new Dictionary<int, GameplayTagNode>();
		}
		m_hashCode2NodeDict.Clear();
		if (m_string2NodeDict == null)
		{
			m_string2NodeDict = new Dictionary<string, GameplayTagNode>();
		}
		m_string2NodeDict.Clear();
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<GameplayTagSetting>("Config/Gameplay/GameplayTagSetting.asset", EAssetOperationModule.World);
		GameplayTagSetting asset = assetOperation.GetAsset<GameplayTagSetting>();
		assetOperation.Dispose();
		if (!asset)
		{
			return;
		}
		foreach (string tag in asset.tags)
		{
			string[] array = tag.Split('.');
			GameplayTagNode gameplayTagNode = m_rootNode;
			foreach (string tagName in array)
			{
				GameplayTagNode gameplayTagNode2 = gameplayTagNode.GenChildNode(tagName);
				m_hashCode2NodeDict.set_Item(gameplayTagNode2.TagHashCode, gameplayTagNode2);
				m_string2NodeDict.set_Item(gameplayTagNode2.Tag, gameplayTagNode2);
				gameplayTagNode = gameplayTagNode2;
			}
		}
		foreach (string uniqueTag in asset.uniqueTags)
		{
			int hashCode = uniqueTag.GetHashCode();
			foreach (GameplayTagNode value in m_hashCode2NodeDict.Values)
			{
				value.RefreshUniqueParentHashCode(hashCode);
			}
		}
	}

	public GameplayTagNode GetTagNode(GameplayTag tag)
	{
		return GetTagNode(tag.HashCode);
	}

	public GameplayTagNode GetTagNode(int hashCode)
	{
		if (m_hashCode2NodeDict != null && m_hashCode2NodeDict.TryGetValue(hashCode, out var value))
		{
			return value;
		}
		return null;
	}

	public GameplayTagNode GetTagNode(string tag)
	{
		if (m_string2NodeDict != null && m_string2NodeDict.TryGetValue(tag, out var value))
		{
			return value;
		}
		return null;
	}

	public bool GetTagNodeOperate(GameplayTag tag, out GameplayTagNode tagNode)
	{
		tagNode = GetTagNode(tag);
		return tagNode != null;
	}

	public void AddTagNodeForDebugGM(string tagName)
	{
	}
}
