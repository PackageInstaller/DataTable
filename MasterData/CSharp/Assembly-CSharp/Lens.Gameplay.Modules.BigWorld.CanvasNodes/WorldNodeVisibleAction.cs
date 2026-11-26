using System;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Common/Action")]
[Description("控制大世界结点显隐（仅单人大世界模式支持此功能）")]
[Name("大世界结点控制（仅单人大世界模式支持此功能）", 0)]
public class WorldNodeVisibleAction : ActionTask
{
	[Flags]
	public enum HiddenFlags
	{
		None = 0,
		NPC = 2,
		Enemy = 4,
		Item = 8,
		Environment = 0x10,
		BattleMonster = 0x20,
		RandomEvt = 0x40,
		TaskTarget = 0x80,
		All = NPC | Enemy | Item | Environment | BattleMonster | RandomEvt | TaskTarget,
		Max = Item
	}

	[Name("结点筛选", 0)]
	public HiddenFlags flags;

	[Name("可见性", 0)]
	public bool visible;

	[Name("AOI是否根据可见性暂停/恢复", 0)]
	public bool isAOIPauseEnable = true;

	private string[] m_azurWorldNodeNames = new string[9]
	{
		string.Empty,
		"[Node-NPC]",
		"[Node-Enemy]",
		"[Node-Item]",
		"[Node-Enviroment]",
		"[Node-BattleMonster]",
		"[Node-RandomEvt]",
		"[Node-TaskTarget]",
		"[Node-BattleField]"
	};

	protected override void OnExecute()
	{
		if (!visible && AzurWorld.Instance.OnlineMode != SceneMode.SceneModeSingleWorld)
		{
			EndAction();
			return;
		}
		for (int i = 1; i < 8; i++)
		{
			if (flags.HasFlag((HiddenFlags)(1 << i)))
			{
				AzurWorld.Instance.SetNodeVisible(m_azurWorldNodeNames.SafeGetData(i), visible, WorldConst.EAzurWorldNodeHideType.ActionTask);
			}
		}
		if (visible)
		{
			BattleFieldEntity battleFieldEntity = entity.GetEntity<BattleFieldEntity>();
			if (battleFieldEntity != null)
			{
				AzurWorld.AOI?.BlockBattleItemShow(block: false);
				battleFieldEntity.SetBattleItemShowBlocked(blocked: false);
			}
		}
		else if (AzurWorld.proxyCenter.curWorldType == EWorldType.World)
		{
			BattleFieldEntity battleFieldEntity2 = entity.GetEntity<BattleFieldEntity>();
			if (battleFieldEntity2 != null)
			{
				AzurWorld.AOI?.BlockBattleItemShow(block: true);
				battleFieldEntity2.SetBattleItemShowBlocked(blocked: true);
			}
		}
		EndAction();
	}

	protected override void OnStop()
	{
	}
}
