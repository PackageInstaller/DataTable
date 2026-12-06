using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;

namespace GameLogic.Model;

public class AbyssModel : IDataModel
{
	private ProtoData_Abyss_season _seasonInfo;

	private List<ProtoData_Abyss_groupPlayerInfo> _abyssGroupPlayers;

	public ProtoData_Abyss_season SeasonInfo => _seasonInfo;

	public List<ProtoData_Abyss_groupPlayerInfo> AbyssGroupPlayers => _abyssGroupPlayers;

	public void Reset()
	{
		_seasonInfo = Singleton<AbyssManager>.Get().GetAbyssSeasonInfo();
		_abyssGroupPlayers = Singleton<AbyssManager>.Get().GetMyGroupAllPlayerInfo();
	}

	public void Dispose()
	{
	}

	private void SortGroupPlayerList()
	{
	}

	public int GetMyGroupRank()
	{
		if (_abyssGroupPlayers != null)
		{
			for (int i = 0; i < _abyssGroupPlayers.Count; i++)
			{
				if (_abyssGroupPlayers.get_Item(i).user_id == Singleton<PlayerManager>.Get().Master.UserID)
				{
					return i + 1;
				}
			}
		}
		return -1;
	}
}
