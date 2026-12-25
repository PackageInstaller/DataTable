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

	private StaticActor _0024HBb;

	private List<ConfigDataCharacterLifeData> _0024iBb;

	public StaticActor m_info
	{
		get
		{
			if (_0024HBb != null)
			{
				return _0024HBb;
			}
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) || m_confInfo == null)
			{
				return null;
			}
			return projectUPlayerContext.GamePlayer._0024snD(m_confInfo.ID) as StaticActor;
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
			if (_0024iBb != null)
			{
				return _0024iBb;
			}
			_0024iBb = new List<ConfigDataCharacterLifeData>();
			foreach (KeyValuePair<int, ConfigDataCharacterLifeData> allConfigDataCharacterLifeDatum in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataCharacterLifeData())
			{
				if (allConfigDataCharacterLifeDatum.Value.CharId == m_confInfo.ID)
				{
					_0024iBb.Add(allConfigDataCharacterLifeDatum.Value);
				}
			}
			_0024iBb.Sort((ConfigDataCharacterLifeData p1, ConfigDataCharacterLifeData p2) => p1.ID - p2.ID);
			return _0024iBb;
		}
	}

	public CharacterShowInfo(StaticActor p1)
	{
		_0024HBb = null;
		m_confInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(p1._0024IJC());
		m_growInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(p1._0024IJC());
	}

	public CharacterShowInfo(StaticActor p1, bool p2)
	{
		m_confInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(p1._0024IJC());
		m_growInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(p1._0024IJC());
		if (p2)
		{
			_0024HBb = p1;
		}
	}

	public CharacterShowInfo(ConfigDataCharacterStarGrowInfo p1)
	{
		_0024HBb = null;
		m_growInfo = p1;
		m_confInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(p1.ID);
	}

	public CharacterShowInfo()
	{
	}

	public void _0024gTb(StaticActor p1)
	{
		m_confInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(p1._0024IJC());
		m_growInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(p1._0024IJC());
		_0024HBb = p1;
	}
}
