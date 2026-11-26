using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellPetDuelMap : UIModule
{
	protected const string ACTIVE_SELECTED = "active_selected";

	protected const string IMG_MAP = "img_map";

	protected const string TOGGLE_MAP = "toggle_map";

	protected const string TEXT_MAP_NAME = "text_mapName";

	protected const string ONCLICK_SELECT_MAP = "onclick_selectMap";

	protected GameObjectBinderWrapBool m_activeSelected;

	protected LImageBinderWrap<string> m_imgMap;

	protected LToggleBinderWrapBool m_toggleMap;

	protected LTextMeshProUGUIBinderWrap<string> m_textMapName;

	protected LButtonBinderWrap<UnityAction> m_onclickSelectMap;

	private const string RANDOM_MAP_ICON = "UI/Texture/KiboDuelMapPic/tex_petduel_map_bg_01.png";

	private CellPetDuelMapData m_data;

	public int MapId => m_data.mapId;

	public int SelectMapId => m_data.selectMapId;

	public bool IsRandom => m_data.isRandom;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeSelected = new GameObjectBinderWrapBool("active_selected", bind);
		m_imgMap = new LImageBinderWrap<string>("img_map", bind);
		m_toggleMap = new LToggleBinderWrapBool("toggle_map", bind);
		m_textMapName = new LTextMeshProUGUIBinderWrap<string>("text_mapName", bind);
		m_onclickSelectMap = new LButtonBinderWrap<UnityAction>("onclick_selectMap", bind);
	}

	public override void Created()
	{
		m_onclickSelectMap.Add = OnClickSelectMap;
	}

	public override void Destroy()
	{
		m_onclickSelectMap.Remove = OnClickSelectMap;
		base.Destroy();
	}

	public void SetDataContent(CellPetDuelMapData data, int index)
	{
		m_data = data;
		RefreshView();
	}

	private void RefreshView()
	{
		m_activeSelected.Value = m_data.selectMapId == m_data.mapId;
		if (m_data.isRandom)
		{
			m_textMapName.Value = TDWordsTable.GetValue("ui_kiboDuel_60");
			m_imgMap.Value = "UI/Texture/KiboDuelMapPic/tex_petduel_map_bg_01.png";
		}
		else if (TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().HasKey(m_data.mapId))
		{
			TDKiboDuelMap data = TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetData(m_data.mapId);
			m_textMapName.Value = data.name.value ?? string.Empty;
			string[] mapPic = data.mapPic;
			m_imgMap.Value = ((mapPic != null && mapPic.Length != 0 && mapPic[0] != null) ? mapPic[0] : string.Empty);
		}
		else
		{
			m_textMapName.Value = string.Empty;
			m_imgMap.Value = string.Empty;
		}
		m_toggleMap.Value = m_data.isRandom;
	}

	private void OnClickSelectMap()
	{
		m_data.onClickSelect?.Invoke(this);
	}
}
