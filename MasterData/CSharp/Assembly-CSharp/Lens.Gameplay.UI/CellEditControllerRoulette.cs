using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellEditControllerRoulette : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string BTN_ON_CLICK = "btn_onClick";

	protected const string BTN_ON_SELECTED = "btn_onSelected";

	protected const string BTN_ON_DESELECTED = "btn_onDeselected";

	protected const string TXT_TITLE = "txt_title";

	protected const string TXT_POS_IN_USAGE = "txt_posInUsage";

	protected const string ACTIVE_IMG_REPLACING = "active_img_replacing";

	protected const string ACTIVE_POS_AREA = "active_posArea";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LButtonBinderWrap<UnityAction> m_btnOnClick;

	protected LButtonBinderWrap<UnityAction> m_btnOnSelected;

	protected LButtonBinderWrap<UnityAction> m_btnOnDeselected;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPosInUsage;

	protected GameObjectBinderWrapBool m_activeImgReplacing;

	protected GameObjectBinderWrapBool m_activePosArea;

	private int m_id;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_btnOnClick = new LButtonBinderWrap<UnityAction>("btn_onClick", bind);
		m_btnOnSelected = new LButtonBinderWrap<UnityAction>("btn_onSelected", bind);
		m_btnOnDeselected = new LButtonBinderWrap<UnityAction>("btn_onDeselected", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtPosInUsage = new LTextMeshProUGUIBinderWrap<string>("txt_posInUsage", bind);
		m_activeImgReplacing = new GameObjectBinderWrapBool("active_img_replacing", bind);
		m_activePosArea = new GameObjectBinderWrapBool("active_posArea", bind);
	}

	public override void Created()
	{
		m_btnOnClick.Add = OnClick;
		m_btnOnSelected.Add = OnSelected;
		SetPosHighlight(isActive: false);
	}

	public void SetData(int id, int posInUsage = 0)
	{
		m_id = id;
		TDControllerRoulette data = TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetData(id);
		if (data != null)
		{
			if (data.icon != null && data.icon.Length != 0)
			{
				m_imgIcon.Value = data.icon[0];
			}
			m_txtTitle.Value = data.name.value;
		}
		SetPos(posInUsage);
		SetPosHighlight(isActive: false);
	}

	public void SetPos(int pos)
	{
		if (pos > 0)
		{
			m_txtPosInUsage.Value = pos.ToString();
			m_activePosArea.Value = true;
		}
		else
		{
			m_activePosArea.Value = false;
		}
	}

	public void SetPosHighlight(bool isActive)
	{
		m_activeImgReplacing.Value = isActive;
	}

	private void OnClick()
	{
		ControllerRouletteArgs controllerRouletteArgs = ClassManager.Get<ControllerRouletteArgs>();
		controllerRouletteArgs.id = m_id;
		Emit(EControllerRoulette.OptionClicked, (BaseModuleEventArgs)controllerRouletteArgs);
	}

	private void OnSelected()
	{
		ControllerRouletteArgs controllerRouletteArgs = ClassManager.Get<ControllerRouletteArgs>();
		controllerRouletteArgs.id = m_id;
		Emit(EControllerRoulette.OptionSelected, (BaseModuleEventArgs)controllerRouletteArgs);
	}
}
