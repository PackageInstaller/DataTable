using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardLastHalfFormationListUIController : UIControllerBase
{
	private List<SoulAbyssNewHardLastHalfHeroItemUIController> m_heroIconItemList = new List<SoulAbyssNewHardLastHalfHeroItemUIController>();

	[AutoBind("./IconScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_characterRoot;

	[AutoBind("./Detail/NameTitle/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_formationBuffText1;

	[AutoBind("./Detail/NameTitle/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_formationBuffText2;

	[AutoBind("./Detail/NameTitle/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_formationDescButton;

	public event Action<int> EventOnHeroIconClick;

	public event Action EventOnFormationDescButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroIconItemList.Clear();
		foreach (GameObject child in m_characterRoot.GetChildren())
		{
			SoulAbyssNewHardLastHalfHeroItemUIController soulAbyssNewHardLastHalfHeroItemUIController = GameObjectUtility.AddControllerToGameObject<SoulAbyssNewHardLastHalfHeroItemUIController>(child);
			soulAbyssNewHardLastHalfHeroItemUIController.Init();
			soulAbyssNewHardLastHalfHeroItemUIController.EventOnButtonClick += OnHeroIconClick;
			m_heroIconItemList.Add(soulAbyssNewHardLastHalfHeroItemUIController);
		}
		m_formationDescButton.SetActiveSafely(p2: true);
		SetButtonClickListener("m_formationDescButton", OnFormationDescButtonClick);
	}

	public void RefreshFormationInfo(AbyssChallengeRoundInfo p1, int p2 = -1)
	{
		ConfigDataAbysslChallengeBattlePosEffectInfo configDataAbysslChallengeBattlePosEffectInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePosEffectInfo(p1._0024Geb().SecondHalfPosEffectId);
		m_formationBuffText1.SetTextSafely(configDataAbysslChallengeBattlePosEffectInfo.Buf1Desc);
		m_formationBuffText2.SetTextSafely(configDataAbysslChallengeBattlePosEffectInfo.Buf2Desc);
		List<AbyssChallengePosEffectInfo> secondPosEffects = p1.SecondPosEffects;
		for (int i = 0; i < m_heroIconItemList.Count; i++)
		{
			if (i < secondPosEffects.Count)
			{
				m_heroIconItemList.get_Item(i).SetActiveSafely(p2: true);
				m_heroIconItemList.get_Item(i).UpdateItem(i, secondPosEffects.get_Item(i), (i < p1.SecondFormationCharIds.Count) ? p1.SecondFormationCharIds.get_Item(i) : 0);
				m_heroIconItemList.get_Item(i).RefreshSelectState(p2);
			}
			else
			{
				m_heroIconItemList.get_Item(i).SetActiveSafely(p2: false);
			}
		}
	}

	private void OnHeroIconClick(int p1)
	{
		if (EventOnHeroIconClick != null)
		{
			EventOnHeroIconClick(p1);
		}
	}

	private void OnFormationDescButtonClick(UIControllerBase p1)
	{
		if (EventOnFormationDescButtonClick != null)
		{
			EventOnFormationDescButtonClick();
		}
	}
}
