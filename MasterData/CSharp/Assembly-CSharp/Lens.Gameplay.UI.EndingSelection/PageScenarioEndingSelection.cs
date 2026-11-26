using System;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.EndingSelection;

[CSPage("pageScenarioEndingSelection")]
public class PageScenarioEndingSelection : Page, IEscSystem, IUISystem
{
	protected const string ENABLED_BTN_SELECTION_CONFIRM = "enabled_btn_selectionConfirm";

	protected const string ON_CLICK_BTN_SELECTION_CONFIRM = "onClick_btn_selectionConfirm";

	protected const string IMG_END = "img_end";

	protected const string TXT_SELECT_ENDING_TIP = "txt_selectEndingTip";

	protected const string TXT_END_NAME = "txt_endName";

	protected const string TXT_END_DESCRIPTION = "txt_endDescription";

	protected const string LIST_ENDING_CARDS = "list_endingCards";

	protected const string IMG_END2 = "img_end2";

	protected const string GO_FINISH_TAG = "go_finishTag";

	protected const string TXT_BTN_NAME = "txt_btnName";

	protected LButtonBinderWrapBool m_enabledBtnSelectionConfirm;

	protected LButtonBinderWrap<UnityAction> m_onClickBtnSelectionConfirm;

	protected LImageBinderWrap<string> m_imgEnd;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectEndingTip;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEndName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEndDescription;

	protected GameObjectBinderWrapBool m_listEndingCards;

	protected LImageBinderWrap<string> m_imgEnd2;

	protected GameObjectBinderWrapBool m_goFinishTag;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtnName;

	protected const string ANIMATION = "animation";

	protected const string LIST_ENDING_CARDS_C = "list_endingCardsC";

	protected const string RECT_ASPECT_RATIO = "rect_aspectRatio";

	protected const string RECT_BTN = "rect_btn";

	protected Animation m_animation;

	protected RectTransform m_listEndingCardsC;

	protected RectTransform m_rectAspectRatio;

	protected RectTransform m_rectBtn;

	private ModuleEndingCardListBase m_moduleEndingList;

	private Action _onClose;

	private CellEndingCardBase m_selectedEndingCard;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animation = bind.GetComponent<Animation>("animation");
		m_listEndingCardsC = bind.GetComponent<RectTransform>("list_endingCardsC");
		m_rectAspectRatio = bind.GetComponent<RectTransform>("rect_aspectRatio");
		m_rectBtn = bind.GetComponent<RectTransform>("rect_btn");
		m_enabledBtnSelectionConfirm = new LButtonBinderWrapBool("enabled_btn_selectionConfirm", bind);
		m_onClickBtnSelectionConfirm = new LButtonBinderWrap<UnityAction>("onClick_btn_selectionConfirm", bind);
		m_imgEnd = new LImageBinderWrap<string>("img_end", bind);
		m_txtSelectEndingTip = new LTextMeshProUGUIBinderWrap<string>("txt_selectEndingTip", bind);
		m_txtEndName = new LTextMeshProUGUIBinderWrap<string>("txt_endName", bind);
		m_txtEndDescription = new LTextMeshProUGUIBinderWrap<string>("txt_endDescription", bind);
		m_listEndingCards = new GameObjectBinderWrapBool("list_endingCards", bind);
		m_imgEnd2 = new LImageBinderWrap<string>("img_end2", bind);
		m_goFinishTag = new GameObjectBinderWrapBool("go_finishTag", bind);
		m_txtBtnName = new LTextMeshProUGUIBinderWrap<string>("txt_btnName", bind);
	}

	protected void InitializeEndingList<T>() where T : ModuleEndingCardListBase
	{
		m_moduleEndingList = AddModule<T, GameObject>(this, m_listEndingCardsC.gameObject);
		m_moduleEndingList.OnSelectedChange += OnSelectionChange;
		m_moduleEndingList.SetDefaultSelected();
	}

	protected virtual void InitializeEndingListByType()
	{
		InitializeEndingList<ModuleEndingCardList>();
	}

	public override void Created()
	{
		InitializeEndingListByType();
		m_onClickBtnSelectionConfirm.Add = OnSelectionConfirm;
		if (options is PageScenarioEndingSelectionOption pageScenarioEndingSelectionOption)
		{
			_onClose = pageScenarioEndingSelectionOption.OnClose;
		}
		m_txtBtnName.Value = TDWordsTable.GetValue("Cul104001_pageScenarioTravel_cul104001_1055");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_animation.Play();
		if (AppConfigManager.IsMobilePlatformForUI && (float)Screen.width / (float)Screen.height < 1.34f)
		{
			m_rectAspectRatio.localScale = Vector3.one;
			m_rectBtn.localScale = Vector3.one;
			if (Mathf.Approximately((float)Screen.width / (float)Screen.height, 1f))
			{
				m_rectBtn.offsetMin = new Vector2(m_rectBtn.offsetMin.x, -50f);
				m_rectBtn.offsetMax = new Vector2(m_rectBtn.offsetMax.x, -680f);
			}
		}
	}

	protected virtual string GetSelectionChangeAnim()
	{
		return "anim_ScenarioEndingSelection_change";
	}

	private void OnSelectionChange(CellEndingCardBase endingCard)
	{
		TDGameEventsCulEnd data = TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetData(endingCard.EndingID);
		bool flag = false;
		if (m_selectedEndingCard != null)
		{
			TDGameEventsCulEnd data2 = TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetData(m_selectedEndingCard.EndingID);
			m_imgEnd.Value = data2.endingPic[0];
			flag = true;
		}
		else
		{
			m_imgEnd.Value = data.endingPic[0];
		}
		m_animation.Stop();
		m_selectedEndingCard = endingCard;
		m_txtEndName.Value = data.endingName.value;
		m_txtEndDescription.Value = data.endingDesc.value;
		m_enabledBtnSelectionConfirm.Value = !m_selectedEndingCard.IsLock;
		m_imgEnd2.Value = data.endingPic[0];
		m_goFinishTag.Value = m_selectedEndingCard.IsFinished;
		if (flag)
		{
			m_animation.Play(GetSelectionChangeAnim());
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Training_End_Show");
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		_onClose?.Invoke();
	}

	private void OnSelectionConfirm()
	{
		if (m_selectedEndingCard == null || m_selectedEndingCard.IsLock)
		{
			return;
		}
		int endingID = m_selectedEndingCard.EndingID;
		TDGameEventsCulEnd data = TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetData(endingID);
		if (data == null)
		{
			MJLog.LogError("未获取到结局配置数据,ID:{0}", endingID);
			return;
		}
		int difficult = AzurWorld.scenarioManager.RuntimeData.Difficult;
		if (data.trial.TryGetValue(difficult, out var value))
		{
			AzurWorld.scenarioManager.Requester.ActivityGrowUpSelectTrialReq((uint)value, () =>
			{
				UIManager.Close(name);
			});
		}
		else
		{
			MJLog.LogError("没有获取到配置,难度：{0}", difficult);
		}
	}

	public void OnEsc()
	{
	}
}
