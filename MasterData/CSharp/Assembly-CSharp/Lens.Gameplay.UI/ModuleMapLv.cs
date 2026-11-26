using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleMapLv : UIModule
{
	private const string TXT_LV = "txtLv";

	private const string TXT_NAME = "txtName";

	private const string CLICK_LV = "ClickLv";

	private const string LV_ICON = "lvIcon";

	private const string MAP_LV_ROOT = "mapLvRoot";

	private LTextMeshProUGUIBinderWrap<string> m_txtLv;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LButtonBinderWrap<UnityAction> m_clickLv;

	private LImageBinderWrap<string> m_lvIcon;

	private GameObjectBinderWrapBool m_mapLvRoot;

	private static readonly int WorldMapLvSystemId = 311;

	private string path_img_lv = "UI/Atlas/Common/tex_mapLv_word_nd0{0}.png";

	private int mapId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtLv = new LTextMeshProUGUIBinderWrap<string>("txtLv", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txtName", bind);
		m_clickLv = new LButtonBinderWrap<UnityAction>("ClickLv", bind);
		m_lvIcon = new LImageBinderWrap<string>("lvIcon", bind);
		m_mapLvRoot = new GameObjectBinderWrapBool("mapLvRoot", bind);
	}

	public override void Created()
	{
		m_clickLv.Add = OnClicked;
	}

	protected void OnClicked()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(WorldMapLvSystemId))
		{
			UIManager.Open("PageWorldMapLv", new WorldMapLvUIOptions
			{
				mapId = mapId,
				pageBigMap = (parent as PageBigMap)
			});
		}
	}

	public void RefreshByMapId(int _mapId)
	{
		mapId = _mapId;
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.Check(WorldMapLvSystemId))
		{
			m_mapLvRoot.Value = false;
			return;
		}
		int num = LuaShitManager.GetTable("L_WorldMapLvStore").DoFunc<int, int>("getNowLevel", mapId);
		if (!WorldMapLvDifficultyContentUtil.TryGetDifficultyRow(mapId, num, out var row))
		{
			m_mapLvRoot.Value = false;
			return;
		}
		m_mapLvRoot.Value = true;
		m_txtLv.Value = row.desc.value;
		m_txtName.Value = row.name.value;
		m_lvIcon.Value = string.Format(path_img_lv, num);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_clickLv.Remove = OnClicked;
	}
}
