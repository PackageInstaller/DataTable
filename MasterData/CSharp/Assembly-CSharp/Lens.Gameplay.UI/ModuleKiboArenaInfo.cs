using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.UI;

public class ModuleKiboArenaInfo : UIModule
{
	protected const string TOGGLE_IS_RANK = "toggle_isRank";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_NAME_RANK = "txt_nameRank";

	protected const string TXT_RANK_NAME = "txt_rankName";

	protected const string IMG_RANK_ICON = "img_rankIcon";

	protected LToggleBinderWrapBool m_toggleIsRank;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameRank;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRankName;

	protected LImageBinderWrap<string> m_imgRankIcon;

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleIsRank = new LToggleBinderWrapBool("toggle_isRank", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtNameRank = new LTextMeshProUGUIBinderWrap<string>("txt_nameRank", bind);
		m_txtRankName = new LTextMeshProUGUIBinderWrap<string>("txt_rankName", bind);
		m_imgRankIcon = new LImageBinderWrap<string>("img_rankIcon", bind);
	}

	public override void Created()
	{
	}

	public void initModule_playerSelf(bool isPvp)
	{
		m_toggleIsRank.Value = isPvp;
		if (isPvp)
		{
			m_txtNameRank.Value = LuaShitManager.L_PlayerStore.DoFunc<string>("getPlayerName");
			int playerRank = StoreManager.GetStore<KiboArenaStore>().GetPlayerRank();
			m_txtRankName.Value = TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetData(playerRank).name.value;
			m_imgRankIcon.Value = TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetData(playerRank).icon[0];
		}
		else
		{
			m_txtName.Value = LuaShitManager.L_PlayerStore.DoFunc<string>("getPlayerName");
		}
	}

	public void initModule_pvpEnemy(string enemayName)
	{
		m_toggleIsRank.Value = true;
		m_txtNameRank.Value = (string.IsNullOrEmpty(enemayName) ? m_txtNameRank.Value : enemayName);
		int enemyRank = StoreManager.GetStore<KiboArenaStore>().GetEnemyRank();
		m_txtRankName.Value = TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetData(enemyRank).name.value;
		m_imgRankIcon.Value = TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetData(enemyRank).icon[0];
	}

	public void initModule_npcEnmey(int levelId)
	{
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
}
