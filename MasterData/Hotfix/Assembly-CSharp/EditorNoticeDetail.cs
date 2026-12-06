using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class EditorNoticeDetail : MonoBehaviour
{
	private static readonly string[] NOTICE_TYPE_ARRAY = new string[4] { "活动", "系统", "公司", "声明" };

	public UILabel uiLabel_noticeId;

	public UILabel uiLabel_sort;

	public UILabel uiLabel_subTitle;

	public UI2DSprite uiSprite_timeToggle;

	public UILabel uiLabel_banner;

	public UILabel uiLabel_brief;

	public GameObject uiObj_popPull;

	public UILabel uiLabel_type;

	public UIInput uiInput_subTitle;

	public UIInput uiInput_brief;

	public UIInput uiInput_bannerPath;

	public UIInput uiInput_sort;

	public UICtrl_NoticeItemEditorList uiCtrl_listItem;

	private ProtoData_NoticeData _data;

	private ProtoData_NoticeData _copy;

	private List<ProtoData_NoticeItemData> _listItem = new List<ProtoData_NoticeItemData>(10);

	public void Init()
	{
		_data = null;
		_copy = new ProtoData_NoticeData();
		_listItem.Clear();
		GLMisc.SetActive(uiObj_popPull, in_enable: false);
		UIEventListener.Get(uiInput_subTitle.gameObject).onSelect = Process_Subtitle_Select;
		UIEventListener.Get(uiInput_brief.gameObject).onSelect = Process_Brief_Select;
		UIEventListener.Get(uiInput_bannerPath.gameObject).onSelect = Process_BannerPath_Select;
		UIEventListener.Get(uiInput_sort.gameObject).onSelect = Process_Sort_Select;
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
		if (_listItem != null)
		{
			_data.items = new ProtoData_NoticeItemData[_listItem.Count];
			for (int i = 0; i < _listItem.Count; i++)
			{
				_data.items[i] = new ProtoData_NoticeItemData();
				_data.items[i].item_tag = _listItem.get_Item(i).item_tag;
				_data.items[i].banner = _listItem.get_Item(i).banner;
				_data.items[i].context = _listItem.get_Item(i).context;
				_data.items[i].endings = _listItem.get_Item(i).endings;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_Submit>()?.Invoke(_data.noticeId);
	}

	public void CB_PullDownType()
	{
		GLMisc.SetActive(uiObj_popPull, in_enable: true);
	}

	public void CB_SelectType1()
	{
		if (_copy != null)
		{
			_copy.type = 0;
			uiLabel_type.text = NOTICE_TYPE_ARRAY[_copy.type];
			GLMisc.SetActive(uiObj_popPull, in_enable: false);
			Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_SetNoticeDirty>()?.Invoke(NoticeEditUnit.Type, _copy.noticeId);
		}
	}

	public void CB_SelectType2()
	{
		if (_copy != null)
		{
			_copy.type = 1;
			uiLabel_type.text = NOTICE_TYPE_ARRAY[_copy.type];
			GLMisc.SetActive(uiObj_popPull, in_enable: false);
			Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_SetNoticeDirty>()?.Invoke(NoticeEditUnit.Type, _copy.noticeId);
		}
	}

	public void CB_SelectType3()
	{
		if (_copy != null)
		{
			_copy.type = 2;
			uiLabel_type.text = NOTICE_TYPE_ARRAY[_copy.type];
			GLMisc.SetActive(uiObj_popPull, in_enable: false);
			Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_SetNoticeDirty>()?.Invoke(NoticeEditUnit.Type, _copy.noticeId);
		}
	}

	public void CB_SelectType4()
	{
		if (_copy != null)
		{
			_copy.type = 3;
			uiLabel_type.text = NOTICE_TYPE_ARRAY[_copy.type];
			GLMisc.SetActive(uiObj_popPull, in_enable: false);
			Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_SetNoticeDirty>()?.Invoke(NoticeEditUnit.Type, _copy.noticeId);
		}
	}

	public void CB_ToggleShowTime()
	{
		if (_copy != null)
		{
			_copy.open_time = ((_copy.open_time != 1) ? ((byte)1) : ((byte)0));
			GLMisc.SetActive(uiSprite_timeToggle.gameObject, _copy.open_time == 1);
			Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_SetNoticeDirty>()?.Invoke(NoticeEditUnit.Timestamp, _copy.noticeId);
		}
	}

	public void CB_Add()
	{
		ProtoData_NoticeItemData protoData_NoticeItemData = new ProtoData_NoticeItemData();
		protoData_NoticeItemData.item_tag = 0;
		protoData_NoticeItemData.banner = string.Empty;
		protoData_NoticeItemData.context = string.Empty;
		protoData_NoticeItemData.endings = string.Empty;
		_listItem.Add(protoData_NoticeItemData);
		uiCtrl_listItem.AddItem(protoData_NoticeItemData);
		Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_AddItem>()?.Invoke(protoData_NoticeItemData);
	}

	public void CB_Back()
	{
		Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_BackCommon>()?.Invoke();
		Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_CopyData>()?.Invoke(_data, null);
		Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_SetNoticeDirty>()?.Invoke(NoticeEditUnit.All, _copy.noticeId);
	}

	public void RefreshData(ProtoData_NoticeData data)
	{
		if (data != null)
		{
			_data = data;
			CopyNoticeData();
			uiLabel_noticeId.text = _copy.noticeId.ToString();
			uiLabel_subTitle.text = _copy.subtitle;
			uiLabel_brief.text = _copy.brief;
			GLMisc.SetActive(uiSprite_timeToggle.gameObject, _copy.open_time == 1);
			uiLabel_banner.text = _copy.banner;
			uiLabel_sort.text = _copy.ID.ToString();
			uiLabel_type.text = NOTICE_TYPE_ARRAY[_copy.type];
			uiInput_subTitle.value = _copy.subtitle;
			uiInput_brief.value = _copy.brief;
			uiInput_bannerPath.value = _copy.banner;
			uiInput_sort.value = _copy.ID.ToString();
			uiInput_subTitle.defaultText = _copy.subtitle;
			uiInput_brief.defaultText = _copy.brief;
			uiInput_bannerPath.defaultText = _copy.banner;
			uiInput_sort.defaultText = _copy.ID.ToString();
			uiCtrl_listItem.RefreshData(_listItem);
		}
	}

	public void SetItemSort(int sort, int offset)
	{
		int num = sort + offset;
		if (num < 0)
		{
			num = 0;
		}
		else if (num > _listItem.Count)
		{
			num = _listItem.Count - 1;
		}
		if (sort != num)
		{
			ProtoData_NoticeItemData value = _listItem.get_Item(sort);
			_listItem.set_Item(sort, _listItem.get_Item(num));
			_listItem.set_Item(num, value);
			uiCtrl_listItem.RefreshData(_listItem);
		}
	}

	public void DeleteItem(int sort)
	{
		if (sort >= 0 && sort < _listItem.Count)
		{
			_listItem.RemoveAt(sort);
			uiCtrl_listItem.RefreshData(_listItem);
		}
	}

	public void RefreshItem(int sort)
	{
		if (sort >= 0 && sort < _listItem.Count)
		{
			uiCtrl_listItem.RefreshData(sort, _listItem.get_Item(sort));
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
		_listItem.Clear();
		if (_data.items != null)
		{
			for (int i = 0; i < _data.items.Length; i++)
			{
				ProtoData_NoticeItemData protoData_NoticeItemData = new ProtoData_NoticeItemData();
				protoData_NoticeItemData.item_tag = _data.items[i].item_tag;
				protoData_NoticeItemData.banner = _data.items[i].banner;
				protoData_NoticeItemData.context = _data.items[i].context;
				protoData_NoticeItemData.endings = _data.items[i].endings;
				_listItem.Add(protoData_NoticeItemData);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_CopyData>()?.Invoke(_copy, _listItem);
	}

	private void Process_Subtitle_Select(GameObject obj, bool status)
	{
		if (!status && _copy != null)
		{
			_copy.subtitle = uiInput_subTitle.value;
			Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_SetNoticeDirty>()?.Invoke(NoticeEditUnit.Title, _copy.noticeId);
		}
	}

	private void Process_Brief_Select(GameObject obj, bool status)
	{
		if (!status && _copy != null)
		{
			_copy.brief = uiInput_brief.value;
			Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_SetNoticeDirty>()?.Invoke(NoticeEditUnit.Brief, _copy.noticeId);
		}
	}

	private void Process_BannerPath_Select(GameObject obj, bool status)
	{
		if (!status && _copy != null)
		{
			_copy.banner = uiInput_bannerPath.value;
			Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_SetNoticeDirty>()?.Invoke(NoticeEditUnit.Banner, _copy.noticeId);
		}
	}

	private void Process_Sort_Select(GameObject obj, bool status)
	{
		if (!status && _copy != null)
		{
			_copy.ID = Convert.ToByte(uiInput_sort.value);
			Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_SetNoticeDirty>()?.Invoke(NoticeEditUnit.Sort, _copy.noticeId);
		}
	}
}
