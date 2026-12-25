using System;
using System.Collections;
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

public class BattleFirstHandUICtrl : UIControllerBase
{
	private readonly WaitForSeconds m_waitForSeconds05 = new WaitForSeconds(0.5f);

	private Coroutine m_updateRemainTimeCoroutine;

	private List<BattleFirstCardItemUI> m_cardItemCtrls = new List<BattleFirstCardItemUI>(4);

	public Action<int> ActionOnCardClick;

	public Action<int> ActionOnCardDetailBtnClick;

	public BattleCardCharInfoUI m_battleCardCharInfoUI;

	public BattleCardSpellInfoUI m_battleCardSpellInfoUI;

	public BattleCardYokaiInfoUI m_battleCardYokaiInfoUI;

	public SkillDescUIController m_skillDescUIController;

	private BattleTeamUIController m_battleTeamUIController;

	private GameObject[] m_textGroupArray = new GameObject[4];

	private BattleFirstHandUITask.SelectType m_selectType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/Detail/TopGroup/TextGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_textGroup1;

	[AutoBind("./Root/Detail/TopGroup/TextGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_textGroup2;

	[AutoBind("./Root/Detail/TopGroup/TextGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_textGroup3;

	[AutoBind("./Root/Detail/TopGroup/TextGroup4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_textGroup4;

	[AutoBind("./Root/Detail/BottomButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bottomBtnState;

	[AutoBind("./Root/Detail/BottomButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	[AutoBind("./Root/Detail/BottomButtonGroup/ReplaceButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_replaceButton;

	[AutoBind("./Root/Detail/BottomButtonGroup/ReadyTips", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_readyTipsStateCtrl;

	[AutoBind("./Root/Detail/CenterItemGroup/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy1;

	[AutoBind("./Root/Detail/CenterItemGroup/Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy2;

	[AutoBind("./Root/Detail/CenterItemGroup/Dummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy3;

	[AutoBind("./Root/Detail/CenterItemGroup/Dummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy4;

	[AutoBind("./Root/CardDetailDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardDetailUIRoot;

	[AutoBind("./Root/Detail/RemindTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_remindGroup;

	[AutoBind("./Root/Detail/RemindTextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tipText;

	[AutoBind("./Root/Detail/RivalAction", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_remainTimeRoot;

	[AutoBind("./Root/Detail/RivalAction/TextGroup/TextNum1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remainTimeText;

	[AutoBind("./Root/Detail/RivalAction/TextGroup/TextNum1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_remainTimeStateCtrl;

	[AutoBind("./Root/TeamDummy", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_teamUIDummy;

	public event Action<BattleCardDetailInfoUIBase> EventOnCardDetailUIClose;

	public event Action EventOnPvpTimeOut;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitCardDummy();
		InitCardDetailUI();
		m_textGroupArray[0] = m_textGroup1;
		m_textGroupArray[1] = m_textGroup2;
		m_textGroupArray[2] = m_textGroup3;
		m_textGroupArray[3] = m_textGroup4;
	}

	public UIProcess CreateUIProcess(bool p1, bool p2, bool p3 = true)
	{
		if (p1)
		{
			for (int i = 0; i < m_textGroupArray.Length; i++)
			{
				m_textGroupArray[i].SetActiveSafely(p3);
				if ((p2 && i > 1) || (!p2 && i < 2))
				{
					m_textGroupArray[i].SetActiveSafely(p2: false);
				}
			}
		}
		CommonUIStateController mainStateCtrl = m_mainStateCtrl;
		string p4;
		if (p2)
		{
			p4 = (p1 ? "FirstHandShow" : "FirstHandClose");
		}
		else
		{
			p4 = (p1 ? "SecondHandShow" : "SecondHandClose");
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(mainStateCtrl, p4);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = null;
		if (p1 && !p2 && !BattleStaticVar.isInMainBattleState && BattleStaticVar.mainBattle._0024GYC(BattleStaticVar.hostTeamControllerId))
		{
			uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_mainStateCtrl, "LayoutChange");
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo, uIPlayingEffectInfo2);
	}

	public UIProcess HideOldCardsUIProcess(List<int> p1)
	{
		UIPlayingEffectInfo[] array = new UIPlayingEffectInfo[p1.Count];
		for (int i = 0; i < p1.Count; i++)
		{
			array[i] = new UIPlayingEffectInfo(m_cardItemCtrls.get_Item(p1.get_Item(i)).m_mainUIState, "Disappear", p3: false, p4: true);
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, array);
	}

	public UIProcess ShowNewCardsUIProcess(List<int> p1)
	{
		UIPlayingEffectInfo[] array = new UIPlayingEffectInfo[p1.Count];
		for (int i = 0; i < p1.Count; i++)
		{
			array[i] = new UIPlayingEffectInfo(m_cardItemCtrls.get_Item(p1.get_Item(i)).m_mainUIState, "Appear", p3: false, p4: true);
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, array);
	}

	public UIProcess ShowSecondHandChangeUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, "LayoutChange");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshCards(List<int> p1)
	{
		for (int i = 0; i < p1.Count && i < m_cardItemCtrls.Count; i++)
		{
			BattleSouShenCard battleSouShenCard = BattleStaticVar.mainBattle._0024bWC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1.get_Item(i));
			m_cardItemCtrls.get_Item(i).UpdateItem(i, battleSouShenCard._0024hmA(), p3: true, 1, p5: false, p6: true, battleSouShenCard._0024imA());
			m_cardItemCtrls.get_Item(i).SetActiveSafely(p2: true);
		}
	}

	public void UpdateView(BattleFirstHandUITask.SelectType p1, List<int> p2, List<int> p3)
	{
		m_selectType = p1;
		switch (p1)
		{
		case BattleFirstHandUITask.SelectType.CardReplace:
			UpdateView4Replace(p2, p3);
			break;
		case BattleFirstHandUITask.SelectType.CardSelect:
			UpdateView4Select(p2, p3);
			break;
		}
		UpdateRemainTime();
		UpdateBattleTeamInfo();
	}

	private void UpdateView4Replace(List<int> p1, List<int> p2)
	{
		m_remindGroup.SetActiveSafely(p2: true);
		for (int i = 0; i < p1.Count && i < m_cardItemCtrls.Count; i++)
		{
			BattleSouShenCard battleSouShenCard = BattleStaticVar.mainBattle._0024bWC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1.get_Item(i));
			m_cardItemCtrls.get_Item(i).UpdateItem(i, battleSouShenCard._0024hmA(), p3: true, 1, p5: false, p6: true, battleSouShenCard._0024imA());
			m_cardItemCtrls.get_Item(i).SetActiveSafely(p2: true);
			if (p2.Contains(p1.get_Item(i)))
			{
				m_cardItemCtrls.get_Item(i).m_simpleItemCtrl.SetReplaceState();
			}
			else
			{
				m_cardItemCtrls.get_Item(i).m_simpleItemCtrl.SetNormalState();
			}
		}
		if (!BattleStaticVar.isInMainBattleState && BattleStaticVar.mainBattle._0024GYC(BattleStaticVar.hostTeamControllerId))
		{
			m_bottomBtnState.SetToUIStateExtra("ReadyTip");
			m_readyTipsStateCtrl.SetToUIStateExtra("Waiting");
		}
		else
		{
			m_bottomBtnState.SetToUIStateExtra((p2.Count > 0) ? "ReplaceButton" : "ConfirmButton");
		}
	}

	private void UpdateView4Select(List<int> p1, List<int> p2)
	{
		m_remindGroup.SetActiveSafely(p2: false);
		for (int i = 0; i < p1.Count && i < m_cardItemCtrls.Count; i++)
		{
			int num = p1.get_Item(i);
			m_cardItemCtrls.get_Item(i).UpdateItem(i, num, p3: true);
			m_cardItemCtrls.get_Item(i).SetActiveSafely(p2: true);
			if (p2.Contains(num))
			{
				m_cardItemCtrls.get_Item(i).m_simpleItemCtrl.SetSelectState(p1: true);
			}
			else
			{
				m_cardItemCtrls.get_Item(i).m_simpleItemCtrl.SetSelectState(p1: false);
			}
		}
		m_bottomBtnState.SetToUIStateExtra("ConfirmButton");
		if (p2.Count > 0)
		{
			m_bottomBtnState.SetActiveSafely(p2: true);
		}
		else
		{
			m_bottomBtnState.SetActiveSafely(p2: false);
		}
	}

	public override void Clear()
	{
		if (m_battleTeamUIController != null)
		{
			m_battleTeamUIController.Clear();
		}
		base.Clear();
	}

	private void UpdateRemainTime()
	{
		if (BattleHelper._0024Uvb())
		{
			m_remainTimeRoot.SetActiveSafely(p2: true);
			if (m_updateRemainTimeCoroutine != null)
			{
				StopCoroutine(m_updateRemainTimeCoroutine);
				m_updateRemainTimeCoroutine = null;
			}
			m_updateRemainTimeCoroutine = StartCoroutine(UpdateRemainTimeCoroutine());
		}
	}

	private IEnumerator UpdateRemainTimeCoroutine()
	{
		int timeoutTime = 0;
		if (m_selectType == BattleFirstHandUITask.SelectType.CardReplace)
		{
			timeoutTime = ConfigDataSouShenPVPConstInfo.ConstValue.FormationTimeout;
		}
		while (true)
		{
			int num;
			if (m_selectType == BattleFirstHandUITask.SelectType.CardReplace)
			{
				num = timeoutTime - (int)(GameStaticVar.playerContext.GetCurrServerTime() - new DateTime(BattleStaticVar.mainBattle._0024vfd())).TotalSeconds;
			}
			else
			{
				BattleUITask uITask = BattleUITask.GetUITask();
				num = ((uITask == null) ? ((int)(Singleton<BattleManager>.Instance.mainBattle._0024JZC() - GameStaticVar.playerContext.GetCurrServerTime()).TotalSeconds) : Mathf.CeilToInt(uITask.BattleActionTime));
			}
			if (num <= 0)
			{
				break;
			}
			m_remainTimeStateCtrl.SetToUIStateExtra((num <= 10) ? "Reciprocal" : "Normal", p2: false, p3: false);
			m_remainTimeText.text = num.ToString();
			yield return m_waitForSeconds05;
		}
		if (EventOnPvpTimeOut != null)
		{
			EventOnPvpTimeOut();
		}
	}

	private void OnCardClick(int p1, int p2)
	{
		if (ActionOnCardClick != null && p1 < 3)
		{
			ActionOnCardClick(p2);
		}
	}

	private void OnCardDetailBtnClick(int p1)
	{
		if (ActionOnCardDetailBtnClick != null)
		{
			ActionOnCardDetailBtnClick(p1);
		}
	}

	private void InitCardDetailUI()
	{
		m_tipText.text = StringTableId.StringTableId_SouShenChangeCard.GetString();
		m_battleCardCharInfoUI = BattleCardCharInfoUI.Create(m_cardDetailUIRoot.transform);
		m_battleCardCharInfoUI.SetActiveSafely(p2: false);
		m_battleCardCharInfoUI.EventOnCardDetailUIClose += (BattleCardDetailInfoUIBase p1) =>
		{
			if (EventOnCardDetailUIClose != null)
			{
				EventOnCardDetailUIClose(m_battleCardCharInfoUI);
			}
		};
		m_battleCardYokaiInfoUI = BattleCardYokaiInfoUI.Create(m_cardDetailUIRoot.transform);
		m_battleCardYokaiInfoUI.SetActiveSafely(p2: false);
		m_battleCardYokaiInfoUI.EventOnCardDetailUIClose += (BattleCardDetailInfoUIBase p1) =>
		{
			if (EventOnCardDetailUIClose != null)
			{
				EventOnCardDetailUIClose(m_battleCardYokaiInfoUI);
			}
		};
		m_battleCardSpellInfoUI = BattleCardSpellInfoUI.Create(m_cardDetailUIRoot.transform);
		m_battleCardSpellInfoUI.SetActiveSafely(p2: false);
		m_battleCardSpellInfoUI.EventOnCardDetailUIClose += (BattleCardDetailInfoUIBase p1) =>
		{
			if (EventOnCardDetailUIClose != null)
			{
				EventOnCardDetailUIClose(m_battleCardSpellInfoUI);
			}
		};
		m_skillDescUIController = SkillDescUIController.Create(m_cardDetailUIRoot.transform);
		m_skillDescUIController.SetActiveSafely(p2: false);
		m_battleCardCharInfoUI.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_skillDescUIController.m_quit.gameObject);
		m_battleCardYokaiInfoUI.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_skillDescUIController.m_quit.gameObject);
	}

	private void InitCardDummy()
	{
		GameObject cardGameObject = BattleFirstCardItemUI.GetCardGameObject();
		GameObject[] array = new GameObject[4] { m_dummy1, m_dummy2, m_dummy3, m_dummy4 };
		int num = 0;
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(cardGameObject);
			gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
			gameObject2.SetActiveSafely(p2: false);
			BattleFirstCardItemUI ctrl = GameObjectUtility.AddControllerToGameObject<BattleFirstCardItemUI>(gameObject2);
			if (ctrl != null)
			{
				ctrl.Init();
				m_cardItemCtrls.Add(ctrl);
				ctrl.EventOnClickInBattle = OnCardClick;
				ctrl.EventOnDetailButtonClick = (int p1) =>
				{
					OnCardDetailBtnClick((ctrl.m_cardInstanceId == 0) ? ctrl.m_cardId : ctrl.m_cardInstanceId);
				};
			}
			num++;
		}
	}

	private void UpdateBattleTeamInfo()
	{
		if (BattleHelper._0024Uvb())
		{
			if (m_battleTeamUIController == null)
			{
				GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleTeamUIPrefab.prefab");
				m_battleTeamUIController = GameObjectUtility.AddControllerToGameObject<BattleTeamUIController>(GameObjectInstanteUtil.Instantiate(asset, m_teamUIDummy));
			}
			m_teamUIDummy.SetActiveSafely(p2: true);
			if (m_battleTeamUIController != null)
			{
				m_battleTeamUIController.UpdateTeamPlayers();
			}
		}
	}
}
