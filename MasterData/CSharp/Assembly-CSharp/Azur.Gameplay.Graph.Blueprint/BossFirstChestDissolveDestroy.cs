using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Boss首通宝箱 溶解销毁", 0)]
[Category("世界/玩法")]
[Description("溶解并销毁Boss首通宝箱实体，通过Entity反查chestId后执行溶解效果+DestroyObject")]
public class BossFirstChestDissolveDestroy : WorldFlowNode
{
	[Name("溶解时长(秒)", 0)]
	public float dissolveTime = 2f;

	private FlowOutput m_Out;

	private EntityInput<EntityHandle> m_inputEntity;

	private Flow m_InputFlow;

	private uint m_DissolveTimerId;

	private uint m_ChestId;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		m_inputEntity = AddEntityInput<EntityHandle>("Target Entity");
	}

	protected override void OnStop()
	{
		if (m_DissolveTimerId != 0)
		{
			InvokeManager.Cancel(m_DissolveTimerId);
			m_DissolveTimerId = 0u;
		}
		if (m_ChestId != 0)
		{
			AzurWorld.BossFirstChestMgr.DestroyObject(m_ChestId);
			m_ChestId = 0u;
		}
	}

	private void OnFlowInput(Flow f)
	{
		m_InputFlow = f;
		m_DissolveTimerId = 0u;
		m_ChestId = 0u;
		EntityHandle value = m_inputEntity.value;
		int valueOrDefault = (value?.entity?.data?.entityId).GetValueOrDefault();
		if (valueOrDefault == 0)
		{
			MJLog.LogError("[BossFirstChestDissolveDestroy] 无法获取Entity的entityId", ELogModule.World);
			m_Out?.Call(m_InputFlow);
			return;
		}
		uint chestId = AzurWorld.BossFirstChestMgr.FindChestIdByEntityId(valueOrDefault);
		m_ChestId = chestId;
		if (value.IsValid())
		{
			uint capturedChestId = m_ChestId;
			m_DissolveTimerId = WorldHelper.DissolveEntity(value, destroy: false, dissolveTime, isShow: false, EEntityHideSource.Common, () =>
			{
				m_DissolveTimerId = 0u;
				if (capturedChestId != 0)
				{
					AzurWorld.BossFirstChestMgr.DestroyObject(capturedChestId);
				}
				m_ChestId = 0u;
				m_Out?.Call(m_InputFlow);
			});
			if (m_DissolveTimerId == 0)
			{
				if (m_ChestId != 0)
				{
					AzurWorld.BossFirstChestMgr.DestroyObject(m_ChestId);
				}
				m_ChestId = 0u;
				m_Out?.Call(m_InputFlow);
			}
		}
		else
		{
			if (m_ChestId != 0)
			{
				AzurWorld.BossFirstChestMgr.DestroyObject(m_ChestId);
			}
			m_ChestId = 0u;
			m_Out?.Call(m_InputFlow);
		}
	}
}
