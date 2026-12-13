using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public abstract class BattleCardHistoryItemUIBase : UIControllerBase
{
	public CardRecord m_cardRecord;

	public BattleCardInstanceInfo m_cardInstanceIfo;

	[FormerlySerializedAs("cardHistoryCardIconItem")]
	public BattleSouShenHandItemRootUI cardHistoryCardIconItemRoot;

	[AutoBind("./ShortCardDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardItemDummy;

	[AutoBind("./TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardNameText;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickArea;

	[AutoBind("./FriendOrEnemy", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_friendOrEnemyUIState;

	[AutoBind("./FriendOrEnemy/Friend/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public ColorWeaknessComp m_friendImageColorWeakness;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		cardHistoryCardIconItemRoot = BattleSouShenHandItemRootUI.Create(m_cardItemDummy.transform);
		m_clickArea.OnClick.AddListener(() =>
		{
			Singleton<EventManager>.Instance._0024sNb(EventID.SouShenBattleCardHistoryCardItemClick, m_cardInstanceIfo);
		});
	}

	public virtual void RefreshUI(CardRecord _1)
	{
		m_cardRecord = _1;
		m_cardInstanceIfo = new BattleCardInstanceInfo(m_cardRecord.Card._0024NLA(), m_cardRecord.Card._0024MLA(), m_cardRecord.ControllerId, _1);
		cardHistoryCardIconItemRoot.SetData(_1.ControllerId, _1.Card._0024NLA(), _1: true, _1: false, _1);
		m_friendOrEnemyUIState.SetToUIStateExtra((_1.ControllerId == Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId) ? "Friend" : "Enemy", true);
		m_cardNameText.text = m_cardInstanceIfo.CardName;
		m_friendImageColorWeakness.ChangeSprite();
	}
}
