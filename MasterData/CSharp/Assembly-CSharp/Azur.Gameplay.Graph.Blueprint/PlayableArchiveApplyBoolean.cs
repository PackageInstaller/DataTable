using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 存档读取_bool", 0)]
[Color("325ea6")]
[Category("世界/玩法")]
[Description("读取玩法中的布尔值存档数据, 其他情况获取失败时结果默认为false")]
public class PlayableArchiveApplyBoolean : WorldFlowNode
{
	private ValueInput<int> m_ArchiveId;

	private bool m_GetSuccess;

	protected override void RegisterPorts()
	{
		m_ArchiveId = AddValueInput<int>("存档Id");
		AddValueOutput("是否获取成功", () => m_GetSuccess);
		AddValueOutput("Flag", GetFlag);
	}

	private bool GetFlag()
	{
		m_GetSuccess = false;
		if (TryGetBooleanArchiveInfo(out var archiveInfo))
		{
			m_GetSuccess = true;
			return archiveInfo.flag;
		}
		return false;
	}

	private bool TryGetBooleanArchiveInfo(out BooleanArchiveInfo archiveInfo)
	{
		archiveInfo = null;
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return false;
		}
		PlayableArchiveController component = playableUnit.GetComponent<PlayableArchiveController>();
		if (component == null)
		{
			return false;
		}
		archiveInfo = component.GetArchiveInfo(m_ArchiveId.value) as BooleanArchiveInfo;
		return archiveInfo != null;
	}
}
