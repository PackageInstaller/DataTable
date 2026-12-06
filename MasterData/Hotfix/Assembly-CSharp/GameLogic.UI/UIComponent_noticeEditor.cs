using Framework.Helper;
using Framework.Signal;
using HttpProto;

namespace GameLogic.UI;

public class UIComponent_noticeEditor : UIComponentBase
{
	public UILabel uiLabel_noticeId;

	public UILabel uiLabel_sortId;

	public UILabel uiLabel_title;

	private ProtoData_NoticeData _data;

	public int ID
	{
		get
		{
			if (_data == null)
			{
				return 0;
			}
			return _data.noticeId;
		}
	}

	public override void Reset()
	{
		uiLabel_noticeId.text = string.Empty;
		uiLabel_sortId.text = string.Empty;
		uiLabel_title.text = string.Empty;
	}

	public void CB_EditDetail()
	{
		Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_EditDetail>()?.Invoke(_data.noticeId);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Notice_CheckDetail>()?.Invoke(_data, _data.items);
	}

	public void CB_Delete()
	{
		Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_Delete>()?.Invoke(_data.noticeId);
	}

	public void RefreshData(ProtoData_NoticeData data)
	{
		if (data != null)
		{
			_data = data;
			uiLabel_noticeId.text = data.noticeId.ToString();
			uiLabel_sortId.text = data.ID.ToString();
			uiLabel_title.text = data.subtitle;
		}
	}
}
