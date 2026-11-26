using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Modules.AzurSystem;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.UI;

namespace Azur.Gameplay.UI;

public class ModuleAnnouncementPoster : UIModule, IAnnouncementModule
{
	private const string GO_POSTER = "go_poster";

	private GameObjectBinderWrapBool m_goPoster;

	private const string ANNOUNCEMENT_CONTENT = "announcementContent";

	private const string BUTTONRECT = "Button_Rect";

	private const string BUTTON = "Button";

	private RectTransform m_button;

	private RectTransform m_announcementContentRect;

	private Button m_buttonComp;

	private Action onClickBtn;

	private string jumpValue;

	private bool isUrl;

	private CellAnnouncementContent m_announcementContent;

	private int m_announceId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goPoster = new GameObjectBinderWrapBool("go_poster", bind);
		m_announcementContentRect = bind.GetComponent<RectTransform>("announcementContent");
		m_button = bind.GetComponent<RectTransform>("Button_Rect");
		m_buttonComp = bind.GetComponent<Button>("Button");
		if (m_buttonComp != null)
		{
			m_buttonComp.onClick.AddListener(OnClickBtn);
		}
	}

	public override void Created()
	{
		m_goPoster.Value = true;
		m_announcementContent = AddModule<CellAnnouncementContent, GameObject>(this, m_announcementContentRect.gameObject);
	}

	public void InitData(AnnouncementDataBase data)
	{
		m_announceId = data?.GetId() ?? 0;
		string announcementUrl = data?.GetContent() ?? string.Empty;
		string text = data?.GetJumpId() ?? string.Empty;
		string[] array = ((!string.IsNullOrEmpty(text.ToString())) ? text.ToString().Split(',') : new string[0]);
		jumpValue = ((array.Length != 0) ? array[0] : "0");
		isUrl = !string.IsNullOrEmpty(jumpValue) && jumpValue.Length > 5;
		if (!isUrl && !int.TryParse(jumpValue, out var _))
		{
			jumpValue = "0";
		}
		float x = ((array.Length > 1 && float.TryParse(array[1], out var result2)) ? result2 : 0f);
		float y = ((array.Length > 2 && float.TryParse(array[2], out var result3)) ? result3 : 0f);
		if (m_announcementContent != null)
		{
			m_announcementContent.announcementUrl = announcementUrl;
			m_announcementContent.Refresh();
		}
		onClickBtn = () =>
		{
			if (!string.IsNullOrEmpty(jumpValue))
			{
				int result4;
				if (isUrl)
				{
					UIUtil.OpenCommonWebView(jumpValue);
				}
				else if (int.TryParse(jumpValue, out result4) && result4 > 0)
				{
					TDCommonJump data2 = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(result4);
					if (!string.IsNullOrEmpty(data2.page))
					{
						AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EMainPage2, VarList.Get() < data2.page < 3 < m_announceId.ToString() < string.Empty);
					}
					LuaShitManager.SystemBreakManager.DoAction("jumpTo", result4);
				}
			}
		};
		if (m_button != null)
		{
			m_button.anchoredPosition = new Vector2(x, y);
		}
	}

	private void OnClickBtn()
	{
		if (m_announceId > 0)
		{
			if (isUrl)
			{
				Singleton<AnnouncementManager>.Instance.RedirectStaticPoint(m_announceId, AnnouncementManager.StaticPointNewsType.ExternalLinkJump, "", jumpValue);
			}
			else
			{
				Singleton<AnnouncementManager>.Instance.RedirectStaticPoint(m_announceId, AnnouncementManager.StaticPointNewsType.Jump);
			}
		}
		onClickBtn?.Invoke();
	}
}
