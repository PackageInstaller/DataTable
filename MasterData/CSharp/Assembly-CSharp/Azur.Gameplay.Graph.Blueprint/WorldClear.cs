using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("大世界清场", 0)]
[Category("世界/通用/表现")]
[Description("大世界清场")]
public class WorldClear : WorldFlowNode
{
	public List<EWorldObjectType> worldTypes = new List<EWorldObjectType>();

	public bool visible;

	public bool ignorePlayableCreate;

	[Name("仅保留本玩法的对象", 0)]
	[Description("隐藏其他玩法及无玩法归属的对象，只保留本蓝图所属PlayableUnit创建的对象；优先级高于ignorePlayableCreate")]
	public bool keepOnlySelfPlayable;

	private FlowOutput m_Out;

	private bool hasRun;

	private int m_KeepVisiblePlayableId;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Out = AddFlowOutput("Out");
	}

	private void OnInput(Flow f)
	{
		if (!visible)
		{
			DispatchWorldClearState(active: true);
		}
		hasRun = true;
		m_KeepVisiblePlayableId = ResolveSelfPlayableId();
		foreach (EWorldObjectType worldType in worldTypes)
		{
			SetTypeVisible(visible, worldType);
		}
		m_Out.Call(f);
	}

	protected override void OnStop()
	{
		if (!visible && hasRun)
		{
			foreach (EWorldObjectType worldType in worldTypes)
			{
				SetTypeVisible(show: true, worldType);
			}
			DispatchWorldClearState(active: false);
		}
		hasRun = false;
		m_KeepVisiblePlayableId = 0;
	}

	private static void DispatchWorldClearState(bool active)
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnWorldClearStateChanged, VarList.Get() < active);
	}

	private void SetTypeVisible(bool show, EWorldObjectType type)
	{
		if (keepOnlySelfPlayable || ignorePlayableCreate)
		{
			AzurWorld.visbleMgr.SetWorldTypeIgnorePlayableVisible(show, type, EEntityHideSource.WorldClearNodeIgnorePlayable, m_KeepVisiblePlayableId);
		}
		else
		{
			AzurWorld.visbleMgr.SetWorldTypeVisible(show, type, EEntityHideSource.WorldClearNode);
		}
	}

	private int ResolveSelfPlayableId()
	{
		if (!keepOnlySelfPlayable)
		{
			return 0;
		}
		PlayableObject playableObject;
		return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject)?.id ?? 0;
	}
}
