using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageWorldLevelChange")]
public class PageWorldLevelChange : Page
{
	protected const string TXT_LEVEL = "txt_level";

	protected const string TXT_TITLE_LEFT = "txt_title_left";

	protected const string TXT_TITLE_RIGHT = "txt_title_right";

	protected const string BACK_BG = "backBg";

	protected const string FRONT_BG = "frontBg";

	protected const string ON_ANIM_EVENT = "onAnimEvent";

	protected const string LOCAL_VALUE_SETTER = "local valueSetter";

	protected const string ON_CLICK_CLOSE = "onClick_close";

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitleLeft;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitleRight;

	protected LImageBinderWrap<string> m_backBg;

	protected LImageBinderWrap<string> m_frontBg;

	protected LAnimationBinderWrap<UnityAction<string>> m_onAnimEvent;

	protected LTextMeshProUGUIBinderWrap<string> m_localValueSetter;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	private const string PathWorldDifficultyLevelBg = "UI/Atlas/WorldLevel/tex_difficultyswitch_word_{0:D2}.png";

	private const string PathWorldDifficultyPatternIcon = "UI/Atlas/WorldLevel/tex_world_difficulty_pattern_icon_{0:D2}.png";

	private const string SfxSwitchConfirm = "Play_SFX_System_UI_StarDifficult_Switch_Confirm";

	private const string AnimEventChangeFov = "on_anim_change_fov";

	private const string AnimEventChangeFinish = "on_anim_worldlevel_change_finish";

	private const string AnimOutClipName = "anim_worldlevel_change_out";

	private const float FovTweenDuration = 2.046f;

	private const float TempFov = 70f;

	private const string TimerCloseOut = "on_anim_worldlevel_change_out_finish";

	private TimerComponent m_timer;

	private Tweener m_fovTween;

	private Animation m_animation;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_txtTitleLeft = new LTextMeshProUGUIBinderWrap<string>("txt_title_left", bind);
		m_txtTitleRight = new LTextMeshProUGUIBinderWrap<string>("txt_title_right", bind);
		m_backBg = new LImageBinderWrap<string>("backBg", bind);
		m_frontBg = new LImageBinderWrap<string>("frontBg", bind);
		m_onAnimEvent = new LAnimationBinderWrap<UnityAction<string>>("onAnimEvent", bind);
		m_localValueSetter = new LTextMeshProUGUIBinderWrap<string>("local valueSetter", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_onClickClose.Add = OnClickClose;
		m_onAnimEvent.Add = OnAnimEvent;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		ApplyOpenOptions();
		GameAudioManager.PlaySound("Play_SFX_System_UI_StarDifficult_Switch_Confirm");
	}

	public override void OnClose()
	{
		m_fovTween?.Kill();
		m_fovTween = null;
		m_timer?.RemoveTimer("on_anim_worldlevel_change_out_finish");
		m_onClickClose.Remove = OnClickClose;
		m_onAnimEvent.Remove = OnAnimEvent;
		base.OnClose();
	}

	private void ApplyOpenOptions()
	{
		int difficultLv = 1;
		string value = "";
		int mapId = 0;
		if (options is WorldLevelChangeUIOptions worldLevelChangeUIOptions)
		{
			mapId = worldLevelChangeUIOptions.mapId;
			difficultLv = ((worldLevelChangeUIOptions.difficultLv <= 0) ? 1 : worldLevelChangeUIOptions.difficultLv);
			value = worldLevelChangeUIOptions.txtLevel;
		}
		else if (options is LuaUIOptions luaUIOptions)
		{
			mapId = luaUIOptions.Get<int>("mapId");
			int num = luaUIOptions.Get<int>("difficultLv");
			if (num > 0)
			{
				difficultLv = num;
			}
			value = luaUIOptions.Get<string>("txtLevel");
		}
		if (string.IsNullOrEmpty(value))
		{
			value = MapLvTabDataBuilder.RomanNumeralForDifficultLv(difficultLv);
		}
		m_txtLevel.Value = value;
		ApplyTitles(mapId, difficultLv);
		ApplyDifficultyImages(difficultLv);
	}

	private void ApplyTitles(int mapId, int difficultLv)
	{
		if (!WorldMapLvDifficultyContentUtil.TryGetDifficultyRow(mapId, difficultLv, out var row))
		{
			m_txtTitleLeft.Value = "";
			m_txtTitleRight.Value = "";
		}
		else
		{
			List<LangString> modifierTitle = row.modifierTitle;
			m_txtTitleLeft.Value = ((modifierTitle != null && modifierTitle.Count > 0) ? (modifierTitle.get_Item(0).value ?? "") : "");
			m_txtTitleRight.Value = ((modifierTitle != null && modifierTitle.Count > 1) ? (modifierTitle.get_Item(1).value ?? "") : "");
		}
	}

	private void ApplyDifficultyImages(int difficultLv)
	{
		int num = Mathf.Clamp(difficultLv, 1, 7);
		m_backBg.Value = $"UI/Atlas/WorldLevel/tex_world_difficulty_pattern_icon_{num:D2}.png";
		m_frontBg.Value = $"UI/Atlas/WorldLevel/tex_difficultyswitch_word_{num:D2}.png";
	}

	private void OnClickClose()
	{
		UIManager.Close("PageWorldLevelChange");
	}

	private void OnAnimEvent(string animEventStr)
	{
		if (animEventStr == "on_anim_change_fov")
		{
			HandleAnimChangeFov();
		}
		else if (animEventStr == "on_anim_worldlevel_change_finish")
		{
			HandleAnimChangeFinish();
		}
	}

	private void HandleAnimChangeFov()
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics();
		if (tactics != null)
		{
			float cameraFov = tactics.GetCameraFov();
			tactics.SetCameraFov(70f);
			m_fovTween?.Kill();
			m_fovTween = DOTween.To(tactics.GetCameraFov, tactics.SetCameraFov, cameraFov, 2.046f).SetEase(Ease.OutCubic);
		}
	}

	private void HandleAnimChangeFinish()
	{
		if (m_animation == null)
		{
			m_animation = gameObject.GetComponent<Animation>();
		}
		if (m_animation == null)
		{
			OnClickClose();
			return;
		}
		m_animation.Play("anim_worldlevel_change_out");
		AnimationClip clip = m_animation.GetClip("anim_worldlevel_change_out");
		float interval = ((clip != null) ? clip.length : 0f);
		m_timer?.RemoveTimer("on_anim_worldlevel_change_out_finish");
		m_timer?.AddTimerOnce("on_anim_worldlevel_change_out_finish", (float _) =>
		{
			OnClickClose();
		}, interval);
	}
}
