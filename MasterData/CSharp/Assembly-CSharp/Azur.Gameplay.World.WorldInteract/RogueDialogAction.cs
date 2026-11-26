using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.World.WorldInteract;

public class RogueDialogAction : WorldInteractActionBase
{
	private int m_TransferIndex;

	private int m_rogueDialogue;

	private float m_verticalAxis;

	private float m_horizontalAxis;

	private float m_volume;

	private float[] m_cinemaVector = new float[3];

	private RogueCinema m_rogueCinema;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		int.TryParse(Data.overrideParam.Split(',')[0], out m_rogueDialogue);
		int.TryParse(Data.overrideParam.Split(',')[0], out m_TransferIndex);
		float.TryParse(Data.overrideParam.Split(',')[1], out m_cinemaVector[0]);
		float.TryParse(Data.overrideParam.Split(',')[2], out m_cinemaVector[1]);
		float.TryParse(Data.overrideParam.Split(',')[3], out m_cinemaVector[2]);
		float.TryParse(Data.overrideParam.Split(',')[4], out m_verticalAxis);
		float.TryParse(Data.overrideParam.Split(',')[5], out m_horizontalAxis);
		float.TryParse(Data.overrideParam.Split(',')[6], out m_volume);
		m_rogueCinema.m_cinemaVector = m_cinemaVector;
		m_rogueCinema.m_verticalAxis = m_verticalAxis;
		m_rogueCinema.m_horizontalAxis = m_horizontalAxis;
		m_rogueCinema.m_volume = m_volume;
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) > 1u)
		{
			return;
		}
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity != null)
		{
			int worldGuid = worldEntity.GetWorldGuid();
			TDRogueEmergenciesOrigin data = TDBaseTable<TDRogueEmergenciesOriginTable, TDRogueEmergenciesOrigin, int>.GetData(m_rogueDialogue);
			if (data != null)
			{
				int gatherid = data.gatherid;
				int gatherfirstid = data.gatherfirstid;
				string value = data.gathertitle.value;
				DialogueOptions dialogueOptions = ClassManager.Get<DialogueOptions>();
				dialogueOptions.OnReset();
				dialogueOptions.m_rogueDialogueOrigin = m_rogueDialogue;
				dialogueOptions.m_dialogueId = gatherfirstid;
				dialogueOptions.m_dialogueGroupId = gatherid;
				dialogueOptions.m_NpcDialogueId = worldGuid;
				dialogueOptions.m_dialogueTitle = value;
				dialogueOptions.m_rogueCinema = m_rogueCinema;
				UIManager.Open<PageRogueInsideDialogue>(dialogueOptions);
			}
		}
	}
}
