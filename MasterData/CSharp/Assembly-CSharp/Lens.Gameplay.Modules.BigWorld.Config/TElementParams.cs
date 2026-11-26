using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[AzurConfigInterface(typeof(IConfigTElementParams))]
public abstract class TElementParams : ScriptableObject
{
	[Flags]
	public enum EKiBoApplyType
	{
		[InspectorName("出战后生效")]
		ApplyForToBattle = 1,
		[InspectorName("在手牌中生效")]
		ApplyForKiBoCard = 2,
		All = ApplyForToBattle | ApplyForKiBoCard
	}

	public int elementConfigId;

	public string elementName;

	public string describe;

	public List<int> types = new List<int>();

	public ECombineType combineType = ECombineType.Cover;

	public int combineNumber;

	public int stateType;

	public bool isLasting;

	public int mutuallyExclusiveId;

	public bool autoGenerateTags;

	public bool exitBattleClear;

	public string elementIndex;

	public EElementClearType clearType;

	public EExecuteTargetType executeTargetType;

	public List<int> cancelWithTags = new List<int>();

	[NonSerialized]
	public EEntityTypeFilter affectedEntityType;

	public long affectedEntityTypeData;

	public List<MyVector3> customVector3s = new List<MyVector3>();

	public EElementInheritType inheritType;

	public List<int> baseIntParams = new List<int>();

	public List<int> functionParams = new List<int>();

	public FormulaParams formulaParams = new FormulaParams();

	public List<ElementEffect> baseEffectParams = new List<ElementEffect>();

	public int areaType = 2;

	public int maxCount;

	public bool snapshot;

	public EKiBoApplyType kiBoApplyType = EKiBoApplyType.ApplyForToBattle;

	public string groupGuid;

	public abstract EElementType EElementType { get; }

	[AzurConfigField]
	public EElementType elementType => EElementType;

	public abstract Type RuntimeType { get; }

	public virtual void CollectElementEffect(HashSet<string> effectList, int unitId)
	{
		if (baseEffectParams == null)
		{
			return;
		}
		foreach (ElementEffect baseEffectParam in baseEffectParams)
		{
			if ((baseEffectParam.unitId == 0 || baseEffectParam.unitId == unitId) && baseEffectParam.path != null)
			{
				effectList.Add(baseEffectParam.mediaPackName);
			}
		}
	}

	private void OnEnable()
	{
		formulaParams = null;
	}

	public virtual void RemapToClone(Dictionary<TElementParams, TElementParams> original2CloneMap)
	{
	}

	public void CollectReferencedElements(HashSet<TElementParams> referencedElements)
	{
		if (referencedElements.Add(this))
		{
			OnCollectReferencedElements(referencedElements);
		}
	}

	protected virtual void OnCollectReferencedElements(HashSet<TElementParams> referencedElements)
	{
	}

	public virtual List<TElementParams> GetDirectlyUsedElements()
	{
		return null;
	}

	public virtual void CheckValid()
	{
	}

	public virtual void ConvertSimplePath()
	{
		foreach (ElementEffect baseEffectParam in baseEffectParams)
		{
			if (!string.IsNullOrEmpty(baseEffectParam.path))
			{
				if (!baseEffectParam.path.StartsWith("Assets/ResourcesAssets/"))
				{
					baseEffectParam.path = "Assets/ResourcesAssets/" + baseEffectParam.path;
				}
				baseEffectParam.path = PathSwtichUtility.PathT2S(baseEffectParam.path);
			}
		}
	}

	public virtual void ComparePath(ref string oldPath, ref string newPath)
	{
		foreach (ElementEffect baseEffectParam in baseEffectParams)
		{
			if (!string.IsNullOrEmpty(baseEffectParam.path))
			{
				string text = baseEffectParam.path;
				oldPath = oldPath + text + "\n";
				if (!text.StartsWith("Assets/ResourcesAssets/"))
				{
					text = "Assets/ResourcesAssets/" + text;
				}
				newPath = newPath + PathSwtichUtility.PathT2S(text) + "\n";
			}
		}
	}
}
