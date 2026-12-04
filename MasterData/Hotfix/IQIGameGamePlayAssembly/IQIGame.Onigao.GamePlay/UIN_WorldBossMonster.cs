using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_WorldBossMonster : UIBaseNode
{
	protected class UIB_UIN_WorldBossMonster
	{
		public ExImage image_Frame { get; protected set; }

		public ExImage image_Icon { get; protected set; }

		public ExButton btnMonsterHead { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image_Frame", out var value);
			image_Frame = value;
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value2);
			image_Icon = value2;
			__binding.TryGetVariableValue<ExButton>("btnMonsterHead", out var value3);
			btnMonsterHead = value3;
		}
	}

	private int _monsterGroupId;

	private int _monsterId;

	private float _powerCoefficient;

	protected UIB_UIN_WorldBossMonster ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_WorldBossMonster();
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
		ui.btnMonsterHead.onClick.AddListener(OnBtnMonsterHead);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(int monsterGroupId, int monsterId, bool selected, float powerCoefficient)
	{
		Show();
		_monsterGroupId = monsterGroupId;
		_monsterId = monsterId;
		_powerCoefficient = powerCoefficient;
		CfgMonster cfgMonster = TableCenter.monster.Get(monsterId);
		SetImageSprite(ui.image_Icon, cfgMonster.MonsterHeadIcon_fullPath);
		ui.image_Frame.SetActive(selected);
	}

	private void OnBtnMonsterHead()
	{
		OpenUI<UICommonMonsterTips>(UD_UICommonMonsterTips.Create(_monsterGroupId, _monsterId, _powerCoefficient));
	}
}
