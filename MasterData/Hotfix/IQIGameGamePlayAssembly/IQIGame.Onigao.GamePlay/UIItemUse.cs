using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class UIItemUse : UIBaseWindow
{
	protected class UIB_UIItemUse
	{
		public ExButton btnCancel { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public ExButton btnReduce { get; protected set; }

		public ExButton btnAdd { get; protected set; }

		public ExSlider slider { get; protected set; }

		public ExText textTitle { get; protected set; }

		public ExText haveText { get; protected set; }

		public ExText useText { get; protected set; }

		public ExButton button_Min { get; protected set; }

		public ExButton button_Max { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnCancel", out var value);
			btnCancel = value;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value2);
			btnConfirm = value2;
			__binding.TryGetVariableValue<ExButton>("btnReduce", out var value3);
			btnReduce = value3;
			__binding.TryGetVariableValue<ExButton>("btnAdd", out var value4);
			btnAdd = value4;
			__binding.TryGetVariableValue<ExSlider>("slider", out var value5);
			slider = value5;
			__binding.TryGetVariableValue<ExText>("textTitle", out var value6);
			textTitle = value6;
			__binding.TryGetVariableValue<ExText>("haveText", out var value7);
			haveText = value7;
			__binding.TryGetVariableValue<ExText>("useText", out var value8);
			useText = value8;
			__binding.TryGetVariableValue<ExButton>("button_Min", out var value9);
			button_Min = value9;
			__binding.TryGetVariableValue<ExButton>("button_Max", out var value10);
			button_Max = value10;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIItemUse",
		layer = EUILayer.Pop
	};

	private NumerCappedRange limitNum = NumerCappedRange.NewFromPool();

	private int _nMax;

	private bool _syncingSlider;

	public override IUICreateConfig createConfig => _createConfig;

	private UD_ItemUse dataItemUse => _data as UD_ItemUse;

	protected UIB_UIItemUse ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIItemUse();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.btnCancel.onClick.AddListener(Close);
		ui.btnConfirm.onClick.AddListener(OnClickUse);
		ui.btnAdd.onClick.AddListener(OnClickAdd);
		ui.btnReduce.onClick.AddListener(OnClickReduce);
		ui.slider.onValueChanged.AddListener(OnBarValueChanged);
		ui.button_Min.onClick.AddListener(OnBtnMin);
		ui.button_Max.onClick.AddListener(OnbtnMax);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
		limitNum?.Put2Pool();
		limitNum = null;
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_ItemUse uD_ItemUse = (UD_ItemUse)data;
		if (uD_ItemUse != null && uD_ItemUse.cntOnceChange > 0 && uD_ItemUse.cfgData != null)
		{
			_nMax = Singleton<ItemModule>.Instance.GetCanUseMaxNum(uD_ItemUse.itemCid, uD_ItemUse.itemSid);
			limitNum.Sync(1f, _nMax);
			ShowSlider();
			ui.textTitle.text = uD_ItemUse.strTitle;
			ui.haveText.text = APIUIItemUse.GetStrLimitUse(limitNum.maxIntValue);
			ShowCanUse();
		}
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

	private void ShowCanUse()
	{
		ui.useText.text = APIUIItemUse.GetStrUsing(limitNum.currentIntValue);
	}

	private void OnClickUse()
	{
		if (limitNum.current != 0f && dataItemUse != null)
		{
			SendUseAsync().Forget();
		}
	}

	private async UniTaskVoid SendUseAsync()
	{
		ItemUseResult itemUseResult = await Singleton<ItemModule>.Instance.UseItemAsync(new UseItemRequestPOD
		{
			itemId = dataItemUse.itemSid,
			itemCid = dataItemUse.itemCid,
			num = limitNum.currentIntValue
		});
		if (itemUseResult.IsSuccess)
		{
			Singleton<ItemModule>.Instance.UpItemCdInfo(itemUseResult.Response.result.itemCdInfo);
			Close();
			NoticeModule.ShowUIItemGet(itemUseResult.Response.result.addItems);
		}
	}

	private void OnBarValueChanged(float val)
	{
		if (!_syncingSlider)
		{
			int num = (int)val;
			if (limitNum.SetCurrentReturnIsChanged(num))
			{
				ShowCanUse();
			}
		}
	}

	private void ReCalcSlilder(bool isAdd)
	{
		int num = dataItemUse.cntOnceChange * (isAdd ? 1 : (-1));
		if (limitNum.AddCurrentReturnIsChanged(num))
		{
			ShowCanUse();
			ShowSlider();
		}
	}

	private void OnClickAdd()
	{
		ReCalcSlilder(isAdd: true);
	}

	private void OnClickReduce()
	{
		ReCalcSlilder(isAdd: false);
	}

	private void OnbtnMax()
	{
		limitNum.SetCurrent(_nMax);
		ShowSlider();
		ShowCanUse();
	}

	private void OnBtnMin()
	{
		limitNum.SetCurrent(0f);
		ShowSlider();
		ShowCanUse();
	}
}
