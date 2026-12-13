using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.UI;

public class BuddhaMissionInfoUITask(string _1) : UITask(TaskName)
{
	private int m_buddhaAffixLevelId;

	private List<CharActorList> m_leaderCharActor = new List<CharActorList>();

	private List<CharActorList> m_enemyCharActorList = new List<CharActorList>();

	private BuddhaMissionInfoUIController m_mainCtrl;

	private static string ParamKey_AffixLevelId = "AffixLevelId";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BuddhaMissionInfoUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/FuTuTa/FuTuTaDescUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BuddhaMissionInfoUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BuddhaMissionInfoUIController"),
			m_ctrlName = "BuddhaMissionInfoUIController"
		}
	};

	public static string TaskName = "BuddhaMissionInfoUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartBuddhaMissionInfoUITask(UIIntent _1, int _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam(ParamKey_AffixLevelId, _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is BuddhaMissionInfoUITask))
		{
			Debug.LogError("BuddhaMissionInfoUITask.StartBuddhaMissionInfoUITask start fail");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_bGButtonImage", null);
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BuddhaMissionInfoUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_bGButtonImage", OnBackButtonClick);
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(m_buddhaAffixLevelId);
		ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(configDataBuddhaAffixLevelInfo.Group);
		list.Add(configDataBuddhaLevelGroupInfo.MiniMap);
		HashSet<ActorSign> hashSet = new HashSet<ActorSign>();
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (CharActorList item in m_leaderCharActor)
		{
			hashSet.Add(item.SignId);
			hashSet2.Add((int)item.CareerId);
		}
		foreach (CharActorList enemyCharActor in m_enemyCharActorList)
		{
			hashSet.Add(enemyCharActor.SignId);
			hashSet2.Add((int)enemyCharActor.CareerId);
		}
		foreach (ActorSign item2 in hashSet)
		{
			list.Add(CommonUtility.GetPropertyPath(item2));
		}
		foreach (int item3 in hashSet2)
		{
			ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo(item3);
			list.Add(configDataCareerInfo.BattleIconPath);
		}
		return list;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_enemyCharActorList.Clear();
		m_leaderCharActor.Clear();
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(m_buddhaAffixLevelId);
		RepeatedField<CharActorList> charActorList = ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(configDataBuddhaAffixLevelInfo.Group).CharActorList;
		for (int i = 0; i < charActorList.Count; i++)
		{
			if (charActorList.get_Item(i).ActorType > 0)
			{
				m_leaderCharActor.Add(charActorList.get_Item(i));
			}
			else
			{
				m_enemyCharActorList.Add(charActorList.get_Item(i));
			}
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateMissionInfo(m_buddhaAffixLevelId, m_leaderCharActor, m_enemyCharActorList);
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_buddhaAffixLevelId = uIIntentCustom.GetStructParam<int>(ParamKey_AffixLevelId);
		}
	}
}
