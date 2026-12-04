using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIPetTip : UIBaseWindow
{
	protected class UIB_UIPetTip
	{
		public ExButton btnClose { get; protected set; }

		public GameObject main { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<GameObject>("main", out var value2);
			main = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPetTip",
		layer = EUILayer.Pop
	};

	private UIN_CommonPetTips _mainContent;

	private HeroData _heroData;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIPetTip ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPetTip();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_mainContent = InitChildNode<UIN_CommonPetTips>(ui.main);
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_PetTip uD_PetTip = data as UD_PetTip;
		_heroData = uD_PetTip.heroData;
		_mainContent.ShowWear(uD_PetTip.petData, uD_PetTip.heroData, OnClickTipPanelBtn);
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.AddClickEvent(OnClickBtnClose);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClickBtnClose()
	{
		Close();
	}

	private void OnClickTipPanelBtn(UIN_CommonPetTips.PetTipBtnType btnType, Pet pet)
	{
		switch (btnType)
		{
		case UIN_CommonPetTips.PetTipBtnType.Detail:
			OpenUI<UIPetWarehouse>(UD_PetWarehouse.Create(pet));
			Close();
			break;
		case UIN_CommonPetTips.PetTipBtnType.TakeOff:
			Singleton<HeroModule>.Instance.SendWearPet(_heroData.cid, 0L).Forget();
			Close();
			break;
		default:
			LogGame.LogError($"不支持操作：{btnType}");
			break;
		}
	}
}
