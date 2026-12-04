#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using cfg.client;

namespace CSnap.Client;

public class ItemDetailsSourceItemCell : AUIItemView
{
	private MonoItemDetailsSourceItemCell _monoData;

	private int _id;

	protected override void OnOpen()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoItemDetailsSourceItemCell>();
		}
		_monoData.btnClick.onClick.AddListener(OnClick);
	}

	protected override void OnClose()
	{
		_monoData.btnClick.onClick.RemoveListener(OnClick);
	}

	public void setData(int id)
	{
		_id = id;
		Navigate navigate = PbConfigManager.GetTables().TbNavigate.Get(_id);
		if (navigate == null)
		{
			CSnapLogInstance.Error("查询不到id" + _id);
		}
		else
		{
			_monoData.txtSourceDesc.SetTBText(navigate.Name);
		}
	}

	private void OnClick()
	{
		NavigateController.Instance.DoActivityNavigateByNavId(_id);
		MonoSingleton<UIViewManager>.Instance.CloseScreen(_window.ScreenId);
	}
}
