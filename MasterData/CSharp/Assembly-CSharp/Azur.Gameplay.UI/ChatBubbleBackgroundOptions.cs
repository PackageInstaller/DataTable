namespace Azur.Gameplay.UI;

public class ChatBubbleBackgroundOptions : UIOptions
{
	public int m_id;

	public int m_sortValue;

	public BubbleBackGroundStatus m_status;

	public BubbleShowType m_showType;

	public bool m_isDirty;

	public override void OnReset()
	{
		base.OnReset();
		m_id = 0;
		m_sortValue = 0;
		m_isDirty = false;
		m_status = BubbleBackGroundStatus.None;
		m_showType = BubbleShowType.None;
	}
}
