using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using Unity.Mathematics;
using UnityEngine;

public class UIPop_ExchangeDiamond : UIBase
{
	public UIInput uIInput;

	public UILabel label_number;

	public UIGrid grid_left;

	public UIGrid grid_right;

	private int _number;

	private int _maxNumber;

	private UIComponent_item _leftItem;

	private UIComponent_item _rightItem;

	public override void Init()
	{
		base.Init();
		UIEventListener.Get(uIInput.gameObject).onSelect = Process_Number_Select;
	}

	public override void RequestData()
	{
		base.RequestData();
		_maxNumber = DataMisc.GetMyItemNumber(1);
		_number = 1;
		_leftItem = GLMisc.GetUIComponent<UIComponent_item>(Name_UIComponent.UIComponent_item, grid_left.transform);
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(1);
		_leftItem.RefreshData(data);
		_rightItem = GLMisc.GetUIComponent<UIComponent_item>(Name_UIComponent.UIComponent_item, grid_right.transform);
		GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(5);
		_rightItem.RefreshData(data2);
		RefreshUI();
	}

	public void RefreshUI()
	{
		GLMisc.SetText(label_number, _number.ToString());
		uIInput.value = _number.ToString();
		_leftItem.RefreshCount(_number);
		_rightItem.RefreshCount(_number);
	}

	public void CB_ClickAdd()
	{
		_number++;
		_number = math.clamp(_number, 1, _maxNumber);
		RefreshUI();
	}

	public void CB_ClickReduce()
	{
		_number--;
		_number = math.clamp(_number, 1, _maxNumber);
		RefreshUI();
	}

	public void CB_ClickMin()
	{
		_number = 1;
		_number = math.clamp(_number, 1, _maxNumber);
		RefreshUI();
	}

	public void CB_ClickMax()
	{
		_number = _maxNumber;
		_number = math.clamp(_number, 1, _maxNumber);
		RefreshUI();
	}

	public void CB_ClickSure()
	{
		if (DataMisc.GetMyItemNumber(1) <= 0)
		{
			CommonUI.ShowCommonTips(GLMisc.StringText("EasyBuy_PayDiamondNotEnough"), GLMisc.StringText("UIPop_ExchangeStaminaText11"), () =>
			{
				HelperGotoUI.Go(34 + ";3;1");
			});
		}
		else
		{
			EasyBuy.SendExchangeItemMsg(5, _number, closeMe, showRewardTips: true);
		}
	}

	public void CB_ClickCancel()
	{
		closeMe();
	}

	public void Input_OnValuChange()
	{
		_number = math.clamp(uIInput.value.ToInt(), 1, _maxNumber);
		RefreshUI();
	}

	private void Process_Number_Select(GameObject obj, bool status)
	{
		if (!status)
		{
			_number = math.clamp(uIInput.value.ToInt(), 1, _maxNumber);
			RefreshUI();
		}
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
