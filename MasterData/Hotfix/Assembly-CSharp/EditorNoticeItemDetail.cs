using Framework.Helper;
using Framework.Signal;
using GameLogic;
using HttpProto;
using UnityEngine;

public class EditorNoticeItemDetail : MonoBehaviour
{
	public UILabel uiLabel_sort;

	public UILabel uiLabel_banner;

	public UILabel uiLable_context;

	public UILabel uiLable_endings;

	public UIInput uiInput_banner;

	public UIInput uiInput_context;

	public UIInput uiInput_endings;

	private ProtoData_NoticeItemData _item;

	private int _sort;

	public void Init()
	{
		_item = null;
		_sort = 0;
		UIEventListener.Get(uiInput_banner.gameObject).onSelect = Process_Banner_Select;
		UIEventListener.Get(uiInput_context.gameObject).onSelect = Process_Context_Select;
		UIEventListener.Get(uiInput_endings.gameObject).onSelect = Process_Ending_Select;
	}

	public void CB_Back()
	{
		Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_BackDetail>()?.Invoke();
	}

	public void RefreshData(int sort, ProtoData_NoticeItemData item)
	{
		if (item != null)
		{
			_item = item;
			_sort = sort;
			uiLabel_sort.text = (_sort + 1).ToString();
			uiLabel_banner.text = _item.banner;
			uiLable_context.text = _item.context;
			uiLable_endings.text = _item.endings;
			uiInput_banner.value = _item.banner;
			uiInput_context.value = _item.context;
			uiInput_endings.value = _item.endings;
			uiInput_banner.defaultText = _item.banner;
			uiInput_context.defaultText = _item.context;
			uiInput_endings.defaultText = _item.endings;
		}
	}

	private void Process_Banner_Select(GameObject obj, bool status)
	{
		if (!status && _item != null)
		{
			_item.banner = uiInput_banner.value;
			Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_RefreshItem>()?.Invoke(_sort);
			Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_SetNoticeItemDirty>()?.Invoke(NoticeEditUnit.Banner, _sort);
		}
	}

	private void Process_Context_Select(GameObject obj, bool status)
	{
		if (!status && _item != null)
		{
			_item.context = uiInput_context.value;
			Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_RefreshItem>()?.Invoke(_sort);
			Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_SetNoticeItemDirty>()?.Invoke(NoticeEditUnit.Context, _sort);
		}
	}

	private void Process_Ending_Select(GameObject obj, bool status)
	{
		if (!status && _item != null)
		{
			_item.endings = uiInput_endings.value;
			Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_RefreshItem>()?.Invoke(_sort);
			Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_SetNoticeItemDirty>()?.Invoke(NoticeEditUnit.Endings, _sort);
		}
	}
}
