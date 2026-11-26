using Lens.Framework;

namespace Azur.Gameplay.FunctionModuleForbid;

public class ForbidReasonBuilder
{
	private ForbidReason m_BuildingForbidReason;

	public bool isBuilding => m_BuildingForbidReason != null;

	public void StartBuild(bool isCustomReason, EForbidReasonType reasonType, string customReasonType)
	{
		if (m_BuildingForbidReason != null)
		{
			AbandonBuild();
		}
		m_BuildingForbidReason = ClassManager.Get<ForbidReason>();
		m_BuildingForbidReason.Init(isCustomReason, reasonType, customReasonType);
	}

	public ForbidReason FinishBuild()
	{
		ForbidReason buildingForbidReason = m_BuildingForbidReason;
		m_BuildingForbidReason = null;
		return buildingForbidReason;
	}

	public void AbandonBuild()
	{
		if (m_BuildingForbidReason != null)
		{
			ClassManager.Free(m_BuildingForbidReason);
			m_BuildingForbidReason = null;
		}
	}

	public void AddForbidAction(EForbidModuleType moduleType, ForbidAction action)
	{
		if (m_BuildingForbidReason != null)
		{
			m_BuildingForbidReason.AddForbidAction(moduleType, action);
		}
	}

	public void AddShowFlyMsgForbidAction(EForbidModuleType moduleType, string msgKey)
	{
		if (m_BuildingForbidReason != null)
		{
			ShowFlyMsgForbidAction showFlyMsgForbidAction = ClassManager.Get<ShowFlyMsgForbidAction>();
			showFlyMsgForbidAction.Init(msgKey);
			m_BuildingForbidReason.AddForbidAction(moduleType, showFlyMsgForbidAction);
		}
	}

	public void AddCloseUIPageAction(EForbidModuleType moduleType, string pageName)
	{
		if (m_BuildingForbidReason != null)
		{
			CloseUIPageAction closeUIPageAction = ClassManager.Get<CloseUIPageAction>();
			closeUIPageAction.Init(pageName);
			m_BuildingForbidReason.AddForbidAction(moduleType, closeUIPageAction);
		}
	}
}
