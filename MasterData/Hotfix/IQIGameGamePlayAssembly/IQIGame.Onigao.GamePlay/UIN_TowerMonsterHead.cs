using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_TowerMonsterHead : UIBaseNode
{
	protected class UIB_UIN_TowerMonsterHead
	{
		public ExImage image_Icon { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value);
			image_Icon = value;
		}
	}

	protected UIB_UIN_TowerMonsterHead ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_TowerMonsterHead();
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
		Show();
		CfgMonster cfgMonster = TableCenter.monster.Get(monsterID);
		SetImageSprite(ui.image_Icon, cfgMonster.MonsterHeadIcon_fullPath);
	}
}
