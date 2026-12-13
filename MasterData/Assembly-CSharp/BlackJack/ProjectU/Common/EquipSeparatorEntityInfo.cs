using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class EquipSeparatorEntityInfo
{
	[CompilerGenerated]
	private Dictionary<int, EquipSeparatorCharacterInfo> _0024aEA;

	[CompilerGenerated]
	private List<int> _0024AEA;

	[CompilerGenerated]
	private ConfigDataEquipSeparatorTypeInfo _0024bEA;

	public EquipSeparatorType ESType => (EquipSeparatorType)ESConf.ID;

	public Dictionary<int, EquipSeparatorCharacterInfo> AllCharacters
	{
		[CompilerGenerated]
		get
		{
			return _0024aEA;
		}
		[CompilerGenerated]
		set
		{
			_0024aEA = value;
		}
	}

	public List<int> NewCharacterIds
	{
		[CompilerGenerated]
		get
		{
			return _0024AEA;
		}
		[CompilerGenerated]
		set
		{
			_0024AEA = value;
		}
	}

	public ConfigDataEquipSeparatorTypeInfo ESConf
	{
		[CompilerGenerated]
		get
		{
			return _0024bEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024bEA = value;
		}
	}

	public EquipSeparatorEntityInfo(EquipSeparatorType _1)
	{
		ESConf = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)_1);
		AllCharacters = new Dictionary<int, EquipSeparatorCharacterInfo>();
		NewCharacterIds = new List<int>();
	}

	public bool _0024wGb()
	{
		if (ESConf.SaveType == 1)
		{
			return false;
		}
		return true;
	}
}
