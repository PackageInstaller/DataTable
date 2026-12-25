using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class CommandLineModuleSetting : CommandLineModule
{
	private List<QualityMaterial> mChangeTerrainList = new List<QualityMaterial>();

	protected void Start()
	{
		commands.Add("fps", ChangeFps);
		commands.Add("getquality", GetQuality);
		commands.Add("setquality", SetQuality);
		commands.Add("record", Record);
		commands.Add("savebattle", SaveBattle);
		commands.Add("chat", TestSensitiveWord);
		commands.Add("uploadlog", UploadLog);
		commands.Add("redpoint", Redpoint_Full);
		commands.Add("getrate", GetRate);
		commands.Add("setsh", SetSH);
		commands.Add("setpe", ChangeQualityPostEffect);
		commands.Add("setre", ChangeQualityResolution);
		commands.Add("setehf", EnableEHF);
		commands.Add("setfsr", EnableFSR);
		commands.Add("setfsrquality", ChangeFSRQuality);
		commands.Add("setaa", ChangeAA);
		commands.Add("setother", ChangeQualityGameObjectAndMaterial);
		commands.Add("openui", OpenUI);
		commands.Add("opench", OpenChara);
		commands.Add("setrate", SetRate);
		commands.Add("settex", SetTextureLimit);
		commands.Add("setlodbias", SetLodBias);
		commands.Add("openterrain", OpenTerrain);
		commands.Add("getshadow", GetShadowMode);
		commands.Add("colorweak", ColorWeakness);
		commands.Add("setresolution", SetResolution);
		commands.Add("getresolution", GetResolution);
	}

	public override void Help()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("fps: modify fps. Example： fps 60 \n");
		stringBuilder.Append("getquality: Get Quality. Example： getquality \n");
		stringBuilder.Append("setquality: Set Quality. Example： setquality 0 \n");
		stringBuilder.Append("AutoPlayDialogue: 0 is disable, 1 is enable. Example： autoplaydialogue 1 \n");
		stringBuilder.Append("record \n");
		stringBuilder.Append("savebattle 文件名: 另存当前战报，自动补 .bin 后缀\n");
		stringBuilder.Append("chat: words \n");
		stringBuilder.Append("uploadlog \n");
		stringBuilder.Append("redpoint: ui, num \n");
		stringBuilder.Append("setpe: Set PostEffect Level. Example： setpe 0 \n");
		stringBuilder.Append("setre: Set Resolution Level. Example： setre 0 \n");
		stringBuilder.Append("setother: Set QualityGameObjectAndMaterial Level. Example： setqg 0 \n");
		stringBuilder.Append("getrate \n");
		stringBuilder.Append("setsh \n");
		stringBuilder.Append("openui 0:close 1:open \n");
		stringBuilder.Append("opench 0:close 1:open \n");
		stringBuilder.Append("shadow 0:close fit 1:stable fit \n");
		stringBuilder.Append("colorweakness 0:close  1:open \n");
		CommandLineCore.Print(stringBuilder.ToString());
	}

	private void ChangeFps(string[] p1)
	{
		Application.targetFrameRate = int.Parse(p1[2]);
	}

	private void GetQuality(string[] p1)
	{
		CommandLineCore.Print("QualitySetting: " + Singleton<QualityManager>.Instance.CurrentQuality);
	}

	private void SetQuality(string[] p1)
	{
		QualityManager.EQuality currentQuality = (QualityManager.EQuality)int.Parse(p1[2]);
		QualityManager.EQuality currentQuality2 = Singleton<QualityManager>.Instance.CurrentQuality;
		Singleton<QualityManager>.Instance.CurrentQuality = currentQuality;
		Singleton<QualityManager>.Instance._0024CPb();
		CommandLineCore.Print($"QualitySetting: From {currentQuality2} To {Singleton<QualityManager>.Instance.CurrentQuality}");
	}

	private void SaveBattle(string[] p1)
	{
		int num = ((p1.Length >= 2 && string.Equals(p1[1], "savebattle", StringComparison.OrdinalIgnoreCase)) ? 2 : 0);
		if (p1.Length != num + 1 || string.IsNullOrWhiteSpace(p1[num]))
		{
			CommandLineModule.PrintError("用法：+savebattle 文件名（自动补 .bin 后缀，不含目录）");
			return;
		}
		BattleBase p2 = (Singleton<BattleManager>.HasInstance ? Singleton<BattleManager>.Instance.mainBattle : null);
		if (BattleLocalManager.Instance.TrySaveDiagnosticBattle(p2, p1[num], out var p3, out var p4))
		{
			CommandLineModule.PrintSuccess("战报已保存：" + p3);
		}
		else
		{
			CommandLineModule.PrintError("保存战报失败：" + p4);
		}
	}

	private void Record(string[] p1)
	{
		if (p1.Length == 2)
		{
			if (!Singleton<BattleManager>.HasInstance && BattleLocalManager.Instance != null)
			{
				BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
				BattleLocal p2 = BattleLocal._0024jEb((((ProjectUPlayerContext)PlayerContextBase.GetInstance()).GamePlayer as GamePlayer)._0024kKd(), mainBattle._0024HWA());
				BattleLocalManager.Instance.Save2Local(p2);
			}
		}
		else if (p1.Length == 3 && p1[2] == "delete")
		{
			BattleLocalManager.Instance.DelFromLocal();
		}
	}

	private void TestSensitiveWord(string[] p1)
	{
		string p2 = p1[2];
		HashSet<string> hashSet = Singleton<SensitiveWordManager>.Instance._0024tDb(null, p2);
		string text = "";
		foreach (string item in hashSet)
		{
			text = text + item + ";";
		}
		CommandLineCore.Print("Sensitive Words: " + text);
	}

	private void UploadLog(string[] p1)
	{
		StartCoroutine(GameManager.Instance.UploadClientLogFile(UploadCB));
		CommandLineCore.Print("Uploading...");
	}

	private void Redpoint(string[] p1)
	{
		string s = p1[2];
		string s2 = p1[3];
		int p2 = int.Parse(s);
		int p3 = int.Parse(s2);
		Singleton<RedPointSystem>.Instance._0024yPb((RedPointSystem.E_UIList)p2, p3);
	}

	private void Redpoint_Full(string[] p1)
	{
		int p2 = int.Parse(p1[2]);
		int p3 = int.Parse(p1[p1.Length - 1]);
		string format = Singleton<RedPointSystem>.Instance._0024zPb((RedPointSystem.E_UIList)p2);
		List<string> list = new List<string>();
		if (p1.Length > 4)
		{
			for (int i = 3; i < p1.Length; i++)
			{
				list.Add(p1[i]);
			}
		}
		object[] args = list.ToArray();
		string p4 = string.Format(format, args);
		Singleton<RedPointSystem>.Instance._0024WPb(p4, p3);
	}

	private void UploadCB(bool p1)
	{
		CommandLineCore.Print("Upload: " + (p1 ? "Success" : "Fail"));
	}

	private void ChangeQualityPostEffect(string[] p1)
	{
		int num = int.Parse(p1[2]);
		PostProcessLayer component = Camera.main.GetComponent<PostProcessLayer>();
		if (component != null)
		{
			if (num == 0)
			{
				component.enabled = false;
			}
			else
			{
				component.enabled = true;
			}
		}
		CommandLineCore.Print($"PostEffect:  To {num}");
	}

	private void EnableEHF(string[] p1)
	{
		int num = int.Parse(p1[2]);
		if (num == 0)
		{
			Singleton<QualityManager>.Instance._0024fPb(p1: false);
		}
		else
		{
			Singleton<QualityManager>.Instance._0024fPb(p1: true);
		}
		CommandLineCore.Print($"EHF:  To {num}");
	}

	private void ChangeQualityResolution(string[] p1)
	{
		int num = int.Parse(p1[2]);
		Singleton<QualityManager>.Instance._0024hPb((QualityManager.EResolution)num);
		CommandLineCore.Print($"Resolution:  To {num}");
	}

	private void EnableFSR(string[] p1)
	{
		int.Parse(p1[2]);
		CommandLineCore.Print($"PC端禁止启用FSR。");
	}

	private void ChangeFSRQuality(string[] p1)
	{
		int.Parse(p1[2]);
		CommandLineCore.Print($"PC端禁止启用FSR。");
	}

	private void ChangeAA(string[] p1)
	{
		int num = int.Parse(p1[2]);
		PostProcessLayer component = Camera.main.GetComponent<PostProcessLayer>();
		if (component != null)
		{
			if (num == 1)
			{
				component.antialiasingMode = PostProcessLayer.Antialiasing.TemporalAntialiasing;
				CommandLineCore.Print($"AAType:  To TAA");
			}
			else
			{
				component.antialiasingMode = PostProcessLayer.Antialiasing.None;
				CommandLineCore.Print($"AAType:  To None");
			}
		}
	}

	private void ChangeQualityGameObjectAndMaterial(string[] p1)
	{
		int num = int.Parse(p1[2]);
		Singleton<EventManager>.Instance._0024BOb(EventID.Quality_Change, num);
		CommandLineCore.Print($"GameObjectAndMaterial:  To {num}");
	}

	private void GetRate(string[] p1)
	{
		CommandLineCore.Print($"Android Model:  {SystemInfo.deviceModel}");
		CommandLineCore.Print($"Android GPU:  {SystemInfo.graphicsDeviceName}");
		CommandLineCore.Print($"Android CPU Count:  {SystemInfo.processorCount}");
		CommandLineCore.Print($"Android CPU Freq:  {SystemInfo.processorFrequency}");
		CommandLineCore.Print($"Android Memory:  {SystemInfo.systemMemorySize}");
		CommandLineCore.Print($"Device Rating:  {DeviceInfoRatingHelper._0024Rob()}");
	}

	private void SetSH(string[] p1)
	{
		switch (int.Parse(p1[2]))
		{
		case 1:
			Shader.EnableKeyword("_SHADERSH_ON");
			break;
		case 0:
			Shader.DisableKeyword("_SHADERSH_ON");
			break;
		}
	}

	private void OpenUI(string[] p1)
	{
		switch (int.Parse(p1[2]))
		{
		case 1:
			SceneManager.Instance.m_uiSceneGroup1Camera.enabled = true;
			SceneManager.Instance.m_uiSceneGroup2Camera.enabled = true;
			CommandLineCore.Print("Open UI Camera");
			break;
		case 0:
			SceneManager.Instance.m_uiSceneGroup1Camera.enabled = false;
			SceneManager.Instance.m_uiSceneGroup2Camera.enabled = false;
			CommandLineCore.Print("Close UI Camera");
			break;
		}
	}

	private void OpenChara(string[] p1)
	{
		int num = int.Parse(p1[2]);
		int num2 = LayerMask.NameToLayer("Character");
		switch (num)
		{
		case 1:
			Camera.main.cullingMask |= 1 << num2;
			CommandLineCore.Print("Open Character Layer");
			break;
		case 0:
			Camera.main.cullingMask &= ~(1 << num2);
			CommandLineCore.Print("Close Character Layer");
			break;
		}
	}

	private void SetShadowType(string[] p1)
	{
		switch (int.Parse(p1[2]))
		{
		case 1:
			QualitySettings.shadowProjection = ShadowProjection.CloseFit;
			CommandLineCore.Print("Close Fit");
			break;
		case 0:
			QualitySettings.shadowProjection = ShadowProjection.StableFit;
			CommandLineCore.Print("Stable Fit");
			break;
		}
	}

	private void GetShadowMode(string[] p1)
	{
		CommandLineCore.Print("Shadow Mode: " + QualitySettings.shadowmaskMode);
	}

	private void SetRate(string[] p1)
	{
		Application.targetFrameRate = int.Parse(p1[2]);
	}

	private void SetTextureLimit(string[] p1)
	{
		QualitySettings.masterTextureLimit = int.Parse(p1[2]);
	}

	private void SetLodBias(string[] p1)
	{
		QualitySettings.lodBias = float.Parse(p1[2]);
	}

	private void ColorWeakness(string[] p1)
	{
		int num = int.Parse(p1[2]);
		LocalConfig.Instance.Data.SetColorWeakness(num == 1);
	}

	private void OpenTerrain(string[] p1)
	{
		int num = int.Parse(p1[2]);
		QualityMaterial[] array = UnityEngine.Object.FindObjectsOfType<QualityMaterial>();
		if (num == 0)
		{
			mChangeTerrainList.Clear();
			QualityMaterial[] array2 = array;
			foreach (QualityMaterial qualityMaterial in array2)
			{
				if (qualityMaterial.gameObject.name.ToLower().Contains("terrain") && qualityMaterial.gameObject.activeInHierarchy)
				{
					qualityMaterial.gameObject.SetActiveSafely(p2: false);
					mChangeTerrainList.Add(qualityMaterial);
				}
			}
			return;
		}
		foreach (QualityMaterial mChangeTerrain in mChangeTerrainList)
		{
			mChangeTerrain.gameObject.SetActiveSafely(p2: true);
		}
		mChangeTerrainList.Clear();
	}

	private void SetResolution(string[] p1)
	{
		if (p1.Length < 4)
		{
			CommandLineCore.PrintError("params error need 4 params");
			return;
		}
		string s = p1[2];
		string s2 = p1[3];
		int num = int.Parse(s);
		int num2 = int.Parse(s2);
		Screen.SetResolution(num, num2, fullscreen: true);
		MonoBehaviour.print($"resolution {num} {num2}");
	}

	private void GetResolution(string[] p1)
	{
		int systemWidth = Display.main.systemWidth;
		int systemHeight = Display.main.systemHeight;
		int renderingWidth = Display.main.renderingWidth;
		int renderingHeight = Display.main.renderingHeight;
		int width = Screen.currentResolution.width;
		int height = Screen.currentResolution.height;
		int width2 = Screen.width;
		int height2 = Screen.height;
		CommandLineCore.Print($"display resolution {systemWidth} {systemHeight} {renderingWidth} {renderingHeight}");
		CommandLineCore.Print($"Screen resolution {width} {height} {width2} {height2}");
		if ((bool)Camera.main)
		{
			CommandLineCore.Print($"camera pixel {Camera.main.pixelWidth} {Camera.main.pixelHeight} {Camera.main.pixelRect.width} {Camera.main.pixelRect.height}");
		}
	}
}
