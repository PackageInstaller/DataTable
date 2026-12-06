using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class NoticeSettingMainMgr : MonoBehaviour
{
	public static readonly string DEFAULT_CHANNEL_LIST = "";

	public static readonly string DEFAULT_PCHANNEL = "NA";

	public static readonly string DEFAULT_OS = "android";

	public GameObject uiObj_maintainActive;

	public GameObject uiObj_maintainInactive;

	public GameObject uiObj_commonActive;

	public GameObject uiObj_commonInactive;

	public EditorNoticeMaintain editor_maintain;

	public EditorNoticeCommon editor_common;

	public EditorNoticeDetail editor_detail;

	public EditorNoticeItemDetail editor_itemDetail;

	public UI_Notice ui_notice;

	public UI_NoticeDetail ui_detail;

	public UIInput uiInput_dir;

	public UILabel uiLabel_dir;

	public UIInput uiInput_serverId;

	public UILabel uiLabel_serverId;

	public UIInput uiInput_channel;

	public UILabel uiLabel_channel;

	public UIInput uiInput_pchannel;

	public UILabel uiLabel_pchannel;

	public UIInput uiInput_os;

	public UILabel uiLabel_os;

	private bool _maintain;

	private NoticeEditorManager _manager;

	private bool _requested;

	private string _dir;

	private int _serverId;

	private string _channelStr = string.Empty;

	private string _pchannel = string.Empty;

	private string _os = string.Empty;

	public static bool Valid { get; private set; }

	public string Dir => _dir;

	public int ServeId => _serverId;

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_NoticeEditor_EditSort>(CallBack_EditSort);
		Singleton<SignalManager>.Get().Subscribe<Signal_NoticeEditor_Delete>(CallBack_DeleteNotice);
		Singleton<SignalManager>.Get().Subscribe<Signal_NoticeEditor_EditDetail>(CallBack_EditNoticeDetail);
		Singleton<SignalManager>.Get().Subscribe<Signal_NoticeEditor_FlushData_Add>(CallBack_FlushData_AddNotice);
		Singleton<SignalManager>.Get().Subscribe<Signal_NoticeEditor_FlushData_Delete>(CallBack_FlushData_DeleteNotice);
		Singleton<SignalManager>.Get().Subscribe<Signal_NoticeEditor_Submit>(CallBack_SubmitNotice);
		Singleton<SignalManager>.Get().Subscribe<Signal_NoticeEditor_FlushData_SubmitSuccess>(CallBack_FlushData_SubmitSuccess);
		Singleton<SignalManager>.Get().Subscribe<Signal_NoticeEditor_BackCommon>(CallBack_FlushData_BackCommon);
		Singleton<SignalManager>.Get().Subscribe<Signal_NoticeEditor_SetItemSort>(CallBack_SetItemSort);
		Singleton<SignalManager>.Get().Subscribe<Signal_NoticeEditor_DeleteItem>(CallBack_DeleteItem);
		Singleton<SignalManager>.Get().Subscribe<Signal_NoticeEditor_EditItem>(CallBack_EditItem);
		Singleton<SignalManager>.Get().Subscribe<Signal_NoticeEditor_FlushData_RefreshItem>(CallBack_FlushData_RefreshItem);
		Singleton<SignalManager>.Get().Subscribe<Signal_NoticeEditor_BackDetail>(CallBack_FlushData_BackDetail);
		Singleton<SignalManager>.Get().Subscribe<Signal_NoticeEditor_CheckDetail>(CallBack_CheckDetail);
		_channelStr = DEFAULT_CHANNEL_LIST;
		_pchannel = DEFAULT_PCHANNEL;
		_os = DEFAULT_OS;
		ui_notice.InitEditor();
		ui_detail.InitEditor();
		_manager = Singleton<NoticeEditorManager>.Get();
		RefreshDirAndServerId();
		RefreshChannelList();
		RefreshPChannel();
		RefreshOS();
		editor_maintain.Init();
		editor_common.Init();
		editor_detail.Init();
		editor_itemDetail.Init();
		_manager.RequestData();
		RefreshSwitchButton();
		RefreshPage();
		UIEventListener.Get(uiInput_channel.gameObject).onSelect = Process_Channel_Select;
		UIEventListener.Get(uiInput_pchannel.gameObject).onSelect = Process_PChannel_Select;
		UIEventListener.Get(uiInput_os.gameObject).onSelect = Process_OS_Select;
		UIEventListener.Get(uiInput_dir.gameObject).onSelect = Process_Dir_Select;
		UIEventListener.Get(uiInput_serverId.gameObject).onSelect = Process_ServerId_Select;
		Valid = true;
	}

	private void LateUpdate()
	{
		if (!_requested)
		{
			return;
		}
		List<ProtoData_NoticeData> list = null;
		if (_manager != null && !_manager.NetWait)
		{
			if (_maintain)
			{
				list = _manager.GetMaintainData();
				editor_common.RefreshData(list, _maintain);
				GLMisc.SetActive(ui_detail, in_enable: true);
			}
			else
			{
				list = _manager.GetCommonData();
				editor_common.RefreshData(list, _maintain);
				ui_notice.RequestEditorData();
			}
			_requested = false;
		}
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_NoticeEditor_EditSort>(CallBack_EditSort);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_NoticeEditor_Delete>(CallBack_DeleteNotice);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_NoticeEditor_EditDetail>(CallBack_EditNoticeDetail);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_NoticeEditor_FlushData_Add>(CallBack_FlushData_AddNotice);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_NoticeEditor_FlushData_Delete>(CallBack_FlushData_DeleteNotice);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_NoticeEditor_Submit>(CallBack_SubmitNotice);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_NoticeEditor_FlushData_SubmitSuccess>(CallBack_FlushData_SubmitSuccess);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_NoticeEditor_BackCommon>(CallBack_FlushData_BackCommon);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_NoticeEditor_SetItemSort>(CallBack_SetItemSort);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_NoticeEditor_DeleteItem>(CallBack_DeleteItem);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_NoticeEditor_EditItem>(CallBack_EditItem);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_NoticeEditor_FlushData_RefreshItem>(CallBack_FlushData_RefreshItem);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_NoticeEditor_BackDetail>(CallBack_FlushData_BackDetail);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_NoticeEditor_CheckDetail>(CallBack_CheckDetail);
		ui_notice.TermEditor();
		ui_detail.TermEditor();
		_manager.Dispose();
		_manager = null;
		Valid = false;
	}

	public void CB_SwitchMaintainMode()
	{
		if (!_maintain)
		{
			_maintain = true;
			RefreshSwitchButton();
			RefreshPage();
		}
	}

	public void CB_SwitchCommonMode()
	{
		if (_maintain)
		{
			_maintain = false;
			RefreshSwitchButton();
			RefreshPage();
		}
	}

	public void CB_AddNotice()
	{
		if (_maintain)
		{
			_manager?.AddNotice(NoticeClassify.Maintain, GetChannelList());
		}
		else
		{
			_manager?.AddNotice(editor_common.Classify, GetChannelList());
		}
	}

	public int GetFirstChannel()
	{
		int result = 0;
		if (!string.IsNullOrEmpty(_channelStr))
		{
			string[] array = _channelStr.Split('|');
			int num = 0;
			if (num < array.Length)
			{
				int.TryParse(array[num], out var result2);
				result = result2;
			}
		}
		return result;
	}

	public string GetPChannel()
	{
		return _pchannel;
	}

	public string GetOS()
	{
		return _os;
	}

	private void RefreshPage()
	{
		GLMisc.SetActive(editor_common, in_enable: true);
		GLMisc.SetActive(editor_maintain, in_enable: false);
		GLMisc.SetActive(editor_detail, in_enable: false);
		GLMisc.SetActive(editor_itemDetail, in_enable: false);
		_requested = true;
	}

	private void RefreshSwitchButton()
	{
		GLMisc.SetActive(uiObj_maintainActive, _maintain);
		GLMisc.SetActive(uiObj_maintainInactive, !_maintain);
		GLMisc.SetActive(uiObj_commonActive, !_maintain);
		GLMisc.SetActive(uiObj_commonInactive, _maintain);
	}

	private void CallBack_ReposCommonList()
	{
		editor_common.ReposNoticeList();
	}

	private void CallBack_EditSort(byte ori, byte aft)
	{
		if (_manager.SetNoticeSort(ori, aft))
		{
			editor_common.ReposNoticeList();
		}
	}

	private void CallBack_DeleteNotice(int id)
	{
		_manager.DeleteNotice(id, GetChannelList());
	}

	private void CallBack_FlushData_DeleteNotice(int id)
	{
		editor_common.RemoveNotice(id);
	}

	private void CallBack_EditNoticeDetail(int id)
	{
		if (_maintain)
		{
			ProtoData_NoticeData maintainNoticeDetail = _manager.GetMaintainNoticeDetail(id);
			if (maintainNoticeDetail != null)
			{
				GLMisc.SetActive(editor_maintain, in_enable: true);
				GLMisc.SetActive(editor_common, in_enable: false);
				GLMisc.SetActive(editor_detail, in_enable: false);
				GLMisc.SetActive(editor_itemDetail, in_enable: false);
				editor_maintain.RefreshData(maintainNoticeDetail);
			}
		}
		else
		{
			ProtoData_NoticeData commonNoticeDetail = _manager.GetCommonNoticeDetail(id);
			if (commonNoticeDetail != null)
			{
				GLMisc.SetActive(editor_maintain, in_enable: false);
				GLMisc.SetActive(editor_common, in_enable: false);
				GLMisc.SetActive(editor_detail, in_enable: true);
				GLMisc.SetActive(editor_itemDetail, in_enable: false);
				editor_detail.RefreshData(commonNoticeDetail);
			}
		}
	}

	private void CallBack_FlushData_AddNotice(ProtoData_NoticeData notice)
	{
		editor_common.AddNotice(notice);
	}

	private void CallBack_SubmitNotice(int noticeId)
	{
		_manager.UpdateNotice(noticeId, GetChannelList());
	}

	private void CallBack_FlushData_SubmitSuccess()
	{
		editor_common.RefreshNoticeList();
	}

	private void CallBack_FlushData_BackCommon()
	{
		GLMisc.SetActive(editor_maintain, in_enable: false);
		GLMisc.SetActive(editor_common, in_enable: true);
		GLMisc.SetActive(editor_detail, in_enable: false);
		GLMisc.SetActive(editor_itemDetail, in_enable: false);
	}

	private void CallBack_SetItemSort(int sort, int offset)
	{
		editor_detail.SetItemSort(sort, offset);
	}

	private void CallBack_DeleteItem(int sort)
	{
		editor_detail.DeleteItem(sort);
	}

	private void CallBack_EditItem(int sort, ProtoData_NoticeItemData item)
	{
		if (item != null)
		{
			GLMisc.SetActive(editor_maintain, in_enable: false);
			GLMisc.SetActive(editor_common, in_enable: false);
			GLMisc.SetActive(editor_detail, in_enable: false);
			GLMisc.SetActive(editor_itemDetail, in_enable: true);
			editor_itemDetail.RefreshData(sort, item);
		}
	}

	private void CallBack_FlushData_RefreshItem(int sort)
	{
		editor_detail.RefreshItem(sort);
	}

	private void CallBack_FlushData_BackDetail()
	{
		GLMisc.SetActive(editor_maintain, in_enable: false);
		GLMisc.SetActive(editor_common, in_enable: false);
		GLMisc.SetActive(editor_detail, in_enable: true);
		GLMisc.SetActive(editor_itemDetail, in_enable: false);
	}

	private void CallBack_CheckDetail(bool enabled)
	{
		if (enabled)
		{
			GLMisc.SetActive(ui_detail.gameObject, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(ui_detail.gameObject, in_enable: false);
		}
	}

	private void Process_Channel_Select(GameObject obj, bool status)
	{
		if (!status)
		{
			_channelStr = uiInput_channel.value;
			uiLabel_channel.text = uiInput_channel.value;
			_manager.RequestData();
			RefreshSwitchButton();
			RefreshPage();
		}
	}

	private void Process_PChannel_Select(GameObject obj, bool status)
	{
		if (!status)
		{
			_pchannel = uiInput_pchannel.value;
			uiLabel_pchannel.text = uiInput_pchannel.value;
			_manager.RequestData();
			RefreshSwitchButton();
			RefreshPage();
		}
	}

	private void Process_OS_Select(GameObject obj, bool status)
	{
		if (!status)
		{
			_os = uiInput_os.value;
			uiLabel_os.text = uiInput_os.value;
			_manager.RequestData();
			RefreshSwitchButton();
			RefreshPage();
		}
	}

	private void Process_Dir_Select(GameObject obj, bool status)
	{
		if (!status)
		{
			_dir = uiInput_dir.value;
			uiLabel_dir.text = uiInput_dir.value;
			_manager.RequestData();
			RefreshSwitchButton();
			RefreshPage();
		}
	}

	private void Process_ServerId_Select(GameObject obj, bool status)
	{
		if (!status)
		{
			_serverId = Convert.ToInt32(uiInput_serverId.value);
			uiLabel_serverId.text = uiInput_serverId.value;
			_manager.RequestData();
			RefreshSwitchButton();
			RefreshPage();
		}
	}

	private void RefreshDirAndServerId()
	{
		if (MonoSingleton<VGMain>.Valid())
		{
			_dir = MonoSingleton<VGMain>.Get().IpFromDir;
			_serverId = ((MonoSingleton<VGMain>.Get().LocalSI != null) ? MonoSingleton<VGMain>.Get().LocalSI.server_id : 0);
		}
		if (_serverId == 0)
		{
			_serverId = 1;
		}
		uiInput_dir.value = _dir;
		uiLabel_dir.text = uiInput_dir.value;
		uiInput_serverId.value = _serverId.ToString();
		uiLabel_serverId.text = uiInput_serverId.value;
	}

	private void RefreshChannelList()
	{
		uiInput_channel.value = _channelStr;
		uiLabel_channel.text = uiInput_channel.value;
	}

	private void RefreshPChannel()
	{
		uiInput_pchannel.value = _pchannel;
		uiLabel_pchannel.text = uiInput_pchannel.value;
	}

	private void RefreshOS()
	{
		uiInput_os.value = _os;
		uiLabel_os.text = uiInput_os.value;
	}

	private List<int> GetChannelList()
	{
		List<int> list = new List<int>();
		if (!string.IsNullOrEmpty(_channelStr))
		{
			string[] array = _channelStr.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				int.TryParse(array[i], out var result);
				list.Add(result);
			}
		}
		return list;
	}
}
