using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class ModuleKiboDuelPlayerInfo : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string TXT_NAME_RANK = "txt_nameRank";

	protected const string TXT_RANK_NAME = "txt_rankName";

	protected const string TOGGLE_IS_RANK = "toggle_isRank";

	protected const string IMG_RANK_ICON = "img_rankIcon";

	protected const string ACTIVE_ROOT = "active_root";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameRank;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRankName;

	protected LToggleBinderWrapBool m_toggleIsRank;

	protected LImageBinderWrap<string> m_imgRankIcon;

	protected GameObjectBinderWrapBool m_activeRoot;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtNameRank = new LTextMeshProUGUIBinderWrap<string>("txt_nameRank", bind);
		m_txtRankName = new LTextMeshProUGUIBinderWrap<string>("txt_rankName", bind);
		m_toggleIsRank = new LToggleBinderWrapBool("toggle_isRank", bind);
		m_imgRankIcon = new LImageBinderWrap<string>("img_rankIcon", bind);
		m_activeRoot = new GameObjectBinderWrapBool("active_root", bind);
	}

	public override void Created()
	{
		m_activeRoot.Value = false;
	}

	public void InitModulePlayerSelf(bool isPvp)
	{
		m_activeRoot.Value = true;
		m_toggleIsRank.Value = isPvp;
		if (!isPvp)
		{
			m_txtName.Value = AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName;
			return;
		}
		m_txtNameRank.Value = AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName;
		int playerKiboArenaRank = KiboDuelArenaLuaWrapper.GetPlayerKiboArenaRank();
		m_txtRankName.Value = KiboDuelArenaLuaWrapper.GetPlayerRankName(playerKiboArenaRank);
		m_imgRankIcon.Value = KiboDuelArenaLuaWrapper.GetPlayerRankIcon(playerKiboArenaRank);
	}

	public void InitModulePvpEnemy(int playerId)
	{
		m_activeRoot.Value = true;
		uint[] infoTypes = new uint[2] { 1u, 11u };
		uint[] playerIds = new uint[1] { (uint)playerId };
		AzurWorld.FriendManager?.RequestBaseInfo(infoTypes, playerIds, () =>
		{
			if (bind != null)
			{
				PlayerInfoData playerBaseInfo = StoreManager.GetStore<FriendStore>().GetPlayerBaseInfo(playerId);
				RefreshModulePlayer(playerBaseInfo);
			}
		});
	}

	public void InitModuleNpcEnmey(int levelId)
	{
		m_activeRoot.Value = true;
		m_toggleIsRank.Value = false;
		TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(levelId);
		if (!(data == null))
		{
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.worldSpawnerId);
			if (!(data2 == null))
			{
				m_txtName.Value = data2.name.value;
			}
		}
	}

	private void RefreshModulePlayer(PlayerInfoData baseInfo)
	{
		m_toggleIsRank.Value = true;
		m_txtNameRank.Value = ((baseInfo != null) ? baseInfo.playerName : string.Empty);
		m_txtRankName.Value = KiboDuelArenaLuaWrapper.GetEnemyRankName();
		m_imgRankIcon.Value = KiboDuelArenaLuaWrapper.GetEnemyRankIcon();
	}
}
