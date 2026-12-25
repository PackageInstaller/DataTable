using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuRankTeamDamageItemUIController : UIControllerBase
{
	private readonly List<SixXuanXuRankTeamDamageHeroUIController> m_heroCtrls = new List<SixXuanXuRankTeamDamageHeroUIController>();

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./DamageGroup/DamageText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_damageText;

	[AutoBind("./HeroGroup/HeroItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem0;

	[AutoBind("./HeroGroup/HeroItemPrefab (1)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem1;

	[AutoBind("./HeroGroup/HeroItemPrefab (2)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem2;

	[AutoBind("./HeroGroup/HeroItemPrefab (3)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem3;

	[AutoBind("./HeroGroup/HeroItemPrefab (4)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem4;

	public event Action<CharSimpleInfo> EventOnHeroItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroCtrls.Add(GameObjectUtility.AddControllerToGameObject<SixXuanXuRankTeamDamageHeroUIController>(m_heroItem0));
		m_heroCtrls.Add(GameObjectUtility.AddControllerToGameObject<SixXuanXuRankTeamDamageHeroUIController>(m_heroItem1));
		m_heroCtrls.Add(GameObjectUtility.AddControllerToGameObject<SixXuanXuRankTeamDamageHeroUIController>(m_heroItem2));
		m_heroCtrls.Add(GameObjectUtility.AddControllerToGameObject<SixXuanXuRankTeamDamageHeroUIController>(m_heroItem3));
		m_heroCtrls.Add(GameObjectUtility.AddControllerToGameObject<SixXuanXuRankTeamDamageHeroUIController>(m_heroItem4));
		foreach (SixXuanXuRankTeamDamageHeroUIController heroCtrl in m_heroCtrls)
		{
			if (heroCtrl != null)
			{
				heroCtrl.EventOnHeroItemClick += OnHeroItemClick;
			}
		}
	}

	public override void Clear()
	{
		foreach (SixXuanXuRankTeamDamageHeroUIController heroCtrl in m_heroCtrls)
		{
			if (heroCtrl != null)
			{
				heroCtrl.EventOnHeroItemClick -= OnHeroItemClick;
			}
		}
		EventOnHeroItemClick = null;
		m_heroCtrls.Clear();
		base.Clear();
	}

	public void UpdateView(ConfigDataSixXuanXuLevelInfo p1, SixXuanXuChallengeRecordInfo p2)
	{
		m_nameText.SetTextSafely(GetLevelTitle(p1));
		m_damageText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(p2?.Damage ?? 0));
		List<CharSimpleInfo> list = p2?.CharInfos;
		for (int i = 0; i < m_heroCtrls.Count; i++)
		{
			CharSimpleInfo p3 = ((list != null && i < list.Count) ? list.get_Item(i) : null);
			m_heroCtrls.get_Item(i).UpdateView(p3);
		}
	}

	private string GetLevelTitle(ConfigDataSixXuanXuLevelInfo p1)
	{
		return SixXuanXuUtil.GetLevelName(p1);
	}

	private void OnHeroItemClick(CharSimpleInfo p1)
	{
		if (EventOnHeroItemClick != null)
		{
			EventOnHeroItemClick(p1);
		}
	}
}
