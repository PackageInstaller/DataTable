using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class TaiWuUnrealSeaViewData
{
	public TaiWuUnrealSeaNodeViewData FocusNode;

	public TaiWuUnrealSeaNodeViewData BattleReturnFromNode;

	public bool IsBattleReturn;

	public bool NeedRoleMove;

	public int CurrentMapId;

	private readonly List<TaiWuUnrealSeaNodeViewData> m_nodes = new List<TaiWuUnrealSeaNodeViewData>();

	public int SettingId { get; private set; }

	public ConfigDataUnrealSeaSetting SettingConfig { get; private set; }

	public ConfigDataTaiWuUnrealSeaClientInfo ClientConfig { get; private set; }

	public int ActivityId
	{
		get
		{
			if (SettingConfig == null)
			{
				return 0;
			}
			return SettingConfig.ActivityID;
		}
	}

	public List<TaiWuUnrealSeaNodeViewData> Nodes => m_nodes;

	public TaiWuUnrealSeaViewData(int _1, ConfigDataUnrealSeaSetting _1, ConfigDataTaiWuUnrealSeaClientInfo _1)
	{
		SettingId = _1;
		SettingConfig = _1;
		ClientConfig = _1;
	}
}
