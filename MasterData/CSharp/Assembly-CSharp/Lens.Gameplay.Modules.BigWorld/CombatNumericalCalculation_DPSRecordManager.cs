using System.Collections.Generic;
using Lens.Framework.Core;
using Lens.Framework.Utility;

namespace Lens.Gameplay.Modules.BigWorld;

public class CombatNumericalCalculation_DPSRecordManager : IDPSRecordManager
{
	public IReadOnlyList<string> operators => DPSRecordManager.operators;

	public IReadOnlyList<string> functions => DPSRecordManager.functions;

	public int PLAYER_OTHER_DAMAGE => -114514;

	public int ENEMY_OTHER_DAMAGE => -1919810;

	public bool DpsConsole(ICombatNumericalUnit executorData)
	{
		if (Singleton<DPSRecordManager>.isInstanced && (DPSRecordManager.GetIsRecording() || DPSRecordManager.outputConsole) && (0xD044806 & (1L << executorData.entityType)) > 0)
		{
			return true;
		}
		return false;
	}

	public bool DpsRecord(ICombatNumericalUnit executorData)
	{
		AliveData data = ((AliveEntity)executorData).data;
		if (Singleton<DPSRecordManager>.isInstanced && (DPSRecordManager.GetIsRecording() || DPSRecordManager.outputConsole) && (data.entityType == EEntityType.Monster || data.entityType == EEntityType.Hero || data.entityType == EEntityType.Pet || data.entityType == EEntityType.KiBo || data.entityType == EEntityType.KiBoMonster))
		{
			return true;
		}
		return false;
	}

	public bool GetIsRecording()
	{
		return DPSRecordManager.GetIsRecording();
	}

	public void Record(int entityId, float damage, int skillGroupId)
	{
		DPSRecordManager.Record(entityId, damage, skillGroupId);
	}

	public void RecordNew(int entityId, IDPSRecordContext context)
	{
		if (context is CombatNumericalCalculation_DpsRecordContext combatNumericalCalculation_DpsRecordContext)
		{
			DPSRecordManager.RecordNew(entityId, combatNumericalCalculation_DpsRecordContext);
		}
	}
}
