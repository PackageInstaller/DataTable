using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

public class EditorNoticeMaintain : MonoBehaviour
{
	public UILabel uiLabel_noticeId;

	public UILabel uiLabel_subTitle;

	public UI2DSprite uiSprite_timeToggle;

	public UILabel uiLable_context;

	public UILabel uiLabel_ending;

	public UIInput uiInput_subTitle;

	public UIInput uiInput_context;

	public UIInput uiInput_ending;

	private ProtoData_NoticeData _data;

	private ProtoData_NoticeData _copy;

	public void Init()
	{
		_data = null;
		_copy = new ProtoData_NoticeData();
		UIEventListener.Get(uiInput_subTitle.gameObject).onSelect = Process_SubTitle_Select;
		UIEventListener.Get(uiInput_context.gameObject).onSelect = Process_Context_Select;
		UIEventListener.Get(uiInput_ending.gameObject).onSelect = Process_Ending_Select;
	}

	public void CB_ToggleShowTime()
	{
		if (_copy != null)
		{
			_copy.open_time = ((_copy.open_time != 1) ? ((byte)1) : ((byte)0));
			GLMisc.SetActive(uiSprite_timeToggle.gameObject, _copy.open_time == 1);
		}
	}

	public void CB_Submit()
	{
		if (_data == null)
		{
			return;
		}
		_data.noticeId = _copy.noticeId;
		_data.ID = _copy.ID;
		_data.timestamp = _copy.timestamp;
		_data.open_time = _copy.open_time;
		_data.type = _copy.type;
		_data.classify = _copy.classify;
		_data.title = _copy.title;
		_data.subtitle = _copy.subtitle;
		_data.brief = _copy.brief;
		_data.banner = _copy.banner;
		if (_data.items == null || _data.items.Length < 2)
		{
			_data.items = new ProtoData_NoticeItemData[2];
		}
		for (int i = 0; i < _data.items.Length; i++)
		{
			if (_data.items[i] == null)
			{
				_data.items[i] = new ProtoData_NoticeItemData();
			}
			if (_copy != null && i < _copy.items.Length)
			{
				_data.items[i].item_tag = _copy.items[i].item_tag;
				_data.items[i].banner = _copy.items[i].banner;
				_data.items[i].context = _copy.items[i].context;
				_data.items[i].endings = _copy.items[i].endings;
			}
			else
			{
				_data.items[i].item_tag = 0;
				_data.items[i].banner = string.Empty;
				_data.items[i].context = string.Empty;
				_data.items[i].endings = string.Empty;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_Submit>()?.Invoke(_data.noticeId);
	}

	public void CB_Back()
	{
		Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_BackCommon>()?.Invoke();
	}

	public void RefreshData(ProtoData_NoticeData data)
	{
		if (data != null)
		{
			_data = data;
			CopyNoticeData();
			uiLabel_noticeId.text = _copy.noticeId.ToString();
			uiLabel_subTitle.text = _copy.subtitle;
			uiInput_subTitle.value = _copy.subtitle;
			uiInput_subTitle.defaultText = _copy.subtitle;
			GLMisc.SetActive(uiSprite_timeToggle.gameObject, _copy.open_time == 1);
			if (_copy.items.Length >= 1)
			{
				uiLable_context.text = _copy.items[0].context;
				uiInput_context.value = _copy.items[0].context;
				uiInput_context.defaultText = _copy.items[0].context;
			}
			else
			{
				uiLable_context.text = string.Empty;
				uiInput_context.value = string.Empty;
				uiInput_context.defaultText = string.Empty;
			}
			if (_copy.items.Length >= 2)
			{
				uiLabel_ending.text = _copy.items[1].context;
				uiInput_ending.value = _copy.items[1].context;
				uiInput_ending.defaultText = _copy.items[1].context;
			}
			else
			{
				uiLabel_ending.text = string.Empty;
				uiInput_ending.value = string.Empty;
				uiInput_ending.defaultText = string.Empty;
			}
		}
	}

	private void CopyNoticeData()
	{
		if (_data == null)
		{
			return;
		}
		_copy.noticeId = _data.noticeId;
		_copy.ID = _data.ID;
		_copy.timestamp = _data.timestamp;
		_copy.open_time = _data.open_time;
		_copy.type = _data.type;
		_copy.classify = _data.classify;
		_copy.title = _data.title;
		_copy.subtitle = _data.subtitle;
		_copy.brief = _data.brief;
		_copy.banner = _data.banner;
		if (_copy.items == null)
		{
			_copy.items = new ProtoData_NoticeItemData[2];
		}
		for (int i = 0; i < _copy.items.Length; i++)
		{
			_copy.items[i] = new ProtoData_NoticeItemData();
			if (_data.items != null && i < _data.items.Length)
			{
				_copy.items[i].item_tag = _data.items[i].item_tag;
				_copy.items[i].banner = _data.items[i].banner;
				_copy.items[i].context = _data.items[i].context;
				_copy.items[i].endings = _data.items[i].endings;
			}
			else
			{
				_copy.items[i].item_tag = 0;
				_copy.items[i].banner = string.Empty;
				_copy.items[i].context = string.Empty;
				_copy.items[i].endings = string.Empty;
			}
		}
	}

	private void Process_SubTitle_Select(GameObject obj, bool status)
	{
		if (!status && _copy != null)
		{
			_copy.subtitle = uiInput_subTitle.value;
		}
	}

	private void Process_Context_Select(GameObject obj, bool status)
	{
		if (!status && _copy != null)
		{
			if (_copy.items == null)
			{
				_copy.items = new ProtoData_NoticeItemData[2];
			}
			if (_copy.items[0] == null)
			{
				_copy.items[0] = new ProtoData_NoticeItemData();
			}
			_copy.items[0].context = uiInput_context.value;
		}
	}

	private void Process_Ending_Select(GameObject obj, bool status)
	{
		if (!status && _copy != null)
		{
			if (_copy.items == null)
			{
				_copy.items = new ProtoData_NoticeItemData[2];
			}
			if (_copy.items[1] == null)
			{
				_copy.items[1] = new ProtoData_NoticeItemData();
			}
			_copy.items[1].context = uiInput_ending.value;
		}
	}
}
