using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur.WorldHud;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudKiboDuelComponent : HudSubBaseComponent, IUIEntity
{
	public LImage imgIcon;

	public LImage imgBackground;

	public LList listStar;

	private TableComponent<CellKiboDuelLevelStar> m_list;

	private int m_starNum;

	private LuaTable m_petDuelStore;

	private int m_levelId;

	private Vector3 m_iconInitPos;

	public IUIEntity parent { get; set; }

	public override void Reset2Cache()
	{
		base.Reset2Cache();
		m_petDuelStore.DoStoreUnListenCallFunc("areaLevel_changed", onEvent_areaLevelChanaged);
		UIEntityRegistry.ReleaseAndRemoveEntity(m_list);
		m_list = null;
	}

	public override void Init(HudSysView view)
	{
		base.Init(view);
		m_iconInitPos = imgIcon.transform.localPosition;
		m_list = UIEntityRegistry.CreateAndAddEntity<TableComponent<CellKiboDuelLevelStar>>(this);
		listStar.onAddHandler = OnList_AddCell;
		listStar.onDeleteHandler = OnList_DeleteCell;
		m_petDuelStore = LuaShitManager.GetTable("L_PetDuelStore");
		m_petDuelStore.DoStoreListenCallFunc("areaLevel_changed", onEvent_areaLevelChanaged);
	}

	private void onEvent_areaLevelChanaged()
	{
		UpdateLevelLimit();
	}

	public override void Refresh()
	{
		if (m_UserToken != null && m_UserToken is KiboDuelToken { levelId: var levelId } kiboDuelToken)
		{
			m_levelId = levelId;
			int num = m_petDuelStore.DoFunc<int, int>("getChallengeCount", levelId);
			if (num > 0)
			{
				listStar.totalCount = num;
				m_starNum = m_petDuelStore.DoFunc<int, int>("getKiBoDuelStarNum", levelId);
				listStar.ReloadData();
				imgIcon.transform.localPosition = m_iconInitPos;
			}
			else
			{
				listStar.totalCount = 0;
				listStar.ReloadData();
				imgIcon.transform.localPosition = Vector3.zero;
			}
			UpdateLevelLimit();
			if (!string.IsNullOrEmpty(kiboDuelToken.backgroundPath))
			{
				imgBackground.LoadSprite(kiboDuelToken.backgroundPath);
				imgBackground.SetNativeSize();
			}
			if (!string.IsNullOrEmpty(kiboDuelToken.iconPath))
			{
				imgIcon.LoadSprite(kiboDuelToken.iconPath);
				imgIcon.SetNativeSize();
			}
		}
	}

	private void UpdateLevelLimit()
	{
		_ = m_levelId;
		bool visible = m_petDuelStore.DoFunc<int, bool>("isUnlockAreaLevel", m_levelId);
		m_View.SetVisible(visible);
	}

	private void OnList_AddCell(GameObject go, int index, bool isAnim)
	{
		m_list.Spawn(go, index).SetStarActive(index < m_starNum);
	}

	private void OnList_DeleteCell(GameObject go, int index, bool isAnim)
	{
		m_list.Despawn(index);
	}
}
