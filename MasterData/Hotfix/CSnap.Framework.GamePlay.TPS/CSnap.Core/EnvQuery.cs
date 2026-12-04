using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Server;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Core;

[Serializable]
[CreateAssetMenu(menuName = "AI/EQS/EnvQuery")]
public class EnvQuery : EnvQueryBase
{
	[SerializeField]
	public Transform CenterOfItems;

	[SerializeField]
	[BBParam("中心点Vector3")]
	public Vector3 Center;

	public List<EnvQueryItem> envQueryItems;

	[BBParam("点映射模式")]
	public EnvQueryTraceMode queryTraceMode;

	[BBParam("最佳点选择模式")]
	public EnvQueryBestResultSelectMode queryResultSelectMode;

	[HideInInspector]
	public uint QueryEntityID;

	public bool Enabled { get; set; }

	public Vector3 GetCenter()
	{
		if (!(CenterOfItems != null))
		{
			return Center;
		}
		return CenterOfItems.position;
	}

	public override bool StartQuery(FTaskContext context)
	{
		base.StartQuery(context);
		QueryEntityID = context.OwnerEntity.ID;
		if (Generator == null)
		{
			return false;
		}
		Clear();
		if (Generator != null)
		{
			envQueryItems = Generator.GenerateItems(EnvQueryTests.Count, this);
		}
		else
		{
			envQueryItems = new List<EnvQueryItem>();
		}
		Enabled = true;
		return envQueryItems.Count > 0;
	}

	public override void InjectBBParam(Dictionary<string, FAIDynamicParam> nameValueDic)
	{
		CenterOfItems = EQSHelper.GetValueFromBBParam<Transform>("CenterOfItems", nameValueDic);
		queryTraceMode = EQSHelper.GetValueFromBBParam<EnvQueryTraceMode>("queryTraceMode", nameValueDic);
		queryResultSelectMode = EQSHelper.GetValueFromBBParam<EnvQueryBestResultSelectMode>("queryResultSelectMode", nameValueDic);
		Center = EQSHelper.GetValueFromBBParam<Vector3>("Center", nameValueDic);
		Generator.InjectBBParam(nameValueDic);
		foreach (EnvQueryTest envQueryTest in EnvQueryTests)
		{
			envQueryTest.InjectBBParam(nameValueDic);
		}
	}

	public override EnvQueryBase Clone(string name = "")
	{
		return null;
	}

	public override void UpdateQuery()
	{
		UpdateItemCacheCenter();
		ResetScore();
		foreach (EnvQueryItem envQueryItem in envQueryItems)
		{
			envQueryItem.UpdateProjection();
		}
		for (int i = 0; i < EnvQueryTests.Count; i++)
		{
			EnvQueryTests.get_Item(i).RunTest(i, envQueryItems, NodeContext.AttachedEntityWorld);
			EnvQueryTests.get_Item(i).NormalizeItemScores(i, envQueryItems);
		}
		FinalizeQuery();
	}

	public void UpdateItemCacheCenter()
	{
		foreach (EnvQueryItem envQueryItem in envQueryItems)
		{
			envQueryItem.UpdateCacheCenter(GetCenter());
		}
	}

	public override void Clear()
	{
		ResetScore();
		Enabled = false;
		if (envQueryItems != null)
		{
			CommonObjectPool.Instance().RecycleContainerAllToPool(envQueryItems);
			envQueryItems.Clear();
		}
	}

	private void ResetScore()
	{
		if (envQueryItems == null)
		{
			return;
		}
		foreach (EnvQueryItem envQueryItem in envQueryItems)
		{
			envQueryItem.Score = 0f;
		}
	}

	private void PostModifyScore()
	{
		foreach (EnvQueryItem envQueryItem in envQueryItems)
		{
			if ((ExcludePostModifyMethods & EEnvQueryPostModifyMethod.AbsoluteArea) == 0)
			{
				AbsoluteAreaModify(envQueryItem);
			}
			if ((ExcludePostModifyMethods & EEnvQueryPostModifyMethod.Role) == 0)
			{
				RoleModify(envQueryItem);
			}
			if ((ExcludePostModifyMethods & EEnvQueryPostModifyMethod.SceneArea) == 0)
			{
				AreaModify(envQueryItem);
			}
			envQueryItem.Score = Mathf.Max(0f, (envQueryItem.Score < 0.01f) ? 0f : envQueryItem.Score);
			if (!envQueryItem.IsValid)
			{
				envQueryItem.Score = -1f;
			}
		}
	}

	private void AreaModify(EnvQueryItem envQueryItem)
	{
	}

	private void AbsoluteAreaModify(EnvQueryItem envQueryItem)
	{
		if (AIDispatchUtility.ContainsInAnyAbsoluteArea(envQueryItem.GetWorldPosition().ToFloat3(), excludeGameObjects: new List<uint> { QueryEntityID }.ToArray(), world: NodeContext.AttachedEntityWorld, queryMonsterEntity: NodeContext.EntityActor.OwnerEntity))
		{
			GlobalCombatParam globalCombatParam = AIDispatchUtility.GetGlobalCombatParam(NodeContext.AttachedEntityWorld);
			envQueryItem.Score -= globalCombatParam.AbsoluteAreaMinueScore;
		}
	}

	private void RoleModify(EnvQueryItem envQueryItem)
	{
		envQueryItem.GetWorldPosition();
		envQueryItem.Score = Mathf.Max(0f, envQueryItem.Score);
	}

	private void FinalizeQuery()
	{
		NormalizeScore();
		PostModifyScore();
		envQueryItems.Sort((EnvQueryItem preItem, EnvQueryItem nextItem) => -1 * preItem.Score.CompareTo(nextItem.Score));
		int num = 0;
		switch (queryResultSelectMode)
		{
		case EnvQueryBestResultSelectMode.Best:
			BestResult = envQueryItems.FirstOrDefault();
			break;
		case EnvQueryBestResultSelectMode.BestFivePercent:
			num = Mathf.CeilToInt((float)envQueryItems.Count * 0.05f);
			break;
		case EnvQueryBestResultSelectMode.BestTwentyFivePercent:
			num = Mathf.CeilToInt((float)envQueryItems.Count * 0.25f);
			break;
		}
		if (num > 0)
		{
			int index = UnityEngine.Random.Range(0, num);
			BestResult = envQueryItems.get_Item(index);
		}
		else if (queryResultSelectMode != EnvQueryBestResultSelectMode.Best)
		{
			BestResult = null;
		}
		LastQueryResults.Clear();
		foreach (EnvQueryItem envQueryItem in envQueryItems)
		{
			LastQueryResults.Add(envQueryItem.GetWorldPosition());
		}
	}

	private void NormalizeScore()
	{
		if (envQueryItems == null || envQueryItems.Count < 1)
		{
			return;
		}
		float score = envQueryItems.get_Item(0).Score;
		float score2 = envQueryItems.get_Item(0).Score;
		foreach (EnvQueryItem envQueryItem in envQueryItems)
		{
			if (envQueryItem.Score > score)
			{
				score = envQueryItem.Score;
			}
			if (envQueryItem.Score < score2)
			{
				score2 = envQueryItem.Score;
			}
		}
		if (score == score2)
		{
			return;
		}
		foreach (EnvQueryItem envQueryItem2 in envQueryItems)
		{
			envQueryItem2.Score = (envQueryItem2.Score - score2) / (score - score2);
		}
	}
}
