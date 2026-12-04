using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PetEggChallengeLevelCell : UIBaseNode
{
	protected class UIB_UIN_PetEggChallengeLevelCell
	{
		public ExImage imageIcon { get; protected set; }

		public GameObject lockObj { get; protected set; }

		public ExText lockDes { get; protected set; }

		public ExText nameText { get; protected set; }

		public ExButton button_MonsterInfo { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imageIcon", out var value);
			imageIcon = value;
			__binding.TryGetVariableValue<GameObject>("lockObj", out var value2);
			lockObj = value2;
			__binding.TryGetVariableValue<ExText>("lockDes", out var value3);
			lockDes = value3;
			__binding.TryGetVariableValue<ExText>("nameText", out var value4);
			nameText = value4;
			__binding.TryGetVariableValue<ExButton>("button_MonsterInfo", out var value5);
			button_MonsterInfo = value5;
		}
	}

	private PetEggChallengeLevelData _petEggLevelData;

	protected UIB_UIN_PetEggChallengeLevelCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PetEggChallengeLevelCell();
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
	}

	protected override void AddUGUIListener()
	{
		ui.button_MonsterInfo.onClick.AddListener(OnBtnMonsterInfo);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(PetEggChallengeLevelData petEggLevelData)
	{
		Show();
		_petEggLevelData = petEggLevelData;
		SetImageSprite(ui.imageIcon, petEggLevelData.cfgInfo.PetImage_fullPath);
		ui.nameText.text = petEggLevelData.cfgInfo.PetName;
		bool flag = petEggLevelData.IsUnlock();
		ui.lockObj.SetActive(!flag);
		ui.button_MonsterInfo.SetActive(flag);
		if (!flag)
		{
			CfgCondition cfgCondition = TableCenter.condition.Get(petEggLevelData.cfgInfo.Unlock);
			ui.lockDes.text = cfgCondition.FailDesc;
		}
	}

	private void OnBtnMonsterInfo()
	{
		if (_petEggLevelData != null)
		{
			OpenUI<UICommonMonsterTips>(UD_UICommonMonsterTips.Create(_petEggLevelData.cfgInfo.MonsterTeamGroup));
		}
	}
}
