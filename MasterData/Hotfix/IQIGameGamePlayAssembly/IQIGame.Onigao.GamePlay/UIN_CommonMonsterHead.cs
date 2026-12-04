using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonMonsterHead : UIBaseNode
{
	protected class UIB_UIN_CommonMonsterHead
	{
		public ExImage image { get; protected set; }

		public GameObject choose { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image", out var value);
			image = value;
			__binding.TryGetVariableValue<GameObject>("choose", out var value2);
			choose = value2;
		}
	}

	protected UIB_UIN_CommonMonsterHead ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonMonsterHead();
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

	public void Show(int monsterID)
	{
		CfgMonster cfgMonster = TableCenter.monster.Get(monsterID);
		SetImageSprite(ui.image, cfgMonster.MonsterHeadIcon_fullPath);
	}
}
