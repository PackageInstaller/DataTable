using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelBookUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./UnderGroup/ProgressGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtProgress;

	[AutoBind("./Scroll", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Scroll/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public HorizontalLayoutGroup m_layout;

	[AutoBind("./Scroll/ViewPort/Content/ItemBook", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabBookCard;

	[AutoBind("./Scroll/ViewPort/Content/ItemLock", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabLockBookCard;

	public List<TravelBookCard> NormalCards { get; private set; }

	public List<TravelLockBookCard> LockCards { get; private set; }

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_txtProgress.text = string.Empty;
		TravelBookCard item = GameObjectUtility.AddControllerToGameObject<TravelBookCard>(m_prefabBookCard);
		NormalCards = new List<TravelBookCard> { item };
		TravelLockBookCard item2 = GameObjectUtility.AddControllerToGameObject<TravelLockBookCard>(m_prefabLockBookCard);
		LockCards = new List<TravelLockBookCard> { item2 };
		HideCards();
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowCards(TravelHomeBuilding p1, List<ConfigDataHomeTravelNoteInfo> p2, bool p3)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < p2.Count; i++)
		{
			ConfigDataHomeTravelNoteInfo noteVO = p2.get_Item(i);
			List<HomeTravelNoteAchievementInfo> achievementInfosByNoteId = p1.GetAchievementInfosByNoteId(noteVO.ID);
			bool isUnlock = achievementInfosByNoteId.Count > 0;
			if (TravelUIUtility.IsEnablePreviewBook)
			{
				isUnlock = true;
			}
			BaseTravelBookCard baseTravelBookCard;
			if (!isUnlock)
			{
				if (num2 < LockCards.Count)
				{
					baseTravelBookCard = LockCards.get_Item(num2);
				}
				else
				{
					baseTravelBookCard = CreateCard(p1: true);
					LockCards.Add(baseTravelBookCard as TravelLockBookCard);
				}
				num2++;
			}
			else
			{
				if (num < NormalCards.Count)
				{
					baseTravelBookCard = NormalCards.get_Item(num);
				}
				else
				{
					baseTravelBookCard = CreateCard(p1: false);
					NormalCards.Add(baseTravelBookCard as TravelBookCard);
				}
				num++;
			}
			baseTravelBookCard.NoteVO = noteVO;
			if (baseTravelBookCard is TravelBookCard)
			{
				int count = achievementInfosByNoteId.Count;
				int achievementCount = noteVO.GetAchievementCount();
				(baseTravelBookCard as TravelBookCard).Inflate(count, achievementCount);
				(baseTravelBookCard as TravelBookCard).SetRedPointActive(TravelUIUtility.HasRedPointForTravelNote(p1, noteVO));
			}
			baseTravelBookCard.SetCardClickListener((UIControllerBase uIControllerBase) =>
			{
				if (isUnlock)
				{
					TravelBookOpenUITask.Log($"Open {noteVO.ID}: {ConfigDataUtils._0024Shb(noteVO.NameLoc)}, {ConfigDataUtils._0024Shb(noteVO.DescTitleLoc)}");
					TravelBookOpenUITask.StartTask(new TravelBookOpenUIParam
					{
						BookVO = noteVO
					});
				}
				else
				{
					TravelBookOpenUITask.Log($"Lock {noteVO.ID}: {ConfigDataUtils._0024Shb(noteVO.NameLoc)}, {ConfigDataUtils._0024Shb(noteVO.DescTitleLoc)}");
					TravelUIUtility.ShowTip5();
				}
			});
			baseTravelBookCard.transform.SetAsLastSibling();
			baseTravelBookCard.SetActive(p1: true);
			baseTravelBookCard.PlayShow(p3, 0.22f + 0.1f * (float)i);
		}
		for (int num3 = num2; num3 < LockCards.Count; num3++)
		{
			LockCards.get_Item(num3).SetActive(p1: false);
		}
		for (int num4 = num; num4 < NormalCards.Count; num4++)
		{
			NormalCards.get_Item(num4).SetActive(p1: false);
		}
	}

	public BaseTravelBookCard CreateCard(bool p1)
	{
		GameObject p2 = GameObjectInstanteUtil.Instantiate(p1 ? m_prefabLockBookCard : m_prefabBookCard, m_layout.transform);
		BaseTravelBookCard baseTravelBookCard = ((!p1) ? ((BaseTravelBookCard)GameObjectUtility.AddControllerToGameObject<TravelBookCard>(p2)) : ((BaseTravelBookCard)GameObjectUtility.AddControllerToGameObject<TravelLockBookCard>(p2)));
		baseTravelBookCard.Initlize(p1 ? "TravelLockBookCard" : "TravelBookCard", p2: true);
		return baseTravelBookCard;
	}

	public void HideCards()
	{
		foreach (TravelBookCard normalCard in NormalCards)
		{
			normalCard.SetActive(p1: false);
		}
		foreach (TravelLockBookCard lockCard in LockCards)
		{
			lockCard.SetActive(p1: false);
		}
	}
}
