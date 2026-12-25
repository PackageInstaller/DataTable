using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class EquipSeparatorEntityInfo
{
	[CompilerGenerated]
	private Dictionary<int, EquipSeparatorCharacterInfo> _0024sEA;

	[CompilerGenerated]
	private List<int> _0024SEA;

	[CompilerGenerated]
	private List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024mnb;

	[CompilerGenerated]
	private ConfigDataEquipSeparatorTypeInfo _0024tEA;

	public EquipSeparatorType ESType => (EquipSeparatorType)ESConf.ID;

	public Dictionary<int, EquipSeparatorCharacterInfo> AllCharacters
	{
		[CompilerGenerated]
		get
		{
			return _0024sEA;
		}
		[CompilerGenerated]
		set
		{
			_0024sEA = value;
		}
	}

	public List<int> NewCharacterIds
	{
		[CompilerGenerated]
		get
		{
			return _0024SEA;
		}
		[CompilerGenerated]
		set
		{
			_0024SEA = value;
		}
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> ReInforceItems
	{
		[CompilerGenerated]
		get
		{
			return _0024mnb;
		}
		[CompilerGenerated]
		set
		{
			_0024mnb = value;
		}
	}

	public ConfigDataEquipSeparatorTypeInfo ESConf
	{
		[CompilerGenerated]
		get
		{
			return _0024tEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024tEA = value;
		}
	}

	public EquipSeparatorEntityInfo(EquipSeparatorType p1)
	{
		ESConf = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)p1);
		AllCharacters = new Dictionary<int, EquipSeparatorCharacterInfo>();
		NewCharacterIds = new List<int>();
		ReInforceItems = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
	}

	public bool _0024cHb()
	{
		if (ESConf.SaveType == 1)
		{
			return false;
		}
		return true;
	}
}
