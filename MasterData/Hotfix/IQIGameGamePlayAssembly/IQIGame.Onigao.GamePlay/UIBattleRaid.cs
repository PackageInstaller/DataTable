using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIBattleRaid : UIBaseWindow
{
	protected class UIB_UIBattleRaid
	{
		public GameObject BlueTeam { get; protected set; }

		public GameObject RedTeam { get; protected set; }

		public GameObject Normal { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("BlueTeam", out var value);
			BlueTeam = value;
			__binding.TryGetVariableValue<GameObject>("RedTeam", out var value2);
			RedTeam = value2;
			__binding.TryGetVariableValue<GameObject>("Normal", out var value3);
			Normal = value3;
		}
	}

	public class UD_BattleRaid : UIBaseData
	{
		public BattleTeamId strikeTeam;

		public override void OnPoolReset()
		{
			strikeTeam = BattleTeamId.Red;
		}

		public static UD_BattleRaid Create(BattleTeamId strikeTeam)
		{
			UD_BattleRaid uD_BattleRaid = ClassPool<UD_BattleRaid>.Get();
			uD_BattleRaid.strikeTeam = strikeTeam;
			return uD_BattleRaid;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIBattleRaid",
		parentPath = "Battle",
		layer = EUILayer.Normal
	};

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIBattleRaid ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIBattleRaid();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_BattleRaid uD_BattleRaid)
		{
			ui.Normal.SetActive(uD_BattleRaid.strikeTeam == BattleTeamId.Null);
			ui.BlueTeam.SetActive(uD_BattleRaid.strikeTeam == BattleTeamId.Blue);
			ui.RedTeam.SetActive(uD_BattleRaid.strikeTeam == BattleTeamId.Red);
		}
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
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
}
