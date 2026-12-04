using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PetEggChallenge : UIBaseNode
{
	protected class UIB_UIN_PetEggChallenge
	{
		public ExLoopHorizontalScrollRect petEggChallenges { get; protected set; }

		public ExText petEggChallengeName { get; protected set; }

		public ExText petEggChallengeInfo { get; protected set; }

		public ExButton petEggChallengeBtn { get; protected set; }

		public ExRawImage rawImage_Bg { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("petEggChallenges", out var value);
			petEggChallenges = value;
			__binding.TryGetVariableValue<ExText>("petEggChallengeName", out var value2);
			petEggChallengeName = value2;
			__binding.TryGetVariableValue<ExText>("petEggChallengeInfo", out var value3);
			petEggChallengeInfo = value3;
			__binding.TryGetVariableValue<ExButton>("petEggChallengeBtn", out var value4);
			petEggChallengeBtn = value4;
			__binding.TryGetVariableValue<ExRawImage>("rawImage_Bg", out var value5);
			rawImage_Bg = value5;
		}
	}

	private LoopScrollAdapter<UIN_PetEggChallengeCell> _petEggChallengesAdapter;

	private int _indexSelected;

	private List<PetEggChallengeData> _petEggChallenges;

	public int selectPetEggChallengeID;

	protected UIB_UIN_PetEggChallenge ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PetEggChallenge();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_petEggChallengesAdapter = InitLoopScroll<UIN_PetEggChallengeCell>(ui.petEggChallenges, OnPetEggCellChallenge);
		_petEggChallengesAdapter.InitSelector(UnitSelectType.ByExToggle, OnPetEggChallengeSelected);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.petEggChallengeBtn.onClick.AddListener(OnClickPetEggChallengeBtn);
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
		_petEggChallenges = GameDataCenter.PlayerData.petEggChallenge.petEggChallengeDatas;
		if (selectID > 0)
		{
			int num = _petEggChallenges.FindIndex((PetEggChallengeData data) => data.petEggChallengeCid == selectID);
			if (num != -1)
			{
				_indexSelected = num;
			}
		}
		_petEggChallengesAdapter.RefillCells(_petEggChallenges.Count, _indexSelected);
		ui.petEggChallenges.gameObject.SetActive(_petEggChallenges.Count > 1);
	}

	private void OnPetEggChallengeSelected(int index, UIN_PetEggChallengeCell node, bool isOn)
	{
		if (!isOn)
		{
			node.SetSelect(isSelect: false);
			return;
		}
		_indexSelected = index;
		node?.SetSelect(isSelect: true);
		ShowChallengeInfo();
	}

	private void OnPetEggCellChallenge(UIN_PetEggChallengeCell cell, int index)
	{
		PetEggChallengeData petEggChallengeData = _petEggChallenges.get_Item(index);
		cell.Show(petEggChallengeData);
		cell.RefreshChoose(_indexSelected == index);
	}

	private void ShowChallengeInfo()
	{
		PetEggChallengeData petEggChallengeData = _petEggChallenges.get_Item(_indexSelected);
		ui.petEggChallengeName.text = petEggChallengeData.cfgInfo.Name;
		ui.petEggChallengeInfo.text = petEggChallengeData.cfgInfo.Desc;
		selectPetEggChallengeID = petEggChallengeData.petEggChallengeCid;
		if (!string.IsNullOrEmpty(petEggChallengeData.cfgInfo.BigBg_fullPath))
		{
			SetRawImageTexture(ui.rawImage_Bg, petEggChallengeData.cfgInfo.BigBg_fullPath);
		}
	}

	private void OnClickPetEggChallengeBtn()
	{
		PetEggChallengeData petEggChallengeData = _petEggChallenges.get_Item(_indexSelected);
		OpenUI<UIPetEggChallengeLevel>(UD_UIPetEggChallengeLevel.Create(petEggChallengeData.petEggChallengeCid));
	}
}
