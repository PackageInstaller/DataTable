using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellNameIntroWnd : UIModule
{
	protected const string TXT_TITTLE = "txt_tittle";

	protected const string TXT_DESC = "txt_desc";

	protected const string BTN_TEST = "btn_test";

	protected const string ALPHA_ARROW = "alpha_arrow";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTittle;

	protected LHyperTextBinderWrap<string> m_txtDesc;

	protected LButtonBinderWrap<UnityAction> m_btnTest;

	protected CanvasGroupBinderWrapFloat m_alphaArrow;

	protected const string CONTENT_SIZE_CHANGE_LISTENER = "contentSizeChangeListener";

	protected const string TRANS_ARROW = "trans_arrow";

	protected const string ANIM = "anim";

	protected UISizeChangeListener m_contentSizeChangeListener;

	protected RectTransform m_transArrow;

	protected Animation m_anim;

	private RectTransform mRectTrans;

	private int mIntroId;

	private int mIntroIndex;

	private int mArrowPosType;

	private float mWndWidth;

	private float mWndHeight;

	private float arrow_offset_Y = 40f;

	private Action<int, float> mOnContentSizeChangeCb;

	private TimerComponent m_timer;

	private string mTimer_PlayOutAnim = "mTimer_PlayOutAnim";

	public override void BindComponent()
	{
		base.BindComponent();
		m_contentSizeChangeListener = bind.GetComponent<UISizeChangeListener>("contentSizeChangeListener");
		m_transArrow = bind.GetComponent<RectTransform>("trans_arrow");
		m_anim = bind.GetComponent<Animation>("anim");
		m_txtTittle = new LTextMeshProUGUIBinderWrap<string>("txt_tittle", bind);
		m_txtDesc = new LHyperTextBinderWrap<string>("txt_desc", bind);
		m_btnTest = new LButtonBinderWrap<UnityAction>("btn_test", bind);
		m_alphaArrow = new CanvasGroupBinderWrapFloat("alpha_arrow", bind);
	}

	public override void Created()
	{
		m_btnTest.Add = OnClickBtn;
		mRectTrans = gameObject.GetComponent<RectTransform>();
		mWndWidth = mRectTrans.rect.width;
		mWndHeight = mRectTrans.rect.height;
		m_contentSizeChangeListener.RegisterOnSizeChangeFunc(OnContentSizeChanged);
		m_timer = AddComponent<TimerComponent>();
		if (m_timer.FindTimer(mTimer_PlayOutAnim))
		{
			m_timer.RemoveTimer(mTimer_PlayOutAnim);
		}
	}

	public override void OnClose()
	{
		m_btnTest.Remove = OnClickBtn;
		m_contentSizeChangeListener.UnregisterOnSizeChangeFunc();
		if (m_timer.FindTimer(mTimer_PlayOutAnim))
		{
			m_timer.RemoveTimer(mTimer_PlayOutAnim);
		}
	}

	public void SetInfoData(int introIndex, int introId, int arrowPosType, Action<int, float> onSizeChangeCb = null)
	{
		mIntroId = introId;
		mIntroIndex = introIndex;
		mArrowPosType = arrowPosType;
		mOnContentSizeChangeCb = onSizeChangeCb;
		TDCommonAnnotation data = TDBaseTable<TDCommonAnnotationTable, TDCommonAnnotation, int>.GetData(introId);
		if (data != null)
		{
			m_txtTittle.Value = data.name.value;
			m_txtDesc.Value = data.desc.value;
		}
		else
		{
			m_txtTittle.Value = "";
			m_txtDesc.Value = "";
		}
		if (mArrowPosType != -1)
		{
			SetArrowPos(mArrowPosType);
		}
		else
		{
			ToggleShowArrow(toggle: false);
		}
		m_contentSizeChangeListener.SyncSize();
	}

	public void RefreshArrowPos()
	{
		if (mArrowPosType != -1)
		{
			SetArrowPos(mArrowPosType);
		}
		else
		{
			ToggleShowArrow(toggle: false);
		}
	}

	private void OnContentSizeChanged(float sizeX, float sizeY)
	{
		if (mOnContentSizeChangeCb != null)
		{
			mOnContentSizeChangeCb(mIntroIndex, sizeY);
			RefreshArrowPos();
		}
	}

	public void SetArrowPos(int posType)
	{
		mWndWidth = mRectTrans.rect.width;
		mWndHeight = mRectTrans.rect.height;
		ToggleShowArrow(toggle: true);
		switch (posType)
		{
		case 0:
			m_transArrow.localScale = new Vector3(-1f, 1f, 1f);
			m_transArrow.anchoredPosition = new Vector2((0f - mWndWidth) / 2f, 0f - arrow_offset_Y);
			break;
		case 1:
			m_transArrow.localScale = new Vector3(-1f, 1f, 1f);
			m_transArrow.anchoredPosition = new Vector2((0f - mWndWidth) / 2f, 0f - mWndHeight + arrow_offset_Y);
			break;
		case 2:
			m_transArrow.localScale = new Vector3(1f, 1f, 1f);
			m_transArrow.anchoredPosition = new Vector2(mWndWidth / 2f, 0f - arrow_offset_Y);
			break;
		case 3:
			m_transArrow.localScale = new Vector3(1f, 1f, 1f);
			m_transArrow.anchoredPosition = new Vector2(mWndWidth / 2f, 0f - mWndHeight + arrow_offset_Y);
			break;
		}
	}

	private void ToggleShowArrow(bool toggle)
	{
		float value = 1f;
		if (!toggle)
		{
			value = 0f;
		}
		m_alphaArrow.Value = value;
	}

	public void PlayEnterAnim()
	{
		string enterAnimName = GetEnterAnimName();
		AnimationState animationState = m_anim.get_Item(enterAnimName);
		if (!(animationState == null))
		{
			m_anim.Stop();
			animationState.enabled = true;
			animationState.speed = 1f;
			animationState.weight = 1f;
			m_anim.Play(enterAnimName);
			animationState.time = 0f;
		}
	}

	private string GetEnterAnimName()
	{
		if (mArrowPosType == -1)
		{
			return "anim_NameIntroduce_in";
		}
		return "anim_NameIntroduce_arrow_in";
	}

	public void StopAnim()
	{
		if (!(m_anim == null))
		{
			m_anim.Stop();
		}
	}

	public void PlayOutAnim()
	{
		if (mArrowPosType != -1)
		{
			m_anim.Play("anim_NameIntroduce_arrow_out");
		}
		else
		{
			m_anim.Play("anim_NameIntroduce_out");
		}
	}

	public void PlayOutAnimWithCb(Action<int> callback = null)
	{
		PlayOutAnim();
		int capturedId = mIntroId;
		if (m_timer.FindTimer(mTimer_PlayOutAnim))
		{
			m_timer.RemoveTimer(mTimer_PlayOutAnim);
		}
		m_timer.AddTimerOnce(mTimer_PlayOutAnim, (float time) =>
		{
			callback?.Invoke(capturedId);
		}, 0.167f);
	}

	private void OnClickBtn()
	{
	}
}
