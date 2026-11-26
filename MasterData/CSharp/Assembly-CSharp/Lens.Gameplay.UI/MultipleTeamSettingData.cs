using Azur.Gameplay.Core.Misc;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class MultipleTeamSettingData : IClass
{
	private const string LEVEL_LIMIT_KEY_FORMAT = "multiple_team_level_limit_{0}";

	private const int DEFAUL_LEVEL_LIMIT = 1;

	private string m_levelLimitKey;

	private int m_levelLimit;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		m_levelLimit = 0;
	}

	public int GetLevelLimit()
	{
		if (m_levelLimit <= 0)
		{
			if (!PlayerPrefsUtility.HasKey(_GetPlayerPrefabsKey()))
			{
				SetLevelLimit(1);
			}
			m_levelLimit = PlayerPrefsUtility.GetInt(_GetPlayerPrefabsKey(), 1);
		}
		return m_levelLimit;
	}

	public void SetLevelLimit(int levelLimit)
	{
		if (m_levelLimit != levelLimit)
		{
			m_levelLimit = levelLimit;
			PlayerPrefsUtility.SetInt(_GetPlayerPrefabsKey(), levelLimit);
		}
	}

	private string _GetPlayerPrefabsKey()
	{
		if (string.IsNullOrEmpty(m_levelLimitKey))
		{
			m_levelLimitKey = StringTool.Format("multiple_team_level_limit_{0}", (long)(AzurWorld.playerMgr?.myPlayerId ?? 0));
		}
		return m_levelLimitKey;
	}
}
