using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PeakArenaVersusUIController : PeakArenaBattleLoadingUIController
{
	public void ShowView(PeakArenaPlayerSimpleInfo p1, PeakArenaPlayerSimpleInfo p2, string p3, Action<bool> p4)
	{
		m_isLeftFirst = p1 != null && p1.UserId == p3;
		string text = GameStaticVar.gamePlayer._0024qkD();
		if (p2 != null && p2.UserId == text)
		{
			PeakArenaPlayerSimpleInfo peakArenaPlayerSimpleInfo = p1;
			p1 = p2;
			p2 = peakArenaPlayerSimpleInfo;
			m_isLeftFirst = !m_isLeftFirst;
		}
		if (p1 != null)
		{
			ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = UIUtility.GetCharacterShowInfoByHeadIcon(p1.HeadIcon, p1.BattleShowIcon);
			if (characterShowInfoByHeadIcon != null)
			{
				m_leftCharWrap.SetActor(characterShowInfoByHeadIcon.ID, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
			}
			m_leftPlayerLevelText.text = p1.Level.ToString();
			m_leftPlayerNameText.text = p1.Name;
			UIUtility.SetPlayerNameplate(m_leftPlayerNameTagDummy, p1.EquipTitle);
			SetStarScore(m_leftPlayerStarGroup, p1.Grade, p1.Star, m_leftPlayerScoreTxt, p1.Score);
			PeakArenaUtils.AttachGradeIcon(p1.Grade, m_leftPlayerRankRoot, p3: true);
		}
		if (p2 != null)
		{
			ConfigDataCharacterShowInfo characterShowInfoByHeadIcon2 = UIUtility.GetCharacterShowInfoByHeadIcon(p2.HeadIcon, p2.BattleShowIcon);
			if (characterShowInfoByHeadIcon2 != null)
			{
				m_rightCharWrap.SetActor(characterShowInfoByHeadIcon2.ID, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
			}
			m_rightPlayerLevelText.text = p2.Level.ToString();
			m_rightPlayerNameText.text = p2.Name;
			UIUtility.SetPlayerNameplate(m_rightNameTagDummy, p2.EquipTitle);
			SetStarScore(m_rightPlayerStarGroup, p2.Grade, p2.Star, m_rightPlayerScoreTxt, p2.Score);
			PeakArenaUtils.AttachGradeIcon(p2.Grade, m_rightPlayerRankRoot, p3: true);
		}
		m_uiStateController.SetToUIStateExtra("Show", p2: false, p3: false, p4);
	}

	public void CloseView(Action<bool> p1)
	{
		HideLoadingUI(p1);
	}
}
