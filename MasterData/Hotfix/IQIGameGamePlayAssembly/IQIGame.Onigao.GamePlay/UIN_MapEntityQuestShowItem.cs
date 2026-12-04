using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapEntityQuestShowItem : UIBaseNode
{
	protected class UIB_UIN_MapEntityQuestShowItem
	{
		public ExText textName { get; protected set; }

		public ExImage background { get; protected set; }

		public ExImage imgRewardShow { get; protected set; }

		public GameObject imgCanFail { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textName", out var value);
			textName = value;
			__binding.TryGetVariableValue<ExImage>("background", out var value2);
			background = value2;
			__binding.TryGetVariableValue<ExImage>("imgRewardShow", out var value3);
			imgRewardShow = value3;
			__binding.TryGetVariableValue<GameObject>("imgCanFail", out var value4);
			imgCanFail = value4;
		}
	}

	protected UIB_UIN_MapEntityQuestShowItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MapEntityQuestShowItem();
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
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(int questCid)
	{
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
}
