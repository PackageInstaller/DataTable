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
		int count = BattleStaticVar.mainBattle._0024LuC().Count;
		int childCount = m_itemContent.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = m_itemContent.GetChild(i).gameObject;
			GameObject gameObject2 = m_noticeFxState.transform.GetChild(i).gameObject;
			m_backFxStateCtrl.transform.GetChild(i).SetActiveSafely(i < count);
			if (i >= count)
			{
				gameObject2.SetActiveSafely(_1: false);
				gameObject.SetActiveSafely(_1: false);
			}
			else
			{
				gameObject2.SetActiveSafely(_1: true);
				gameObject.SetActiveSafely(_1: true);
				m_talismanItemCtrls.Add(GameObjectUtility.AddControllerToGameObject<BattleTalismanItemUICtrl>(gameObject));
			}
		}
		Singleton<EventManager>.Instance._0024nNb<BattleActorInfo>(EventID.BattleFocusActor, OnActorFocus);
	}

	public override void Clear()
	{
		base.Clear();
		Singleton<EventManager>.Instance._0024PNb<BattleActorInfo>(EventID.BattleFocusActor, OnActorFocus);
	}

	public void UpdateView(int _1)
	{
		BattleBase mainBattle = BattleStaticVar.mainBattle;
		List<int> list = mainBattle._0024LuC();
		bool flag = !list.IsNullOrEmpty();
		gameObject.SetActiveSafely(flag);
		if (flag)
		{
			for (int i = 0; i < m_talismanItemCtrls.Count; i++)
			{
				ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ((i < list.Count) ? ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(list.get_Item(i)) : null);
				BattleTalismanItemUICtrl battleTalismanItemUICtrl = m_talismanItemCtrls.get_Item(i);
				bool _2 = false;
				int num = ((configDataSixXuanXuTalismanInfo != null) ? mainBattle._0024puC(configDataSixXuanXuTalismanInfo.ID, out _2) : 0);
				battleTalismanItemUICtrl.UpdateView(configDataSixXuanXuTalismanInfo, num, _2);
			}
		}
	}

	public void ShowNoticeBaseValue(bool _1, BattleActorChar _1, bool _1)
	{
		if (_1)
		{
			BattleBase mainBattle = BattleStaticVar.mainBattle;
			if (!_1)
			{
				m_curRateValue = (float)mainBattle._0024IuC(_1) / 10000f;
			}
			m_noticeValueText.SetTextSafely($"X{m_curRateValue:F1}");
			m_noticeState.SetToUIStateExtra("Show", false, false);
		}
		else
		{
			m_noticeState.SetToUIStateExtra("Close", true, false);
		}
		m_noticeFxState.SetToUIStateExtra("0", true, false);
		m_backFxStateCtrl.SetToUIStateExtra("0", true, false);
	}

	public void ShowNotice(SixXuanXuTalismanRateInfo _1, Action<bool> _1)
	{
		int num = BattleStaticVar.mainBattle._0024LuC().IndexOf(_1.m_talismanId);
		m_talismanItemCtrls.GetValueSafely(num)?.ShowNotice(_1.m_modifyDamageRate, _1);
		m_noticeFxState.SetToUIStateExtra((num + 1).ToString());
		SetNoticeFinalDamageRate(_1.m_finalDamageRate);
		if (_1.m_modifyDamageRate > 0)
		{
			string text = "1";
			if (_1.m_finalDamageRate >= 15000 && _1.m_finalDamageRate < 18000)
			{
				text = "2";
			}
			else if (_1.m_finalDamageRate >= 19000)
			{
				text = "3";
			}
			m_noticeState.SetToUIStateExtra(text);
		}
	}

	public void UpdateTaskCount(int _1, int _1, bool _1, bool _1, Action<bool> _1)
	{
		int num = -1;
		BattleTalismanItemUICtrl battleTalismanItemUICtrl = null;
		foreach (BattleTalismanItemUICtrl talismanItemCtrl in m_talismanItemCtrls)
		{
			num++;
			if (talismanItemCtrl.ConfigId == _1)
			{
				battleTalismanItemUICtrl = talismanItemCtrl;
				break;
			}
		}
		if (battleTalismanItemUICtrl == null)
		{
			_1?.Invoke(obj: true);
			return;
		}
		battleTalismanItemUICtrl.UpdateTaskCount(_1);
		if (_1)
		{
			battleTalismanItemUICtrl.ShowDerivedTalisman();
			m_backFxStateCtrl.SetToUIStateExtra((num + 1).ToString(), _1, _1: true, _1);
		}
		else
		{
			_1?.Invoke(obj: true);
		}
	}

	public void ResetTaskState()
	{
		m_backFxStateCtrl.SetToUIStateExtra("0", true);
		foreach (BattleTalismanItemUICtrl talismanItemCtrl in m_talismanItemCtrls)
		{
			talismanItemCtrl.ResetTaskState();
		}
	}

	private void SetNoticeFinalDamageRate(int _1)
	{
		m_curRateValue = (float)_1 / 10000f;
		m_noticeValueText.SetTextSafely($"X{m_curRateValue:F1}");
	}

	private void OnActorFocus(BattleActorInfo _1)
	{
		if (m_talismanItemCtrls.IsNullOrEmpty())
		{
			return;
		}
		if (_1 == null)
		{
			foreach (BattleTalismanItemUICtrl talismanItemCtrl in m_talismanItemCtrls)
			{
				talismanItemCtrl.ShowPredictHighLight(_1: false);
			}
			return;
		}
		BattleActorChar battleActor = _1.BattleActor;
		if (battleActor == null)
		{
			return;
		}
		BattleBase mainBattle = BattleStaticVar.mainBattle;
		if (m_talismanIds == null)
		{
			m_talismanIds = new List<int>();
		}
		ActorSkillBase actorSkillBase = null;
		BattleGrid battleGrid = null;
		BattleGrid battleGrid2 = null;
		if (Singleton<BattleModeHandler>.Instance != null)
		{
			actorSkillBase = Singleton<BattleModeHandler>.Instance.CastSkillInfo;
			battleGrid = mainBattle._0024xwA(Singleton<BattleModeHandler>.Instance.SkillTarget);
			battleGrid2 = mainBattle._0024xwA(Singleton<BattleModeHandler>.Instance.TargetGrid);
		}
		mainBattle._0024kuC(battleActor, actorSkillBase, battleGrid, battleGrid2, out m_talismanIds);
		foreach (int configId in m_talismanIds)
		{
			m_talismanItemCtrls.Find((BattleTalismanItemUICtrl battleTalismanItemUICtrl) => battleTalismanItemUICtrl.IsThisTalisman(configId))?.ShowPredictHighLight(_1: true);
		}
	}

	private void OnBtnClick()
	{
		List<int> list = BattleStaticVar.mainBattle._0024LuC();
		SixXuanXuTalismanPopUpUITask.ShowCarryTalismanList(null, list);
	}
}
