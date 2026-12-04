using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class InGameCommonBDTag : AUIItemView
{
	[SerializeField]
	private GameObject go_nml;

	[SerializeField]
	private GameObject go_none;

	[SerializeField]
	private Image img_highlight;

	[SerializeField]
	private Image img_bg;

	[SerializeField]
	private Image img_icon;

	[SerializeField]
	private UITextMeshPro txt_name;

	private UIButton btn_self;

	private UILayoutElement layoutEle;

	private SkillPassiveTag m_data;

	public int BDId
	{
		get
		{
			if (m_data != null)
			{
				return m_data.Id;
			}
			return 0;
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		btn_self = gameObject.GetComponent<UIButton>();
		layoutEle = gameObject.GetComponent<UILayoutElement>();
		if (btn_self != null)
		{
			btn_self.onClick.AddListener(OnClick);
		}
	}

	protected override void OnClear()
	{
		base.OnClear();
		if (btn_self != null)
		{
			btn_self.onClick.RemoveListener(OnClick);
		}
	}

	public void ShowItemView(int tagId, bool showSuit = false)
	{
		UIUtils.SetActive(go_nml, tagId != 0);
		UIUtils.SetActive(go_none, tagId == 0);
		if (tagId != 0)
		{
			if (m_data == null || m_data.Id != tagId)
			{
				SkillPassiveTag data = PbConfigManager.GetTables().TbSkillPassiveTag.Get(tagId);
				ShowItemView(data, showSuit);
			}
			else
			{
				SetHighlight(showSuit);
			}
			RefPreferrWidth(tagId == 0);
		}
	}

	public void ShowItemView(SkillPassiveTag data, bool showSuit = false)
	{
		if (data != null)
		{
			if (m_data == null || m_data.Id != data.Id)
			{
				m_data = data;
				DrawBase();
			}
			SetHighlight(showSuit);
		}
	}

	private void DrawBase()
	{
		if (img_bg != null)
		{
			UIUtils.SetColor(img_bg, m_data.Color);
		}
		UIUtils.SetImageAsync(m_data.Icon, img_icon);
		if (txt_name != null)
		{
			txt_name.SetText((ulong)m_data.Name);
		}
	}

	public void SetHighlight(bool showSuit)
	{
		if (img_highlight != null)
		{
			if (showSuit && m_data.IsSetTag > 0)
			{
				UIUtils.SetActive(img_highlight.gameObject, flag: true);
				UIUtils.SetColor(img_highlight, m_data.Color);
			}
			else
			{
				UIUtils.SetActive(img_highlight.gameObject, flag: false);
			}
		}
	}

	private void OnClick()
	{
		if (m_data != null)
		{
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ItemDetailsTipsPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemDetailsTipsPanelController", new ItemTipsParam(transform));
			}
			Signals.Get<ShowSimpleTipsSignal>().Dispatch((ulong)m_data.Name, (ulong)m_data.Desc);
		}
	}

	private void RefPreferrWidth(bool isEmpty)
	{
		if (layoutEle == null)
		{
			return;
		}
		RectTransform rectTransform = transform as RectTransform;
		if (rectTransform != null)
		{
			Vector2 sizeDelta = rectTransform.sizeDelta;
			float num = layoutEle.minWidth;
			if (!isEmpty)
			{
				num = txt_name.GetPreferredValues(layoutEle.maxWidth, float.PositiveInfinity).x + 38f;
				num = Mathf.Clamp(num, layoutEle.minWidth, layoutEle.maxWidth);
			}
			sizeDelta.x = num;
			layoutEle.usePreferredWidth = true;
			layoutEle.preferredWidth = num;
		}
	}
}
