using System;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MentorBattlePrepareUIController : UIControllerBase
{
	public Action ActionOnCloseBtnClick;

	public Action<int> ActionOnAttackBtnClick;

	public Action<int> ActionOnCardDetailBtnClick;

	private GameObjectPool<SouShenCardItemUIController> m_cardItemPool = new GameObjectPool<SouShenCardItemUIController>();

	private int m_hallMentorId;

	private const string cardPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/CardFxItemUIPrefab.prefab";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/UnderGroup/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ensureBtn;

	[AutoBind("./Detail/HeroDummy", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_flatActorWrap;

	[AutoBind("./Detail/HeroDummy", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	[AutoBind("./Detail/DialogBox/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desc;

	[AutoBind("./Detail/DialogBox", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dialogBox;

	[AutoBind("./Detail/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mentorName;

	[AutoBind("./Detail/TitleGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroPropertyIcon;

	[AutoBind("./Detail/TitleGroup/JobImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroJobIcon;

	[AutoBind("./Detail/CardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardDummy;

	[AutoBind("./Detail/GetText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_getAllState;

	[AutoBind("./Detail/UnderGroup/BubbleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bubbleGroup;

	[AutoBind("./Detail/UnderGroup/BubbleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCount;

	[AutoBind("./Detail/UnderGroup/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_skillState;

	[AutoBind("./Detail/UnderGroup/SkillGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillIcon;

	[AutoBind("./Detail/UnderGroup/SkillGroup/CostGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillCost;

	[AutoBind("./Detail/UnderGroup/SkillGroup/TextScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillDesc;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_flatActorWrap.Init(m_staticHeroWrap);
		GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/CardFxItemUIPrefab.prefab");
		m_cardItemPool.Setup(asset, m_cardDummy);
		m_closeBtn.AddClickListener(OnCloseBtnClick);
		m_ensureBtn.AddClickListener(OnAttackBtnClick);
		if (m_skillDesc is UnderscoreLinkText)
		{
			((UnderscoreLinkText)m_skillDesc).OnLinkClick.AddListener(OnContentLinkTextClick);
		}
	}

	public void ShowUI(int p1)
	{
		m_hallMentorId = p1;
		m_bubbleGroup.SetActiveSafely(p2: false);
		m_getAllState.SetActiveSafely(p2: false);
		m_cardItemPool.Deactive();
		SouShenGuildHallInfo souShenGuildHallInfo = GameStaticVar.gamePlayer._0024DFe();
		if (souShenGuildHallInfo == null)
		{
			Debug.LogError("guildHall == null");
			return;
		}
		SouShenGuildHallMonsterRefinerInfo souShenGuildHallMonsterRefinerInfo = souShenGuildHallInfo._0024AMb(p1);
		if (souShenGuildHallMonsterRefinerInfo == null)
		{
			Debug.LogError("hallRefinerInfo == null:" + p1);
			return;
		}
		m_mainState.SetToUIStateExtra("Show");
		UpdateInfo(p1, souShenGuildHallMonsterRefinerInfo);
	}

	private void UpdateInfo(int p1, SouShenGuildHallMonsterRefinerInfo p2)
	{
		ConfigDataSouShenGuildHallMonsterRefinerInfo configDataSouShenGuildHallMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenGuildHallMonsterRefinerInfo(p1);
		if (configDataSouShenGuildHallMonsterRefinerInfo != null)
		{
			for (int i = 0; i < configDataSouShenGuildHallMonsterRefinerInfo.RewardCardsInfo.Count; i++)
			{
				RewardCardInfo rewardCardInfo = configDataSouShenGuildHallMonsterRefinerInfo.RewardCardsInfo.get_Item(i);
				SouShenCardItemUIController souShenCardItemUIController = m_cardItemPool.Allocate(out var p3);
				if (p3)
				{
					souShenCardItemUIController.Init();
				}
				int p4 = i;
				souShenCardItemUIController.UpdateItem(p4, rewardCardInfo.CardId, p3: true, 1, p5: false, p6: false);
				souShenCardItemUIController.EventOnDetailButtonClick = (int obj) =>
				{
					if (ActionOnCardDetailBtnClick != null)
					{
						ActionOnCardDetailBtnClick(obj);
					}
				};
				souShenCardItemUIController.EventOnClick = (int num, int obj) =>
				{
					if (ActionOnCardDetailBtnClick != null)
					{
						ActionOnCardDetailBtnClick(obj);
					}
				};
				bool gotState = p2.RolledCardIds.Contains(rewardCardInfo.CardId);
				souShenCardItemUIController.SetGotState(gotState);
			}
			bool flag = configDataSouShenGuildHallMonsterRefinerInfo.RewardCardsInfo.Select((RewardCardInfo rewardCardInfo2) => rewardCardInfo2.CardId).Except(p2.RolledCardIds).Any();
			if (p2.RolledCardIds.Count > 0 && !flag)
			{
				m_bubbleGroup.SetActiveSafely(p2: true);
				m_itemCount.SetTextSafely(configDataSouShenGuildHallMonsterRefinerInfo.RewardYaoChen);
				m_getAllState.SetActiveSafely(p2: true);
			}
		}
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(p2.MonsterRefinerId);
		if (configDataSouShenMonsterRefinerInfo == null)
		{
			Debug.LogError("refinerCfg == null:" + p2.MonsterRefinerId);
			return;
		}
		int p5 = ((configDataSouShenMonsterRefinerInfo.CharacterId > 0) ? configDataSouShenMonsterRefinerInfo.CharacterId : configDataSouShenMonsterRefinerInfo.NPCCharId);
		m_flatActorWrap.SetActor(p5, EFlatActorRootType.None);
		m_flatActorWrap.SetNormalColor();
		m_flatActorWrap.SetActiveSafely(p2: true);
		m_desc.SetTextSafely(configDataSouShenMonsterRefinerInfo.Description);
		m_dialogBox.SetActiveSafely(!string.IsNullOrEmpty(configDataSouShenMonsterRefinerInfo.Description));
		m_mentorName.SetTextSafely(configDataSouShenMonsterRefinerInfo.Name);
		m_heroJobIcon.SetActiveSafely(p2: false);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p5);
		if (configDataCharacterInfo != null)
		{
			ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataCharacterInfo.ActorSign);
			if (configDataActorSignInfo != null)
			{
				m_heroPropertyIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataActorSignInfo.NormalSignIconPath));
			}
		}
		Sprite sprite = AssetUtility.GetSprite(configDataSouShenMonsterRefinerInfo.SepllIcon);
		m_skillIcon.SetSpriteSafely(sprite);
		m_skillState.SetToUIStateExtra(SouShenUIUtility.IsRefinerHasSpellEffect(configDataSouShenMonsterRefinerInfo.ID) ? "Cost" : "Passive");
		m_skillCost.SetTextSafely(configDataSouShenMonsterRefinerInfo.MonsterRefinerSpellCost);
		m_skillDesc.SetTextSafely(configDataSouShenMonsterRefinerInfo.SpellEffectDescOutOfBattle);
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p1 != null)
			{
				p1();
			}
		});
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnCloseBtnClick != null)
		{
			ActionOnCloseBtnClick();
		}
	}

	private void OnAttackBtnClick()
	{
		if (ActionOnAttackBtnClick != null)
		{
			ActionOnAttackBtnClick(m_hallMentorId);
		}
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		if (p1.Equals("skill"))
		{
			CommonSkillSimpleDescUIController.ShowSkillDesc(p2, transform);
		}
		else if (p1.Equals("buff"))
		{
			CommonSkillSimpleDescUIController.ShowBuffDesc(p2, transform);
		}
	}
}
