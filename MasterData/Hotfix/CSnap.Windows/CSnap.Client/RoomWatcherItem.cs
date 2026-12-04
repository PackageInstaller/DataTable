using System.Collections;
using Model;

namespace CSnap.Client;

public class RoomWatcherItem : AUISelectLoopCell
{
	private MonoRoomWatcherItem monoData;

	private UIButton _btn;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoRoomWatcherItem>();
		}
		monoData.userHeadItemView.RemoveButtonAction();
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
		_btn.onClick.AddListener(OnBtnClick);
	}

	public override void OnReleaseCell()
	{
		_btn.onClick.RemoveListener(OnBtnClick);
	}

	private void OnBtnClick()
	{
		Signals.Get<SelectWatcherSignal>().Dispatch(_index);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		RoomUserData roomUserData = (RoomUserData)dataList.get_Item(index);
		if (roomUserData.Equals(default(RoomUserData)))
		{
			UIUtils.SetActive(monoData.userHeadItemView.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(monoData.userHeadItemView.gameObject, flag: true);
		monoData.userHeadItemView.Refresh(roomUserData.head.headId, roomUserData.head.frameId);
	}
}
