using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class DynamicDNAConverterController : ScriptableObject, IDNAConverter, IDynamicDNAConverter
{
	[SerializeField]
	[Tooltip("A DNA Asset defines the names that will be available to the DNA Converters when modifying the Avatar. Often displayed in the UI as 'sliders'. Click the 'Inspect' button to view the assigned asset")]
	private DynamicDnaAsset _dnaAsset;

	[SerializeField]
	private List<DynamicDNAPlugin> _plugins = new List<DynamicDNAPlugin>();

	[SerializeField]
	[BaseCharacterModifier.Config(true)]
	[Tooltip("Overall Modifiers apply to ALL characters that use this converter. You use this to make a Female race shorter than a Male race for example. They can change an entire races base scale, height and radius (used for fitting the collider), its mass, and update its bounds.  Its elements can selectively be enabled and are calculated after all other DNA Converters have made changes to the avatar. Usually you only use these once per race, on the base 'Converter Controller' for the race.")]
	private BaseCharacterModifier _overallModifiers = new BaseCharacterModifier();

	private List<string> _usedDNANames = new List<string>();

	[SerializeField]
	[Tooltip("A 'nice name' to use when Categorizing DNASetters in the UI")]
	private string _displayValue;

	[NonSerialized]
	private List<DynamicDNAPlugin> _applyDNAPrepassPlugins = new List<DynamicDNAPlugin>();

	[NonSerialized]
	private List<DynamicDNAPlugin> _applyDNAPlugins = new List<DynamicDNAPlugin>();

	[NonSerialized]
	private bool _prepared;

	private Dictionary<string, List<UnityAction<string, float>>> _dnaCallbackDelegates = new Dictionary<string, List<UnityAction<string, float>>>();

	public string DisplayValue => _displayValue;

	public Type DNAType => typeof(DynamicDna);

	public int DNATypeHash
	{
		get
		{
			if (_dnaAsset != null)
			{
				return _dnaAsset.dnaTypeHash;
			}
			return 0;
		}
	}

	public DNAConvertDelegate PreApplyDnaAction => ApplyDNAPrepass;

	public DNAConvertDelegate ApplyDnaAction => ApplyDNA;

	public DynamicDnaAsset dnaAsset => DNAAsset;

	public DynamicDnaAsset DNAAsset
	{
		get
		{
			if (_dnaAsset != null)
			{
				return _dnaAsset;
			}
			return null;
		}
		set
		{
			_dnaAsset = value;
		}
	}

	public int PluginCount => _plugins.Count;

	public BaseCharacterModifier overallModifiers => _overallModifiers;

	public float liveScale
	{
		get
		{
			return _overallModifiers.liveScale;
		}
		set
		{
			_overallModifiers.liveScale = value;
		}
	}

	public float baseScale => _overallModifiers.scale;

	public void Prepare()
	{
		if (_prepared)
		{
			return;
		}
		for (int i = 0; i < _plugins.Count; i++)
		{
			if (_plugins.get_Item(i).ApplyPass == DynamicDNAPlugin.ApplyPassOpts.Standard)
			{
				if (!_applyDNAPlugins.Contains(_plugins.get_Item(i)))
				{
					_applyDNAPlugins.Add(_plugins.get_Item(i));
				}
			}
			else if (_plugins.get_Item(i).ApplyPass == DynamicDNAPlugin.ApplyPassOpts.PrePass && !_applyDNAPrepassPlugins.Contains(_plugins.get_Item(i)))
			{
				_applyDNAPrepassPlugins.Add(_plugins.get_Item(i));
			}
		}
		_prepared = true;
	}

	public bool AddDnaCallbackDelegate(UnityAction<string, float> callback, string targetDnaName)
	{
		bool result = false;
		if (!_dnaCallbackDelegates.ContainsKey(targetDnaName))
		{
			_dnaCallbackDelegates.Add(targetDnaName, new List<UnityAction<string, float>>());
		}
		if (!_dnaCallbackDelegates.get_Item(targetDnaName).Contains(callback))
		{
			_dnaCallbackDelegates.get_Item(targetDnaName).Add(callback);
			result = true;
		}
		return result;
	}

	public bool RemoveDnaCallbackDelegate(UnityAction<string, float> callback, string targetDnaName)
	{
		bool result = false;
		if (!_dnaCallbackDelegates.ContainsKey(targetDnaName))
		{
			result = true;
		}
		else
		{
			if (_dnaCallbackDelegates.get_Item(targetDnaName).Contains(callback))
			{
				_dnaCallbackDelegates.get_Item(targetDnaName).Remove(callback);
				result = true;
			}
			if (_dnaCallbackDelegates.get_Item(targetDnaName).Count == 0)
			{
				_dnaCallbackDelegates.Remove(targetDnaName);
			}
		}
		return result;
	}

	public void ApplyDNAPrepass(AvatarData avatarData, Skeleton skeleton)
	{
		if (!_prepared)
		{
			Prepare();
		}
		DnaBase dna = avatarData.GetDna(DNATypeHash);
		if (((DynamicDnaBase)dna).dnaAsset != DNAAsset && DNAAsset != null)
		{
			((DynamicDnaBase)dna).dnaAsset = DNAAsset;
		}
		if (_applyDNAPrepassPlugins.Count > 0)
		{
			for (int i = 0; i < _applyDNAPrepassPlugins.Count; i++)
			{
				_applyDNAPrepassPlugins.get_Item(i).ApplyDNA(avatarData, skeleton, DNATypeHash);
			}
		}
	}

	public void ApplyDNA(AvatarData avatarData, Skeleton skeleton)
	{
		DnaBase dnaBase = null;
		liveScale = -1f;
		avatarData.OnCharacterBeforeUpdated += ApplyHeightMassRadius;
		avatarData.OnCharacterBeforeDnaUpdated += ApplyAdjustScale;
		dnaBase = avatarData.GetDna(DNATypeHash);
		if (((DynamicDnaBase)dnaBase).dnaAsset != DNAAsset)
		{
			((DynamicDnaBase)dnaBase).dnaAsset = DNAAsset;
		}
		for (int i = 0; i < _applyDNAPlugins.Count; i++)
		{
			_applyDNAPlugins.get_Item(i).ApplyDNA(avatarData, skeleton, DNATypeHash);
		}
		ApplyDnaCallbackDelegates(avatarData);
	}

	public void ApplyAdjustScale(AvatarData avatarData)
	{
		_overallModifiers.AdjustScale(avatarData.skeleton);
		avatarData.OnCharacterBeforeDnaUpdated -= ApplyAdjustScale;
	}

	public void ApplyHeightMassRadius(AvatarData avatarData)
	{
		_overallModifiers.UpdateCharacterHeightMassRadius(avatarData, avatarData.skeleton);
		avatarData.OnCharacterBeforeUpdated -= ApplyHeightMassRadius;
	}

	public void ApplyDnaCallbackDelegates(AvatarData avatarData)
	{
		if (_dnaCallbackDelegates.Count == 0)
		{
			return;
		}
		DnaBase dna = avatarData.GetDna(DNATypeHash);
		if (dna.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, List<UnityAction<string, float>>> dnaCallbackDelegate in _dnaCallbackDelegates)
		{
			for (int i = 0; i < dnaCallbackDelegate.Value.Count; i++)
			{
				dnaCallbackDelegate.Value.get_Item(i)(dnaCallbackDelegate.Key, (dna as DynamicDna).GetValue(dnaCallbackDelegate.Key, failSilently: true));
			}
		}
	}

	public List<string> GetUsedDNANames(bool forceRefresh = false)
	{
		if ((_usedDNANames.Count == 0) | forceRefresh)
		{
			CompileUsedDNANamesList();
		}
		return _usedDNANames;
	}

	public DynamicDNAPlugin GetPlugin(int index)
	{
		if (_plugins.Count > index)
		{
			return _plugins.get_Item(index);
		}
		return null;
	}

	public DynamicDNAPlugin GetPlugin(string name)
	{
		for (int i = 0; i < _plugins.Count; i++)
		{
			if (_plugins.get_Item(i).name == name)
			{
				return _plugins.get_Item(i);
			}
		}
		return null;
	}

	public List<DynamicDNAPlugin> GetPlugins()
	{
		return _plugins;
	}

	public List<DynamicDNAPlugin> GetPlugins(Type pluginType)
	{
		List<DynamicDNAPlugin> list = new List<DynamicDNAPlugin>();
		for (int i = 0; i < _plugins.Count; i++)
		{
			if (pluginType.IsAssignableFrom(_plugins.get_Item(i).GetType()))
			{
				list.Add(_plugins.get_Item(i));
			}
		}
		return list;
	}

	public DynamicDNAPlugin AddPlugin(Type pluginType)
	{
		DynamicDNAPlugin dynamicDNAPlugin = null;
		dynamicDNAPlugin = CreatePlugin(pluginType, this);
		if (dynamicDNAPlugin != null)
		{
			_prepared = false;
			_plugins.Add(dynamicDNAPlugin);
			if (Application.isPlaying)
			{
				Prepare();
			}
			return dynamicDNAPlugin;
		}
		return null;
	}

	public bool DeletePlugin(DynamicDNAPlugin pluginToDelete)
	{
		if (_plugins.Contains(pluginToDelete))
		{
			_prepared = false;
			_plugins.Remove(pluginToDelete);
		}
		ValidatePlugins();
		return false;
	}

	public void ValidatePlugins()
	{
		List<DynamicDNAPlugin> list = new List<DynamicDNAPlugin>();
		for (int i = 0; i < _plugins.Count; i++)
		{
			if (_plugins.get_Item(i) != null && DynamicDNAPlugin.IsValidPlugin(_plugins.get_Item(i)))
			{
				list.Add(_plugins.get_Item(i));
				if (_plugins.get_Item(i).converterController != this)
				{
					_plugins.get_Item(i).converterController = this;
				}
			}
		}
		_plugins = list;
		CompileUsedDNANamesList();
	}

	private void CompileUsedDNANamesList()
	{
		_usedDNANames.Clear();
		for (int i = 0; i < _plugins.Count; i++)
		{
			foreach (KeyValuePair<string, List<int>> indexesForDnaName in _plugins.get_Item(i).IndexesForDnaNames)
			{
				if (!_usedDNANames.Contains(indexesForDnaName.Key) && !string.IsNullOrEmpty(indexesForDnaName.Key))
				{
					_usedDNANames.Add(indexesForDnaName.Key);
				}
			}
		}
	}

	private static DynamicDNAPlugin CreatePlugin(Type pluginType, DynamicDNAConverterController converter)
	{
		if (pluginType == null)
		{
			return null;
		}
		if (converter == null)
		{
			return null;
		}
		if (!DynamicDNAPlugin.IsValidPluginType(pluginType))
		{
			return null;
		}
		DynamicDNAPlugin obj = ScriptableObject.CreateInstance(pluginType) as DynamicDNAPlugin;
		obj.name = converter.GetUniquePluginName(pluginType.Name.Replace("Plugin", "") + "s");
		return obj;
	}

	public string GetUniquePluginName(string desiredName, DynamicDNAPlugin existingPlugin = null)
	{
		int num = 0;
		for (int i = 0; i < _plugins.Count; i++)
		{
			if (_plugins.get_Item(i).name == desiredName && (existingPlugin == null || (existingPlugin != null && existingPlugin != _plugins.get_Item(i))))
			{
				num++;
			}
		}
		return desiredName + ((num != 0) ? num.ToString() : "");
	}
}
