using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMountSnackAutoUse : UIModule
{
	protected const string BTN_TIP = "btn_Tip";

	protected LButtonBinderWrap<UnityAction> m_btnTip;

	protected const string MODULE_SELECT_NUM = "moduleSelectNum";

	protected UIBinding m_moduleSelectNum;

	private const int DEFAULT_VALUE = 50;

	private const int MIN_VALUE = 1;

	private int MAX_VALUE = 100;

	private const int STEP = 1;

	private const int SNACK_BAG_TYPE = 1;

	private Action m_clickTipCallBack;

	private ModuleSelectNum m_moduleSelect;

	private int m_currentValue = 50;

	public int CurrentValue => m_currentValue;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleSelectNum = bind.GetComponent<UIBinding>("moduleSelectNum");
		m_btnTip = new LButtonBinderWrap<UnityAction>("btn_Tip", bind);
	}

	public override void Created()
	{
		MAX_VALUE = TDGameTable.QueryInt(ConstType.PET_SATIETY_MAX_VALUE, 100);
		m_currentValue = AzurWorld.BagMgr.getSnackBagThreshold(1);
		m_btnTip.Add = _OnTipBtnClick;
		m_moduleSelect = AddModule<ModuleSelectNum, GameObject>(this, m_moduleSelectNum.gameObject);
		m_moduleSelect.initModule(_OnSelectNumChange, null, MAX_VALUE, 1, m_currentValue);
		_RefreshDisplay();
	}

	public override void OnClose()
	{
		m_clickTipCallBack = null;
		m_btnTip.Remove = _OnTipBtnClick;
		base.OnClose();
	}

	public void Init(Action clickTipCallBack)
	{
		m_clickTipCallBack = clickTipCallBack;
	}

	private void _OnSelectNumChange(int value)
	{
		m_currentValue = value;
	}

	private void _OnTipBtnClick()
	{
		m_clickTipCallBack?.Invoke();
	}

	private void _RefreshDisplay()
	{
	}
}
