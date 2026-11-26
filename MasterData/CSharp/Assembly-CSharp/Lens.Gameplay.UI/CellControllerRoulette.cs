using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellControllerRoulette : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string GO_NORMAL = "go_normal";

	protected const string GO_EMPTY = "go_empty";

	protected const string ON_CLICK_SELECT = "onClick_select";

	protected const string TXT_INDEX = "txt_index";

	protected const string TXT_NAME = "txt_name";

	protected const string ACTIVE_REPLACING = "active_replacing";

	protected const string IMG_REPLACING_TARGET = "img_replacing_target";

	protected LImageBinderWrap<string> m_imgIcon;

	protected GameObjectBinderWrapBool m_goNormal;

	protected GameObjectBinderWrapBool m_goEmpty;

	protected LButtonBinderWrap<UnityAction> m_onClickSelect;

	protected LTextMeshProUGUIBinderWrap<string> m_txtIndex;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_activeReplacing;

	protected LImageBinderWrap<string> m_imgReplacingTarget;

	private int index;

	private uint id;

	public uint ID => id;

	public int Index => index;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_goNormal = new GameObjectBinderWrapBool("go_normal", bind);
		m_goEmpty = new GameObjectBinderWrapBool("go_empty", bind);
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClick_select", bind);
		m_txtIndex = new LTextMeshProUGUIBinderWrap<string>("txt_index", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_activeReplacing = new GameObjectBinderWrapBool("active_replacing", bind);
		m_imgReplacingTarget = new LImageBinderWrap<string>("img_replacing_target", bind);
	}

	public override void Created()
	{
	}

	public override void OnPreOpen()
	{
	}

	public override void OnClose()
	{
	}

	public void InitCell(bool isInit, int inIndex, int inType = 1, int ownerRoulette = 1)
	{
		m_txtIndex.Value = (inIndex + 1).ToString();
		index = inIndex + 1;
		id = 0u;
		TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.TableKeyEnumerator keysEnumerator = TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetInstance().GetKeysEnumerator();
		while (keysEnumerator.MoveNext())
		{
			TDControllerRoulette data = TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetData(keysEnumerator.Current);
			if (data.owner_roulette == ownerRoulette && data.default_wheel_slot == index && inType == data.type)
			{
				id = (uint)keysEnumerator.Current;
				break;
			}
		}
		Refresh();
	}

	public void SetData(int inId, int inIndex)
	{
		m_txtIndex.Value = (inIndex + 1).ToString();
		index = inIndex + 1;
		id = (uint)inId;
		Refresh();
	}

	public void SetReplacingTarget(bool isActive, int targetId = 0)
	{
		m_activeReplacing.Value = isActive;
		if (targetId > 0)
		{
			TDControllerRoulette data = TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetData(targetId);
			if (data != null)
			{
				m_imgReplacingTarget.Value = data.icon[0];
			}
		}
	}

	private void Refresh()
	{
		m_activeReplacing.Value = false;
		if (id == 0)
		{
			m_goEmpty.Value = true;
			m_goNormal.Value = false;
			return;
		}
		TDControllerRoulette data = TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetData((int)id);
		bool flag = true;
		if (data.system_enum > 0)
		{
			flag &= AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(data.system_enum);
		}
		if (flag)
		{
			m_goNormal.Value = true;
			m_goEmpty.Value = false;
			m_txtName.Value = data.name.value;
			if (data.icon != null && data.icon.Length != 0)
			{
				m_imgIcon.Value = data.icon[0];
			}
		}
		else
		{
			m_goEmpty.Value = true;
			m_goNormal.Value = false;
		}
	}

	private void ClickSelected()
	{
	}

	public void EquipSelected()
	{
	}
}
