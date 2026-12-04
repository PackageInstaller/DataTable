using System.Collections;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class ActivityMouldThreeTabGroupItem : AUITabGroupCell
{
	private MonoActivityMouldThreeTabGroupItem _monoData;

	private ModelActivity _modelActivity;

	private int _actId;

	public override void OnInitCell()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityMouldThreeTabGroupItem>();
		}
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
	}

	public override void OnReleaseCell()
	{
	}

	public override void OnRefreshCell(IList dataList, int index)
	{
		ActivityTabData activityTabData = (ActivityTabData)dataList.get_Item(index);
		_monoData.txtTabName.SetText(activityTabData.titleTxt);
		_monoData.txtTabNameNoSel.SetText(activityTabData.titleTxt);
		UIUtils.SetActive(_monoData.goLine, index > 0);
		if (_actId != activityTabData.actId)
		{
			if (_modelActivity.GetMouldImagePath(activityTabData.actId, activityTabData.mouldPlayIndex, 0, out var path))
			{
				UIUtils.SetImageAsync(path, _monoData.imgBg);
			}
			if (_modelActivity.GetMouldColor(activityTabData.actId, activityTabData.mouldPlayIndex, 0, out var color))
			{
				ColorUtility.TryParseHtmlString(color, out var color2);
				_monoData.txtTabName.color = color2;
			}
			_actId = activityTabData.actId;
		}
	}

	public override void OnSelected(bool isSelect)
	{
	}
}
