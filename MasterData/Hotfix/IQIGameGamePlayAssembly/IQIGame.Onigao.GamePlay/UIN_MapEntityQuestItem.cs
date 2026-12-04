using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapEntityQuestItem : UIBaseNode
{
	protected class UIB_UIN_MapEntityQuestItem
	{
		public ExText textName { get; protected set; }

		public ExButton button { get; protected set; }

		public ExImage background { get; protected set; }

		public ExImage imgRewardShow { get; protected set; }

		public GameObject imgCanFail { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textName", out var value);
			textName = value;
			__binding.TryGetVariableValue<ExButton>("button", out var value2);
			button = value2;
			__binding.TryGetVariableValue<ExImage>("background", out var value3);
			background = value3;
			__binding.TryGetVariableValue<ExImage>("imgRewardShow", out var value4);
			imgRewardShow = value4;
			__binding.TryGetVariableValue<GameObject>("imgCanFail", out var value5);
			imgCanFail = value5;
		}
	}

	private int _questCid;

	private Action<int> onClickQuest;

	protected UIB_UIN_MapEntityQuestItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MapEntityQuestItem();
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
		ui.button.onClick.AddListener(OnClickButton);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(int questCid, Action<int> onClickQuest)
	{
		_questCid = questCid;
		this.onClickQuest = onClickQuest;
		CfgQuest cfgQuest = TableCenter.quest.Get(questCid);
		ui.textName.text = cfgQuest.Name;
		ui.imgCanFail.SetActive(cfgQuest.CanFail);
		SetImageSprite(ui.background, APIUIMap.GetEntityRelatedQuestBg(cfgQuest.Type));
		bool flag = APIUIMap.TryGetQuestRewardShowImgPath(cfgQuest.RewardShowType, out var path);
		ui.imgRewardShow.SetActive(flag);
		if (flag)
		{
			SetImageSprite(ui.imgRewardShow, path);
		}
	}

	private void OnClickButton()
	{
		onClickQuest?.Invoke(_questCid);
	}
}
