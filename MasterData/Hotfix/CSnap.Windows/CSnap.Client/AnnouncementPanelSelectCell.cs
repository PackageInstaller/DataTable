using System;
using System.Collections;
using CSnap.Gameplay;
using Model;

namespace CSnap.Client;

public class AnnouncementPanelSelectCell : AUISelectLoopCell
{
	private MonoTogSelTab monoData;

	private AnnouncementData data;

	private ModelAnnouncement modelData;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoTogSelTab>();
		}
		modelData = ModelFacade4Lobby.GetModel<ModelAnnouncement>();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (dataList != null && dataList.Count > index)
		{
			bool flag = false;
			if (_selectHandler != null)
			{
				flag = _selectHandler.CheckIsSelect(index);
			}
			data = (AnnouncementData)dataList.get_Item(index);
			UIUtils.SetActive(monoData.normalRoot.gameObject, !flag);
			UIUtils.SetActive(monoData.isOnRoot.gameObject, flag);
			UIUtils.SetActive(monoData.contentRedPot.gameObject, !modelData.IsRead(data));
			if (flag && monoData.contentRedPot.gameObject.activeSelf)
			{
				modelData.MarkAsRead(data);
				UIUtils.SetActive(monoData.contentRedPot.gameObject, flag: false);
			}
			monoData.txtTitle1.SetText(data.name);
			DateTime dateTime = Util.TimeStamp2DateTimeLocal(data.time);
			monoData.txtDateMonth1.SetText(GetMonthStr(dateTime.Month));
			monoData.txtDateDay1.SetText(IntToStringCache.ToStringCached(dateTime.Day));
			monoData.txtTitle2.SetText(data.name);
			monoData.txtDateMonth2.SetText(GetMonthStr(dateTime.Month));
			monoData.txtDateDay2.SetText(IntToStringCache.ToStringCached(dateTime.Day));
		}
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		if (isSelect && monoData.contentRedPot.gameObject.activeSelf)
		{
			modelData.MarkAsRead(data);
			UIUtils.SetActive(monoData.contentRedPot.gameObject, flag: false);
		}
		UIUtils.SetActive(monoData.normalRoot.gameObject, !isSelect);
		UIUtils.SetActive(monoData.isOnRoot.gameObject, isSelect);
	}

	private string GetMonthStr(int month)
	{
		return month + "/";
	}
}
