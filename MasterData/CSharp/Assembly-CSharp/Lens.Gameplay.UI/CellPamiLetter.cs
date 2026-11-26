using System;
using System.Globalization;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellPamiLetter : UIModule
{
	private const string ON_CLICK = "on_click";

	private const string TOGGLE_SELECT = "toggle_Select";

	private const string TXT_LETTER1 = "txt_letter1";

	private const string TXT_LETTER2 = "txt_letter2";

	private const string TXT_DATE1 = "txt_date1";

	private const string TXT_DATE2 = "txt_date2";

	private const string TXT_DAY1 = "txt_day1";

	private const string TXT_DAY2 = "txt_day2";

	private const string RED_DOT = "rect_redDot";

	private const string ANIM_CHOOSE = "anim_choose";

	protected ActionBinderWrap p_onClick;

	protected BinderWrap<bool> p_toggleSelect;

	protected BinderWrap2<string> p_textLetter;

	protected BinderWrap2<string> p_textDate;

	protected BinderWrap2<string> p_textDay;

	protected BinderWrap<bool> p_redDot;

	protected Animation p_animChoose;

	private const int KIBO_GROUP_ID = 201;

	protected int p_guid;

	private int m_isSelected = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		p_onClick = new ActionBinderWrap("on_click", bind);
		p_toggleSelect = new BinderWrap<bool>("toggle_Select", bind);
		p_textLetter = new BinderWrap<string>("txt_letter1", bind).AddBind("txt_letter2", bind);
		p_textDate = new BinderWrap<string>("txt_date1", bind).AddBind("txt_date2", bind);
		p_textDay = new BinderWrap<string>("txt_day1", bind).AddBind("txt_day2", bind);
		p_redDot = new BinderWrap<bool>("rect_redDot", bind);
		p_animChoose = bind.GetComponent<Animation>("anim_choose");
	}

	public override void Created()
	{
		p_onClick += new UnityAction(OnClick);
	}

	public override void Destroy()
	{
		p_onClick -= new UnityAction(OnClick);
		base.Destroy();
	}

	public void Refresh(PamiLetter letter, bool isSelected = false)
	{
		p_guid = letter.guid;
		int letterId = letter.letterId;
		int num = (isSelected ? 1 : 0);
		if (m_isSelected != num)
		{
			p_toggleSelect.value = isSelected;
			if (isSelected)
			{
				p_animChoose?.Play("anim_PamiMail_cellLetter_select");
			}
			m_isSelected = num;
		}
		p_redDot.value = letter.redDot;
		TDPamiLetterList data = TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetData(letterId);
		if (data.groupId == 201)
		{
			LTextMeshProUGUI obj = p_textLetter.bindData1.obj as LTextMeshProUGUI;
			LTextMeshProUGUI lTextMeshProUGUI = p_textLetter.bindData2.obj as LTextMeshProUGUI;
			obj?.SetLangString(data.title);
			lTextMeshProUGUI?.SetLangString(data.title);
		}
		else
		{
			p_textLetter.value = data.title.value;
		}
		DateTimeOffset dateTimeOffset = TimeUtility.TimestampToLocalDateTime(letter.timestamp);
		string value = dateTimeOffset.ToString("MM/dd");
		p_textDate.value = value;
		string value2 = dateTimeOffset.ToString("ddd", CultureInfo.InvariantCulture);
		p_textDay.value = value2;
	}

	private void OnClick()
	{
		if (parent is PagePamiMailView pagePamiMailView && pagePamiMailView.selectedGuid != p_guid)
		{
			pagePamiMailView.SelectLetter(p_guid, isRefresh: true, isChange: true);
		}
	}
}
