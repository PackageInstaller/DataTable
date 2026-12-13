using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PeakArenaVersusUIController : PeakArenaBattleLoadingUIController
{
	public void ShowView(PeakArenaPlayerSimpleInfo _1, PeakArenaPlayerSimpleInfo _1, string _1, Action<bool> _1)
	{
		m_isLeftFirst = _1 != null && _1.UserId == _1;
		string text = GameStaticVar.gamePlayer._0024ojD();
		if (_1 != null && _1.UserId == text)
		{
			PeakArenaPlayerSimpleInfo peakArenaPlayerSimpleInfo = _1;
			_1 = _1;
			_1 = peakArenaPlayerSimpleInfo;
			m_isLeftFirst = !m_isLeftFirst;
		}
		if (_1 != null)
		{
			ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = UIUtility.GetCharacterShowInfoByHeadIcon(_1.HeadIcon, _1.BattleShowIcon);
			if (characterShowInfoByHeadIcon != null)
			{
				m_leftCharWrap.SetActor(characterShowInfoByHeadIcon.ID, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
			}
			m_leftPlayerLevelText.text = _1.Level.ToString();
			m_leftPlayerNameText.text = _1.Name;
			UIUtility.SetPlayerNameplate(m_leftPlayerNameTagDummy, _1.EquipTitle);
			SetStarScore(m_leftPlayerStarGroup, _1.Grade, _1.Star, m_leftPlayerScoreTxt, _1.Score);
			PeakArenaUtils.AttachGradeIcon(_1.Grade, m_leftPlayerRankRoot, _1: true);
		}
		if (_1 != null)
		{
			ConfigDataCharacterShowInfo characterShowInfoByHeadIcon2 = UIUtility.GetCharacterShowInfoByHeadIcon(_1.HeadIcon, _1.BattleShowIcon);
			if (characterShowInfoByHeadIcon2 != null)
			{
				m_rightCharWrap.SetActor(characterShowInfoByHeadIcon2.ID, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
			}
			m_rightPlayerLevelText.text = _1.Level.ToString();
			m_rightPlayerNameText.text = _1.Name;
			UIUtility.SetPlayerNameplate(m_rightNameTagDummy, _1.EquipTitle);
			SetStarScore(m_rightPlayerStarGroup, _1.Grade, _1.Star, m_rightPlayerScoreTxt, _1.Score);
			PeakArenaUtils.AttachGradeIcon(_1.Grade, m_rightPlayerRankRoot, _1: true);
		}
		m_uiStateController.SetToUIStateExtra("Show", _1: false, _1: false, _1);
	}

	public void CloseView(Action<bool> _1)
	{
		HideLoadingUI(_1);
	}
}
