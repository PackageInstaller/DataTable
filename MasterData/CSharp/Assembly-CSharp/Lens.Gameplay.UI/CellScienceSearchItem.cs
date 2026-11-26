using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellScienceSearchItem : UIModule
{
	public struct CellScienceSearchData
	{
		public int techTreeId;

		public int productId;

		public TechnologyNodeStatus status;

		public int sortOrder;
	}

	private const string ACTIVE_SELECTED = "activeSelected";

	private const string ROOT_ON_CLICK = "rootOnClick";

	private const string BIG_NODE_ACTIVE = "bigNodeActive";

	private const string SMALL_NODE_ACTIVE = "smallNodeActive";

	private const string MAX_LEVEL_ACTIVE = "maxLevelActive";

	private const string TYPE_ICON_ACTIVE = "typeIconActive";

	private GameObjectBinderWrapBool m_activeSelected;

	private LButtonBinderWrap<UnityAction> m_rootOnClick;

	private GameObjectBinderWrapBool m_bigNodeActive;

	private GameObjectBinderWrapBool m_smallNodeActive;

	private GameObjectBinderWrapBool m_maxLevelActive;

	private GameObjectBinderWrapBool m_typeIconActive;

	private const string TECH_ICON = "techIcon";

	private const string BG = "bg";

	private const string TYPE_ICON = "typeIcon";

	private const string NAME = "name";

	private const string MAT_REPLACER = "matReplacer";

	private LImage m_techIcon;

	private LImage m_bg;

	private LImage m_typeIcon;

	private LTextMeshProUGUI m_name;

	private LImageMaterialReplacer m_matReplacer;

	private const string GrayBGPath = "Assets/Arts/UI/Page/HomeScience/tex_home_technology_bg_06.png";

	private static readonly string[] TypeBgs = new string[3] { "Assets/Arts/UI/Page/HomeScience/tex_home_technology_bg_04.png", "Assets/Arts/UI/Page/HomeScience/tex_home_technology_bg_05.png", "Assets/Arts/UI/Page/HomeScience/tex_home_technology_bg_03.png" };

	private CellScienceSearchData m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_techIcon = bind.GetComponent<LImage>("techIcon");
		m_bg = bind.GetComponent<LImage>("bg");
		m_typeIcon = bind.GetComponent<LImage>("typeIcon");
		m_name = bind.GetComponent<LTextMeshProUGUI>("name");
		m_matReplacer = bind.GetComponent<LImageMaterialReplacer>("matReplacer");
		m_activeSelected = new GameObjectBinderWrapBool("activeSelected", bind);
		m_rootOnClick = new LButtonBinderWrap<UnityAction>("rootOnClick", bind);
		m_bigNodeActive = new GameObjectBinderWrapBool("bigNodeActive", bind);
		m_smallNodeActive = new GameObjectBinderWrapBool("smallNodeActive", bind);
		m_maxLevelActive = new GameObjectBinderWrapBool("maxLevelActive", bind);
		m_typeIconActive = new GameObjectBinderWrapBool("typeIconActive", bind);
	}

	public override void Created()
	{
		m_rootOnClick.Add = OnClick;
	}

	public void SetData(CellScienceSearchData data)
	{
		m_data = data;
		Refresh();
	}

	private void Refresh()
	{
		TDHomeTechnologyTree data = TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(m_data.techTreeId);
		string[] technologyCurrencyPageIcon = TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetData(data.category).technologyCurrencyPageIcon;
		string[] icon = data.icon;
		m_typeIcon.LoadSprite((technologyCurrencyPageIcon != null && technologyCurrencyPageIcon.Length != 0) ? technologyCurrencyPageIcon[0] : string.Empty);
		m_techIcon.LoadSprite((icon != null && icon.Length != 0) ? icon[0] : string.Empty);
		m_name.text = data.name.value;
		TechnologyNodeStatus technologyNodeStatus = m_data.status;
		if ((uint)(technologyNodeStatus - 1) <= 1u)
		{
			m_bg.LoadSprite("Assets/Arts/UI/Page/HomeScience/tex_home_technology_bg_06.png");
			m_matReplacer.SetMaterialByIndex(1);
		}
		else
		{
			m_bg.LoadSprite(TypeBgs[data.category - 1]);
			m_matReplacer.SetDefaultMaterial();
		}
		bool flag = m_data.status == TechnologyNodeStatus.MaxLevel;
		m_maxLevelActive.Value = flag;
		m_typeIconActive.Value = !flag;
		m_smallNodeActive.Value = data.nodeType == 3;
		m_bigNodeActive.Value = data.nodeType < 3;
	}

	private void OnClick()
	{
		if (m_data.techTreeId > 0)
		{
			(parent as CellScienceSearchGroupItem).Emit(PageScienceSearch.E_Event.SelectItem, m_data.techTreeId);
		}
	}

	public void OnSelecteItem(int id)
	{
		if (m_data.techTreeId > 0)
		{
			m_activeSelected.Value = m_data.techTreeId == id;
		}
	}
}
