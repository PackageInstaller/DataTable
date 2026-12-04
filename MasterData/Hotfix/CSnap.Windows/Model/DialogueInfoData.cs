using CSnap.Client;
using CSnap.UIFramework;
using cfg.common;

namespace Model;

public class DialogueInfoData : IParameterData
{
	public int m_groupId;

	public int m_stepId;

	private ModelDialogue _modelDialogue;

	public dialogueConfig m_dialogCfg;

	public DialogueInfoData(int groupId, int stepId = -1)
	{
		m_groupId = groupId;
		m_stepId = stepId;
		_modelDialogue = ModelFacade4All.GetModel<ModelDialogue>();
		if (m_stepId == -1)
		{
			m_stepId = _modelDialogue.GetNextDialogueStep(m_groupId, m_stepId);
		}
		m_dialogCfg = PbConfigManager.GetTables().TbdialogueConfig.Get(m_groupId, m_stepId);
	}

	public bool isEmpty()
	{
		if (m_groupId != -1 && m_stepId != -1)
		{
			return m_dialogCfg == null;
		}
		return true;
	}

	public bool MoveToNext()
	{
		m_stepId = _modelDialogue.GetNextDialogueStep(m_groupId, m_stepId);
		m_dialogCfg = PbConfigManager.GetTables().TbdialogueConfig.Get(m_groupId, m_stepId);
		return !isEmpty();
	}
}
