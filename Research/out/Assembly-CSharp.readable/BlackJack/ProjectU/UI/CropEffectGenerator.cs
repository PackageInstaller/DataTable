using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CropEffectGenerator
{
	private static readonly Dictionary<SeedType, string> s_justSeedDict = new Dictionary<SeedType, string>
	{
		{
			SeedType.SeedType_Root,
			"JustSeedRoot"
		},
		{
			SeedType.SeedType_Tree,
			"JustSeedTree"
		},
		{
			SeedType.SeedType_Vine,
			"JustSeedVines"
		}
	};

	private static readonly Dictionary<SeedType, string> s_seedingDict = new Dictionary<SeedType, string>
	{
		{
			SeedType.SeedType_Root,
			"SeedlingRoot"
		},
		{
			SeedType.SeedType_Tree,
			"SeedlingTree"
		},
		{
			SeedType.SeedType_Vine,
			"SeedlingVines"
		}
	};

	private static readonly Dictionary<SeedType, string> s_harvestDict = new Dictionary<SeedType, string>
	{
		{
			SeedType.SeedType_Root,
			"HarvestRoot"
		},
		{
			SeedType.SeedType_Tree,
			"HarvestTree"
		},
		{
			SeedType.SeedType_Vine,
			"HarvestVines"
		}
	};

	private CommonUIStateController m_state;

	public CropEffectGenerator(CommonUIStateController p1)
	{
		m_state = p1;
	}

	public void UpdateBloomStageState(SeedType p1)
	{
		if (s_justSeedDict.TryGetValue(p1, out var value))
		{
			m_state.SetToUIStateExtra(value);
		}
	}

	public void UpdateSeedingStageState(SeedType p1)
	{
		if (s_seedingDict.TryGetValue(p1, out var value))
		{
			m_state.SetToUIStateExtra(value);
		}
	}

	private void SetRawImage(Image p1, string p2)
	{
		p1.sprite = AssetUtility.GetSprite(p2);
		p1.SetNativeSize();
	}
}
