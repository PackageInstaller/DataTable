using System;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellPetEggItem : UIModule
{
	protected const string ICON_EGG = "icon_egg";

	protected const string TXT_EGG_NAME = "txt_eggName";

	protected const string ACTIVE_HATCHED = "active_hatched";

	protected const string ACTIVE_EMPTY = "active_empty";

	protected const string PROGRESS = "progress";

	protected const string ACTIVE_PROGRESS = "active_progress";

	protected const string TXT_TIME = "txt_time";

	protected const string ACTIVE_TIME = "active_time";

	protected const string ON_CLICK_REMOVE_BTN = "onClick_removeBtn";

	protected const string ACTIVE_REMOVE_BTN = "active_removeBtn";

	protected const string ACTIVE_SELECTED = "active_selected";

	protected const string ON_CLICK_SELECTED = "onClick_selected";

	protected const string TXT_SELECT_NUM = "txt_selectNum";

	protected const string ACTIVE_SELECT_NUM = "active_selectNum";

	protected LImageBinderWrap<string> m_iconEgg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEggName;

	protected GameObjectBinderWrapBool m_activeHatched;

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected LImageBinderWrapFloat m_progress;

	protected GameObjectBinderWrapBool m_activeProgress;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected GameObjectBinderWrapBool m_activeTime;

	protected LButtonBinderWrap<UnityAction> m_onClickRemoveBtn;

	protected GameObjectBinderWrapBool m_activeRemoveBtn;

	protected GameObjectBinderWrapBool m_activeSelected;

	protected LButtonBinderWrap<UnityAction> m_onClickSelected;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectNum;

	protected GameObjectBinderWrapBool m_activeSelectNum;

	public Action<int> onSelected;

	public PetEggData m_EggData { get; private set; }

	public int m_Index { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_iconEgg = new LImageBinderWrap<string>("icon_egg", bind);
		m_txtEggName = new LTextMeshProUGUIBinderWrap<string>("txt_eggName", bind);
		m_activeHatched = new GameObjectBinderWrapBool("active_hatched", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("active_empty", bind);
		m_progress = new LImageBinderWrapFloat("progress", bind);
		m_activeProgress = new GameObjectBinderWrapBool("active_progress", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_activeTime = new GameObjectBinderWrapBool("active_time", bind);
		m_onClickRemoveBtn = new LButtonBinderWrap<UnityAction>("onClick_removeBtn", bind);
		m_activeRemoveBtn = new GameObjectBinderWrapBool("active_removeBtn", bind);
		m_activeSelected = new GameObjectBinderWrapBool("active_selected", bind);
		m_onClickSelected = new LButtonBinderWrap<UnityAction>("onClick_selected", bind);
		m_txtSelectNum = new LTextMeshProUGUIBinderWrap<string>("txt_selectNum", bind);
		m_activeSelectNum = new GameObjectBinderWrapBool("active_selectNum", bind);
	}

	public override void Created()
	{
		m_onClickRemoveBtn.Add = _OnClickRemove;
		m_onClickSelected.Add = _OnClickSelected;
	}

	private void _OnClickRemove()
	{
	}

	private void _OnClickSelected()
	{
		onSelected?.Invoke(m_Index);
	}

	public void RefreshHatchView(int index, PetEggData eggData)
	{
	}

	public void RefreshSelected(bool isSelect, int num)
	{
		m_activeSelected.Value = isSelect;
		m_txtSelectNum.Value = num.ToString();
		m_activeSelectNum.Value = isSelect && num > 0;
	}

	public void RefreshView(int index, PetEggData eggData)
	{
		m_EggData = eggData;
		m_Index = index;
		m_activeProgress.Value = false;
		m_activeTime.Value = false;
		m_activeEmpty.Value = false;
		m_activeHatched.Value = false;
		m_activeRemoveBtn.Value = false;
		m_activeSelected.Value = false;
		m_activeSelectNum.Value = false;
		if (eggData == null)
		{
			m_activeEmpty.Value = true;
			return;
		}
		TDPetEgg data = TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData((int)eggData.configId);
		m_iconEgg.Value = data.eggImg.SafeGetData(0);
		m_txtEggName.Value = data.name.value;
	}
}
