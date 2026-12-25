using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class SingleBlockProcessAdapter : BlockProcessAdapter
{
	public ProcessType processType => m_processList.get_Item(0).Type;

	public ActionProcess process => m_processList.get_Item(0);

	protected override ProcessClip OnGetClip()
	{
		if (m_processList.Count > 0)
		{
			return ActionProcessFactory.CreateProcessClip(process);
		}
		return null;
	}
}
