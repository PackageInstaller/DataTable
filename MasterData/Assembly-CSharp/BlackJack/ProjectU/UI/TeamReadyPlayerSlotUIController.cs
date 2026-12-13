using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamReadyPlayerSlotUIController : UIControllerBase
{
	[AutoBind("./AttachRoot", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_attachRoot;

	[AutoBind("./ChatGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_chatStateCtrl;

	[AutoBind("./ChatGroup", AutoBindAttribute.InitState.NotInit, false)]
	private SmallExpressionParseDesc m_smallExpression;

	[AutoBind("./ChatGroup/EmojiImageItem", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_emojiImage;

	[AutoBind("./ChatGroup/DetailGroup/DialogText", AutoBindAttribute.InitState.NotInit, false)]
	private EmojiText m_dialogText;

	private TeamReadyPlayerUIController m_playerCtrl;

	private TeamPlayerContext m_context;

	private int m_slotId;

	public TeamPlayerContext context => m_context;

	public TeamReadyPlayerUIController playerCtrl => m_playerCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_dialogText.Init(m_smallExpression, m_emojiImage);
	}

	public void Init(GameObject _1, int _1)
	{
		m_slotId = _1;
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(_1, m_attachRoot.transform);
		gameObject.transform.localPosition = Vector3.zero;
		m_playerCtrl = GameObjectUtility.AddControllerToGameObject<TeamReadyPlayerUIController>(gameObject);
		m_playerCtrl.SetIndex(m_slotId);
	}

	public void SetPlayer(TeamPlayerContext _1)
	{
		m_context = _1;
		if (_1.isEmpty)
		{
			SetEmpty();
			return;
		}
		m_playerCtrl.SetActiveSafely(_1: true);
		m_playerCtrl.SetPlayer(_1);
		HideChatBubble();
	}

	public void SetEmpty()
	{
		m_playerCtrl.SetActiveSafely(_1: false);
		HideChatBubble();
	}

	public void ShowChatBubble(string _1)
	{
		m_chatStateCtrl.SetActiveSafely(_1: true);
		m_chatStateCtrl.SetToUIStateExtra(m_context.isHost ? "Me" : "Other");
		m_dialogText.SetContent(_1);
	}

	public void HideChatBubble()
	{
		m_chatStateCtrl.SetActiveSafely(_1: false);
	}
}
