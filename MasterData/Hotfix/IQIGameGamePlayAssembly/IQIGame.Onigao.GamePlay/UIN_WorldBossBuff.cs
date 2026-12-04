using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_WorldBossBuff : UIBaseNode
{
	protected class UIB_UIN_WorldBossBuff
	{
		public ExImage image_Icon { get; protected set; }

		public ExText text_Num { get; protected set; }

		public GameObject lockNode { get; protected set; }

		public ExImage image_Frame { get; protected set; }

		public ExText text_Condition { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value);
			image_Icon = value;
			__binding.TryGetVariableValue<ExText>("text_Num", out var value2);
			text_Num = value2;
			__binding.TryGetVariableValue<GameObject>("lockNode", out var value3);
			lockNode = value3;
			__binding.TryGetVariableValue<ExImage>("image_Frame", out var value4);
			image_Frame = value4;
			__binding.TryGetVariableValue<ExText>("text_Condition", out var value5);
			text_Condition = value5;
		}
	}

	protected UIB_UIN_WorldBossBuff ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_WorldBossBuff();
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

	public void Show(int skillId, int unlockLevel, int bossLevel)
	{
		Show();
		CfgSkill cfgSkill = TableCenter.skill.Get(skillId);
		if (cfgSkill != null)
		{
			SetImageSprite(ui.image_Icon, cfgSkill.Icon_fullPath);
		}
		bool flag = bossLevel >= unlockLevel;
		ui.lockNode.SetActive(!flag);
		ui.text_Num.text = unlockLevel.ToString();
		ui.text_Condition.text = APIUIWorldBossMain.GetLockDes(unlockLevel);
	}
}
