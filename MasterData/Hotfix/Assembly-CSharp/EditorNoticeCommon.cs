using System.Collections.Generic;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class EditorNoticeCommon : MonoBehaviour
{
	public UILabel uiLabel_title;

	public GameObject uiObj_switch;

	public UICtrl_NoticePreviewList uiCtrl_previewList;

	public GameObject uiObj_activityActive;

	public GameObject uiObj_activityInactive;

	public GameObject uiObj_systemActive;

	public GameObject uiObj_systemInactive;

	private List<ProtoData_NoticeData> _listData;

	private NoticeClassify _classify = NoticeClassify.Activity;

	public NoticeClassify Classify => _classify;

	public void Init()
	{
		_classify = NoticeClassify.Activity;
	}

	public void CB_SwitchActivity()
	{
		_classify = NoticeClassify.Activity;
		RefreshSwitchClassify();
		RefreshNoticeList();
	}

	public void CB_SwitchSystem()
	{
		_classify = NoticeClassify.System;
		RefreshSwitchClassify();
		RefreshNoticeList();
	}

	public void RefreshData(List<ProtoData_NoticeData> listData, bool maintain)
	{
		_listData = listData;
		uiLabel_title.text = (maintain ? "维护公告" : "通用公告");
		GLMisc.SetActive(uiObj_switch, !maintain);
		_classify = ((!maintain) ? NoticeClassify.Activity : NoticeClassify.Maintain);
		RefreshSwitchClassify();
		RefreshNoticeList();
	}

	public void ReposNoticeList()
	{
		uiCtrl_previewList.Reposition();
	}

	public void AddNotice(ProtoData_NoticeData data)
	{
		uiCtrl_previewList.AddNoitce(data);
	}

	public void RemoveNotice(int id)
	{
		uiCtrl_previewList.RemoveNoitce(id);
	}

	public void RefreshNoticeList()
	{
		uiCtrl_previewList.RefreshData(_listData, _classify);
	}

	private void RefreshSwitchClassify()
	{
		GLMisc.SetActive(uiObj_activityActive, _classify == NoticeClassify.Activity);
		GLMisc.SetActive(uiObj_activityInactive, _classify != NoticeClassify.Activity);
		GLMisc.SetActive(uiObj_systemActive, _classify == NoticeClassify.System);
		GLMisc.SetActive(uiObj_systemInactive, _classify != NoticeClassify.System);
	}
}
