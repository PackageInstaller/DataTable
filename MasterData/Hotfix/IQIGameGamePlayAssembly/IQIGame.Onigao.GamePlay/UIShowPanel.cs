using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.POD;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIShowPanel : UIBaseNode
{
	protected class UIB_UIShowPanel
	{
		public ExButton btnApplyAll { get; protected set; }

		public ExLoopVerticalScrollRect loopVSRFriendSearch { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnApplyAll", out var value);
			btnApplyAll = value;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVSRFriendSearch", out var value2);
			loopVSRFriendSearch = value2;
		}
	}

	private LoopScrollAdapter<UI_FriendSearchMould> friendCells;

	private List<FriendPOD> searchList { get; set; } = new List<FriendPOD>(8);

	protected UIB_UIShowPanel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIShowPanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		friendCells = InitLoopScroll<UI_FriendSearchMould>(ui.loopVSRFriendSearch, OnSearchFriendChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnApplyAll.AddClickEvent(() =>
		{
			OnClickApplyAll().Forget();
		});
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		searchList = null;
	}

	private void OnSearchFriendChanged(UI_FriendSearchMould module, int arg2)
	{
		FriendPOD friendData = searchList.get_Item(arg2);
		module.Show(friendData);
	}

	private async UniTaskVoid OnClickApplyAll()
	{
		Dictionary<long, FriendPOD> searchListData = Singleton<FriendModule>.Instance.GetSearchListData();
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, FriendPOD> item in searchListData)
		{
			if (!Singleton<FriendModule>.Instance.IsBlocked(item.Value.id))
			{
				list.Add(item.Value.id);
			}
		}
		if (await Singleton<FriendModule>.Instance.AddFriend(list))
		{
			Singleton<FriendModule>.Instance.DeleteSearchListData(0L);
		}
	}

	internal void RefillCells()
	{
		List<KeyValuePair<long, FriendPOD>> list = Singleton<FriendModule>.Instance.GetSearchListData().ToList();
		searchList.Clear();
		foreach (KeyValuePair<long, FriendPOD> item in list)
		{
			searchList.Add(item.Value);
		}
		friendCells.RefillCells(searchList.Count);
	}
}
