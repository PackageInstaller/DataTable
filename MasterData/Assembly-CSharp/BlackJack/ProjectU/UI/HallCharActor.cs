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

	private void InitData(SouShenGuildHallMonsterRefinerInfo _1)
	{
		m_refinerInfo = _1;
		m_confMonsterRefineInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(_1.NPCMonsterRefinerConf.MonsterRefiner);
	}

	protected override void OnInit()
	{
		m_chrObj = gameObject.GetOrAddComponent<NormalSceneActor>();
		m_animator = gameObject.GetComponent<Animator>();
		DefaultAni();
	}

	public static HallCharActor CreateActor(SouShenGuildHallMonsterRefinerInfo _1, HallCharSlotSetting _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(_1.NPCMonsterRefinerConf.MonsterRefiner);
		if (configDataSouShenMonsterRefinerInfo.NPCCharId == 0)
		{
			Debug.LogError("In HallCharActor CreateActor, charId is null, info.NPCMonsterRefinerConf.id is  " + _1.NPCMonsterRefinerConf.ID);
			return null;
		}
		HallCharActor hallCharActor = HomeActorBase.Create<HallCharActor>(configDataSouShenMonsterRefinerInfo.NPCCharId, _1.gameObject);
		hallCharActor.InitData(_1);
		hallCharActor.Init(_1);
		return hallCharActor;
	}

	public void Refresh()
	{
		DefaultAni(_1: false);
	}

	private void DefaultAni(bool _1 = true)
	{
		RepeatedField<string> defaultActionList = m_confMonsterRefineInfo.DefaultActionList;
		if (!string.IsNullOrEmpty(HallCharSlotSetting.DefaultAni))
		{
			PlayAnimation(HallCharSlotSetting.DefaultAni, _1);
		}
		if (defaultActionList.Count > 0 && m_animator != null)
		{
			int index = new System.Random().Next(defaultActionList.Count);
			string text = defaultActionList.get_Item(index);
			PlayAnimation(text, _1);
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
