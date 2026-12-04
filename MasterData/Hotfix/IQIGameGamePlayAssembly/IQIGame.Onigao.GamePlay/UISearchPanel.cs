using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UISearchPanel : UIBaseNode
{
	protected class UIB_UISearchPanel
	{
		public ExText searchId { get; protected set; }

		public ExButton btnRecommand { get; protected set; }

		public ExButton btnSearch { get; protected set; }

		public ExText txtId { get; protected set; }

		public ExButton btnCopyUID { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("searchId", out var value);
			searchId = value;
			__binding.TryGetVariableValue<ExButton>("btnRecommand", out var value2);
			btnRecommand = value2;
			__binding.TryGetVariableValue<ExButton>("btnSearch", out var value3);
			btnSearch = value3;
			__binding.TryGetVariableValue<ExText>("txtId", out var value4);
			txtId = value4;
			__binding.TryGetVariableValue<ExButton>("btnCopyUID", out var value5);
			btnCopyUID = value5;
		}
	}

	protected UIB_UISearchPanel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UISearchPanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.txtId.text = APIUIFriend.GetPlayerUIDStr();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnRecommand.AddClickEvent(OnClickRecommand);
		ui.btnSearch.AddClickEvent(OnClickSearch);
		ui.btnCopyUID.AddClickEvent(OnClickCopyUID);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClickSearch()
	{
		string text = ui.searchId.text.Trim();
		if (!string.IsNullOrEmpty(text))
		{
			if (long.TryParse(text, out var result) && result == GameDataCenter.PlayerData.guid)
			{
				NoticeModule.ShowNotice(APIUIFriend.Notice_Search_Self);
			}
			else
			{
				Singleton<FriendModule>.Instance.SearchPlayer(text).Forget();
			}
		}
	}

	private void OnClickCopyUID()
	{
		PlayerData playerData = GameDataCenter.PlayerData;
		if (playerData != null)
		{
			GUIUtility.systemCopyBuffer = playerData.guid.ToString();
			NoticeModule.ShowNotice(APIUIFriend.Notice_Copy_UID);
		}
	}

	private void OnClickRecommand()
	{
		Singleton<FriendModule>.Instance.RecommandPlayer().Forget();
	}
}
