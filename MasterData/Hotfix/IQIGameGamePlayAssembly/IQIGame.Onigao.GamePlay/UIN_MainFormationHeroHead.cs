using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MainFormationHeroHead : UIBaseNode
{
	protected class UIB_UIN_MainFormationHeroHead
	{
		public ExImage headIcon { get; protected set; }

		public CanvasGroup canvasGroup { get; protected set; }

		public ExButton btnCaptainOn { get; protected set; }

		public ExButton btnCaptainOff { get; protected set; }

		public ExButton btnFormation { get; protected set; }

		public ExImage hpBar { get; protected set; }

		public ExImage spBar { get; protected set; }

		public GameObject hpRoot { get; protected set; }

		public GameObject spRoot { get; protected set; }

		public ExImage imgBgLeader { get; protected set; }

		public ExImage imgBgNormal { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("headIcon", out var value);
			headIcon = value;
			__binding.TryGetVariableValue<CanvasGroup>("canvasGroup", out var value2);
			canvasGroup = value2;
			__binding.TryGetVariableValue<ExButton>("btnCaptainOn", out var value3);
			btnCaptainOn = value3;
			__binding.TryGetVariableValue<ExButton>("btnCaptainOff", out var value4);
			btnCaptainOff = value4;
			__binding.TryGetVariableValue<ExButton>("btnFormation", out var value5);
			btnFormation = value5;
			__binding.TryGetVariableValue<ExImage>("hpBar", out var value6);
			hpBar = value6;
			__binding.TryGetVariableValue<ExImage>("spBar", out var value7);
			spBar = value7;
			__binding.TryGetVariableValue<GameObject>("hpRoot", out var value8);
			hpRoot = value8;
			__binding.TryGetVariableValue<GameObject>("spRoot", out var value9);
			spRoot = value9;
			__binding.TryGetVariableValue<ExImage>("imgBgLeader", out var value10);
			imgBgLeader = value10;
			__binding.TryGetVariableValue<ExImage>("imgBgNormal", out var value11);
			imgBgNormal = value11;
		}
	}

	private UIMainFormation.HeroHeadData _heroHeadData;

	protected UIB_UIN_MainFormationHeroHead ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MainFormationHeroHead();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_heroHeadData = default;
	}

	protected override void AddUGUIListener()
	{
		ui.btnFormation.AddClickEvent(OnOpenUIFormation);
		ui.btnCaptainOn.AddClickEvent(OnClickBtnCaptainOn);
		ui.btnCaptainOff.AddClickEvent(OnClickBtnCaptainOff);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(UIMainFormation.HeroHeadData formationHeroData)
	{
		_heroHeadData = formationHeroData;
		Show();
		SetImageSprite(ui.headIcon, _heroHeadData.headIcon);
		ui.btnCaptainOn.SetActive(!_heroHeadData.isBench && _heroHeadData.isCaptain);
		ui.btnCaptainOff.SetActive(!_heroHeadData.isBench && !_heroHeadData.isCaptain);
		ui.imgBgLeader.gameObject.SetActive(_heroHeadData.isCaptain);
		ui.imgBgNormal.gameObject.SetActive(!_heroHeadData.isCaptain);
		ui.canvasGroup.alpha = (_heroHeadData.isBench ? 0.6f : 1f);
		ui.hpRoot.SetActive(_heroHeadData.attrs.maxHp > 0);
		ui.spRoot.SetActive(_heroHeadData.attrs.maxSp > 0);
		ui.hpBar.fillAmount = ((_heroHeadData.attrs.maxHp > 0) ? ((float)_heroHeadData.attrs.hp / (float)_heroHeadData.attrs.maxHp) : 0f);
		ui.hpBar.color = APIUIMainFormation.GetHpBarColor(_heroHeadData.attrs.hp, _heroHeadData.attrs.maxHp);
		ui.spBar.fillAmount = ((_heroHeadData.attrs.maxSp > 0) ? ((float)_heroHeadData.attrs.sp / (float)_heroHeadData.attrs.maxSp) : 0f);
		gameObject.name = "MainFormationHeroHead_" + formationHeroData.heroCid;
	}

	private void OnOpenUIFormation()
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10010) && GameScenePlayUtil.CheckSpeUIOperation())
		{
			OpenUI<UIFormation>();
		}
	}

	private void OnClickBtnCaptainOn()
	{
	}

	private void OnClickBtnCaptainOff()
	{
		if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.Level)
		{
			LevelMoveComponent moveComponent = Singleton<LevelPlayModule>.Instance.levelPlay.regionCtrl.entityCtrl.GetMainCharacter().GetMoveComponent();
			if (moveComponent != null && moveComponent.isOnCarrier)
			{
				NoticeModule.ShowNoticeNoCall(500018);
				return;
			}
		}
		if (GameScenePlayUtil.CheckSpeUIOperation())
		{
			FormationModule.NetCore.CS_setCaptain(_heroHeadData.formId, _heroHeadData.heroCid);
		}
	}
}
