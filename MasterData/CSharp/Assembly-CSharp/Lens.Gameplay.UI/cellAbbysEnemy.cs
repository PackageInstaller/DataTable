using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class cellAbbysEnemy : UIModule
{
	private const string TXT_LEVEL = "txt_level";

	private const string IMG_ICON = "img_icon";

	private const string ACTIVE_SELECT = "active_select";

	private const string IMG_ELE_BG = "img_ele_bg";

	private const string IMG_ELE_ICON = "img_ele_icon";

	private const string ACTIVE_BOSS_SIGN = "active_boss_icon";

	private const string BTN_SELECT = "btn_select";

	private LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	private LImageBinderWrap<string> m_imgIcon;

	private GameObjectBinderWrapBool m_activeSelect;

	private LImageBinderWrap<string> m_imgEleBg;

	private LImageBinderWrap<string> m_imgEleIcon;

	private GameObjectBinderWrapBool m_activeBossIcon;

	private LButtonBinderWrap<UnityAction> m_btnSelect;

	private Action<int> m_selectCb;

	private int m_index;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_imgEleBg = new LImageBinderWrap<string>("img_ele_bg", bind);
		m_imgEleIcon = new LImageBinderWrap<string>("img_ele_icon", bind);
		m_activeBossIcon = new GameObjectBinderWrapBool("active_boss_icon", bind);
		m_btnSelect = new LButtonBinderWrap<UnityAction>("btn_select", bind);
	}

	public override void Created()
	{
		m_btnSelect.Add = OnClickSelect;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnSelect.Remove = OnClickSelect;
	}

	private void OnClickSelect()
	{
		m_selectCb?.Invoke(m_index);
	}

	public void SetSelect(bool bShow)
	{
		m_activeSelect.Value = bShow;
	}

	public void OnRefresh(int configId, int level, int selectIndex, int index, Action<int> action)
	{
		TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(configId);
		m_imgIcon.Value = data.avatarTexture[0];
		m_txtLevel.Value = level.ToString();
		TDElementType data2 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(data.element.get_Item(0));
		m_imgEleBg.Value = data2.professionColor[1];
		m_imgEleIcon.Value = data2.petPuzzleIcon[1];
		SetSelect(selectIndex == index);
		int enemyType = data.enemyType;
		m_activeBossIcon.Value = enemyType == 1;
		m_index = index;
		m_selectCb = action;
	}
}
