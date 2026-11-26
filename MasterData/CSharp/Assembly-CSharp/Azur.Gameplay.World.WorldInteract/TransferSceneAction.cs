using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.WorldInteract;

public class TransferSceneAction : WorldInteractActionBase
{
	private int m_PosId;

	private int m_SceneId;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_PosId = 0;
		m_SceneId = 0;
		if (int.TryParse(Data.overrideParam, out m_PosId))
		{
			m_SceneId = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(m_PosId).cityId;
			TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(m_SceneId);
			TDWords data2 = TDWordsTable.GetData("ui_leaveFor");
			Data.SetLangString(data2.words, data.city);
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u && m_SceneId != 0 && m_PosId != 0)
		{
			AzurWorld.proxyCenter.RequestTransfer(m_SceneId, m_PosId);
		}
	}
}
