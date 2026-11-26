using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellCaptureCardInfo : UIModule
{
	private const string BIND_ON_CLICK_SPHERE = "onClick_sphere";

	private const string BIND_TXT_SHORTCUT_KEY = "txt_shortCutKet";

	private const string BIND_TXT_CARD_COUNT = "txt_cardCount";

	private const string BIND_IMG_CARD_ICON = "img_cardIcon";

	private const string BIND_ACTIVE_TUIJIAN = "active_tuijian";

	private const string BIND_ACTIVE_CARD = "active_card";

	private const string BIND_ACTIVE_ROOT = "active_root";

	private const string BIND_ACTIVE_IMAGE = "active_image";

	private const string BIND_ACTIVE_NUM = "active_num";

	private const int MAX_COUNT_DISPLAY = 9999;

	private static readonly EInputKeyType[] BallKeyTypes = new EInputKeyType[6]
	{
		EInputKeyType.EMainPetCatchBall1,
		EInputKeyType.EMainPetCatchBall2,
		EInputKeyType.EMainPetCatchBall3,
		EInputKeyType.EMainPetCatchBall4,
		EInputKeyType.EMainPetCatchBall5,
		EInputKeyType.EMainPetCatchBall6
	};

	private Animator m_anim;

	private GameObjectBinderWrapBool m_tuijian;

	private int m_ballIndex = -1;

	private int m_keyIndex = -1;

	private int m_sphereId;

	private int m_count;

	private int m_quality;

	private int m_type;

	private string m_icon;

	public int index = -1;

	public int count => m_count;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animator>("anim");
		bind.SetAction("onClick_sphere", OnClick);
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RefreshIndexAndShortcut();
		RefreshCountText(m_count);
		RegisterShortcut();
	}

	public override void OnHide()
	{
		UnregisterShortcut();
		base.OnHide();
	}

	public override void OnClose()
	{
		UnregisterShortcut();
		base.OnClose();
	}

	public void SetCardData(CaptureBallData data)
	{
		if (data != null)
		{
			SetChildrenActive(active: true);
			m_sphereId = data.sphereId;
			m_count = data.cnt;
			m_quality = data.quality;
			m_type = GetBallTypeByItemId((uint)m_sphereId);
			m_icon = data.bg;
			RefreshIndexAndShortcut();
			RefreshIcon();
			RefreshCountText(m_count);
		}
	}

	public void SetCardData(int id)
	{
		SetChildrenActive(active: false);
		m_sphereId = id;
		m_count = 0;
		m_quality = 0;
		m_type = 0;
		RefreshIndexAndShortcut();
		RefreshCountText(m_count);
	}

	public void SetRecommend(bool isRecommended)
	{
		bind.SetBool("active_tuijian", isRecommended);
	}

	public void RefreshCardData(CaptureBallData data)
	{
		if (data != null)
		{
			if (m_sphereId == data.sphereId)
			{
				m_count = data.cnt;
			}
			RefreshCountText(m_count);
		}
	}

	public void PlayInitAnim(int selectedSphereId)
	{
		string animName = ((m_sphereId == selectedSphereId) ? "anim_battlecapture_card_show_select" : "show_none");
		PlayAnim(animName);
	}

	public void PlayHideAnim()
	{
		PlayAnim("anim_battlecapture_card_hide");
	}

	public void PlaySelectAnim(int oldSphereId, int newSphereId)
	{
		if (oldSphereId == m_sphereId)
		{
			PlayAnim("anim_battlecapture_card_to_none");
		}
		if (newSphereId == m_sphereId)
		{
			PlayAnim("toSelect");
		}
	}

	public void PlayUnSelectAnim(int sphereId)
	{
		if (sphereId == m_sphereId)
		{
			PlayAnim("anim_battlecapture_card_to_none");
		}
	}

	private void RefreshIndexAndShortcut()
	{
		m_ballIndex = ((gameObject != null) ? gameObject.transform.GetSiblingIndex() : (-1));
		m_keyIndex = ((m_ballIndex >= 0 && m_ballIndex < BallKeyTypes.Length) ? m_ballIndex : (-1));
		bind.SetString("txt_shortCutKet", (m_ballIndex >= 0) ? (m_ballIndex + 1).ToString() : string.Empty);
	}

	private void RegisterShortcut()
	{
		if (m_keyIndex >= 0 && m_keyIndex < BallKeyTypes.Length)
		{
			InputManager.AddKeyListener(BallKeyTypes[m_keyIndex], OnShortcutPressed);
		}
	}

	private void UnregisterShortcut()
	{
		if (m_keyIndex >= 0 && m_keyIndex < BallKeyTypes.Length)
		{
			InputManager.RemoveKeyListener(BallKeyTypes[m_keyIndex], OnShortcutPressed);
		}
	}

	private void OnShortcutPressed(bool isPress)
	{
		if (isPress)
		{
			OnClick();
		}
	}

	private void OnClick()
	{
		if (parent is PageBattlePetCatch { bBlockHand: false, catchIsStart: false, isClose: false, isPlayingAnim: false } pageBattlePetCatch)
		{
			if (m_count <= 0)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_noItem"));
			}
			else
			{
				pageBattlePetCatch.onClick_sphere(m_sphereId, m_count, m_quality, m_type);
			}
		}
	}

	private void RefreshIcon()
	{
		string val = ((m_type != 0) ? m_icon : "UI/Texture/PetBoxCard/tex_pet_card_element_0.png");
		bind.SetString("img_cardIcon", val);
	}

	private void RefreshCountText(int count)
	{
		int num = Mathf.Clamp(count, 0, 9999);
		bind.SetString("txt_cardCount", num.ToString());
	}

	private int GetBallTypeByItemId(uint itemId)
	{
		return TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)itemId).subId;
	}

	private void PlayAnim(string animName)
	{
		if (!(m_anim == null) && !string.IsNullOrEmpty(animName))
		{
			m_anim.Play(animName);
		}
	}

	private void SetChildrenActive(bool active)
	{
		bind.SetBool("active_card", active);
		bind.SetBool("active_image", active);
		bind.SetBool("active_num", active);
		bind.SetBool("active_root", active);
	}
}
