using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChooseGiftSlider : UIBaseNode
{
	protected class UIB_UIN_ChooseGiftSlider
	{
		public ExText textUseNum { get; protected set; }

		public ExSlider slider { get; protected set; }

		public ExButton btnAdd { get; protected set; }

		public ExButton btnMinus { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textUseNum", out var value);
			textUseNum = value;
			__binding.TryGetVariableValue<ExSlider>("slider", out var value2);
			slider = value2;
			__binding.TryGetVariableValue<ExButton>("btnAdd", out var value3);
			btnAdd = value3;
			__binding.TryGetVariableValue<ExButton>("btnMinus", out var value4);
			btnMinus = value4;
		}
	}

	private string strFmtNum;

	private NumerCappedRange limitNum;

	private Action<NumerCappedRange> funcNumChanged;

	private bool _syncingSlider;

	protected UIB_UIN_ChooseGiftSlider ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChooseGiftSlider();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.slider.onValueChanged.AddListener(OnSliderValueChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		ClearData();
	}

	protected override void AddUGUIListener()
	{
		ui.btnAdd.onClick.AddListener(OnClickAdd);
		ui.btnMinus.onClick.AddListener(OnClickReduce);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		ClearData();
	}

	public void Show(string strFmtNum, NumerCappedRange limitNum, Action<NumerCappedRange> callNumChanged)
	{
		ClearData();
		SetData(strFmtNum, limitNum, callNumChanged);
		ExecuteOutCall();
		if (!limitNum.isHasRange)
		{
			Hide();
			ClearData();
		}
		else
		{
			Show();
			ShowSlider();
			ShowNumText();
		}
	}

	private void ClearData()
	{
		limitNum?.Put2Pool();
		strFmtNum = null;
		limitNum = null;
		funcNumChanged = null;
	}

	private void SetData(string strFmtNum, NumerCappedRange limitNum, Action<NumerCappedRange> callNumChanged)
	{
		this.strFmtNum = strFmtNum;
		this.limitNum = limitNum;
		funcNumChanged = callNumChanged;
	}

	private void ShowNumText()
	{
		ui.textUseNum.text = string.Format(strFmtNum, limitNum.current, limitNum.max);
	}

	private void ShowSlider()
	{
		_syncingSlider = true;
		try
		{
			ui.slider.SetNumberCapped(limitNum);
		}
		finally
		{
			_syncingSlider = false;
		}
	}

	private void OnSliderValueChanged(float sliderValue)
	{
		if (!_syncingSlider)
		{
			int num = Math.Max((int)sliderValue, 1);
			if (limitNum.SetCurrentReturnIsChanged(num))
			{
				ExecuteSliderChanged();
			}
		}
	}

	private void ExecuteSliderChanged()
	{
		ShowNumText();
		ExecuteOutCall();
	}

	private void ExecuteOutCall()
	{
		funcNumChanged?.Invoke(limitNum);
	}

	private void CalcSlilder(bool isAdd)
	{
		int num = (isAdd ? 1 : (-1));
		if (limitNum.AddCurrentReturnIsChanged(num))
		{
			ExecuteSliderChanged();
			ShowSlider();
		}
	}

	private void OnClickAdd()
	{
		CalcSlilder(isAdd: true);
	}

	private void OnClickReduce()
	{
		CalcSlilder(isAdd: false);
	}
}
