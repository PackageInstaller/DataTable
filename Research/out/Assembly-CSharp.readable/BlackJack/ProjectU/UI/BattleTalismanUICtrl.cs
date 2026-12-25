using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleTalismanUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_clickBtn;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_itemContent;

	[AutoBind("./Notic", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_noticeState;

	[AutoBind("./Notic/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_noticeValueText;

	[AutoBind("./NoticeFxGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_noticeFxState;

	[AutoBind("./BackFxGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_backFxStateCtrl;

	private readonly List<BattleTalismanItemUICtrl> m_talismanItemCtrls = new List<BattleTalismanItemUICtrl>();

	private List<int> m_talismanIds;

	private float m_curRateValue;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickBtn.OnClick.AddListener(OnBtnClick);
		int count = BattleStaticVar.mainBattle._0024OZC().Count;
		int childCount = m_itemContent.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject p = m_itemContent.GetChild(i).gameObject;
			GameObject p2 = m_noticeFxState.transform.GetChild(i).gameObject;
			m_backFxStateCtrl.transform.GetChild(i).SetActiveSafely(i < count);
			if (i >= count)
			{
				p2.SetActiveSafely(p2: false);
				p.SetActiveSafely(p2: false);
			}
			else
			{
				p2.SetActiveSafely(p2: true);
				p.SetActiveSafely(p2: true);
				m_talismanItemCtrls.Add(GameObjectUtility.AddControllerToGameObject<BattleTalismanItemUICtrl>(p));
			}
		}
		Singleton<EventManager>.Instance._0024Wob<BattleActorInfo>(EventID.BattleFocusActor, OnActorFocus);
	}

	public override void Clear()
	{
		base.Clear();
		Singleton<EventManager>.Instance._0024zob<BattleActorInfo>(EventID.BattleFocusActor, OnActorFocus);
	}

	public void UpdateView(int p1)
	{
		BattleBase mainBattle = BattleStaticVar.mainBattle;
		List<int> list = mainBattle._0024OZC();
		bool flag = !list.IsNullOrEmpty();
		gameObject.SetActiveSafely(flag);
		if (flag)
		{
			for (int i = 0; i < m_talismanItemCtrls.Count; i++)
			{
				ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ((i < list.Count) ? ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(list.get_Item(i)) : null);
				BattleTalismanItemUICtrl battleTalismanItemUICtrl = m_talismanItemCtrls.get_Item(i);
				bool p2 = false;
				int p3 = ((configDataSixXuanXuTalismanInfo != null) ? mainBattle._0024sZC(configDataSixXuanXuTalismanInfo.ID, out p2) : 0);
				battleTalismanItemUICtrl.UpdateView(configDataSixXuanXuTalismanInfo, p3, p2);
			}
		}
	}

	public void ShowNoticeBaseValue(bool p1, BattleActorChar p2, bool p3)
	{
		if (p1)
		{
			BattleBase mainBattle = BattleStaticVar.mainBattle;
			if (!p3)
			{
				m_curRateValue = (float)mainBattle._0024LZC(p2) / 10000f;
			}
			m_noticeValueText.SetTextSafely($"X{m_curRateValue:F1}");
			m_noticeState.SetToUIStateExtra("Show", p2: false, p3: false);
		}
		else
		{
			m_noticeState.SetToUIStateExtra("Close", p2: true, p3: false);
		}
		m_noticeFxState.SetToUIStateExtra("0", p2: true, p3: false);
		m_backFxStateCtrl.SetToUIStateExtra("0", p2: true, p3: false);
	}

	public void ShowNotice(SixXuanXuTalismanRateInfo p1, Action<bool> p2)
	{
		int num = BattleStaticVar.mainBattle._0024OZC().IndexOf(p1.m_talismanId);
		m_talismanItemCtrls.GetValueSafely(num)?.ShowNotice(p1.m_modifyDamageRate, p2);
		m_noticeFxState.SetToUIStateExtra((num + 1).ToString());
		SetNoticeFinalDamageRate(p1.m_finalDamageRate);
		if (p1.m_modifyDamageRate > 0)
		{
			string p3 = "1";
			if (p1.m_finalDamageRate >= 15000 && p1.m_finalDamageRate < 18000)
			{
				p3 = "2";
			}
			else if (p1.m_finalDamageRate >= 19000)
			{
				p3 = "3";
			}
			m_noticeState.SetToUIStateExtra(p3);
		}
	}

	public void UpdateTaskCount(int p1, int p2, bool p3, bool p4, Action<bool> p5)
	{
		int num = -1;
		BattleTalismanItemUICtrl battleTalismanItemUICtrl = null;
		foreach (BattleTalismanItemUICtrl talismanItemCtrl in m_talismanItemCtrls)
		{
			num++;
			if (talismanItemCtrl.ConfigId == p1)
			{
				battleTalismanItemUICtrl = talismanItemCtrl;
				break;
			}
		}
		if (battleTalismanItemUICtrl == null)
		{
			p5?.Invoke(obj: true);
			return;
		}
		battleTalismanItemUICtrl.UpdateTaskCount(p2);
		if (p3)
		{
			battleTalismanItemUICtrl.ShowDerivedTalisman();
			m_backFxStateCtrl.SetToUIStateExtra((num + 1).ToString(), p4, p3: true, p5);
		}
		else
		{
			p5?.Invoke(obj: true);
		}
	}

	public void ResetTaskState()
	{
		m_backFxStateCtrl.SetToUIStateExtra("0", p2: true);
		foreach (BattleTalismanItemUICtrl talismanItemCtrl in m_talismanItemCtrls)
		{
			talismanItemCtrl.ResetTaskState();
		}
	}

	private void SetNoticeFinalDamageRate(int p1)
	{
		m_curRateValue = (float)p1 / 10000f;
		m_noticeValueText.SetTextSafely($"X{m_curRateValue:F1}");
	}

	private void OnActorFocus(BattleActorInfo p1)
	{
		if (m_talismanItemCtrls.IsNullOrEmpty())
		{
			return;
		}
		foreach (BattleTalismanItemUICtrl talismanItemCtrl in m_talismanItemCtrls)
		{
			talismanItemCtrl.ShowPredictHighLight(p1: false);
		}
		if (p1 == null)
		{
			return;
		}
		BattleActorChar battleActor = p1.BattleActor;
		if (battleActor == null)
		{
			return;
		}
		BattleBase mainBattle = BattleStaticVar.mainBattle;
		if (m_talismanIds == null)
		{
			m_talismanIds = new List<int>();
		}
		ActorSkillBase p2 = null;
		BattleGrid p3 = null;
		BattleGrid p4 = null;
		if (Singleton<BattleModeHandler>.Instance != null)
		{
			p2 = Singleton<BattleModeHandler>.Instance.CastSkillInfo;
			p3 = mainBattle._0024SWA(Singleton<BattleModeHandler>.Instance.SkillTarget);
			p4 = mainBattle._0024SWA(Singleton<BattleModeHandler>.Instance.TargetGrid);
		}
		mainBattle._0024nZC(battleActor, p2, p3, p4, out m_talismanIds);
		foreach (int configId in m_talismanIds)
		{
			m_talismanItemCtrls.Find((BattleTalismanItemUICtrl battleTalismanItemUICtrl) => battleTalismanItemUICtrl.IsThisTalisman(configId))?.ShowPredictHighLight(p1: true);
		}
	}

	private void OnBtnClick()
	{
		List<int> p = BattleStaticVar.mainBattle._0024OZC();
		SixXuanXuTalismanPopUpUITask.ShowCarryTalismanList(null, p);
	}
}
