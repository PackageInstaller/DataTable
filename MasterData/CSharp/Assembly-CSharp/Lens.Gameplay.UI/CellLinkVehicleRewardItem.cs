using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Setting;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellLinkVehicleRewardItem : UIModule
{
	protected const string ON_CLICK_REWARD = "onClick_Reward";

	protected const string GO_REWARD = "go_reward";

	protected const string GO_PROCESS = "go_process";

	protected const string GO_RECEIVE = "go_receive";

	protected const string GO_FINISH = "go_finish";

	protected const string ITEM_REWARD = "item_reward";

	protected const string NUM_NORMAL = "num_normal";

	protected const string NUM_CLAIMED = "num_claimed";

	protected const string NUM_CLAIMABLE = "num_claimable";

	protected const string TXT_NUM = "txt_num";

	protected const string BACKGROUND1 = "Background1";

	protected LButtonBinderWrap<UnityAction> m_onClickReward;

	protected GameObjectBinderWrapBool m_goReward;

	protected GameObjectBinderWrapBool m_goProcess;

	protected GameObjectBinderWrapBool m_goReceive;

	protected GameObjectBinderWrapBool m_goFinish;

	protected UIBindingBinderWrap<CellIconCircle> m_itemReward;

	protected GameObjectBinderWrapBool m_numNormal;

	protected GameObjectBinderWrapBool m_numClaimed;

	protected GameObjectBinderWrapBool m_numClaimable;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LImageBinderWrap<string> m_background1;

	protected const string ANIM_CELL = "anim_cell";

	protected const string CURVE_BACK = "curveBack";

	protected const string TXT_NUM_TMP = "txt_numTMP";

	protected const string ITEM_POS = "itemPos";

	protected const string NUM_CONTAINER = "numContainer";

	protected const string CELL_ICON_CIRCLE = "cellIconCircle";

	protected Animator m_animCell;

	protected RectTransform m_curveBack;

	protected LTextMeshProUGUI m_txtNumTmp;

	protected RectTransform m_itemPos;

	protected RectTransform m_numContainer;

	protected RectTransform m_cellIconCircle;

	private const string CURVE_BACKGROUND = "Background";

	private const string CURVE_FILL = "Fill Area/Fill";

	private const string CURVE_HEAD_EFFECT = "headEffect";

	private const int CURVE_ANIM_FRAMES = 100;

	private static readonly int ID_CLIP_RECT_ENABLED = Shader.PropertyToID("_ClipRectEnabled");

	private static readonly int ID_CLIP_RECT_CANVAS = Shader.PropertyToID("_ClipRectCanvas");

	private static readonly int ID_ROOT_CANVAS_WORLD_TO_LOCAL = Shader.PropertyToID("_RootCanvasWorldToLocal");

	private static readonly Vector3[] s_corners = new Vector3[4];

	private List<RewardData> m_rewardData;

	private GameEventRewardState m_eventReawardState;

	private bool m_isGetReward;

	private ActivityRewardState m_lastRewardState;

	private Action<int> m_onClickRewardCallBack;

	private bool isWaitPlayRewardAnim;

	private int m_rewardIndex;

	private bool m_isLastCell;

	private bool m_isProgressCell;

	private List<LSlider> m_curveSliders = new List<LSlider>();

	private List<Vector3> m_curveDefaultPos = new List<Vector3>();

	private float m_cellWidth;

	private Color m_numColorClaimable = new Color32(130, 124, 117, byte.MaxValue);

	private Color m_numColorClaimed = new Color32(114, 134, 151, byte.MaxValue);

	private Color m_numColorNormal = new Color32(61, 85, 124, byte.MaxValue);

	private List<RectTransform> m_itemPosMarks = new List<RectTransform>();

	private List<RectTransform> m_numPosMarks = new List<RectTransform>();

	private RectTransform m_clipRect;

	private List<LImage> m_curveBgImages = new List<LImage>();

	private List<LImage> m_curveFillImages = new List<LImage>();

	private List<List<LImage>> m_curveHeadEffectImages = new List<List<LImage>>();

	private List<Animation> m_curveAnimations = new List<Animation>();

	private List<GameObject> m_curveHeadEffects = new List<GameObject>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_animCell = bind.GetComponent<Animator>("anim_cell");
		m_curveBack = bind.GetComponent<RectTransform>("curveBack");
		m_txtNumTmp = bind.GetComponent<LTextMeshProUGUI>("txt_numTMP");
		m_itemPos = bind.GetComponent<RectTransform>("itemPos");
		m_numContainer = bind.GetComponent<RectTransform>("numContainer");
		m_cellIconCircle = bind.GetComponent<RectTransform>("cellIconCircle");
		m_onClickReward = new LButtonBinderWrap<UnityAction>("onClick_Reward", bind);
		m_goReward = new GameObjectBinderWrapBool("go_reward", bind);
		m_goProcess = new GameObjectBinderWrapBool("go_process", bind);
		m_goReceive = new GameObjectBinderWrapBool("go_receive", bind);
		m_goFinish = new GameObjectBinderWrapBool("go_finish", bind);
		m_itemReward = new UIBindingBinderWrap<CellIconCircle>("item_reward", bind, this);
		m_numNormal = new GameObjectBinderWrapBool("num_normal", bind);
		m_numClaimed = new GameObjectBinderWrapBool("num_claimed", bind);
		m_numClaimable = new GameObjectBinderWrapBool("num_claimable", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_background1 = new LImageBinderWrap<string>("Background1", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_itemReward.Dispose();
	}

	public override void Created()
	{
		CacheCurveSliders();
		CacheItemPos();
		RegistEvent();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		AzurWorld.SettingManager?.RegisterEvent(ESettingEvent.ResolutionChanged, OnResolutionChanged);
	}

	public override void OnClose()
	{
		AzurWorld.SettingManager?.UnregisterEvent(ESettingEvent.ResolutionChanged, OnResolutionChanged);
		UnregistEvent();
		base.OnClose();
	}

	private void RegistEvent()
	{
		m_onClickReward.Add = onClick_Reward;
	}

	private void UnregistEvent()
	{
		m_onClickReward.Remove = onClick_Reward;
	}

	public void SetData(GameEventRewardState rewardState, int? preRewardId, Action<int> onClickReward, int index, bool isLastCell, RectTransform clipRect, bool isProgressCell)
	{
		m_rewardIndex = index;
		m_isLastCell = isLastCell;
		m_isProgressCell = isProgressCell;
		m_onClickRewardCallBack = onClickReward;
		m_clipRect = clipRect;
		OnRefreshUI(rewardState, isRefresh: false);
		TDGameEventsReward data = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetData(m_eventReawardState.reward_id);
		if (data != null)
		{
			m_rewardData = DataUtil.ParseRewardConfig(data.rewardShow);
			int para = data.para;
			m_txtNum.Value = para.ToString();
			RefreshRewardList(rewardState);
			RefreshSchduleView(rewardState, data, preRewardId);
			RefreshItemPos();
		}
		SetupCurveClipMaterial();
	}

	private void OnRefreshUI(GameEventRewardState rewardState, bool isRefresh)
	{
		m_eventReawardState = rewardState;
		m_lastRewardState = rewardState.reward_state;
		m_isGetReward = m_lastRewardState == ActivityRewardState.ArsRewarded;
		bool value = m_lastRewardState == ActivityRewardState.ArsFinish;
		RefreshBg(m_eventReawardState.reward_state);
		RefreshNumNode(m_eventReawardState.reward_state);
		m_goReward.Value = value;
	}

	private void RefreshRewardList(GameEventRewardState rewardState)
	{
		if (m_rewardData != null && m_rewardData.Count != 0)
		{
			RewardData rewardData = m_rewardData.get_Item(0);
			CellIconCircle.CellIconCircleParams cellIconCircleParams = new CellIconCircle.CellIconCircleParams();
			cellIconCircleParams.itemType = rewardData.itemType;
			cellIconCircleParams.itemId = rewardData.itemId;
			cellIconCircleParams.itemNum = rewardData.itemNum;
			cellIconCircleParams.hideReduceNum = true;
			if (rewardState.reward_state == ActivityRewardState.ArsFinish)
			{
				cellIconCircleParams.callback = OnClickClaimableIcon;
			}
			m_itemReward.Value.SetGeneralContent(rewardData.itemType, rewardData.itemId, cellIconCircleParams);
			CellIconCircle.STATE rewardState2 = GetRewardState(rewardState.reward_state);
			m_itemReward.Value.RefreshState(rewardState2);
		}
	}

	private void RefreshSchduleView(GameEventRewardState rewardState, TDGameEventsReward rewardConfig, int? preRewardId)
	{
		float sliderValue = 1f;
		if (m_lastRewardState == ActivityRewardState.ArsNone && rewardConfig.para > 0)
		{
			int num = 0;
			if (preRewardId.HasValue)
			{
				TDGameEventsReward data = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetData(preRewardId.Value);
				if (data != null)
				{
					num = data.para;
				}
			}
			int num2 = ((rewardConfig.para - num == 0) ? 1 : (rewardConfig.para - num));
			sliderValue = math.clamp((float)(rewardState.reward_val - num) / (float)num2, 0f, 1f);
		}
		RefreshCurveSlider(sliderValue);
		RefreshCurveAnimation(sliderValue);
	}

	private void CacheItemPos()
	{
		m_itemPosMarks.Clear();
		m_numPosMarks.Clear();
		if (!(m_itemPos == null))
		{
			for (int i = 0; i < m_itemPos.childCount; i++)
			{
				Transform child = m_itemPos.GetChild(i);
				m_itemPosMarks.Add(child.Find("itemPos") as RectTransform);
				m_numPosMarks.Add(child.Find("numPos") as RectTransform);
			}
		}
	}

	private void RefreshItemPos()
	{
		if (m_itemPosMarks.Count == 0)
		{
			return;
		}
		int index = m_rewardIndex % m_itemPosMarks.Count;
		RectTransform rectTransform = m_itemPosMarks.get_Item(index);
		if (rectTransform != null && m_cellIconCircle != null)
		{
			m_cellIconCircle.position = rectTransform.position;
			GameObject gameObject = m_goReceive.bindData.obj as GameObject;
			if (gameObject != null)
			{
				gameObject.transform.position = rectTransform.position;
			}
		}
		RectTransform rectTransform2 = m_numPosMarks.get_Item(index);
		if (rectTransform2 != null && m_numContainer != null)
		{
			m_numContainer.position = rectTransform2.position;
		}
	}

	private void CacheCurveSliders()
	{
		m_curveSliders.Clear();
		m_curveDefaultPos.Clear();
		m_curveBgImages.Clear();
		m_curveFillImages.Clear();
		m_curveAnimations.Clear();
		m_curveHeadEffects.Clear();
		m_curveHeadEffectImages.Clear();
		if (m_curveBack == null)
		{
			return;
		}
		if (gameObject.transform is RectTransform rectTransform)
		{
			m_cellWidth = rectTransform.rect.width;
		}
		for (int i = 0; i < m_curveBack.childCount; i++)
		{
			Transform child = m_curveBack.GetChild(i);
			LSlider component = child.GetComponent<LSlider>();
			m_curveSliders.Add(component);
			m_curveAnimations.Add(child.GetComponent<Animation>());
			Transform transform = child.Find("headEffect");
			m_curveHeadEffects.Add((transform != null) ? transform.gameObject : null);
			List<LImage> list = new List<LImage>();
			if (transform != null)
			{
				transform.GetComponentsInChildren(includeInactive: true, list);
			}
			m_curveHeadEffectImages.Add(list);
			m_curveDefaultPos.Add(child.localPosition);
			Transform transform2 = child.Find("Background");
			m_curveBgImages.Add((transform2 != null) ? transform2.GetComponent<LImage>() : null);
			Transform transform3 = child.Find("Fill Area/Fill");
			m_curveFillImages.Add((transform3 != null) ? transform3.GetComponent<LImage>() : null);
		}
	}

	private void OnResolutionChanged(ESettingEvent eventType, VarList list)
	{
		SetupCurveClipMaterial();
	}

	public void SetupCurveClipMaterial()
	{
		if (m_clipRect == null)
		{
			return;
		}
		Canvas componentInParent = m_clipRect.GetComponentInParent<Canvas>();
		if (componentInParent == null)
		{
			return;
		}
		Matrix4x4 worldToLocalMatrix = componentInParent.rootCanvas.transform.worldToLocalMatrix;
		m_clipRect.GetWorldCorners(s_corners);
		Vector2 lhs = new Vector2(float.MaxValue, float.MaxValue);
		Vector2 lhs2 = new Vector2(float.MinValue, float.MinValue);
		for (int i = 0; i < s_corners.Length; i++)
		{
			Vector2 rhs = worldToLocalMatrix.MultiplyPoint(s_corners[i]);
			lhs = Vector2.Min(lhs, rhs);
			lhs2 = Vector2.Max(lhs2, rhs);
		}
		Vector4 clipRectCanvas = new Vector4(lhs.x, lhs.y, lhs2.x, lhs2.y);
		for (int j = 0; j < m_curveBgImages.Count; j++)
		{
			SetClipParams(m_curveBgImages.get_Item(j), clipRectCanvas, worldToLocalMatrix);
		}
		for (int k = 0; k < m_curveFillImages.Count; k++)
		{
			SetClipParams(m_curveFillImages.get_Item(k), clipRectCanvas, worldToLocalMatrix);
		}
		if (m_isProgressCell && m_curveHeadEffectImages.Count > 0)
		{
			int index = m_rewardIndex % m_curveHeadEffectImages.Count;
			List<LImage> list = m_curveHeadEffectImages.get_Item(index);
			for (int l = 0; l < list.Count; l++)
			{
				SetClipParams(list.get_Item(l), clipRectCanvas, worldToLocalMatrix);
			}
		}
	}

	private void SetClipParams(LImage image, Vector4 clipRectCanvas, Matrix4x4 worldToLocal)
	{
		if (!(image == null) && !(image.material == null))
		{
			image.material.SetFloat(ID_CLIP_RECT_ENABLED, 1f);
			image.material.SetVector(ID_CLIP_RECT_CANVAS, clipRectCanvas);
			image.material.SetMatrix(ID_ROOT_CANVAS_WORLD_TO_LOCAL, worldToLocal);
		}
	}

	private void RefreshCurveAnimation(float sliderValue)
	{
		if (m_curveAnimations.Count == 0)
		{
			return;
		}
		int num = m_rewardIndex % m_curveAnimations.Count;
		for (int i = 0; i < m_curveAnimations.Count; i++)
		{
			bool flag = m_isProgressCell && i == num;
			if (i < m_curveHeadEffects.Count && m_curveHeadEffects.get_Item(i) != null)
			{
				m_curveHeadEffects.get_Item(i).SetActive(flag);
			}
			Animation animation = m_curveAnimations.get_Item(i);
			if (!(animation == null))
			{
				if (flag)
				{
					SampleCurveAnimation(animation, sliderValue);
				}
				else
				{
					animation.Stop();
				}
			}
		}
	}

	private void SampleCurveAnimation(Animation anim, float sliderValue)
	{
		AnimationClip clip = anim.clip;
		if (!(clip == null))
		{
			AnimationState animationState = anim.get_Item(clip.name);
			if (!(animationState == null))
			{
				int num = Mathf.Clamp(Mathf.FloorToInt(sliderValue * 100f), 0, 100);
				anim.Play(clip.name);
				animationState.weight = 1f;
				animationState.speed = 0f;
				animationState.normalizedTime = (float)num / 100f;
				anim.Sample();
			}
		}
	}

	private void RefreshCurveSlider(float sliderValue)
	{
		if (m_curveSliders.Count == 0)
		{
			return;
		}
		int num = m_rewardIndex % m_curveSliders.Count;
		int num2 = (m_rewardIndex + 1) % m_curveSliders.Count;
		for (int i = 0; i < m_curveSliders.Count; i++)
		{
			LSlider lSlider = m_curveSliders.get_Item(i);
			if (!(lSlider == null))
			{
				Transform transform = lSlider.transform;
				transform.localPosition = new Vector2(m_curveDefaultPos.get_Item(i).x, transform.localPosition.y);
				bool flag = i == num;
				bool flag2 = m_isLastCell && num2 != num && i == num2;
				transform.gameObject.SetActive(flag | flag2);
				if (flag)
				{
					lSlider.value = sliderValue;
				}
				else if (flag2)
				{
					Vector3 localPosition = transform.localPosition;
					localPosition.x += m_cellWidth;
					transform.localPosition = localPosition;
					lSlider.value = ((sliderValue >= 1f) ? 1 : 0);
				}
			}
		}
	}

	private void RefreshNumNode(ActivityRewardState state)
	{
		bool flag = state == ActivityRewardState.ArsFinish;
		bool flag2 = state == ActivityRewardState.ArsRewarded;
		m_numClaimable.Value = flag;
		m_numClaimed.Value = flag2;
		m_numNormal.Value = !flag && !flag2;
		if (m_txtNumTmp != null)
		{
			LTextMeshProUGUI txtNumTmp = m_txtNumTmp;
			Color color;
			if (flag)
			{
				color = m_numColorClaimable;
			}
			else
			{
				color = (flag2 ? m_numColorClaimed : m_numColorNormal);
			}
			txtNumTmp.color = color;
		}
	}

	private void RefreshBg(ActivityRewardState state)
	{
		switch (state)
		{
		case ActivityRewardState.ArsNone:
			m_goProcess.Value = true;
			m_goReceive.Value = false;
			m_goFinish.Value = false;
			break;
		case ActivityRewardState.ArsRewarded:
			m_goProcess.Value = false;
			m_goReceive.Value = false;
			m_goFinish.Value = true;
			break;
		default:
			m_goProcess.Value = false;
			m_goReceive.Value = true;
			m_goFinish.Value = false;
			break;
		}
	}

	private void onClick_Reward()
	{
		m_onClickRewardCallBack?.Invoke(m_eventReawardState.reward_group_id);
	}

	private void OnClickClaimableIcon(LuaTable _)
	{
		onClick_Reward();
	}

	public static CellIconCircle.STATE GetRewardState(ActivityRewardState rewardState)
	{
		return rewardState switch
		{
			ActivityRewardState.ArsFinish => CellIconCircle.STATE.CLAIMABLE, 
			ActivityRewardState.ArsRewarded => CellIconCircle.STATE.CLAIMED, 
			_ => CellIconCircle.STATE.NORMAL, 
		};
	}
}
