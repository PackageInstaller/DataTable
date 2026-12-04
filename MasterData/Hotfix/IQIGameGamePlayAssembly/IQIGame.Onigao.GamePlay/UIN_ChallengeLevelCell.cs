using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChallengeLevelCell : UIBaseNode
{
	protected class UIB_UIN_ChallengeLevelCell
	{
		public ExImage imageIcon { get; protected set; }

		public GameObject lockObj { get; protected set; }

		public ExText lockDes { get; protected set; }

		public ExText nameText { get; protected set; }

		public ExImage costImage { get; protected set; }

		public ExText costNum { get; protected set; }

		public ExButton button_Monster { get; protected set; }

		public ExImage imageDifficulty { get; protected set; }

		public ExImage imageDifficultyBG { get; protected set; }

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
			__binding.TryGetVariableValue<ExImage>("costImage", out var value5);
			costImage = value5;
			__binding.TryGetVariableValue<ExText>("costNum", out var value6);
			costNum = value6;
			__binding.TryGetVariableValue<ExButton>("button_Monster", out var value7);
			button_Monster = value7;
			__binding.TryGetVariableValue<ExImage>("imageDifficulty", out var value8);
			imageDifficulty = value8;
			__binding.TryGetVariableValue<ExImage>("imageDifficultyBG", out var value9);
			imageDifficultyBG = value9;
		}
	}

	private CfgChallengeLevel _cfg;

	protected UIB_UIN_ChallengeLevelCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChallengeLevelCell();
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
		ui.button_Monster.onClick.AddListener(OnBtnMonsterClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(CfgChallengeLevel cfg)
	{
		_cfg = cfg;
		SetImageSprite(ui.imageIcon, cfg.Icon_fullPath);
		if (!Singleton<ChallengeModule>.Instance.CheckChallengeLevelUnlock(cfg.Id))
		{
			ui.button_Monster.SetActive(isActive: false);
			ui.lockObj.SetActive(value: true);
			ui.lockDes.text = APIUIChallenge.GetChallengeLevelLockDes(cfg.Unlock);
		}
		else
		{
			ui.button_Monster.SetActive(isActive: true);
			ui.lockObj.SetActive(value: false);
		}
		SetImageSprite(ui.costImage, TableCenter.item.Get(4).Icon_fullPath);
		SetImageSprite(ui.imageDifficulty, APIUIChallenge.GetDifficultyTopImage(cfg.Sorting));
		SetImageSprite(ui.imageDifficultyBG, APIUIChallenge.GetDifficultyBgImage(cfg.Sorting));
		ui.costNum.text = cfg.Cost.ToString();
		ui.nameText.text = cfg.Name;
	}

	private void OnBtnMonsterClick()
	{
		if (_cfg != null)
		{
			OpenUI<UICommonMonsterTips>(UD_UICommonMonsterTips.Create(_cfg.MonsterTeamGroup));
		}
	}
}
