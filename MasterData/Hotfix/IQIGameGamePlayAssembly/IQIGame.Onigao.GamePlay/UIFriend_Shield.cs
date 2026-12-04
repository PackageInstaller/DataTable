using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIFriend_Shield : UIBaseNode
{
	protected class UIB_UIFriend_Shield
	{
		public ExLoopVerticalScrollRect loopVSRFriendShield { get; protected set; }

		public GameObject empty { get; protected set; }

		public ExText friendShieldNum { get; protected set; }

		public ExText totalFriendShieldNum { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVSRFriendShield", out var value);
			loopVSRFriendShield = value;
			__binding.TryGetVariableValue<GameObject>("empty", out var value2);
			empty = value2;
			__binding.TryGetVariableValue<ExText>("friendShieldNum", out var value3);
			friendShieldNum = value3;
			__binding.TryGetVariableValue<ExText>("totalFriendShieldNum", out var value4);
			totalFriendShieldNum = value4;
		}
	}

	private LoopScrollAdapter<UI_FriendShieldMould> friendCells;

	public List<FriendPOD> friendShieldList { get; set; } = new List<FriendPOD>(32);

	protected UIB_UIFriend_Shield ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIFriend_Shield();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		friendCells = InitLoopScroll<UI_FriendShieldMould>(ui.loopVSRFriendShield, OnSheildChanged);
	}

	protected override void OnShow()
	{
		ui.empty.SetActive(value: false);
		UpdateFriendCells();
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.FriendChanged, OnFriendChanged);
	}

	protected override void OnDispose()
	{
		friendShieldList = null;
	}

	public void UpdateFriendCells()
	{
		InitDataList();
		friendCells.RefillCells(friendShieldList.Count);
		ui.empty.SetActive(friendShieldList.Count == 0);
		ui.friendShieldNum.text = friendShieldList.Count.ToString();
		ui.totalFriendShieldNum.text = $"/{TableCenter.global.FriendParam.get_Item(3)}";
	}

	public void InitDataList()
	{
		friendShieldList.Clear();
		foreach (KeyValuePair<long, FriendPOD> shieldListDatum in Singleton<FriendModule>.Instance.GetShieldListData())
		{
			friendShieldList.Add(shieldListDatum.Value);
		}
		friendShieldList.Sort(FriendModuleExtensions.CompareFriendDisplayOrder);
	}

	private void OnSheildChanged(UI_FriendShieldMould module, int arg2)
	{
		FriendPOD data = friendShieldList.get_Item(arg2);
		module.Show(data);
	}

	private void OnFriendChanged()
	{
		if (isActive)
		{
			UpdateFriendCells();
		}
	}
}
