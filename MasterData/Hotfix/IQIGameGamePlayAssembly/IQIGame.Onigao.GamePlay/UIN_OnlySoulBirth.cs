using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_OnlySoulBirth : UIBaseNode
{
	protected class UIB_UIN_OnlySoulBirth
	{
		public GameObject soulHead { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("soulHead", out var value);
			soulHead = value;
		}
	}

	private readonly List<int> _birthdaySoulIDs = new List<int>();

	private ListScrollAdapter<UIN_ActivitySignSoulHead> _soulHeads;

	protected UIB_UIN_OnlySoulBirth ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_OnlySoulBirth();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_soulHeads = InitListScroll<UIN_ActivitySignSoulHead>(ui.soulHead, OnSoulHeadChanged);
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
		Show();
		_soulHeads.RefillCells(_birthdaySoulIDs.Count);
	}

	private void OnSoulHeadChanged(UIN_ActivitySignSoulHead cell, int index)
	{
		cell.Show(_birthdaySoulIDs.get_Item(index));
	}
}
