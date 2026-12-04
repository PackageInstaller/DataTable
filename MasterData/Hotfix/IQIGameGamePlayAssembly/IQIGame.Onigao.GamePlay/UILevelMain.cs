using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UILevelMain : UIBaseWindow
{
	protected class UIB_UILevelMain
	{
		public GameObject buff { get; protected set; }

		public ExButton btnSettlement { get; protected set; }

		public Animation mapNameAnim { get; protected set; }

		public ExText mapNameText { get; protected set; }

		public GameObject btnPortableItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("buff", out var value);
			buff = value;
			__binding.TryGetVariableValue<ExButton>("btnSettlement", out var value2);
			btnSettlement = value2;
			__binding.TryGetVariableValue<Animation>("mapNameAnim", out var value3);
			mapNameAnim = value3;
			__binding.TryGetVariableValue<ExText>("mapNameText", out var value4);
			mapNameText = value4;
			__binding.TryGetVariableValue<GameObject>("btnPortableItem", out var value5);
			btnPortableItem = value5;
		}

		public virtual void StartBinding(GameObject __go)
		{
			ObjectBinding component = __go.GetComponent<ObjectBinding>();
			if (component != null)
			{
				InitBinding(component);
			}
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UILevelMain",
		layer = EUILayer.Main,
		businessType = 1
	};

	private UIN_LevelBuffOverView _buffOverView;

	private UIN_PortableItemEntrance _portableItemEntrance;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UILevelMain ui { get; set; }

	private UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UILevelMain();
		ui.StartBinding(gameObject);
	}

	protected override void OnInit()
	{
		isUpdate = true;
		_buffOverView = InitChildNode<UIN_LevelBuffOverView>(ui.buff, showFollowParent: true);
		_portableItemEntrance = InitChildNode<UIN_PortableItemEntrance>(ui.btnPortableItem, showFollowParent: true);
		ui.btnSettlement.SetActive(isActive: false);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (Singleton<GameplayAreaManager>.Instance.curSceneArea is LevelPlayModule)
		{
			PlayMapNameAnim(Singleton<LevelPlayModule>.Instance.levelPlay.regionCtrl.cfgRegionPack.cfgRegionInstance.Name);
		}
	}

	protected override void OnHide()
	{
	}

	private void PlayMapNameAnim(string mapName)
	{
		ui.mapNameAnim.gameObject.SetActive(value: true);
		ui.mapNameText.text = mapName;
		ui.mapNameAnim.Play();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.Level_BattleSettlement, OnLevelBattleSettlement);
		uiMsgDispatcher.AddListener(MsgEventType.ItemPortableViewed, OnItemPortableViewed);
		uiMsgDispatcher.AddListener(MsgEventType.Level_OccupationControlDefaultUI, OnOccupationChanged);
	}

	private void OnItemPortableViewed()
	{
		_portableItemEntrance.Refresh(refreshCD: false);
	}

	private void OnLevelBattleSettlement()
	{
		ui.btnSettlement.SetActive(isActive: true);
	}

	private void OnOccupationChanged()
	{
		if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.Level)
		{
			HideCanvas(Singleton<LevelPlayModule>.Instance.levelPlay.occupationAffectUI == LevelOccupationAffectUI.ForbiddenInteractAndHide, 1);
		}
	}

	private void OnBtnSettlementClick()
	{
		ui.btnSettlement.SetActive(isActive: false);
		BattleSettlementData battleSettlementData = LevelPlayUtil.GetDynLevelPlayer()?.ObtainBattleSettlementData();
		if (battleSettlementData != null)
		{
			OpenUI<UIBattleSettlement>(UD_BattleSettlement.Create(battleSettlementData));
		}
	}

	protected override void OnDispose()
	{
	}
}
