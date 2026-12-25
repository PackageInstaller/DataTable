using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCardHistoryRefinerSkillItem : UIControllerBase
{
	public CardRecord m_cardRecord;

	[AutoBind("./SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillImage;

	[AutoBind("./TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickArea;

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_skillDesScrollRect;

	[AutoBind("./ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_skillDesText;

	[AutoBind("./FriendOrEnemy", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_friendOrEnemy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickArea.OnClick.AddListener(() =>
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.SouShenBattleCardHistoryRefinerSkillItemClick, m_cardRecord);
		});
	}

	public void RefreshUI(CardRecord p1)
	{
		m_cardRecord = p1;
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = BattleStaticVar.mainBattle._0024EVC(p1.ControllerId);
		m_nameText.text = battleActorSouShenMonsterRefiner._0024MHA().SpellEffectName;
		m_skillDesText.text = battleActorSouShenMonsterRefiner._0024MHA().SpellEffectDesc;
		m_skillImage.sprite = AssetUtility.GetSprite(battleActorSouShenMonsterRefiner._0024MHA().SepllIcon);
		m_friendOrEnemy.SetToUIStateExtra((p1.ControllerId == Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId) ? "Friend" : "Enemy", p2: true);
		m_skillDesScrollRect.ScrollToTop();
	}

	public void SetLinkTextEvent(Action<string, string> p1)
	{
		m_skillDesText.OnLinkClick.RemoveAllListeners();
		m_skillDesText.OnLinkClick.AddListener((string arg, string arg2) =>
		{
			if (p1 != null)
			{
				p1(arg, arg2);
			}
		});
	}
}
