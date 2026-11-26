using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.UI;

public class CellRogueInsideStoryDialogue : UIModule
{
	private const string TITLE_ROOT = "title_root";

	private const string TXT_NAME = "txt_name";

	private const string TXT_MESSAGE = "txt_message";

	private GameObjectBinderWrapBool m_titleRoot;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtMessage;

	private int m_id;

	public override void BindComponent()
	{
		base.BindComponent();
		m_titleRoot = new GameObjectBinderWrapBool("title_root", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtMessage = new LTextMeshProUGUIBinderWrap<string>("txt_message", bind);
	}

	public override void Created()
	{
	}

	public void SetByDialogueId(int id, int eventIndex = 0)
	{
		m_id = id;
		TDRogueEmergenciesGather data = TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetData(id);
		if (data != null)
		{
			m_titleRoot.Value = false;
			switch ((ERogueDialogueType)data.charactertype)
			{
			case ERogueDialogueType.NpcDialogue:
				m_titleRoot.Value = true;
				m_txtName.Value = data.charactername.value;
				m_txtMessage.Value = data.speechcontent.value;
				break;
			case ERogueDialogueType.PlayerDialogue:
				m_titleRoot.Value = true;
				m_txtName.Value = LuaShitManager.GetTable("L_PlayerStore").DoFunc<string>("getPlayerName");
				m_txtMessage.Value = data.speechcontent.value;
				break;
			case ERogueDialogueType.EventDialogue:
				m_titleRoot.Value = true;
				m_txtMessage.Value = data.jumptext.get_Item(eventIndex).value;
				break;
			case ERogueDialogueType.NarrationDialogue:
				break;
			}
		}
	}
}
