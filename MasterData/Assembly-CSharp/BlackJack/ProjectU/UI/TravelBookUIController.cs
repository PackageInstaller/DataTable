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

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowCards(TravelHomeBuilding _1, List<ConfigDataHomeTravelNoteInfo> _1, bool _1)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < _1.Count; i++)
		{
			ConfigDataHomeTravelNoteInfo noteVO = _1.get_Item(i);
			List<HomeTravelNoteAchievementInfo> achievementInfosByNoteId = _1.GetAchievementInfosByNoteId(noteVO.ID);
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
					baseTravelBookCard = CreateCard(_1: true);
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
					baseTravelBookCard = CreateCard(_1: false);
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
				(baseTravelBookCard as TravelBookCard).SetRedPointActive(TravelUIUtility.HasRedPointForTravelNote(_1, noteVO));
			}
			baseTravelBookCard.SetCardClickListener(delegate
			{
				if (isUnlock)
				{
					TravelBookOpenUITask.Log($"Open {noteVO.ID}: {ConfigDataUtils._0024MGb(noteVO.NameLoc)}, {ConfigDataUtils._0024MGb(noteVO.DescTitleLoc)}");
					TravelBookOpenUITask.StartTask(new TravelBookOpenUIParam
					{
						BookVO = noteVO
					});
				}
				else
				{
					TravelBookOpenUITask.Log($"Lock {noteVO.ID}: {ConfigDataUtils._0024MGb(noteVO.NameLoc)}, {ConfigDataUtils._0024MGb(noteVO.DescTitleLoc)}");
					TravelUIUtility.ShowTip5();
				}
			});
			baseTravelBookCard.transform.SetAsLastSibling();
			baseTravelBookCard.SetActive(_1: true);
			baseTravelBookCard.PlayShow(_1, 0.22f + 0.1f * (float)i);
		}
		for (int num3 = num2; num3 < LockCards.Count; num3++)
		{
			LockCards.get_Item(num3).SetActive(_1: false);
		}
		for (int num4 = num; num4 < NormalCards.Count; num4++)
		{
			NormalCards.get_Item(num4).SetActive(_1: false);
		}
	}

	public BaseTravelBookCard CreateCard(bool _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(_1 ? m_prefabLockBookCard : m_prefabBookCard, m_layout.transform);
		BaseTravelBookCard baseTravelBookCard = ((!_1) ? ((BaseTravelBookCard)GameObjectUtility.AddControllerToGameObject<TravelBookCard>(gameObject)) : ((BaseTravelBookCard)GameObjectUtility.AddControllerToGameObject<TravelLockBookCard>(gameObject)));
		baseTravelBookCard.Initlize(_1 ? "TravelLockBookCard" : "TravelBookCard", _1: true);
		return baseTravelBookCard;
	}

	public void HideCards()
	{
		foreach (TravelBookCard normalCard in NormalCards)
		{
			normalCard.SetActive(_1: false);
		}
		foreach (TravelLockBookCard lockCard in LockCards)
		{
			lockCard.SetActive(_1: false);
		}
	}
}
