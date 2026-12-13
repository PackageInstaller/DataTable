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

	private StaticActor _0024OzA;

	private List<ConfigDataCharacterLifeData> _0024pzA;

	public StaticActor m_info
	{
		get
		{
			if (_0024OzA != null)
			{
				return _0024OzA;
			}
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) || m_confInfo == null)
			{
				return null;
			}
			return projectUPlayerContext.GamePlayer._0024ahD(m_confInfo.ID) as StaticActor;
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
			if (_0024pzA != null)
			{
				return _0024pzA;
			}
			_0024pzA = new List<ConfigDataCharacterLifeData>();
			foreach (KeyValuePair<int, ConfigDataCharacterLifeData> allConfigDataCharacterLifeDatum in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataCharacterLifeData())
			{
				if (allConfigDataCharacterLifeDatum.Value.CharId == m_confInfo.ID)
				{
					_0024pzA.Add(allConfigDataCharacterLifeDatum.Value);
				}
			}
			_0024pzA.Sort((ConfigDataCharacterLifeData configDataCharacterLifeData, ConfigDataCharacterLifeData configDataCharacterLifeData2) => configDataCharacterLifeData.ID - configDataCharacterLifeData2.ID);
			return _0024pzA;
		}
	}

	public CharacterShowInfo(StaticActor _1)
	{
		_0024OzA = null;
		m_confInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(_1._0024QeC());
		m_growInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(_1._0024QeC());
	}

	public CharacterShowInfo(StaticActor _1, bool _1)
	{
		m_confInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(_1._0024QeC());
		m_growInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(_1._0024QeC());
		if (_1)
		{
			_0024OzA = _1;
		}
	}

	public CharacterShowInfo(ConfigDataCharacterStarGrowInfo _1)
	{
		_0024OzA = null;
		m_growInfo = _1;
		m_confInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(_1.ID);
	}

	public CharacterShowInfo()
	{
	}

	public void _0024uSb(StaticActor _1)
	{
		m_confInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(_1._0024QeC());
		m_growInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(_1._0024QeC());
		_0024OzA = _1;
	}
}
