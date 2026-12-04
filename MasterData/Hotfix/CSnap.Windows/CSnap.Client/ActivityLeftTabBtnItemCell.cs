using System.Collections;
using Model;
using ProtoObject;

namespace CSnap.Client;

public class ActivityLeftTabBtnItemCell : AUISelectLoopCell
{
	private MonoActivityLeftTabBtnItem _monoData;

	private ModelActivity _modelActivity;

	private UIButton _btn;

	private int _actId;

	public override void OnInitCell()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityLeftTabBtnItem>();
		}
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
	}

	public override void OnReleaseCell()
	{
		_btn.interactable = true;
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_actId = (int)dataList.get_Item(index);
		ActivityTable actTableInfo = _modelActivity.GetActTableInfo(_actId);
		if (actTableInfo != null)
		{
			_monoData.txtTitle.SetTBText(actTableInfo.TitleId);
			_monoData.txtTitleH.SetTBText(actTableInfo.TitleId);
			UIUtils.SetImageAsync(actTableInfo.Icon, _monoData.imgIcon);
		}
		ShowSelected(IsSelect);
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		ShowSelected(isSelect);
	}

	private void ShowSelected(bool isSelect)
	{
		_btn.interactable = !isSelect;
		bool flag = _modelActivity.GetActivityNewDot(_actId) > 0;
		UIUtils.SetActive(_monoData.goNew, !isSelect & flag);
		UIUtils.SetActive(_monoData.goRedDot, !isSelect && !flag && (_modelActivity.GetActivityPlayNewDot(_actId) > 0 || _modelActivity.GetActivityRedDot(_actId) > 0));
	}
}
