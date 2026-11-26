using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class DialogueOptions : UIOptions
{
	public int m_dialogueId;

	public int m_dialogueGroupId;

	public int m_NpcDialogueId;

	public int m_rogueDialogueOrigin;

	public string m_dialogueTitle;

	public RogueCinema m_rogueCinema;

	public override void OnReset()
	{
		base.OnReset();
		m_dialogueId = 0;
		m_dialogueGroupId = 0;
		m_NpcDialogueId = 0;
		m_rogueDialogueOrigin = 0;
		m_dialogueTitle = "";
	}
}
