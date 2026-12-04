using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_Challenge : UIBaseNode
{
	protected class UIB_UIN_Challenge
	{
		public ExLoopHorizontalScrollRect challengeList { get; protected set; }

		public ExText challengeName { get; protected set; }

		public ExText challengeInfo { get; protected set; }

		public ExButton enterBtn { get; protected set; }

		public ExRawImage rawImage_Bg { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("challengeList", out var value);
			challengeList = value;
			__binding.TryGetVariableValue<ExText>("challengeName", out var value2);
			challengeName = value2;
			__binding.TryGetVariableValue<ExText>("challengeInfo", out var value3);
			challengeInfo = value3;
			__binding.TryGetVariableValue<ExButton>("enterBtn", out var value4);
			enterBtn = value4;
			__binding.TryGetVariableValue<ExRawImage>("rawImage_Bg", out var value5);
			rawImage_Bg = value5;
		}
	}

	private LoopScrollAdapter<UIN_ChallengeCell> _challengeCells;

	private int _indexSelected;

	private IReadOnlyList<CfgChallenge> _challengeCfgs;

	public int selectChallengeID;

	protected UIB_UIN_Challenge ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_Challenge();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_challengeCells = InitLoopScroll<UIN_ChallengeCell>(ui.challengeList, OnChallengeCellChanged);
		_challengeCells.InitSelector(UnitSelectType.ByExToggle, OnChallengeCellSelected);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.enterBtn.onClick.AddListener(OnClickEnterBtn);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(int selectID)
	{
		Show();
		_indexSelected = 0;
		_challengeCfgs = TableCenter.challenge.DataList;
		if (selectID > 0)
		{
			for (int i = 0; i < _challengeCfgs.Count; i++)
			{
				if (_challengeCfgs.get_Item(i).Id == selectID)
				{
					_indexSelected = i;
					break;
				}
			}
		}
		_challengeCells.RefillCellsToIndex(_challengeCfgs.Count, _indexSelected);
		ui.challengeList.gameObject.SetActive(_challengeCfgs.Count > 1);
	}

	private void OnChallengeCellChanged(UIN_ChallengeCell item, int index)
	{
		CfgChallenge cfgChallenge = _challengeCfgs.get_Item(index);
		item.Show(cfgChallenge);
		item.RefreshChoose(_indexSelected == index);
	}

	private void OnChallengeCellSelected(int index, UIN_ChallengeCell item, bool isOn)
	{
		if (!isOn)
		{
			item.SetSelect(isSelect: false);
			return;
		}
		_indexSelected = index;
		item?.SetSelect(isSelect: true);
		ShowChallengeInfo();
	}

	private void OnClickEnterBtn()
	{
		CfgChallenge cfgChallenge = _challengeCfgs.get_Item(_indexSelected);
		if (GameDataCenter.PlayerData.level >= cfgChallenge.Unlock)
		{
			OpenUI<UIChallengeLevel>(UD_UIChallengeLevel.Create(cfgChallenge.Id));
		}
		else
		{
			NoticeModule.ShowNotice(APIUIChallenge.NoticeCid_LevelLock).Forget();
		}
	}

	private void ShowChallengeInfo()
	{
		CfgChallenge cfgChallenge = _challengeCfgs.get_Item(_indexSelected);
		ui.challengeName.text = cfgChallenge.Name;
		ui.challengeInfo.text = cfgChallenge.Desc;
		selectChallengeID = cfgChallenge.Id;
		if (!string.IsNullOrEmpty(cfgChallenge.BigBg_fullPath))
		{
			SetRawImageTexture(ui.rawImage_Bg, cfgChallenge.BigBg_fullPath);
		}
	}
}
