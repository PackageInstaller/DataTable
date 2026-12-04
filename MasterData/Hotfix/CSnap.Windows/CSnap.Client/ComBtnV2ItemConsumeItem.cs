using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class ComBtnV2ItemConsumeItem : AUIItemView
{
	private MonoComBtnV2ItemConsumeItem _monoData;

	private UIButton _btn;

	private ConsumeData _consumeData;

	private void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoComBtnV2ItemConsumeItem>();
		}
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		BindUI();
		_btn.onClick.AddListener(OnClick);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_btn.onClick.RemoveListener(OnClick);
	}

	public void SetData(ConsumeData data)
	{
		BindUI();
		_consumeData = data;
		UIUtils.SetImageAsync(PbConfigManager.GetTables().TbItemsBase.Get(data.id).Icon, _monoData.imgConsumeIcon);
		if (data.showCur)
		{
			_monoData.txtNumber.SetText(UIUtils.GetTextCostTwoShow(data.id, data.num));
		}
		else
		{
			_monoData.txtNumber.SetText(UIUtils.GetTextCost(data.id, data.num));
		}
	}

	public void OnClick()
	{
		_btn.interactable = false;
		ModelFacade4All.GetModel<ModelItem>()?.ShowItemDetailsTips(_consumeData.id, _consumeData.num, transform, ResetClick);
	}

	public void ResetClick()
	{
		if (_btn != null)
		{
			_btn.interactable = true;
		}
	}
}
