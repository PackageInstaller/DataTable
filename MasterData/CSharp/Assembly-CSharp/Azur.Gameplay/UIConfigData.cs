using System;
using System.Collections.Generic;

namespace Azur.Gameplay;

[Serializable]
public struct UIConfigData
{
	public ConfigSection config { get; set; }

	public AudioDefaultSection audioDefault { get; set; }

	public PrefixSection prefix { get; set; }

	public MemoryWeightSection memoryWeight { get; set; }

	public PagesExtraPropertySection pagesExtraProperty { get; set; }

	public List<AuxiliaryItem> auxiliary { get; set; }

	public Dictionary<string, PageConfig> pages { get; set; }

	public UIConfigData(ConfigSection config, AudioDefaultSection audioDefault, PrefixSection prefix, MemoryWeightSection memoryWeight, PagesExtraPropertySection pagesExtraProperty, List<AuxiliaryItem> auxiliary, Dictionary<string, PageConfig> pages)
	{
		this.config = config;
		this.audioDefault = audioDefault;
		this.prefix = prefix;
		this.memoryWeight = memoryWeight;
		this.pagesExtraProperty = pagesExtraProperty;
		this.auxiliary = auxiliary;
		this.pages = pages;
	}
}
