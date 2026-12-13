using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public struct XYSTreasureItem(int _1, bool _1, int _1 = 0)
{
	public int m_treasureItemConfigId = _1;

	public bool m_isOwn = _1;

	public bool m_isNew = false;

	public int m_num = _1;

	private ConfigDataClimbTowerTreasureCardInfo m_cfg = null;

	public ConfigDataClimbTowerTreasureCardInfo m_treasureConfig
	{
		get
		{
			if (m_cfg == null)
			{
				m_cfg = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(m_treasureItemConfigId);
			}
			return m_cfg;
		}
	}

	public Sprite TreasureQualityImage
	{
		get
		{
			if (m_treasureConfig.Rarity == 1)
			{
				return ResourceManager.Instance.LoadAssetSync<Sprite>("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_R.png@Font_R");
			}
			if (m_treasureConfig.Rarity == 2)
			{
				return ResourceManager.Instance.LoadAssetSync<Sprite>("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SR.png@Font_SR");
			}
			return ResourceManager.Instance.LoadAssetSync<Sprite>("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SSR.png@Font_SSR");
		}
	}

	public string TreasureName => ConfigDataUtils._0024kGb(m_treasureConfig.NameStrKey);

	public string TreasureDes => ConfigDataUtils._0024kGb(m_treasureConfig.ItemDescriptStrKey);

	public string TreasureStory => ConfigDataUtils._0024kGb(m_treasureConfig.StoryDescriptStrKey);

	public Sprite TreasureIconImage => ResourceManager.Instance.LoadAssetSync<Sprite>(m_treasureConfig.Icon);
}
