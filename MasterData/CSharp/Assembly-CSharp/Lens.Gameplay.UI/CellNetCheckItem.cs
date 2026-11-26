using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellNetCheckItem : UIModule
{
	protected const string TXT_CHECK_NAME = "txtCheckName";

	protected const string CHECK_STATUS = "checkStatus";

	protected const string IMG_RIGHT = "imgRight";

	protected const string IMG_CHECKING = "imgChecking";

	protected const string IMG_ERROR = "imgError";

	protected LTextMeshProUGUIBinderWrap<string> m_txtCheckName;

	protected GameObjectBinderWrapBool m_checkStatus;

	protected GameObjectBinderWrapBool m_imgRight;

	protected GameObjectBinderWrapBool m_imgChecking;

	protected GameObjectBinderWrapBool m_imgError;

	private NetCheckEntry m_curEntry;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtCheckName = new LTextMeshProUGUIBinderWrap<string>("txtCheckName", bind);
		m_checkStatus = new GameObjectBinderWrapBool("checkStatus", bind);
		m_imgRight = new GameObjectBinderWrapBool("imgRight", bind);
		m_imgChecking = new GameObjectBinderWrapBool("imgChecking", bind);
		m_imgError = new GameObjectBinderWrapBool("imgError", bind);
	}

	public override void Created()
	{
		Reset();
	}

	public void OnRefresh(NetCheckEntry entry)
	{
		m_curEntry = entry;
		m_txtCheckName.Value = entry.Name;
		SetNetCheckStatus(entry.State);
	}

	public void SetNetCheckStatus(ENetCheckState state)
	{
		if (!m_curEntry.Equals(default(NetCheckEntry)) && m_curEntry.State != state)
		{
			m_curEntry.State = state;
		}
		m_checkStatus.Value = state != ENetCheckState.None;
		m_imgRight.Value = state == ENetCheckState.Success;
		m_imgChecking.Value = state == ENetCheckState.Checking;
		m_imgError.Value = state == ENetCheckState.Fail;
	}

	public ENetCheckState GetNetCheckStatus()
	{
		return m_curEntry.State;
	}

	public void Reset()
	{
		SetNetCheckStatus(ENetCheckState.None);
	}
}
