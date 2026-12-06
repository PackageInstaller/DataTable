using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIPop_ChatFriendList : UIBase
{
	public NewCommonLoopScrollList friendLoopScrollList;

	public Transform trans_noFriend;

	private List<ProtoData_Friend__brief> friendDataList;

	private ProtoData_Friend__brief _selectFriendData;

	private Transform _selectTrans;

	public override void Init()
	{
		base.Init();
		friendLoopScrollList.refreshFunc = RefreshFriendItem;
		RefreshFriendLoopList();
	}

	public override void Term()
	{
		base.Term();
	}

	private void RefreshFriendLoopList()
	{
		friendDataList = Singleton<FriendManager>.Get().GetFriendList(FriendOption.Check);
		friendLoopScrollList.RefreshList(friendDataList.Count);
		GLMisc.SetActive(trans_noFriend, friendDataList.Count == 0);
	}

	private void RefreshFriendItem(int dataIndex, Transform trans)
	{
		if (friendDataList.Count > dataIndex)
		{
			ProtoData_Friend__brief friendData = friendDataList.get_Item(dataIndex);
			GLMisc.SetPlayerPortrait(GLMisc.GetUI2DSprite(trans, "sprite_Head"), spriteBox: GLMisc.GetUI2DSprite(trans, "sprite_Frame"), portrait: friendData.portrait_0, box: friendData.portrait_1);
			GLMisc.SetText(trans, "label_PlayerName", friendData.user_name);
			GLMisc.SetText(trans, "label_Level", friendData.lvl.ToString());
			Transform spriteSelect = GLMisc.GetChild(trans, "spriteSelect", isActive: false);
			if (_selectFriendData == friendData)
			{
				GLMisc.SetActive(spriteSelect, in_enable: true);
			}
			GLMisc.AddButtonListener(trans, () =>
			{
				ClickFriendItem(friendData, spriteSelect);
			});
		}
	}

	private void ClickFriendItem(ProtoData_Friend__brief data, Transform transSelect)
	{
		_selectFriendData = data;
		GLMisc.SetActive(_selectTrans, in_enable: false);
		_selectTrans = transSelect;
		GLMisc.SetActive(_selectTrans, in_enable: true);
	}

	public void CB_ClickCreateChatBtn()
	{
		if (_selectFriendData != null)
		{
			Singleton<ChatManager>.Get().LastChatPlayer = _selectFriendData;
			Singleton<SignalManager>.Get().Find<Signal_Flush_Chat_SwitchPanel>()?.Invoke(ChatType.Friend);
			closeMe();
		}
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
