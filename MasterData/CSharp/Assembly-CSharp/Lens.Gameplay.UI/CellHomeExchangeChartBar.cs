using System;
using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellHomeExchangeChartBar : UIModule
{
	protected const string NUM = "num";

	protected const string DATE = "date";

	protected const string ACTIVE_INCOME = "active_income";

	protected const string ACTIVE_NUM = "active_num";

	protected LTextMeshProUGUIBinderWrap<string> m_num;

	protected LTextMeshProUGUIBinderWrap<string> m_date;

	protected GameObjectBinderWrapBool m_activeIncome;

	protected GameObjectBinderWrapBool m_activeNum;

	protected const string ROOT_CONTENT = "rootContent";

	protected const string RECT_EXTRA = "rect_extra";

	protected const string RECT_YESTERDAY = "rect_Yesterday";

	protected const string RECT_EMPTY = "rect_Empty";

	protected const string RECT_PAST = "rect_Past";

	protected const string TXT_INCOME_NUM = "txt_IncomeNum";

	protected const string ANI_ICON_INCOME = "ani_IconIncome";

	protected LContentSizeFitterWithMax m_rootContent;

	protected RectTransform m_rectExtra;

	protected RectTransform m_rectYesterday;

	protected RectTransform m_rectEmpty;

	protected RectTransform m_rectPast;

	protected LTextMeshProUGUI m_txtIncomeNum;

	protected Animation m_aniIconIncome;

	private const float maxHeight = 236.34f;

	private const float fixedHeight = 63.660004f;

	private const float minExtraHeight = 7f;

	private Sequence _sequence;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rootContent = bind.GetComponent<LContentSizeFitterWithMax>("rootContent");
		m_rectExtra = bind.GetComponent<RectTransform>("rect_extra");
		m_rectYesterday = bind.GetComponent<RectTransform>("rect_Yesterday");
		m_rectEmpty = bind.GetComponent<RectTransform>("rect_Empty");
		m_rectPast = bind.GetComponent<RectTransform>("rect_Past");
		m_txtIncomeNum = bind.GetComponent<LTextMeshProUGUI>("txt_IncomeNum");
		m_aniIconIncome = bind.GetComponent<Animation>("ani_IconIncome");
		m_num = new LTextMeshProUGUIBinderWrap<string>("num", bind);
		m_date = new LTextMeshProUGUIBinderWrap<string>("date", bind);
		m_activeIncome = new GameObjectBinderWrapBool("active_income", bind);
		m_activeNum = new GameObjectBinderWrapBool("active_num", bind);
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		base.OnClose();
		if (_sequence != null)
		{
			_sequence.Kill();
		}
	}

	public void Refresh(int num, int extraNum, DateTime dateTime, int maxNum)
	{
		if (_sequence == null)
		{
			_sequence.Kill();
		}
		PageHomeExchangeIncomeHistory page = parent as PageHomeExchangeIncomeHistory;
		int num2 = TDGameExtend.intVal(TDGameTable.GetData("DAILY_REFRESH_TIME")) * 3600;
		DateTime time = TimeUtility.TimestampToDateTime(TimeUtility.Now - (double)num2);
		DateTime time2 = dateTime.AddDays(1.0);
		bool flag = TimeUtility.IsSameDay(time, time2);
		if (num == 0)
		{
			m_activeNum.Value = false;
			m_rectEmpty.ActiveTrans(isActive: true);
			m_rectYesterday.ActiveTrans(isActive: false);
			m_rectExtra.ActiveTrans(isActive: false);
			m_rectPast.ActiveTrans(isActive: false);
			m_rootContent.maxHeight = 300f;
			if (flag)
			{
				page.SetIncomeText(0);
			}
		}
		else
		{
			m_activeNum.Value = true;
			m_activeIncome.Value = flag;
			m_rectEmpty.ActiveTrans(isActive: false);
			m_rectYesterday.ActiveTrans(flag);
			m_rectExtra.ActiveTrans(flag && extraNum > 0);
			m_rectPast.ActiveTrans(!flag);
			if (flag)
			{
				m_rectExtra.sizeDelta = new Vector2(m_rectExtra.sizeDelta.x, 0f);
				m_rootContent.maxHeight = 63.660004f;
				m_txtIncomeNum.SetText("{0}", 0f);
				page.SetIncomeText(0);
				m_aniIconIncome.Play("anim_home_exchange_history_cell_yesterday");
				_sequence = DOTween.Sequence();
				_sequence.SetTarget(this);
				GameAudioManager.PlaySound("Play_SFX_System_UI_Exchange_Report_01");
				float currentNum = 0f;
				float num3 = Mathf.Max(236.34f * ((float)(num - extraNum) / (float)maxNum), 7f);
				TweenerCore<float, float, FloatOptions> t = DOTween.To(() => m_rootContent.maxHeight, (float x) =>
				{
					m_rootContent.maxHeight = x;
				}, 63.660004f + num3, 0.633f);
				t.SetEase(Ease.InOutSine);
				_sequence.Insert(0f, t);
				_sequence.Insert(0f, DOTween.To(() => currentNum, (float x) =>
				{
					currentNum = x;
					m_txtIncomeNum.SetText("{0}", (int)currentNum);
					page.SetIncomeText((int)currentNum);
				}, num - extraNum, 0.633f).SetEase(Ease.InOutSine));
				if (extraNum > 0)
				{
					float num4 = Mathf.Max(236.34f * ((float)extraNum / (float)maxNum) + 4f, 7f);
					TweenerCore<Vector2, Vector2, VectorOptions> t2 = m_rectExtra.DOSizeDelta(new Vector2(m_rectExtra.sizeDelta.x, num4), 0.4f);
					t2.SetEase(Ease.OutQuart);
					TweenerCore<float, float, FloatOptions> t3 = DOTween.To(() => m_rootContent.maxHeight, (float x) =>
					{
						m_rootContent.maxHeight = x;
					}, 63.660004f + num3 + num4, 0.4f);
					t3.SetEase(Ease.OutQuart);
					_sequence.Insert(1.133f, t3);
					_sequence.Insert(1.133f, t2);
					_sequence.InsertCallback(1.133f, () =>
					{
						GameAudioManager.PlaySound("Play_SFX_System_UI_Exchange_Report_02");
					});
					_sequence.Insert(1.133f, DOTween.To(() => currentNum, (float x) =>
					{
						currentNum = x;
						m_txtIncomeNum.SetText("{0}", (int)currentNum);
						page.SetIncomeText((int)currentNum);
					}, num, 0.4f).SetEase(Ease.InOutSine));
					_sequence.InsertCallback(1.4f, () =>
					{
						m_aniIconIncome.Play("anim_home_exchange_history_cell_percent");
						GameAudioManager.PlaySound("Play_SFX_System_UI_Exchange_Report_03");
						page.SetIncomeChangeMark(show: true);
					});
				}
				else
				{
					_sequence.InsertCallback(0.6f, () =>
					{
						page.SetIncomeChangeMark(show: true);
					});
				}
			}
			else
			{
				m_rootContent.maxHeight = 63.660004f + 236.34f * ((float)num / (float)maxNum);
				m_num.Value = num.ToString();
			}
		}
		m_date.Value = $"{dateTime.Month}.{dateTime.Day}";
	}
}
