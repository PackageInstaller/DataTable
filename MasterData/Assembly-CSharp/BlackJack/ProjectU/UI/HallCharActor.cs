using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HallCharActor : HallCharActorBase
{
	public SouShenGuildHallMonsterRefinerInfo m_refinerInfo;

	public ConfigDataSouShenMonsterRefinerInfo m_confMonsterRefineInfo;

	private void InitData(SouShenGuildHallMonsterRefinerInfo p1)
	{
		m_refinerInfo = p1;
		m_confMonsterRefineInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(p1.NPCMonsterRefinerConf.MonsterRefiner);
	}

	protected override void OnInit()
	{
		m_chrObj = gameObject.GetOrAddComponent<NormalSceneActor>();
		m_animator = gameObject.GetComponent<Animator>();
		DefaultAni();
	}

	public static HallCharActor CreateActor(SouShenGuildHallMonsterRefinerInfo p1, HallCharSlotSetting p2)
	{
		if (p1 == null)
		{
			return null;
		}
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(p1.NPCMonsterRefinerConf.MonsterRefiner);
		if (configDataSouShenMonsterRefinerInfo.NPCCharId == 0)
		{
			Debug.LogError("In HallCharActor CreateActor, charId is null, info.NPCMonsterRefinerConf.id is  " + p1.NPCMonsterRefinerConf.ID);
			return null;
		}
		HallCharActor hallCharActor = HomeActorBase.Create<HallCharActor>(configDataSouShenMonsterRefinerInfo.NPCCharId, p2.gameObject);
		hallCharActor.InitData(p1);
		hallCharActor.Init(p2);
		return hallCharActor;
	}

	public void Refresh()
	{
		DefaultAni(p1: false);
	}

	private void DefaultAni(bool p1 = true)
	{
		RepeatedField<string> defaultActionList = m_confMonsterRefineInfo.DefaultActionList;
		if (!string.IsNullOrEmpty(HallCharSlotSetting.DefaultAni))
		{
			PlayAnimation(HallCharSlotSetting.DefaultAni, p1);
		}
		if (defaultActionList.Count > 0 && m_animator != null)
		{
			int index = new System.Random().Next(defaultActionList.Count);
			string p2 = defaultActionList.get_Item(index);
			PlayAnimation(p2, p1);
		}
	}

	private string GetRandomAnimation()
	{
		if (m_confMonsterRefineInfo == null || m_confMonsterRefineInfo.InteractActionList.Count == 0)
		{
			return string.Empty;
		}
		RepeatedField<string> interactActionList = m_confMonsterRefineInfo.InteractActionList;
		int index = new System.Random().Next(interactActionList.Count);
		return interactActionList.get_Item(index);
	}
}
