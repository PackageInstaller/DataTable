using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PlayerBirthAndSoulBirth : UIBaseNode
{
	protected class UIB_UIN_PlayerBirthAndSoulBirth
	{
		public ExText text_PlayerName { get; protected set; }

		public GameObject mould { get; protected set; }

		public GameObject festival_Pop { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_PlayerName", out var value);
			text_PlayerName = value;
			__binding.TryGetVariableValue<GameObject>("mould", out var value2);
			mould = value2;
			__binding.TryGetVariableValue<GameObject>("festival_Pop", out var value3);
			festival_Pop = value3;
		}
	}

	private readonly List<int> _birthdaySoulIDs = new List<int>();

	private ListScrollAdapter<UIN_ActivitySignSoulHead> _soulHeads;

	private UIN_Festival _festival;

	protected UIB_UIN_PlayerBirthAndSoulBirth ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PlayerBirthAndSoulBirth();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_soulHeads = InitListScroll<UIN_ActivitySignSoulHead>(ui.mould, OnSoulHeadChanged);
		_festival = InitChildNode<UIN_Festival>(ui.festival_Pop);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(SignInDayData signInData)
	{
		_birthdaySoulIDs.Clear();
		if (signInData?.birthdaySouls != null)
		{
			_birthdaySoulIDs.AddRange(signInData.birthdaySouls);
		}
		ui.text_PlayerName.text = GameDataCenter.PlayerData.playerName;
		Show();
		_soulHeads.RefillCells(_birthdaySoulIDs.Count);
		if (signInData.hasFestival)
		{
			_festival.Show(signInData);
		}
		else
		{
			_festival.Hide();
		}
	}

	private void OnSoulHeadChanged(UIN_ActivitySignSoulHead cell, int index)
	{
		cell.Show(_birthdaySoulIDs.get_Item(index));
	}
}
