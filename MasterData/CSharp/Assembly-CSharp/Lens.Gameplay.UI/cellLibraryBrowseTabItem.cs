using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class cellLibraryBrowseTabItem : UIModule
{
	protected const string TFM_LEFT_IMG = "tfmLeftImg";

	protected const string TFM_IMG = "tfmImg";

	protected const string TFM_LINE = "tfmLine";

	protected const string TFM_LOCK = "tfmLock";

	protected const string TFM_CLICK_BTN = "tfmClickBtn";

	protected const string ON_CLICK_CLOSE = "onClickClose";

	protected const string SCALE_NUM = "scaleNum";

	protected const string TFMBG = "tfmbg";

	protected const string IMG_TXT = "imgTxt";

	protected GameObjectBinderWrapBool m_tfmLeftImg;

	protected GameObjectBinderWrapBool m_tfmImg;

	protected GameObjectBinderWrapBool m_tfmLine;

	protected GameObjectBinderWrapBool m_tfmLock;

	protected GameObjectBinderWrapBool m_tfmClickBtn;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected RectTransformBinderWrapVector3 m_scaleNum;

	protected GameObjectBinderWrapBool m_tfmbg;

	protected LImageBinderWrap<string> m_imgTxt;

	protected const string IMG_NUM = "imgNum";

	protected const string IMG_LOCK = "imgLock";

	protected LImage m_imgNum;

	protected LImage m_imgLock;

	private static readonly Color s_colorBlack = new Color(0f, 0f, 0f);

	private static readonly Color s_colorWhite = ParseHtmlColor("#FDFDFD");

	private int m_id;

	private int m_index;

	private Action<cellLibraryBrowseTabItem> m_callback;

	public int Id => m_id;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgNum = bind.GetComponent<LImage>("imgNum");
		m_imgLock = bind.GetComponent<LImage>("imgLock");
		m_tfmLeftImg = new GameObjectBinderWrapBool("tfmLeftImg", bind);
		m_tfmImg = new GameObjectBinderWrapBool("tfmImg", bind);
		m_tfmLine = new GameObjectBinderWrapBool("tfmLine", bind);
		m_tfmLock = new GameObjectBinderWrapBool("tfmLock", bind);
		m_tfmClickBtn = new GameObjectBinderWrapBool("tfmClickBtn", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClickClose", bind);
		m_scaleNum = new RectTransformBinderWrapVector3("scaleNum", bind);
		m_tfmbg = new GameObjectBinderWrapBool("tfmbg", bind);
		m_imgTxt = new LImageBinderWrap<string>("imgTxt", bind);
	}

	public override void Created()
	{
		bind.SetAction("onClickClose", OnClickClose);
	}

	public void SetData(int id, int index, Action<cellLibraryBrowseTabItem> callback)
	{
		m_id = id;
		m_index = index;
		m_callback = callback;
		RefreshView();
	}

	private void OnClickClose()
	{
		if (m_index % 2 != 0)
		{
			m_callback?.Invoke(this);
		}
	}

	private void RefreshView()
	{
		bool flag = m_index % 2 != 0;
		bind.SetBool("tfmLeftImg", flag);
		bind.SetBool("tfmLine", !flag);
		bind.SetBool("tfmClickBtn", flag);
		if (!flag)
		{
			bind.SetBool("tfmbg", val: false);
		}
		bool flag2 = LibraryBookStore.GetStore().IsLibraryBookCollect(m_id);
		TDLibraryReadings data = TDBaseTable<TDLibraryReadingsTable, TDLibraryReadings, int>.GetData(m_id);
		bind.SetBool("tfmLock", !flag2 & flag);
		bind.SetBool("tfmImg", flag & flag2);
		if (data != null)
		{
			string[] chapterIcon = data.chapterIcon;
			if (chapterIcon != null && chapterIcon.Length != 0)
			{
				bind.SetString("imgTxt", chapterIcon[0]);
			}
		}
	}

	public void SetSelected(bool isSelected)
	{
		Color color = (isSelected ? s_colorWhite : s_colorBlack);
		Vector3 val = (isSelected ? Vector3.one : new Vector3(0.7f, 0.7f, 0.7f));
		if (m_imgNum != null)
		{
			m_imgNum.color = color;
		}
		if (m_imgLock != null)
		{
			m_imgLock.color = color;
		}
		bind.SetVector3("scaleNum", val);
		bind.SetBool("tfmbg", isSelected);
	}

	private static Color ParseHtmlColor(string html)
	{
		ColorUtility.TryParseHtmlString(html, out var color);
		return color;
	}
}
