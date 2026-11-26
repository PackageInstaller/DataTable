using System;
using System.Collections.Generic;
using Azur.Gameplay.Config;
using Azur.Gameplay.WorldPlayable;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class PlayableObjectConfig : GameplayElementsObjectData
{
	public int id;

	public bool autoGenerate;

	[Tooltip("新框架配置子对象Id，旧框架配置0起始子对象序号。所有依赖对象的实例实际创建完成后，当前对象才会创建。")]
	public List<int> createDependencyObjectIds = new List<int>();

	public bool addPlayableAoiItem;

	public bool forceReset = true;

	public string desc;

	public string tag;

	public List<EPlayableSubObjectTag> subObjectTags = new List<EPlayableSubObjectTag>();

	public string overrideBlueprintIntParam;

	public string overrideBlueprintFloatParam;

	public string overrideBlueprintBoolParam;

	public string overrideBlueprintStringParam;

	public string overrideAIIntParam;

	public string overrideAIFloatParam;

	public string overrideAIBoolParam;

	public string overrideAIStrParam;

	public string blueprintParamComments;

	public string aiParamComments;

	public int overrideFsmId;

	public string overrideFsmIntParam;

	public string overrideFsmFloatParam;

	public string overrideFsmBoolParam;

	public string overrideFsmStrParam;

	public string fsmParamComments;

	public bool hasAdditionalPrefab;

	public bool blockDefaultInteract = true;

	public EPlayableObjectDefaultState defaultState;

	public PlayableScanOverrideConfig scanOverrideConfig;

	public PlayableInteractOverrideConfig interactOverrideConfig;

	public EPlayableObjectDynamicsPropertyType dynamicsPropertyType;

	[HideInInspector]
	public ObjectTriggerAreaConfig triggerAreaConfig;

	[SerializeField]
	private DynamicsPropertySetting m_DynamicsPropertySetting;

	[NonSerialized]
	private IPropertyVariable m_DynamicsProperty;

	public IPropertyVariable dynamicsProperty
	{
		get
		{
			if (m_DynamicsProperty == null)
			{
				m_DynamicsProperty = new DynamicsPropertyData();
				m_DynamicsPropertySetting?.SetToPropertyVariable(m_DynamicsProperty);
			}
			return m_DynamicsProperty;
		}
	}

	public void GetDynamicPropertyValue(string name, out int value)
	{
		value = 0;
		dynamicsProperty?.GetConfigValue<int>(name, out value);
	}

	public void GetDynamicPropertyValue(string name, out float value)
	{
		value = 0f;
		dynamicsProperty?.GetConfigValue<float>(name, out value);
	}
}
