using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov;

public sealed class DarKovClothCharacterProfile : ScriptableObject
{
	[Serializable]
	public sealed class ChainConfig
	{
		public string chainRootName;

		public OHPOMAHOBMK group;

		public bool manuallyAdded;

		public AnimationCurve nodeRadius = new AnimationCurve();

		public ChainConfig MIAONEDPMMA()
		{
			return new ChainConfig
			{
				chainRootName = chainRootName,
				group = group,
				manuallyAdded = manuallyAdded,
				nodeRadius = DarKovClothProfile.DEDDFCBIHBJ(nodeRadius)
			};
		}
	}

	[SerializeField]
	private string _characterId;

	[SerializeField]
	private List<DarKovClothProfile.GroupTemplate> _groupTemplates = new List<DarKovClothProfile.GroupTemplate>();

	[SerializeField]
	private List<ChainConfig> _chains = new List<ChainConfig>();

	public string CharacterId => _characterId;

	public List<DarKovClothProfile.GroupTemplate> GroupTemplates => _groupTemplates;

	public List<ChainConfig> Chains => _chains;

	public DarKovClothProfile.GroupTemplate AKDLNNMEGBO(OHPOMAHOBMK NLNIODAMACF)
	{
		for (int i = 0; i < _groupTemplates.Count; i++)
		{
			DarKovClothProfile.GroupTemplate groupTemplate = _groupTemplates.get_Item(i);
			if (groupTemplate != null && groupTemplate.group == NLNIODAMACF)
			{
				return groupTemplate;
			}
		}
		return null;
	}

	public void CANAJMOAMLK(DarKovClothCharacterProfile IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return;
		}
		_characterId = IMJEPJKHLDA._characterId;
		_groupTemplates.Clear();
		for (int i = 0; i < IMJEPJKHLDA._groupTemplates.Count; i++)
		{
			_groupTemplates.Add(DarKovClothProfile.LLKKCLPKLNB(IMJEPJKHLDA._groupTemplates.get_Item(i)));
		}
		_chains.Clear();
		for (int j = 0; j < IMJEPJKHLDA._chains.Count; j++)
		{
			ChainConfig chainConfig = IMJEPJKHLDA._chains.get_Item(j);
			if (chainConfig != null)
			{
				_chains.Add(chainConfig.MIAONEDPMMA());
			}
		}
	}

	public bool GCCGBOACIJE(string PEJAADKIFDK)
	{
		ChainConfig chainConfig = KGDIFAOBBJA(PEJAADKIFDK);
		if (chainConfig != null)
		{
			return _chains.Remove(chainConfig);
		}
		return false;
	}

	public void ADELMNBLPMK(OHPOMAHOBMK NLNIODAMACF, DynamicBone JDHGKBKLNCB)
	{
		DarKovClothProfile.ADELMNBLPMK(AKDLNNMEGBO(NLNIODAMACF), JDHGKBKLNCB);
	}

	public void NPDMGKJOMDO(string EKAICMDIJDF, DarKovClothProfile AHONIMNCHFH)
	{
		_characterId = EKAICMDIJDF ?? string.Empty;
		_groupTemplates.Clear();
		for (int i = 0; i < 4; i++)
		{
			OHPOMAHOBMK oHPOMAHOBMK = (OHPOMAHOBMK)i;
			DarKovClothProfile.GroupTemplate groupTemplate = ((AHONIMNCHFH != null) ? AHONIMNCHFH.AKDLNNMEGBO(oHPOMAHOBMK) : null);
			_groupTemplates.Add((groupTemplate != null) ? DarKovClothProfile.LLKKCLPKLNB(groupTemplate) : new DarKovClothProfile.GroupTemplate
			{
				group = oHPOMAHOBMK
			});
		}
		_chains.Clear();
	}

	public void ELMDHDHCALE(string EKAICMDIJDF)
	{
		_characterId = EKAICMDIJDF ?? string.Empty;
	}

	public ChainConfig KGDIFAOBBJA(string PEJAADKIFDK)
	{
		if (string.IsNullOrEmpty(PEJAADKIFDK))
		{
			return null;
		}
		for (int i = 0; i < _chains.Count; i++)
		{
			if (_chains.get_Item(i) != null && string.Equals(_chains.get_Item(i).chainRootName, PEJAADKIFDK, StringComparison.Ordinal))
			{
				return _chains.get_Item(i);
			}
		}
		return null;
	}

	public ChainConfig EKBCFCFFDPO(string PEJAADKIFDK, OHPOMAHOBMK NLNIODAMACF, bool IIGKKMJADCO, AnimationCurve AHCOKJOOODI)
	{
		ChainConfig chainConfig = KGDIFAOBBJA(PEJAADKIFDK);
		if (chainConfig == null)
		{
			chainConfig = new ChainConfig
			{
				chainRootName = PEJAADKIFDK
			};
			_chains.Add(chainConfig);
		}
		chainConfig.group = NLNIODAMACF;
		chainConfig.manuallyAdded = IIGKKMJADCO;
		chainConfig.nodeRadius = DarKovClothProfile.DEDDFCBIHBJ(AHCOKJOOODI);
		return chainConfig;
	}
}
