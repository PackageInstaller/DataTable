using System;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellScenarioEndSimple : UIModule
{
	protected const string TXT_END_NAME = "txt_endName";

	protected const string TXT_END_TIME = "txt_endTime";

	protected const string TAB_ID = "tab_id";

	protected const string IMG_ACTOR = "img_actor";

	protected const string GO_CURRENT = "go_current";

	protected const string GO_DEC_TXT = "go_DecTxt";

	protected const string IMG_RANK = "img_rank";

	protected const string TXT_NUM = "txt_num";

	protected const string ANIM_PLAY = "anim_play";

	protected const string ANIM_ON_END = "anim_onEnd";

	protected const string TXT_CUR_DESC = "txt_curDesc";

	protected const string GO_RANK_ROOT = "go_RankRoot";

	protected LTextMeshProUGUIBinderWrap<string> m_txtEndName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEndTime;

	protected LTabItemBinderWrapInt m_tabId;

	protected LImageBinderWrap<string> m_imgActor;

	protected GameObjectBinderWrapBool m_goCurrent;

	protected GameObjectBinderWrapBool m_goDecTxt;

	protected LImageBinderWrap<string> m_imgRank;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LAnimationBinderWrap<string> m_animPlay;

	protected LAnimationBinderWrap<UnityAction<string>> m_animOnEnd;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurDesc;

	protected GameObjectBinderWrapBool m_goRankRoot;

	protected const string RECT_PAGE_ATTR_INFO_ROOT = "rect_pageAttrInfoRoot";

	protected const string ANIMATION = "animation";

	protected RectTransform m_rectPageAttrInfoRoot;

	protected Animation m_animation;

	private int _id;

	private int _curTipId;

	private ScenarioEndlessSave _data;

	private const string SELECT_ANIM_NAME = "anim_scenario_endlesstrial_save_cell_endsimple_selected";

	public const string IN_ANIM_NAME = "anim_scenario_endlesstrial_save_cell_endsimple_in";

	public const string SHOW_ANIM_NAME = "anim_scenario_endlesstrial_save_cell_endsimple_show";

	private float _selectProgress = -1f;

	private bool _selectAnimMissingLogged;

	private bool _inAnimMissingLogged;

	private bool _showAnimMissingLogged;

	public Action<int, string> OneShotAnimationEnd;

	public RectTransform RankRoot => m_rectPageAttrInfoRoot;

	public int Id => _id;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectPageAttrInfoRoot = bind.GetComponent<RectTransform>("rect_pageAttrInfoRoot");
		m_animation = bind.GetComponent<Animation>("animation");
		m_txtEndName = new LTextMeshProUGUIBinderWrap<string>("txt_endName", bind);
		m_txtEndTime = new LTextMeshProUGUIBinderWrap<string>("txt_endTime", bind);
		m_tabId = new LTabItemBinderWrapInt("tab_id", bind);
		m_imgActor = new LImageBinderWrap<string>("img_actor", bind);
		m_goCurrent = new GameObjectBinderWrapBool("go_current", bind);
		m_goDecTxt = new GameObjectBinderWrapBool("go_DecTxt", bind);
		m_imgRank = new LImageBinderWrap<string>("img_rank", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_animPlay = new LAnimationBinderWrap<string>("anim_play", bind);
		m_animOnEnd = new LAnimationBinderWrap<UnityAction<string>>("anim_onEnd", bind);
		m_txtCurDesc = new LTextMeshProUGUIBinderWrap<string>("txt_curDesc", bind);
		m_goRankRoot = new GameObjectBinderWrapBool("go_RankRoot", bind);
	}

	public override void Created()
	{
		m_animOnEnd.Add = OnAnimationEnd;
		m_txtCurDesc.Value = TDWordsTable.GetValue("ui_common_current_choice");
	}

	public void SetID(int id, int curTipId)
	{
		_id = id;
		_curTipId = curTipId;
		m_tabId.Value = _id;
		SetSelectProgress(0f, force: true);
		if (AzurWorld.scenarioManager.EndlessTrial.Data.ScenarioSaves.TryGetValue(AzurWorld.scenarioManager.GlobalData.CurSelectionID, out var value))
		{
			if (!value.ArchiveDic.TryGetValue(id, out var value2))
			{
				MJLog.LogError("没有找到存档数据{0}", _id);
				return;
			}
			_data = value2;
			RefreshShow();
		}
	}

	public void SetCurTipId(int curTipId)
	{
		_curTipId = curTipId;
		RefreshCurrentShow();
	}

	public void SetRankRoot(bool show)
	{
		m_goRankRoot.Value = show;
	}

	private void RefreshCurrentShow()
	{
		bool flag = _id == _curTipId;
		m_goCurrent.Value = flag;
		m_goDecTxt.Value = !flag;
	}

	private void RefreshShow()
	{
		TDGameEventsCulEnd data = TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetData(_data.EndingId);
		if (!(data == null) && data.systemId == _data.ActivityId)
		{
			m_txtEndName.Value = data.endingName.value;
			RefreshCurrentShow();
			m_txtEndTime.Value = GetRichDateString(_data.SaveTime, 0.45f, 42, 30);
			m_imgRank.Value = GetImgByLevel(_data.ActivityId, _data.GetRank());
			m_txtNum.Value = _data.FinalScore.ToString();
			if (data.endingPic != null && data.endingPic.Length > 2)
			{
				m_imgActor.Value = data.endingPic[2];
			}
		}
	}

	public void SetSelectProgress(float progress)
	{
		SetSelectProgress(progress, force: false);
	}

	public void SetSelectProgress(float progress, bool force)
	{
		progress = Mathf.Clamp01(progress);
		bool flag = Mathf.Approximately(_selectProgress, progress);
		_selectProgress = progress;
		if (!(!force & flag))
		{
			SampleSelectProgress(_selectProgress);
		}
	}

	public bool PlayInAnimation()
	{
		return PlayOneShotAnimation("anim_scenario_endlesstrial_save_cell_endsimple_in", ref _inAnimMissingLogged);
	}

	public bool PlayShowAnimation()
	{
		return PlayOneShotAnimation("anim_scenario_endlesstrial_save_cell_endsimple_show", ref _showAnimMissingLogged);
	}

	private bool PlayOneShotAnimation(string animName, ref bool missingLogged)
	{
		if (m_animation == null)
		{
			return false;
		}
		AnimationState animationState = GetAnimationState(animName, ref missingLogged);
		if (animationState == null)
		{
			return false;
		}
		float progress = ((_selectProgress < 0f) ? 0f : _selectProgress);
		SampleSelectProgress(progress);
		m_animation.Stop();
		DisableAllAnimationStates();
		animationState.enabled = true;
		animationState.weight = 1f;
		animationState.speed = 1f;
		animationState.normalizedTime = 0f;
		animationState.wrapMode = WrapMode.Once;
		m_animPlay.Value = animName;
		return true;
	}

	private void OnAnimationEnd(string animName)
	{
		if (!(animName != "anim_scenario_endlesstrial_save_cell_endsimple_in") || !(animName != "anim_scenario_endlesstrial_save_cell_endsimple_show"))
		{
			OneShotAnimationEnd?.Invoke(_id, animName);
		}
	}

	private void SampleSelectProgress(float progress)
	{
		if (!(m_animation == null))
		{
			AnimationState animationState = GetAnimationState("anim_scenario_endlesstrial_save_cell_endsimple_selected", ref _selectAnimMissingLogged);
			if (!(animationState == null))
			{
				DisableAllAnimationStates();
				animationState.enabled = true;
				animationState.weight = 1f;
				animationState.speed = 0f;
				animationState.wrapMode = WrapMode.ClampForever;
				animationState.normalizedTime = progress;
				m_animation.Sample();
			}
		}
	}

	private void DisableAllAnimationStates()
	{
		if (m_animation == null)
		{
			return;
		}
		foreach (AnimationState item in m_animation)
		{
			item.enabled = false;
		}
	}

	private AnimationState GetAnimationState(string animName, ref bool missingLogged)
	{
		if (m_animation == null)
		{
			return null;
		}
		AnimationState animationState = m_animation.get_Item(animName);
		if (animationState == null)
		{
			if (!missingLogged)
			{
				missingLogged = true;
				MJLog.LogError("CellScenarioEndSimple 找不到动画: {0}", animName);
			}
			return null;
		}
		return animationState;
	}

	private string GetImgByLevel(int activityId, int level)
	{
		TDGameEventsCulFinalrecord data = TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance().GetData(activityId, level);
		if (data == null)
		{
			return "";
		}
		string[] array = ((activityId == 60002) ? data.resource1 : data.resource);
		if (array != null && array.Length != 0)
		{
			return array[0];
		}
		return "";
	}

	private string GetRichDateString(double timeStamp, float yearVOffset = 0.4f, int dateSize = 30, int separatorSize = 22, float separatorVOffset = 0.27f)
	{
		DateTime dateTime = TimeUtility.TimestampToLocalDateTime(timeStamp);
		return $"<voffset={yearVOffset}em>{dateTime:yyyy.}</voffset> " + $"<size={dateSize}>{dateTime:MM}<size={separatorSize}> " + $"<voffset={separatorVOffset}em>/  </voffset></size>{dateTime:dd}</size>";
	}
}
