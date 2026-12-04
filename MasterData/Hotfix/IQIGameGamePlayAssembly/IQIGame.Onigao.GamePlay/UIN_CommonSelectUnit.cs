using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonSelectUnit : UIBaseNode
{
	protected class UIB_UIN_CommonSelectUnit
	{
		public ExButton btnMin { get; protected set; }

		public ExButton btnAdd { get; protected set; }

		public ExButton btnReduce { get; protected set; }

		public ExButton btnMax { get; protected set; }

		public ExText text_01 { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnMin", out var value);
			btnMin = value;
			__binding.TryGetVariableValue<ExButton>("btnAdd", out var value2);
			btnAdd = value2;
			__binding.TryGetVariableValue<ExButton>("btnReduce", out var value3);
			btnReduce = value3;
			__binding.TryGetVariableValue<ExButton>("btnMax", out var value4);
			btnMax = value4;
			__binding.TryGetVariableValue<ExText>("text_01", out var value5);
			text_01 = value5;
		}
	}

	private int MaxNum;

	private int MinNum;

	private int singleBuyLimits;

	private Action<int> callOnNumChanged;

	protected UIB_UIN_CommonSelectUnit ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public int SelectNum { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonSelectUnit();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.btnAdd.AddClickEvent(OnBtnAdd_Clicked);
		ui.btnMin.AddClickEvent(OnBtnMin_Clicked);
		ui.btnMax.AddClickEvent(OnBtnMax_Clicked);
		ui.btnReduce.AddClickEvent(OnBtnReduce_Clicked);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(int CurSelectNum, int MinNum, int MaxNum, Action<int> funcNumChanged, int singleBuyLimits)
	{
		this.MaxNum = MaxNum;
		this.MinNum = MinNum;
		SelectNum = CurSelectNum;
		callOnNumChanged = funcNumChanged;
		this.singleBuyLimits = singleBuyLimits;
		ui.btnAdd.SetActive(this.singleBuyLimits > 0);
		ui.btnReduce.SetActive(this.singleBuyLimits > 0);
		SetCurSelectNum(CurSelectNum);
		Show();
	}

	private void SetCurSelectNum(int curSelectNum)
	{
		bool flag = SelectNum != curSelectNum;
		SelectNum = curSelectNum;
		ui.text_01.text = SelectNum.ToString();
		ui.btnMin.SetActive(SelectNum != MinNum);
		ui.btnMax.SetActive(SelectNum != MaxNum);
		if (flag)
		{
			callOnNumChanged?.Invoke(curSelectNum);
		}
	}

	private void OnBtnAdd_Clicked()
	{
		int num = SelectNum + 1;
		if (num <= singleBuyLimits)
		{
			SetCurSelectNum(num);
		}
	}

	private void OnBtnReduce_Clicked()
	{
		int num = SelectNum - 1;
		if (num >= MinNum)
		{
			SetCurSelectNum(num);
		}
	}

	private void OnBtnMin_Clicked()
	{
		if (MinNum != SelectNum)
		{
			SetCurSelectNum(MinNum);
		}
	}

	private void OnBtnMax_Clicked()
	{
		if (MaxNum != SelectNum)
		{
			SetCurSelectNum(MaxNum);
		}
	}
}
