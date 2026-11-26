using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellProductAccessoryDungeon : UIModule
{
	private const string IMG_ICON = "img_icon";

	private const string TXT_NAME = "txt_name";

	private const string TXT_LEVEL = "txt_level";

	private const string ACTIVE_SELECT = "active_select";

	private const string ACTIVE_LOCK = "active_lock";

	private const string BTN_CLICK = "btn_click";

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	private GameObjectBinderWrapBool m_activeSelect;

	private GameObjectBinderWrapBool m_activeLock;

	private LButtonBinderWrap<UnityAction> m_btnClick;

	private int m_dungeonOptionId;

	private int m_difficulty;

	private DungeonOptionListType m_listType;

	private bool m_isSelected;

	public int DungeonOptionId => m_dungeonOptionId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = OnBtnClick;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnClick.Remove = OnBtnClick;
	}

	private void OnBtnClick()
	{
		if (m_dungeonOptionId > 0)
		{
			DungeonOptionEventArgs e = ClassManager.Get<DungeonOptionEventArgs>();
			e.dungeonOptionId = m_dungeonOptionId;
			e.listType = (int)m_listType;
			e.difficulty = m_difficulty;
			Emit(EProductAccessoryEvent.DungeonOptionChanged, (BaseModuleEventArgs)e);
		}
	}

	public void SetCellData(int id, int difficulty, DungeonOptionListType listType, bool isSelect = false)
	{
		m_dungeonOptionId = id;
		m_difficulty = difficulty;
		m_listType = listType;
		SetSelected(isSelect);
		RefreshModule();
	}

	public void SetSelected(bool isSelect)
	{
		m_isSelected = isSelect;
		if (bind != null)
		{
			m_activeSelect.Value = m_isSelected;
		}
	}

	private void RefreshModule()
	{
		if (bind != null)
		{
			bool flag = TDAccessoryProductTable.CheckUnlockDungeonDifficulty(m_dungeonOptionId, m_difficulty);
			TDAccessoryProduct tDAccessoryProduct = TDAccessoryProductTable.GetTDAccessoryProduct(m_dungeonOptionId, m_difficulty);
			m_txtName.Value = tDAccessoryProduct.name.ToString();
			m_txtLevel.Value = DataConst.Number2Roma.get_Item(m_difficulty);
			string[] pic = tDAccessoryProduct.pic;
			if (pic != null && pic.Length > 0 && !string.IsNullOrEmpty(tDAccessoryProduct.pic[0]))
			{
				m_imgIcon.Value = tDAccessoryProduct.pic[0];
			}
			m_activeLock.Value = !flag;
		}
	}
}
