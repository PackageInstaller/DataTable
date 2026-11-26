using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.WorldInteract;

public class TransferHomeRoadsignAction : WorldInteractActionBase
{
	private int m_PointId;

	private int m_SceneId;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_PointId = 0;
		m_SceneId = 0;
		if (int.TryParse(Data.overrideParam, out m_PointId))
		{
			TDWorldBorthpos data = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(m_PointId);
			m_SceneId = data.cityId;
			TDWords data2 = TDWordsTable.GetData("ui_task_main_goto");
			Data.SetLangString(data2.words, data.name);
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u && m_SceneId != 0 && m_PointId != 0)
		{
			AzurWorld.proxyCenter.RequestTransfer(m_SceneId, m_PointId);
		}
	}
}
