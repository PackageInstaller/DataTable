using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using TMPro;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRealTimeCaptureCardInfo : UIModule
{
	protected const string TXT_RANK = "txtRank";

	protected const string TXT_NUM = "txtNum";

	protected const string IMG_CARD = "imgCard";

	protected const string ACTIVE_SELECTED = "activeSelected";

	protected const string NUM_TIP = "numTip";

	private TextMeshProUGUI m_txtRank;

	private TextMeshProUGUI m_txtNum;

	private LImage m_imgCard;

	private GameObject m_activeSelected;

	private Animator m_animator;

	private GameObject m_numTip;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtRank = bind.GetComponent<TextMeshProUGUI>("txtRank");
		m_txtNum = bind.GetComponent<TextMeshProUGUI>("txtNum");
		m_imgCard = bind.GetComponent<LImage>("imgCard");
		m_activeSelected = bind.Get<Transform>("activeSelected")?.gameObject;
		m_numTip = bind.Get<RectTransform>("numTip")?.gameObject;
		m_animator = gameObject.GetComponent<Animator>();
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RefreshNumTipActive();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnClose()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		base.OnClose();
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshNumTipActive();
	}

	private void RefreshNumTipActive()
	{
		if (m_numTip != null)
		{
			m_numTip.SetActive(AppConfigManager.IsPcPlatformForUI && !InputManager.IsEnableGamePad);
		}
	}

	public static string GetCardNum(int count)
	{
		if (count <= 999)
		{
			return count.ToString();
		}
		return "999+";
	}

	public void SetData(int itemId, int count, int index, bool isSelected)
	{
		if (m_txtRank != null)
		{
			m_txtRank.text = (index + 1).ToString();
		}
		if (m_txtNum != null)
		{
			m_txtNum.text = GetCardNum(count);
		}
		RefreshIcon(itemId);
		SetStatus((count <= 0) ? 1 : 0);
		SetSelect(isSelected);
	}

	public void RefreshSelected(bool isSelected)
	{
		if (m_activeSelected != null)
		{
			m_activeSelected.SetActive(isSelected);
		}
		SetSelect(isSelected);
	}

	public void SetShow(bool show)
	{
		if (m_animator != null && m_animator.gameObject.activeInHierarchy)
		{
			m_animator.SetBool("Show", show);
		}
	}

	public void SetSelect(bool select)
	{
		if (m_animator != null && m_animator.gameObject.activeInHierarchy)
		{
			m_animator.SetBool("Select", select);
		}
	}

	public void SetStatus(int status)
	{
		if (m_animator != null && m_animator.gameObject.activeInHierarchy)
		{
			m_animator.SetInteger("Status", status);
		}
	}

	private void RefreshIcon(int itemId)
	{
		if (m_imgCard == null)
		{
			return;
		}
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
		if (data == null)
		{
			return;
		}
		TDPetCatchitem data2 = TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(data.subId);
		if (!(data2 == null) && data2.cardBgImg != null && data2.cardBgImg.Length > 1)
		{
			string text = data2.cardBgImg[1];
			if (!string.IsNullOrEmpty(text) && m_imgCard != null)
			{
				m_imgCard.spriteName = text;
				m_imgCard.LoadSprite(text, isAtlas: false);
			}
		}
	}
}
