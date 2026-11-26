using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Guide;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMultiRank : UIModule
{
	private LTextMeshProUGUI m_RankText;

	private LImage m_HeadIcon;

	private LTextMeshProUGUI m_TxtLv;

	private LTextMeshProUGUI m_TxtName;

	private GameObject m_GoOn;

	private GameObject m_GoOff;

	private LButton m_GoButton;

	private LButton m_NameBtn;

	private LButton m_HeadBtn;

	private LButton m_HeadGamepadBtn;

	private CanvasGroup m_textInfo;

	private Animation anim_On;

	private EInputKeyType m_ToggleLikeGamepadKey;

	private ulong PlayerId;

	private Action<bool, ulong> m_Action;

	private bool m_IsLiked;

	public void SetRank(int playerId, string rank, string rankIcon, string name, string lv, bool dynamic = true)
	{
		PlayerId = (ulong)playerId;
		RefreshText(rank);
		RefreshIcon(rankIcon, dynamic);
		RefreshName(name);
		RefreshLv(lv);
	}

	public ulong GetPlayerId()
	{
		return PlayerId;
	}

	public void SetVisible(bool visible)
	{
		gameObject.SetActive(visible);
	}

	public void SetAction(Action<bool, ulong> action)
	{
		m_Action = action;
	}

	public void SetIsLiked(bool isLiked)
	{
		m_GoOn?.SetActive(isLiked);
		m_GoOff?.SetActive(!isLiked);
		if (isLiked && !m_IsLiked)
		{
			anim_On?.Play("anim_Multi_settlement_rank_like");
		}
		m_IsLiked = isLiked;
	}

	public override void Created()
	{
		InitUI();
		m_GoButton?.onClick.AddListener(OnGoButtonClick);
		m_HeadBtn?.onClick.AddListener(OnHeadButtonClick);
		m_HeadGamepadBtn?.onClick.AddListener(OnHeadButtonClick);
		m_NameBtn?.onClick.AddListener(OnHeadButtonClick);
	}

	public override void Destroy()
	{
		InputManager.RemoveKeyListener(m_ToggleLikeGamepadKey, TriggerLike);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		m_RankText = null;
		m_HeadIcon = null;
		m_TxtLv = null;
		m_TxtName = null;
		m_GoOn = null;
		m_GoOff = null;
		anim_On = null;
		m_GoButton = null;
		m_Action = null;
		m_HeadBtn = null;
		m_HeadGamepadBtn = null;
		m_NameBtn = null;
		m_textInfo = null;
		base.Destroy();
	}

	private void InitUI()
	{
		m_RankText = bind.GetComponent<LTextMeshProUGUI>("txt_damage");
		m_HeadIcon = bind.GetComponent<LImage>("img_head");
		m_TxtLv = bind.GetComponent<LTextMeshProUGUI>("txt_lv");
		m_TxtName = bind.GetComponent<LTextMeshProUGUI>("txt_name");
		m_GoOn = bind.GetComponent<RectTransform>("on")?.gameObject;
		m_GoOff = bind.GetComponent<RectTransform>("off")?.gameObject;
		m_GoButton = bind.GetComponent<LButton>("toggle_like");
		anim_On = bind.GetComponent<Animation>("anim_on");
		m_HeadBtn = bind.GetComponent<LButton>("btn_head");
		m_HeadGamepadBtn = bind.GetComponent<LButton>("head_gamepad_btn");
		m_NameBtn = bind.GetComponent<LButton>("btn_name");
		m_textInfo = bind.GetComponent<CanvasGroup>("text_info");
		if (anim_On == null)
		{
			MJLog.LogError("ModuleMultiRank Get anim_On failed, gameobject name: {0}", gameObject.name);
		}
		if (m_GoOn == null)
		{
			MJLog.LogError("ModuleMultiRank Get m_GoOn failed, gameobject name: {0}", gameObject.name);
		}
		if (m_GoOff == null)
		{
			MJLog.LogError("ModuleMultiRank Get m_GoOff failed, gameobject name: {0}", gameObject.name);
		}
		if (m_GoButton == null)
		{
			MJLog.LogError("ModuleMultiRank Get toggle_like failed, gameobject name: {0}", gameObject.name);
		}
		if (m_TxtLv == null)
		{
			MJLog.LogError("ModuleMultiRank Get txt_lv failed, gameobject name: {0}", gameObject.name);
		}
		if (m_TxtName == null)
		{
			MJLog.LogError("ModuleMultiRank Get txt_name failed, gameobject name: {0}", gameObject.name);
		}
		if (m_RankText == null)
		{
			MJLog.LogError("ModuleMultiRank Get txt_damage failed, gameobject name: {0}", gameObject.name);
		}
		if (m_HeadIcon == null)
		{
			MJLog.LogError("ModuleMultiRank Get img_damage failed, gameobject name: {0}", gameObject.name);
		}
	}

	private void RefreshText(string text)
	{
		if (m_RankText != null)
		{
			m_RankText.text = text;
		}
	}

	private void RefreshIcon(string text, bool dynamic = true)
	{
		if (m_HeadIcon != null && !string.IsNullOrEmpty(text))
		{
			m_HeadIcon.ClearLoadSpriteData();
			m_HeadIcon.LoadSprite(text, dynamic);
		}
	}

	public void RefreshIcon(Sprite sprite)
	{
		if (m_HeadIcon != null)
		{
			m_HeadIcon.SetSprite(sprite);
		}
	}

	private void RefreshName(string text)
	{
		if (m_TxtName != null)
		{
			m_TxtName.text = text;
		}
	}

	private void RefreshLv(string text)
	{
		if (m_TxtLv != null)
		{
			m_TxtLv.text = text;
		}
	}

	private void OnGoButtonClick()
	{
		m_Action?.Invoke(m_IsLiked, PlayerId);
	}

	private void OnHeadButtonClick()
	{
		if (PlayerId != AzurWorld.playerMgr.myPlayerId)
		{
			CanvasGroup textInfo = m_textInfo;
			if ((object)textInfo == null || !(textInfo.alpha < 1f))
			{
				Transform transform = gameObject.transform;
				Vector3 vector = UIManager.root.InverseTransformPoint(transform.position);
				Vector2 pos = (AppConfigManager.IsPcPlatformForUI ? new Vector2(vector.x + 150f, vector.y + 200f) : ((Vector2)vector));
				AzurWorld.FriendManager.OpenPlayerDetailInfo((uint)PlayerId, EFriendTeamType.MultiPlayer, pos, null, new List<int> { 1, 5, 6, 8 });
				UIManager.GetPage<PageMultiSettlementNew>("PageMultiSettlement")?.SetAlpha(0f);
			}
		}
	}

	public void TriggerLike(bool isPressed)
	{
		OnGoButtonClick();
	}

	public void RegisterToggleLikeGamepadKey(EInputKeyType keyType)
	{
		if (!(m_GoButton == null))
		{
			InputManager.RemoveKeyListener(m_ToggleLikeGamepadKey, TriggerLike);
			InputManager.AddKeyListener(keyType, TriggerLike);
			m_ToggleLikeGamepadKey = keyType;
			LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
			if (GuideConst.InputKey2ActionMap.TryGetValue(keyType, out var value))
			{
				RectTransform component = m_GoButton.GetComponent<RectTransform>();
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, value, 5, component, new Vector3(-60f, 0f, 0f), 1f, LuaCallMode.Self);
			}
		}
	}
}
