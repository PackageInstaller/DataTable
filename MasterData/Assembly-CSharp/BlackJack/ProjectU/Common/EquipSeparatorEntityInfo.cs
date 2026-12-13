using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class EquipSeparatorEntityInfo
{
	[CompilerGenerated]
	private Dictionary<int, EquipSeparatorCharacterInfo> _0024xeA;

	[CompilerGenerated]
	private List<int> _0024XeA;

	[CompilerGenerated]
	private ConfigDataEquipSeparatorTypeInfo _0024yeA;

	public EquipSeparatorType ESType => (EquipSeparatorType)ESConf.ID;

	public Dictionary<int, EquipSeparatorCharacterInfo> AllCharacters
	{
		[CompilerGenerated]
		get
		{
			return _0024xeA;
		}
		[CompilerGenerated]
		set
		{
			_0024xeA = value;
		}
	}

	public List<int> NewCharacterIds
	{
		[CompilerGenerated]
		get
		{
			return _0024XeA;
		}
		[CompilerGenerated]
		set
		{
			_0024XeA = value;
		}
	}

	public ConfigDataEquipSeparatorTypeInfo ESConf
	{
		[CompilerGenerated]
		get
		{
			return _0024yeA;
		}
		[CompilerGenerated]
		private set
		{
			_0024yeA = value;
		}
	}

	public EquipSeparatorEntityInfo(EquipSeparatorType _1)
	{
		ESConf = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)_1);
		AllCharacters = new Dictionary<int, EquipSeparatorCharacterInfo>();
		NewCharacterIds = new List<int>();
	}

	public bool _0024TGb()
	{
		if (ESConf.SaveType == 1)
		{
			return false;
		}
		return true;
	}
}
