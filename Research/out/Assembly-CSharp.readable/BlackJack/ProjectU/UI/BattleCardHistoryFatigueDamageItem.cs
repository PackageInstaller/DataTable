using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCardHistoryFatigueDamageItem : UIControllerBase
{
	public CardRecord m_cardRecord;

	public BattleSouShenHandItemRootUI cardHistoryCardIconItemRoot;

	[AutoBind("./ShortCardDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardItemDummy;

	[AutoBind("./TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardNameText;

	[AutoBind("./FriendOrEnemy", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_friendOrEnemyUIState;

	[AutoBind("./FriendOrEnemy/Friend/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public ColorWeaknessComp m_friendImageColorWeakness;

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_desScrollView;

	[AutoBind("./ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_skillDecText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		cardHistoryCardIconItemRoot = BattleSouShenHandItemRootUI.Create(m_cardItemDummy.transform);
	}

	public void RefreshUI(CardRecord p1)
	{
		m_cardRecord = p1;
		cardHistoryCardIconItemRoot.SetAsFatigueDamageCard();
		m_friendOrEnemyUIState.SetToUIStateExtra((p1.ControllerId == Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId) ? "Friend" : "Enemy", p2: true);
		m_cardNameText.text = StringTableId.StringTableId_BattleCardFatigueDamage.GetString();
		m_friendImageColorWeakness.ChangeSprite();
		m_desScrollView.ScrollToTop();
		m_skillDecText.text = string.Format(StringTableId.StringTableId_BattleCardFatigueDamageDesc.GetString(), p1.P1.ToString());
	}
}
