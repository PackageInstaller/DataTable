using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleType2BufExplainUITask(string _1) : UITask(typeof(CTriditionalStyleType2BufExplainUITask).Name)
{
	private static string ParamKey_EntryId = "EntryId";

	private CTriditionalStyleType2BufExplainUIController m_mainCtrl;

	private int m_entryId;

	private Dictionary<int, List<int>> m_charBufIdDic = new Dictionary<int, List<int>>();

	private List<int> m_commonBufIds = new List<int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CTriditionalStyleType2BufExplainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BaiJieWenDaoPrefab_ABS/BaiJieWenDaoPanelUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CTriditionalStyleType2BufExplainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CTriditionalStyleType2BufExplainUIController"),
			m_ctrlName = "CTriditionalStyleType2BufExplainUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CTriditionalStyleType2BufExplainUITask StartUITask(int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CTriditionalStyleType2BufExplainUITask).Name);
		uIIntentCustom.SetParam(ParamKey_EntryId, _1);
		CTriditionalStyleType2BufExplainUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as CTriditionalStyleType2BufExplainUITask;
		if (obj == null)
		{
			Debug.LogError("start CTriditionalStyleType2BufExplainUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_backBgButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CTriditionalStyleType2BufExplainUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBgButton", OnBackButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		m_commonBufIds.Clear();
		m_charBufIdDic.Clear();
		ConfigDataCTriditionalStyleEntryInfo configDataCTriditionalStyleEntryInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryInfo(m_entryId);
		if (configDataCTriditionalStyleEntryInfo == null)
		{
			return;
		}
		foreach (int levelId in configDataCTriditionalStyleEntryInfo.LevelIds)
		{
			ConfigDataCTriditionalStyleLevelInfo configDataCTriditionalStyleLevelInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(levelId);
			if (configDataCTriditionalStyleLevelInfo == null)
			{
				continue;
			}
			foreach (int bufGroup in configDataCTriditionalStyleLevelInfo.BufGroupList)
			{
				ConfigDataCTriditionalStyleBufGroupInfo configDataCTriditionalStyleBufGroupInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufGroupInfo(bufGroup);
				if (configDataCTriditionalStyleBufGroupInfo == null)
				{
					continue;
				}
				foreach (int buf2 in configDataCTriditionalStyleBufGroupInfo.BufList)
				{
					ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(buf2);
					if (configDataCTriditionalStyleBufInfo != null && configDataCTriditionalStyleBufInfo.Type == CTriditionalStyleBufType.CTriditionalStyleBufType_HighLevel && configDataCTriditionalStyleBufInfo.PreBufList != null && configDataCTriditionalStyleBufInfo.PreBufList.Count >= 2 && !m_commonBufIds.Contains(buf2))
					{
						m_commonBufIds.Add(buf2);
					}
				}
			}
		}
		List<int> list = ((Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null) ? Singleton<BattleManager>.Instance.mainBattle._0024SxC(BattleStaticVar.hostTeamControllerId) : null);
		ConfigDataCTriditionalStyleEntryExtInfo configDataCTriditionalStyleEntryExtInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryExtInfo(configDataCTriditionalStyleEntryInfo.ID);
		List<ConfigDataCTriditionalStyleExtCharsInfo> list2 = new List<ConfigDataCTriditionalStyleExtCharsInfo>();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				int relationalBasicCharacterId = CharacterHelper.GetRelationalBasicCharacterId(list.get_Item(i));
				list.set_Item(i, relationalBasicCharacterId);
			}
		}
		foreach (ConfigDataCTriditionalStyleExtCharsInfo value in ConfigDataLoader.Instance.GetAllConfigDataCTriditionalStyleExtCharsInfo().Values)
		{
			int relationalBasicCharacterId2 = CharacterHelper.GetRelationalBasicCharacterId(value.CharId);
			if (configDataCTriditionalStyleEntryExtInfo.CharGroupId == value.GroupId && (list == null || list.Contains(relationalBasicCharacterId2)))
			{
				list2.Add(value);
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		List<ConfigDataCTriditionalStyleBufInfo> list3 = ((Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null) ? Singleton<BattleManager>.Instance.mainBattle._0024HEd() : null);
		List<ConfigDataCTriditionalStyleBufInfo> list4 = new List<ConfigDataCTriditionalStyleBufInfo>();
		if (list3 != null)
		{
			foreach (ConfigDataCTriditionalStyleBufInfo buf in list3)
			{
				if (list2.Find((ConfigDataCTriditionalStyleExtCharsInfo configDataCTriditionalStyleExtCharsInfo) => configDataCTriditionalStyleExtCharsInfo.CharBufGroupList.Contains(buf.BufGroupId)) != null)
				{
					list4.Add(buf);
				}
			}
		}
		if (list4.Count > 0)
		{
			List<int> list5 = new List<int>();
			foreach (ConfigDataCTriditionalStyleBufInfo item in list4)
			{
				ConfigDataCTriditionalStyleBufGroupInfo configDataCTriditionalStyleBufGroupInfo2 = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufGroupInfo(item.BufGroupId);
				list5.AddRange(configDataCTriditionalStyleBufGroupInfo2.ExclusiveBufGroupList);
			}
			{
				foreach (ConfigDataCTriditionalStyleExtCharsInfo item2 in list2)
				{
					foreach (int bufGroupId in item2.CharBufGroupList)
					{
						if (!list5.Contains(bufGroupId))
						{
							ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo2 = list4.Find((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo3) => configDataCTriditionalStyleBufInfo3.BufGroupId == bufGroupId);
							if (configDataCTriditionalStyleBufInfo2 != null)
							{
								AddCharBuf(item2.CharId, configDataCTriditionalStyleBufInfo2.ID);
								continue;
							}
							ConfigDataCTriditionalStyleBufGroupInfo configDataCTriditionalStyleBufGroupInfo3 = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufGroupInfo(bufGroupId);
							AddCharBuf(item2.CharId, configDataCTriditionalStyleBufGroupInfo3.BufList.Last());
						}
					}
				}
				return;
			}
		}
		foreach (ConfigDataCTriditionalStyleExtCharsInfo item3 in list2)
		{
			foreach (int charBufGroup in item3.CharBufGroupList)
			{
				ConfigDataCTriditionalStyleBufGroupInfo configDataCTriditionalStyleBufGroupInfo4 = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufGroupInfo(charBufGroup);
				AddCharBuf(item3.CharId, configDataCTriditionalStyleBufGroupInfo4.BufList.Last());
			}
		}
	}

	private void AddCharBuf(int _1, int _1)
	{
		if (m_charBufIdDic.ContainsKey(_1))
		{
			m_charBufIdDic.get_Item(_1).Add(_1);
			return;
		}
		m_charBufIdDic.set_Item(_1, new List<int> { _1 });
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.UpdatePanel(m_charBufIdDic, m_commonBufIds);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("CTriditionalStyleType2CharListUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
