#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class BaseSkillView : AUIItemView
{
	[SerializeField]
	private Image img_skillIcon;

	[SerializeField]
	private Image img_SelectBg;

	[SerializeField]
	private GameObject img_levelBg;

	[SerializeField]
	private UITextMeshPro txt_num;

	[SerializeField]
	private Image img_BgFrame;

	[SerializeField]
	private GameObject go_Locked;

	[SerializeField]
	private Image img_normalBg;

	[SerializeField]
	private Image img_bigBg;

	[SerializeField]
	private GameObject img_Selected;

	private UIButton btn;

	private SkillItemInfo m_itemInfo;

	protected override void OnInit()
	{
	}

	protected override void OnClear()
	{
		btn?.onClick.RemoveListener(OnClick);
		Signals.Get<CloseAttributeDetailsCommonPanelController>().RemoveListener(AttrDetailsPanelClosed);
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	private void OnClick()
	{
		UIUtils.SetActive(img_Selected, flag: true);
		DefaultCallback();
	}

	private void DefaultCallback()
	{
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("RoleSkillDetailsFloatingPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleSkillDetailsFloatingPanelController");
		}
		Signals.Get<SkillDescInfoSignal>().Dispatch(m_itemInfo);
	}

	public virtual void ShowItemView(SkillItemInfo skillItemInfo, bool bHave, bool bHistory, bool bLock, bool isBig)
	{
		btn = GetComponent<UIButton>();
		btn?.onClick.RemoveAllListeners();
		Signals.Get<CloseAttributeDetailsCommonPanelController>().RemoveListener(AttrDetailsPanelClosed);
		if (skillItemInfo.skillItemBase != null)
		{
			SetSkillLevel(skillItemInfo, bHave, bHistory, bLock);
			SetSkillIcon(skillItemInfo.skillItemBase.Icon);
			if (!bLock)
			{
				btn?.onClick.AddListener(OnClick);
				m_itemInfo = skillItemInfo;
				Signals.Get<CloseAttributeDetailsCommonPanelController>().AddListener(AttrDetailsPanelClosed);
			}
			UIUtils.SetActive(img_BgFrame.gameObject, isBig);
			UIUtils.SetActive(img_bigBg.gameObject, bHave & isBig);
			UIUtils.SetActive(img_normalBg.gameObject, bHave && !isBig);
			UIUtils.SetActive(img_Selected, flag: false);
		}
	}

	public void ShowItemIcon(SkillItemInfo skillItemInfo, bool bHave)
	{
		if (skillItemInfo.skillItemBase != null)
		{
			go_Locked.SetActive(value: false);
			img_levelBg.SetActive(value: false);
			SetSkillIcon(skillItemInfo.skillItemBase.Icon);
			bool flag = skillItemInfo.skillItemBase.Type == 1;
			UIUtils.SetActive(img_BgFrame.gameObject, flag);
			UIUtils.SetActive(img_bigBg.gameObject, flag: false);
			UIUtils.SetActive(img_normalBg.gameObject, flag: false);
			UIUtils.SetActive(img_Selected, flag: false);
		}
	}

	private void AttrDetailsPanelClosed(bool closed)
	{
		UIUtils.SetActive(img_Selected, flag: false);
	}

	private void SetSkillIcon(int iconIndex)
	{
		string text = PbConfigManager.GetTables()?.TBIcon?.Get(iconIndex)?.SpritePath;
		if (!string.IsNullOrEmpty(text))
		{
			img_skillIcon.sprite = AssetFacadeAdapter.LoadSprite(text);
		}
		else
		{
			Log.Error($"[SkillBaseItem] Load Skill Icon Error!!! Check Icon {iconIndex} SpritePath");
		}
	}

	protected void SetSkillLevel(SkillItemInfo skillItemInfo, bool bHave, bool bHistory, bool bLock)
	{
		go_Locked.SetActive(!bHave);
		switch (skillItemInfo.skillItemBase.Type)
		{
		case 1:
			UIUtils.SetActive(img_levelBg.gameObject, bHave);
			if (!bLock && bHave)
			{
				UITextMeshPro uITextMeshPro = txt_num;
				int level = skillItemInfo.skillItemBase.Level;
				uITextMeshPro.text = level.ToString();
			}
			break;
		case 2:
			UIUtils.SetActive(img_levelBg.gameObject, flag: false);
			break;
		}
	}

	public void ChangeFrameColor(string color)
	{
		img_BgFrame.gameObject.SetActive(value: true);
		Color color2 = UIUtils.StringToColor(color);
		color2.a = 0.5f;
		img_BgFrame.color = color2;
	}
}
