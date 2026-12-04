using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;
using UnityEngine.Events;

namespace IQIGame.Onigao.GamePlay;

public class UIMain : UIBaseWindow
{
	protected class UIB_UIMain
	{
		public RectTransform topRightBtns { get; protected set; }

		public GameObject miniMap { get; protected set; }

		public ExButton btnPhone { get; protected set; }

		public GameObject chatBar { get; protected set; }

		public ExButton btnSetting { get; protected set; }

		public ExButton btnQuest { get; protected set; }

		public GameObject mainCityBuffGroup { get; protected set; }

		public GameObject systemNotice { get; protected set; }

		public GameObject popChangeTime { get; protected set; }

		public Animation uIMain { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("topRightBtns", out var value);
			topRightBtns = value;
			__binding.TryGetVariableValue<GameObject>("miniMap", out var value2);
			miniMap = value2;
			__binding.TryGetVariableValue<ExButton>("btnPhone", out var value3);
			btnPhone = value3;
			__binding.TryGetVariableValue<GameObject>("chatBar", out var value4);
			chatBar = value4;
			__binding.TryGetVariableValue<ExButton>("btnSetting", out var value5);
			btnSetting = value5;
			__binding.TryGetVariableValue<ExButton>("btnQuest", out var value6);
			btnQuest = value6;
			__binding.TryGetVariableValue<GameObject>("mainCityBuffGroup", out var value7);
			mainCityBuffGroup = value7;
			__binding.TryGetVariableValue<GameObject>("systemNotice", out var value8);
			systemNotice = value8;
			__binding.TryGetVariableValue<GameObject>("popChangeTime", out var value9);
			popChangeTime = value9;
			__binding.TryGetVariableValue<Animation>("uIMain", out var value10);
			uIMain = value10;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIMain",
		layer = EUILayer.Main,
		businessType = 1
	};

	private int funcBtnListTweenIndex;

	private bool isTopBtnInEffect;

	private Dictionary<UIMainFoldableBtnType, ExButton> topRightBtns = new Dictionary<UIMainFoldableBtnType, ExButton>(10);

	private UIN_MainChangeTime _popChangeTime;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIMain ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIMain();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		for (int i = 0; i < ui.topRightBtns.childCount; i++)
		{
			Transform child = ui.topRightBtns.GetChild(i);
			if (Enum.TryParse<UIMainFoldableBtnType>(child.name, out var result))
			{
				ExButton component = child.GetComponent<ExButton>();
				component.onClick.AddListener(GetBtnFunc(result));
				component.GetComponent<FunctionBtnMono>();
				if (result == UIMainFoldableBtnType.FunctionTest)
				{
					component.SetActive(Singleton<DevelopSettingModule>.Instance.GetIsOn(DevelopSettingModule.DevelopSettingType.OpenFunctionTest));
				}
				topRightBtns.Add(result, component);
			}
		}
		isUpdate = true;
		InitChildNode<UIN_MapRadar>(ui.miniMap, showFollowParent: true).onPopChangeTime += OnPopChangeTime;
		InitChildNode<UIN_ChatBar>(ui.chatBar, showFollowParent: true);
		InitChildNode<UIN_MainCityBuffGroup>(ui.mainCityBuffGroup, showFollowParent: true);
		InitChildNode<UIN_SecondarySystemNoticePanel>(ui.systemNotice, showFollowParent: true);
		_popChangeTime = InitChildNode<UIN_MainChangeTime>(ui.popChangeTime);
	}

	private UnityAction GetBtnFunc(UIMainFoldableBtnType btnType)
	{
		return btnType switch
		{
			UIMainFoldableBtnType.Hero => WrapWithPreJudge(OnClickHero), 
			UIMainFoldableBtnType.Formation => WrapWithPreJudge(OnClickFormation), 
			UIMainFoldableBtnType.Warehouse => WrapWithPreJudge(OnClickWarehouse), 
			UIMainFoldableBtnType.Equip => WrapWithPreJudge(OnClickEquip), 
			UIMainFoldableBtnType.FunctionTest => WrapWithPreJudge(OnClickBtnFunctionTest), 
			UIMainFoldableBtnType.Lottery => WrapWithPreJudge(OnClickBtnLottery), 
			UIMainFoldableBtnType.Message => WrapWithPreJudge(OnClickBtnMessage), 
			_ => null, 
		};
	}

	private UnityAction WrapWithPreJudge(UnityAction originalAction)
	{
		return () =>
		{
			if (GameScenePlayUtil.CheckSpeUIOperation())
			{
				originalAction();
			}
		};
	}

	protected override void AddUGUIListener()
	{
		ui.btnPhone.AddClickEvent(OnClickBtnPhone);
		ui.btnSetting.AddClickEvent(OnClickSetting);
		ui.btnQuest.AddClickEvent(OnClickQuest);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.Level_OccupationControlDefaultUI, OnOccupationChanged);
	}

	protected override void OnShow(UIBaseData data)
	{
		PlayShowAnimation();
	}

	protected override void OnRevealed()
	{
		PlayShowAnimation();
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
	}

	private void PlayShowAnimation()
	{
		ui.uIMain.playAutomatically = false;
		ui.uIMain.Stop();
		ui.uIMain.Rewind();
		ui.uIMain.Play();
	}

	private void OnClickHero()
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10004))
		{
			OpenUI<UIHeroInfo>();
		}
	}

	private void OnClickFormation()
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10010))
		{
			OpenUI<UIFormation>();
		}
	}

	private void OnClickWarehouse()
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10002))
		{
			OpenUI<UIWarehouse>();
		}
	}

	private void OnClickBtnFunctionTest()
	{
		OpenUI<UIFunctionTest>();
	}

	private void OnClickQuest()
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10014) && GameScenePlayUtil.CheckSpeUIOperation())
		{
			OpenUI<UIQuest>(UD_Quest.GetFromPool(0, QuestType.Main));
		}
	}

	private void OnClickEquip()
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10012))
		{
			OpenUI<UIEquipList>(UD_EquipList.NewFromPool());
		}
	}

	private void OnClickSetting()
	{
		if (GameScenePlayUtil.CheckSpeUIOperation())
		{
			OpenUI<UISetting>();
		}
	}

	private void OnClickBtnPhone()
	{
		if (GameScenePlayUtil.CheckSpeUIOperation())
		{
			OpenUI<UIMain2D>();
		}
	}

	private void OnClickBtnMessage()
	{
		OpenUI<UISMS>();
	}

	private void OnClickBtnLottery()
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10027))
		{
			OpenUI<UILottery>();
		}
	}

	private void OnOccupationChanged()
	{
		if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.Level)
		{
			HideCanvas(Singleton<LevelPlayModule>.Instance.levelPlay.occupationAffectUI == LevelOccupationAffectUI.ForbiddenInteractAndHide, 1);
		}
	}

	private void OnPopChangeTime()
	{
		_popChangeTime.Show();
	}
}
