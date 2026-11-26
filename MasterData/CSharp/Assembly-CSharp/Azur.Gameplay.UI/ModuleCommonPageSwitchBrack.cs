using System;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class ModuleCommonPageSwitchBrack : UIModule
{
	protected const string GO_PREVIOUS = "go_previous";

	protected const string GO_NEXT = "go_next";

	protected const string BTN_PREVIOUS = "btn_previous";

	protected const string BTN_NEXT = "btn_next";

	protected const string TXT_CUR_NUM = "txt_curNum";

	protected const string TXT_TOTAL_NUM = "txt_totalNum";

	protected const string PREVIOUS_DISABLE = "previous_disable";

	protected const string NEXT_DISABLE = "next_disable";

	protected GameObjectBinderWrapBool m_goPrevious;

	protected GameObjectBinderWrapBool m_goNext;

	protected LButtonBinderWrap<UnityAction> m_btnPrevious;

	protected LButtonBinderWrap<UnityAction> m_btnNext;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurNum;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTotalNum;

	protected GameObjectBinderWrapBool m_previousDisable;

	protected GameObjectBinderWrapBool m_nextDisable;

	protected const string ANIM_INFO = "anim_info";

	protected const string PREVIOUS_BTN = "previousBtn";

	protected const string NEXT_BTN = "nextBtn";

	protected Animation m_animInfo;

	protected LButton m_previousBtn;

	protected LButton m_nextBtn;

	private int m_curPageNum;

	private int m_totalPageNum;

	private Action<int> m_onChangePage;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animInfo = bind.GetComponent<Animation>("anim_info");
		m_previousBtn = bind.GetComponent<LButton>("previousBtn");
		m_nextBtn = bind.GetComponent<LButton>("nextBtn");
		m_goPrevious = new GameObjectBinderWrapBool("go_previous", bind);
		m_goNext = new GameObjectBinderWrapBool("go_next", bind);
		m_btnPrevious = new LButtonBinderWrap<UnityAction>("btn_previous", bind);
		m_btnNext = new LButtonBinderWrap<UnityAction>("btn_next", bind);
		m_txtCurNum = new LTextMeshProUGUIBinderWrap<string>("txt_curNum", bind);
		m_txtTotalNum = new LTextMeshProUGUIBinderWrap<string>("txt_totalNum", bind);
		m_previousDisable = new GameObjectBinderWrapBool("previous_disable", bind);
		m_nextDisable = new GameObjectBinderWrapBool("next_disable", bind);
	}

	public override void Created()
	{
		m_btnPrevious.Add = OnClickPrevious;
		m_btnNext.Add = OnClickNext;
	}

	public override void Destroy()
	{
		base.Destroy();
		m_btnPrevious.Remove = OnClickPrevious;
		m_btnNext.Remove = OnClickNext;
	}

	private void PlayForce(Animation animation, string clipName)
	{
		animation.Stop(clipName);
		animation.get_Item(clipName).time = 0f;
		animation.Play(clipName);
	}

	private void OnClickPrevious()
	{
		if (m_curPageNum > 1)
		{
			m_curPageNum--;
			PlayForce(m_animInfo, "anim_pageswitch_toPrev");
			NewOrResetTimer("switchPre", (float go) =>
			{
				SetPage();
			}, 0.1f);
		}
	}

	private void OnClickNext()
	{
		if (m_curPageNum < m_totalPageNum)
		{
			m_curPageNum++;
			PlayForce(m_animInfo, "anim_pageswitch_toNext");
			NewOrResetTimer("switchNext", (float go) =>
			{
				SetPage();
			}, 0.1f);
		}
	}

	public void SetData(int totalPage, Action<int> onChangePage)
	{
		m_totalPageNum = totalPage;
		m_onChangePage = onChangePage;
		m_curPageNum = 1;
		m_txtTotalNum.Value = m_totalPageNum.ToString();
		SetPage(invoke: false);
	}

	public int GetCurPageNum()
	{
		return m_curPageNum;
	}

	public void ResetPage()
	{
		m_curPageNum = 0;
		m_totalPageNum = 0;
		SetPage(invoke: false);
	}

	private void SetPage(bool invoke = true)
	{
		bool flag = m_curPageNum > 1;
		bool flag2 = m_curPageNum < m_totalPageNum;
		m_goPrevious.Value = flag;
		m_previousDisable.Value = !flag;
		m_goNext.Value = flag2;
		m_nextDisable.Value = !flag2;
		if (invoke)
		{
			m_onChangePage?.Invoke(m_curPageNum);
		}
		m_txtCurNum.Value = m_curPageNum.ToString();
	}
}
