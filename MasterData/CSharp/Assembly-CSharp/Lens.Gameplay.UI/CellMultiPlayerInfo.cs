using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellMultiPlayerInfo : UIModule
{
	public LImage m_Icon;

	public LTextMeshProUGUI m_Name;

	public LTextMeshProUGUI m_Title;

	public LTextMeshProUGUI m_Level;

	public LButton m_InviteButton;

	public LButton m_AcceptButton;

	public LImage m_SigneBg;

	public GameObject m_NoSigneBg;

	public LTextMeshProUGUI m_NoSigneText;

	private Action m_InviteButtonOnClick;

	private Action m_AcceptButtonOnClick;

	public override void Created()
	{
		InitUI();
		m_InviteButton.onClick.AddListener(InviteButtonOnClick);
		m_AcceptButton.onClick.AddListener(AcceptButtonOnClick);
	}

	public override void Destroy()
	{
		m_InviteButton.onClick.RemoveAllListeners();
		m_AcceptButton.onClick.RemoveAllListeners();
		ClearUI();
		base.Destroy();
	}

	public void Init(string icon, string name, string title, int level, Action onInvite, Action onAccept, Sprite sp = null)
	{
		if (!string.IsNullOrEmpty(icon))
		{
			m_Icon?.LoadSprite(icon, isAtlas: false);
		}
		else if (sp != null)
		{
			m_Icon.sprite = sp;
		}
		m_Name.text = name;
		m_Title.text = title;
		m_InviteButtonOnClick = onInvite;
		m_AcceptButtonOnClick = onAccept;
		m_Level.text = level.ToString();
		m_NoSigneText.text = TDWordsTable.GetValue("residual_code_cellfriendchatinfo_02");
	}

	public void SetSigneBg(bool isShow)
	{
		m_SigneBg.gameObject.SetActive(isShow);
		m_NoSigneBg.gameObject.SetActive(!isShow);
	}

	private void InitUI()
	{
		m_Icon = bind.GetComponent<LImage>("img_heroBg");
		m_Name = bind.GetComponent<LTextMeshProUGUI>("txt_playerName");
		m_Title = bind.GetComponent<LTextMeshProUGUI>("txt_sign");
		m_InviteButton = bind.GetComponent<LButton>("img_add");
		m_AcceptButton = bind.GetComponent<LButton>("btn_refuse");
		m_Level = bind.GetComponent<LTextMeshProUGUI>("txt_level");
		m_SigneBg = bind.GetComponent<LImage>("name");
		m_NoSigneBg = bind.GetComponent<RectTransform>("go_noTitle")?.gameObject;
		m_NoSigneText = bind.GetComponent<LTextMeshProUGUI>("txt_noTitle");
		_ = m_Level == null;
		if (m_Icon == null)
		{
			MJLog.LogError("CellMultiPlayerInfo: m_Icon is null", ELogModule.MultiTeam);
		}
		if (m_Name == null)
		{
			MJLog.LogError("CellMultiPlayerInfo: m_Name is null", ELogModule.MultiTeam);
		}
		if (m_Title == null)
		{
			MJLog.LogError("CellMultiPlayerInfo: m_Title is null", ELogModule.MultiTeam);
		}
		if (m_InviteButton == null)
		{
			MJLog.LogError("CellMultiPlayerInfo: m_InviteButton is null", ELogModule.MultiTeam);
		}
		if (m_AcceptButton == null)
		{
			MJLog.LogError("CellMultiPlayerInfo: m_AcceptButton is null", ELogModule.MultiTeam);
		}
	}

	private void ClearUI()
	{
		m_Icon = null;
		m_Name = null;
		m_Title = null;
		m_InviteButton = null;
		m_AcceptButton = null;
		m_Level = null;
	}

	private void InviteButtonOnClick()
	{
		m_InviteButtonOnClick?.Invoke();
	}

	private void AcceptButtonOnClick()
	{
		m_AcceptButtonOnClick?.Invoke();
	}
}
