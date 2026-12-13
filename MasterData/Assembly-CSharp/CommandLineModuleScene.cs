using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.ConfigData;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CommandLineModuleScene : CommandLineModule
{
	private int m_sceneIndex;

	private string[] m_scenePaths = new string[3] { "LandScape01Series/Maps/1202_ABS/", "SandCastle01Series/Maps/1910_ABS/", "Luohou01Series/Maps/2509_ABS/" };

	private int[] m_sceneId = new int[3] { 1202, 1910, 2509 };

	private int m_loadCompIndex;

	private bool m_isLoading;

	private List<ConfigDataBattleSceneInfo> m_battleSceneInfos;

	private List<SceneLayerBase> m_sceneLayers;

	private List<string> m_ignoreSceneIdList;

	private void Start()
	{
		commands.Add("loadscene", LoadScene);
		commands.Add("reloadscene", ReloadScene);
		commands.Add("loadnextscene", LoadNextScene);
		commands.Add("loadprevoiusscene", LoadPreviousScene);
		commands.Add("sceneindex", SceneIndex);
		commands.Add("enterbattle", EnterBattle);
		commands.Add("dialog", EnterDialog);
		commands.Add("resetwithdrawtimes", ResetWithdrawTimes);
		commands.Add("dumpins", CollectInstantiate);
		commands.Add("debugct", DebugClimbTower);
		commands.Add("debugguildbattle", DebugGuildBattleStageInfo);
		commands.Add("debugfog", DebugFogInfo);
		commands.Add("opengmconfig", OpenGmConfigDataUI);
		commands.Add("printcharacterlog", PrintCharacterLog);
		commands.Add("showheroincamp", ShowCharacterRefreshInCamp);
		commands.Add("testscene49", LoadSceneTest);
		commands.Add("loadallscene", LoadAllSceneTest);
		commands.Add("setpostoutline", EnablePostOutline);
		commands.Add("setcharacteroutline", EnableCharacterOutline);
		commands.Add("setbrighteneffect", EnableBirghtenEffect);
		commands.Add("setbrighteneffectmode", SetBirghtenEffectQualityMode);
		commands.Add("setactorstate", SetActorState);
	}

	public override void Help()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("loadscene int:sceneIndex\n");
		stringBuilder.Append("reloadscene\n");
		stringBuilder.Append("loadnextscene\n");
		stringBuilder.Append("loadpreviousscene\n");
		stringBuilder.Append("sceneindex\n");
		stringBuilder.Append("enterbattle int:BattleSceneId ");
		CommandLineCore.Print(stringBuilder.ToString());
	}

	public void ReloadScene(string[] _1)
	{
		UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
	}

	public void LoadScene(string[] _1)
	{
		try
		{
			UnityEngine.SceneManagement.SceneManager.LoadScene(int.Parse(_1[2]));
		}
		catch (Exception)
		{
			UnityEngine.SceneManagement.SceneManager.LoadScene(_1[2]);
		}
	}

	public void LoadNextScene(string[] _1)
	{
		UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex + 1);
	}

	public void LoadPreviousScene(string[] _1)
	{
		UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex - 1);
	}

	public void SceneIndex(string[] _1)
	{
		CommandLineCore.Print("Current scene index: " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
	}

	public void EnterBattle(string[] _1)
	{
		try
		{
			int num = int.Parse(_1[2]);
			if (ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(num) != null)
			{
				Singleton<BattleManager>.Instance.StartBattle(num);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
	}

	public void EnterDialog(string[] _1)
	{
		try
		{
			DialogUITask.StartDialogUITask(int.Parse(_1[2]));
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
	}

	public void ResetWithdrawTimes(string[] _1)
	{
		try
		{
			if (Singleton<WithdrawLocalHandler>.HasInstance)
			{
				Singleton<WithdrawLocalHandler>.Instance.InitWithdrawTimes();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
	}

	public void CollectInstantiate(string[] _1)
	{
		try
		{
			GameObjectInstanteUtil.DumpGameObjectInfo(int.Parse(_1[2]));
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
	}

	public void DebugClimbTower(string[] _1)
	{
		try
		{
			XuanYuanSwordTowerEvents.m_showDebugInfo = int.Parse(_1[2]);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
	}

	public void DebugGuildBattleStageInfo(string[] _1)
	{
		try
		{
			GuildBattleMainUIUtil.m_showDebugInfo = int.Parse(_1[2]);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
	}

	public void DebugFogInfo(string[] _1)
	{
		try
		{
			int uSEInstacing = int.Parse(_1[2]);
			int dRAWEveryFrame = int.Parse(_1[3]);
			FogOfWarPass.USEInstacing = uSEInstacing;
			FogOfWarPass.DRAWEveryFrame = dRAWEveryFrame;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
	}

	public void OpenGmConfigDataUI(string[] _1)
	{
		try
		{
			GmConfigDataUITask.StartTask();
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
	}

	private void PrintCharacterLog(string[] _1)
	{
		try
		{
			CommandLineCore.Print(MonoSingleton<CharacterPrefabPoolManager>.Instance.GetCharacterInfoString());
		}
		catch (Exception ex)
		{
			CommandLineCore.Print(ex.Message);
			Debug.LogError(ex.Message);
		}
	}

	private void ShowCharacterRefreshInCamp(string[] _1)
	{
		if (!CampMapTask.IsActive)
		{
			CommandLineCore.PrintError("请在营地地图中使用该gm命令");
			return;
		}
		if (_1.Length <= 2)
		{
			CommandLineCore.PrintError("命令参数不对，ps: showheroincamp 1355");
			return;
		}
		if (_1[2] == "reset")
		{
			CampMapTask.Instance.GMShowRefreshCharacterInCamp(null, _1: true);
			return;
		}
		int num = int.Parse(_1[2]);
		ConfigDataCharacterRefreshInCamp configDataCharacterRefreshInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterRefreshInCamp(num);
		if (configDataCharacterRefreshInCamp == null)
		{
			CommandLineCore.PrintError("找不到配置，请输入 ‘角色刷新规则 - 营地_普通营地.xlsx’ 表中的配置id");
		}
		else
		{
			CampMapTask.Instance.GMShowRefreshCharacterInCamp(configDataCharacterRefreshInCamp);
		}
	}

	private void EnableCharacterOutline(string[] _1)
	{
		if (_1.Length <= 2)
		{
			CommandLineCore.PrintError("命令参数不对，ps: setcharacteroutline 1");
		}
		else if (_1[2] == "1")
		{
			NewCharacterManager.TestCharacterOutline(_1: true);
			CommandLineCore.Print("启用3D角色outline");
		}
		else
		{
			NewCharacterManager.TestCharacterOutline(_1: false);
			CommandLineCore.Print("禁用3D角色outline");
		}
	}

	private void EnablePostOutline(string[] _1)
	{
		if (_1.Length <= 2)
		{
			CommandLineCore.PrintError("命令参数不对，ps: setpostoutline 1");
		}
		else if (_1[2] == "1")
		{
			NewCharacterManager.TestPostOutline(_1: true);
			CommandLineCore.Print("启用后处理outline");
		}
		else
		{
			NewCharacterManager.TestPostOutline(_1: false);
			CommandLineCore.Print("禁用后处理outline");
		}
	}

	private void EnableBirghtenEffect(string[] _1)
	{
		if (_1.Length <= 2)
		{
			CommandLineCore.PrintError("命令参数不对，ps: setbrighteneffect 1");
		}
		else if (_1[2] == "1")
		{
			NewCharacterManager.TestBirghtenEffect(_1: true);
			CommandLineCore.Print("启用角色变亮效果");
		}
		else
		{
			NewCharacterManager.TestBirghtenEffect(_1: false);
			CommandLineCore.Print("禁用角色变亮效果");
		}
	}

	private void SetBirghtenEffectQualityMode(string[] _1)
	{
		if (_1.Length <= 2)
		{
			CommandLineCore.PrintError("命令参数不对，ps: setbrighteneffectmode 1");
		}
		else if (_1[2] == "0")
		{
			NewCharacterManager.TestBirghtenEffectQualityMode(0);
			CommandLineCore.Print("角色变亮效果设为高质量");
		}
		else if (_1[2] == "1")
		{
			NewCharacterManager.TestBirghtenEffectQualityMode(1);
			CommandLineCore.Print("角色变亮效果设为中质量");
		}
		else
		{
			CommandLineCore.PrintError("命令参数不对，变亮效果只有0，1两种模式");
		}
	}

	private void SetActorState(string[] _1)
	{
		if (_1.Length <= 2)
		{
			CommandLineCore.PrintError("命令参数不对，ps: setactorstate 1");
		}
		else if (BattleSceneActorManager.Instance != null)
		{
			if (_1[2] == "1")
			{
				BattleSceneActorManager.Instance.ShowBattleSceneActorExcept(null, _1: true);
				CommandLineCore.Print("显示角色");
			}
			else
			{
				BattleSceneActorManager.Instance.HideBattleSceneActorExcept(null, _1: true);
				CommandLineCore.Print("隐藏角色");
			}
		}
	}

	private void LoadSceneTest(string[] _1)
	{
		try
		{
			if (m_sceneIndex >= 3 || !Singleton<BattleSceneManager>.HasInstance)
			{
				TipWindowUITask.ShowTipWindow("加载完毕或者不在战斗场景内无法加载");
				return;
			}
			if (m_isLoading)
			{
				TipWindowUITask.ShowTipWindow("场景加载中。。。");
				return;
			}
			Scene activieScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
			m_loadCompIndex = 0;
			m_sceneIndex = int.Parse(_1[2]);
			m_sceneIndex %= 3;
			string arg = m_scenePaths[m_sceneIndex];
			int num = m_sceneId[m_sceneIndex];
			string text = string.Format("Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity", arg, num, "");
			string layerName = $"BattleMap_{num}";
			string text2 = string.Format("Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity", arg, num, "_Battle01");
			string layerName2 = $"BattleMap_{num}_Battle01";
			m_isLoading = true;
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.CreateLayer(typeof(UnitySceneLayer), layerName, text, (SceneLayerBase sceneLayerBase) =>
			{
				if (sceneLayerBase == null)
				{
					Debug.LogError($"Load Layer fail task={ToString()} layer={layerName}");
				}
				foreach (GameObject unitySceneRootObj in (sceneLayerBase as UnitySceneLayer).UnitySceneRootObjs)
				{
					unitySceneRootObj.SetActiveSafely(_1: false);
				}
				UnityEngine.SceneManagement.SceneManager.SetActiveScene(activieScene);
				LoadComplete();
			});
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.CreateLayer(typeof(UnitySceneLayer), layerName2, text2, (SceneLayerBase sceneLayerBase) =>
			{
				if (sceneLayerBase == null)
				{
					Debug.LogError($"Load Layer fail task={ToString()} layer={layerName2}");
				}
				foreach (GameObject unitySceneRootObj2 in (sceneLayerBase as UnitySceneLayer).UnitySceneRootObjs)
				{
					unitySceneRootObj2.SetActiveSafely(_1: false);
				}
				UnityEngine.SceneManagement.SceneManager.SetActiveScene(activieScene);
				LoadComplete();
			});
			m_sceneIndex++;
		}
		catch (Exception)
		{
		}
	}

	private void LoadComplete()
	{
		m_loadCompIndex++;
		if (m_loadCompIndex == 2)
		{
			m_isLoading = false;
			TipWindowUITask.ShowTipWindow("场景加载完成");
		}
	}

	private void LoadAllSceneTest(string[] _1)
	{
		if (m_isLoading)
		{
			TipWindowUITask.ShowTipWindow("场景加载中。。。");
			return;
		}
		if (_1.Length >= 3)
		{
			m_ignoreSceneIdList = _1[2].Split('|').ToList();
		}
		m_battleSceneInfos = null;
		m_sceneIndex = 0;
		m_sceneLayers = new List<SceneLayerBase>();
		Dictionary<int, ConfigDataBattleSceneInfo> allConfigDataBattleSceneInfo = ConfigDataLoader.Instance.GetAllConfigDataBattleSceneInfo();
		Dictionary<int, ConfigDataBattleSceneInfo> dictionary = new Dictionary<int, ConfigDataBattleSceneInfo>();
		foreach (KeyValuePair<int, ConfigDataBattleSceneInfo> item in allConfigDataBattleSceneInfo)
		{
			if (!dictionary.ContainsKey(item.Value.BattleMapId))
			{
				dictionary.set_Item(item.Value.BattleMapId, item.Value);
			}
		}
		m_battleSceneInfos = dictionary.Values.ToList();
		if (m_battleSceneInfos.Count != 0)
		{
			m_isLoading = true;
			LoadSceneNext();
		}
	}

	private void LoadSceneNext()
	{
		if (m_sceneIndex >= m_battleSceneInfos.Count)
		{
			m_isLoading = false;
			TipWindowUITask.ShowTipWindow("场景加载完毕");
			return;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_battleSceneInfos.get_Item(m_sceneIndex);
		if (m_ignoreSceneIdList != null && m_ignoreSceneIdList.Contains(configDataBattleSceneInfo.BattleMapId.ToString()))
		{
			Debug.Log($"loadAllScene ignore scene id = {configDataBattleSceneInfo.BattleMapId}");
			m_sceneIndex++;
			LoadSceneNext();
			return;
		}
		Debug.Log($"loadAllScene begin load scene id = {configDataBattleSceneInfo.BattleMapId}");
		string text = string.Format("Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity", configDataBattleSceneInfo.BattleMapResPath, configDataBattleSceneInfo.BattleMapId, "");
		string layerName = $"BattleMap_{configDataBattleSceneInfo.BattleMapId}";
		string text2 = string.Format("Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity", configDataBattleSceneInfo.BattleMapResPath, configDataBattleSceneInfo.BattleMapId, "_Battle01");
		string layerName2 = $"BattleMap_{configDataBattleSceneInfo.BattleMapId}_Battle01";
		BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.CreateLayer(typeof(UnitySceneLayer), layerName, text, (SceneLayerBase sceneLayerBase) =>
		{
			if (sceneLayerBase == null)
			{
				Debug.LogError($"Load Layer fail task={ToString()} layer={layerName}");
			}
			UnitySceneLayer unitySceneLayer = sceneLayerBase as UnitySceneLayer;
			LoadComplete(unitySceneLayer);
		});
		BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.CreateLayer(typeof(UnitySceneLayer), layerName2, text2, (SceneLayerBase sceneLayerBase) =>
		{
			if (sceneLayerBase == null)
			{
				Debug.LogError($"Load Layer fail task={ToString()} layer={layerName2}");
			}
			UnitySceneLayer unitySceneLayer = sceneLayerBase as UnitySceneLayer;
			LoadComplete(unitySceneLayer);
		});
	}

	private void LoadComplete(SceneLayerBase _1)
	{
		m_loadCompIndex++;
		m_sceneLayers.Add(_1);
		if (m_loadCompIndex != 2)
		{
			return;
		}
		m_loadCompIndex = 0;
		foreach (SceneLayerBase sceneLayer in m_sceneLayers)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.FreeLayer(sceneLayer);
		}
		ResourceManager.Instance.UnloadUnusedAssets();
		ResourceManager.Instance.CleanUnusedAssetsCache();
		ResourceManager.Instance.UnloadAllBundle("loadallscene");
		m_sceneIndex++;
		LoadSceneNext();
	}
}
