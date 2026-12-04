#define LOG_PUBLISH
#define LOG_WARNING
using System;
using System.Collections.Generic;
using BulletGraphInfo;
using CSnap.Core;
using CustomGamePlay;
using LogicTimeLineTools;
using Newtonsoft.Json;
using UnityEngine;
using cfg;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class PbConfigService : IPbConfigService, IService
{
	public EServiceType ServiceType => EServiceType.PbConfig;

	public Tables GetTables()
	{
		return PbConfigManager.GetTables();
	}

	public void Initialize()
	{
		PbConfigManager.Initialize();
	}

	public void PostInitialize()
	{
	}

	public void Reset()
	{
	}

	public void PreShutdown()
	{
		PbConfigManager.ShutDown();
	}

	public void Shutdown()
	{
	}

	public void LoadBulletBehaviorJson(Dictionary<int, BulletLogicBehaviorGroup> bulletBehaviorGroupDic)
	{
		bulletBehaviorGroupDic.Clear();
		JsonSerializerSettings settings = new JsonSerializerSettings
		{
			TypeNameHandling = TypeNameHandling.All,
			TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Simple
		};
		string text = "Assets/GameRes/ConfigAsset/bulletSaveInfo.json";
		TextAsset textAsset = AssetFacade4Battle.LoadAsset<TextAsset>(text);
		if ((object)textAsset == null)
		{
			Log.Error("[Bullet]无法获取编辑器配置文件!!,请检查路径:" + text);
			return;
		}
		BulletSaveInfo bulletSaveInfo = JsonConvert.DeserializeObject<BulletSaveInfo>(textAsset.text, settings);
		if (bulletSaveInfo == null)
		{
			return;
		}
		Dictionary<int, string> behaviorSavePath = bulletSaveInfo.behaviorSavePath;
		List<string> list = CollectionPool<List<string>, string>.Get();
		foreach (KeyValuePair<int, string> item in behaviorSavePath)
		{
			list.Add(item.Value);
		}
		for (int i = 0; i < list.Count; i++)
		{
			TextAsset textAsset2 = AssetFacade4Battle.LoadAsset<TextAsset>(list.get_Item(i));
			if ((object)textAsset2 != null)
			{
				BulletGraphData graphData = JsonConvert.DeserializeObject<BulletGraphData>(textAsset2.text, settings);
				HandleGraphData(graphData, bulletBehaviorGroupDic);
			}
		}
	}

	private void HandleGraphData(BulletGraphData graphData, Dictionary<int, BulletLogicBehaviorGroup> bulletBehaviorGroupDic)
	{
		int behaviorGroupId = graphData.BehaviorGroupId;
		if (!bulletBehaviorGroupDic.ContainsKey(behaviorGroupId))
		{
			bulletBehaviorGroupDic.Add(behaviorGroupId, new BulletLogicBehaviorGroup());
		}
		BulletLogicBehaviorGroup bulletLogicBehaviorGroup = bulletBehaviorGroupDic.get_Item(behaviorGroupId);
		foreach (NodeData node in graphData.nodes)
		{
			if (node.bIsValidNode)
			{
				EBulletBehaviorType bulletBehaviorType = node.BulletBehaviorType;
				if (!bulletLogicBehaviorGroup.BulletBehaviorGroupDic.ContainsKey(bulletBehaviorType))
				{
					bulletLogicBehaviorGroup.BulletBehaviorGroupDic.Add(bulletBehaviorType, new List<BulletBehaviorBase>());
				}
				bulletLogicBehaviorGroup.BulletBehaviorGroupDic.get_Item(bulletBehaviorType).Add(node.BulletBehavior);
			}
		}
	}

	public Dictionary<string, EditorLogicTimelineDataBase> GetAllAbilityLogicTimeLine()
	{
		string text = "Assets/GameRes/GameResMobile/Battle/FluxSkill/AbilityJsonData/abilityConfig.json";
		Dictionary<string, EditorLogicTimelineDataBase> dictionary = new Dictionary<string, EditorLogicTimelineDataBase>();
		JsonSerializerSettings jsonSerializerSettings = JsonTool.GetJsonSerializerSettings();
		List<string> list = null;
		try
		{
			IUserAsset userAsset = AssetFacade4Battle.LoadAsset(text);
			TextAsset assetObject = userAsset.GetAssetObject<TextAsset>();
			if ((object)assetObject == null)
			{
				Log.Error("[Ability] Didn't have abilityConfig on Path:" + text);
				userAsset.Release();
				return new Dictionary<string, EditorLogicTimelineDataBase>();
			}
			if (string.IsNullOrEmpty(assetObject.text))
			{
				Log.Error("[Ability] abilityConfig text is empty");
				userAsset.Release();
				return new Dictionary<string, EditorLogicTimelineDataBase>();
			}
			list = JsonConvert.DeserializeObject<List<string>>(assetObject.text, jsonSerializerSettings);
			if (list == null || list.Count == 0)
			{
				Log.Error("[Ability] configFileList is null ||configFileList.Count ==0:" + text);
				userAsset.Release();
				return new Dictionary<string, EditorLogicTimelineDataBase>();
			}
			userAsset.Release();
		}
		catch (Exception ex)
		{
			Log.Error("[GetAllAbilityLogicTimeLine] DeserializeObject abilityConfig exception: " + ex);
			return new Dictionary<string, EditorLogicTimelineDataBase>();
		}
		for (int i = 0; i < list.Count; i++)
		{
			string text2 = "Assets/GameRes/GameResMobile/Battle/FluxSkill/AbilityJsonData/" + list.get_Item(i);
			IUserAsset userAsset2 = AssetFacade4Battle.LoadAsset(text2);
			try
			{
				TextAsset assetObject2 = userAsset2.GetAssetObject<TextAsset>();
				if ((object)assetObject2 == null)
				{
					if (!list.get_Item(i).ToLower().Contains("test"))
					{
						Log.Error("[GetAllAbilityLogicTimeLine] Cannot find file:" + text2 + ",Please Rebuild abilityConfig or check logic");
					}
					userAsset2.Release();
					continue;
				}
				if (string.IsNullOrEmpty(assetObject2.text))
				{
					userAsset2.Release();
					continue;
				}
				EditorLogicTimelineDataBase editorLogicTimelineDataBase = JsonConvert.DeserializeObject<EditorLogicTimelineDataBase>(assetObject2.text, jsonSerializerSettings);
				if (editorLogicTimelineDataBase != null)
				{
					string[] array = list.get_Item(i).Split(".");
					if (array.Length != 0)
					{
						dictionary.Add(array[0], editorLogicTimelineDataBase);
						continue;
					}
					Log.Warning("[Ability]configFileList[i] " + list.get_Item(i) + ":" + text2 + "split count =0");
				}
				else
				{
					Log.Warning("[Ability]Cannot find file:" + text2 + ",Please Rebuild abilityConfig or check logic");
				}
			}
			catch (Exception ex2)
			{
				Log.Error("[GetAllAbilityLogicTimeLine] fail load " + text2 + ", skip, exception: " + ex2);
			}
			finally
			{
				userAsset2?.Release();
			}
		}
		return dictionary;
	}
}
