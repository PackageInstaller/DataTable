using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistMainUIController : UIControllerBase
{
	private int m_entryId;

	private List<BotGameAssistUserInfo> m_userList;

	private BotGameAssistUserInfo m_selectUserInfo;

	private CharacterNameGroupPanel m_nameGroupCtrl;

	private const string ItemPoolName = "Item";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./RightPanel/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./HeroGroup/PowerGroup/MagnifierButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_charDetailButton;

	[AutoBind("./HeroGroup/ArrowLeft", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_preButton;

	[AutoBind("./HeroGroup/ArrowRight", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_nextButton;

	[AutoBind("./RightPanel/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./RightPanel/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public LoopScrollRect m_scrollRect;

	[AutoBind("./RightPanel/ScrollRect/ViewPort/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_userItemObj;

	[AutoBind("./HeroGroup/HeroNamePanel/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./HeroGroup/HeroNamePanel/NameTagDunmmy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	[AutoBind("./TimeGroup/Time", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityTimeText;

	[AutoBind("./RightPanel/Title/BorderImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_seasonText;

	[AutoBind("./RightPanel/Title/BubbleButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bubbleButton;

	[AutoBind("./HeroGroup/Margin/ModelShowPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charPosObj;

	[AutoBind("./HeroGroup/HeroNamePanel/CharNameGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charNameRoot;

	[AutoBind("./HeroGroup/PowerGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_charPowerText;

	[AutoBind("./HeroGroup/TouchImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_characterDragObj;

	public event Action<string> EventOnUserItemClick;

	public event Action<Vector3> EventOnCharacterDrag;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_nameGroupCtrl = GameObjectUtility.AddControllerToGameObject<CharacterNameGroupPanel>(m_charNameRoot);
		m_userItemObj.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_userItemObj);
		GameObjectUtility.AddControllerToGameObject<BotGameAssistUserItemUIController>(m_userItemObj);
		m_easyObjectPool.GetPoolInfoByName("Item").prefab = m_userItemObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		EventTriggerDragListener orAddComponent = m_characterDragObj.GetOrAddComponent<EventTriggerDragListener>();
		if (orAddComponent != null)
		{
			orAddComponent.onDrag = (EventTriggerDragListener.VoidDelegate)Delegate.Combine(orAddComponent.onDrag, new EventTriggerDragListener.VoidDelegate(OnCharacterTriggerDrag));
		}
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("Item" != _1))
		{
			BotGameAssistUserItemUIController component = _1.GetComponent<BotGameAssistUserItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnItemFill);
			component.EventOnButtonClick += OnUserItemClick;
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void InitPanel(int _1, ILBOperationalActivityBase _1, List<BotGameAssistUserInfo> _1)
	{
		m_entryId = _1;
		m_userList = _1;
		m_activityTimeText.SetTextSafely(OperateActivityUIUtil.GetTimeStrWithoutPrefix(_1._0024FCe(), _1._0024gCe()));
		m_seasonText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_PeakArenaSeasonNumber), UIUtility.GetChineseNumbers(m_entryId)));
		string selfUseId = GameStaticVar.gamePlayer._0024PeD();
		int num = m_userList.FindIndex((BotGameAssistUserInfo botGameAssistUserInfo) => botGameAssistUserInfo._0024Wfb() == selfUseId);
		m_bubbleButton.SetActiveSafely(num >= 0);
	}

	public void UpdatePanel(BotGameAssistUserInfo _1, CharSimplestInfo _1, int _1, bool _1)
	{
		m_selectUserInfo = _1;
		m_scrollRect.totalCount = ((m_userList != null) ? m_userList.Count : 0);
		m_scrollRect.RefillCells((!_1) ? m_scrollRect.StartItemIndex : 0, _1);
		UpdateChangeButton(_1);
		UpdateCharInfo(_1);
	}

	private void UpdateChangeButton(int _1)
	{
		m_preButton.SetActiveSafely(_1 > 0);
		m_nextButton.SetActiveSafely(m_selectUserInfo != null && _1 < m_selectUserInfo.DisplayInfo.FormationPosInfos.Count - 1);
	}

	private void UpdateCharInfo(CharSimplestInfo _1)
	{
		if (_1 != null)
		{
			m_nameGroupCtrl.ShowCharacter(_1);
			m_charPowerText.SetTextSafely(_1.BattlePower);
			m_nameText.SetTextSafely(m_selectUserInfo.UserInfoRT.Name);
			UIUtility.SetPlayerNameplate(m_nameTagDummy, m_selectUserInfo.UserInfoRT.EquipTitleId);
		}
	}

	private void OnItemFill(UIControllerBase _1)
	{
		BotGameAssistUserItemUIController botGameAssistUserItemUIController = _1 as BotGameAssistUserItemUIController;
		if (!(botGameAssistUserItemUIController == null))
		{
			BotGameAssistUserInfo valueSafely = m_userList.GetValueSafely(botGameAssistUserItemUIController.GetItemIndex());
			if (valueSafely != null)
			{
				botGameAssistUserItemUIController.UpdateItem(valueSafely, m_selectUserInfo != null && m_selectUserInfo._0024Wfb() == valueSafely._0024Wfb());
			}
		}
	}

	private void OnUserItemClick(string _1)
	{
		if (EventOnUserItemClick != null)
		{
			EventOnUserItemClick(_1);
		}
	}

	private void OnCharacterTriggerDrag(GameObject _1, PointerEventData _1)
	{
		Vector3 vector = new Vector3(_1.delta.x, _1.delta.y);
		RectTransform component = gameObject.transform.GetComponent<RectTransform>();
		Vector2 vector2 = UIUtility.ScreenToLocalPosition(Vector2.zero, component, GetComponentInParent<Camera>());
		vector = UIUtility.ScreenToLocalPosition(vector, component, GetComponentInParent<Camera>()) - vector2;
		if (EventOnCharacterDrag != null)
		{
			EventOnCharacterDrag(vector);
		}
	}
}
