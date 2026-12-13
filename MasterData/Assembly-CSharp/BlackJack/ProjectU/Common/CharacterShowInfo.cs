using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.Common;

public class CharacterShowInfo
{
	public ConfigDataCharacterInfo m_confInfo;

	public ConfigDataCharacterStarGrowInfo m_growInfo;

	private StaticActor _0024kbb;

	private List<ConfigDataCharacterLifeData> _0024Kbb;

	public StaticActor m_info
	{
		get
		{
			if (_0024kbb != null)
			{
				return _0024kbb;
			}
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) || m_confInfo == null)
			{
				return null;
			}
			return projectUPlayerContext.GamePlayer._0024qmD(m_confInfo.ID) as StaticActor;
		}
	}

	public List<ConfigDataCharacterLifeData> charLife
	{
		get
		{
			if (m_confInfo == null)
			{
				return new List<ConfigDataCharacterLifeData>();
			}
			if (_0024Kbb != null)
			{
				return _0024Kbb;
			}
			_0024Kbb = new List<ConfigDataCharacterLifeData>();
			foreach (KeyValuePair<int, ConfigDataCharacterLifeData> allConfigDataCharacterLifeDatum in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataCharacterLifeData())
			{
				if (allConfigDataCharacterLifeDatum.Value.CharId == m_confInfo.ID)
				{
					_0024Kbb.Add(allConfigDataCharacterLifeDatum.Value);
				}
			}
			_0024Kbb.Sort((ConfigDataCharacterLifeData configDataCharacterLifeData, ConfigDataCharacterLifeData configDataCharacterLifeData2) => configDataCharacterLifeData.ID - configDataCharacterLifeData2.ID);
			return _0024Kbb;
		}
	}

	public CharacterShowInfo(StaticActor _1)
	{
		_0024kbb = null;
		m_confInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(_1._0024MIC());
		m_growInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(_1._0024MIC());
	}

	public CharacterShowInfo(StaticActor _1, bool _1)
	{
		m_confInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(_1._0024MIC());
		m_growInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(_1._0024MIC());
		if (_1)
		{
			_0024kbb = _1;
		}
	}

	public CharacterShowInfo(ConfigDataCharacterStarGrowInfo _1)
	{
		_0024kbb = null;
		m_growInfo = _1;
		m_confInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(_1.ID);
	}

	public CharacterShowInfo()
	{
	}

	public void _0024YSb(StaticActor _1)
	{
		m_confInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(_1._0024MIC());
		m_growInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(_1._0024MIC());
		_0024kbb = _1;
	}
}
