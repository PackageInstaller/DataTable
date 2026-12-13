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

	private void ChangeFps(string[] _1)
	{
		Application.targetFrameRate = int.Parse(_1[2]);
	}

	private void GetQuality(string[] _1)
	{
		CommandLineCore.Print("QualitySetting: " + Singleton<QualityManager>.Instance.CurrentQuality);
	}

	private void SetQuality(string[] _1)
	{
		QualityManager.EQuality currentQuality = (QualityManager.EQuality)int.Parse(_1[2]);
		QualityManager.EQuality currentQuality2 = Singleton<QualityManager>.Instance.CurrentQuality;
		Singleton<QualityManager>.Instance.CurrentQuality = currentQuality;
		Singleton<QualityManager>.Instance._0024ROb();
		CommandLineCore.Print($"QualitySetting: From {currentQuality2} To {Singleton<QualityManager>.Instance.CurrentQuality}");
	}

	private void SaveBattle(string[] _1)
	{
		int num = ((_1.Length >= 2 && string.Equals(_1[1], "savebattle", StringComparison.OrdinalIgnoreCase)) ? 2 : 0);
		if (_1.Length != num + 1 || string.IsNullOrWhiteSpace(_1[num]))
		{
			CommandLineModule.PrintError("用法：+savebattle 文件名（自动补 .bin 后缀，不含目录）");
			return;
		}
		BattleBase battleBase = (Singleton<BattleManager>.HasInstance ? Singleton<BattleManager>.Instance.mainBattle : null);
		if (BattleLocalManager.Instance.TrySaveDiagnosticBattle(battleBase, _1[num], out var _2, out var _3))
		{
			CommandLineModule.PrintSuccess("战报已保存：" + _2);
		}
		else
		{
			CommandLineModule.PrintError("保存战报失败：" + _3);
		}
	}

	private void Record(string[] _1)
	{
		if (_1.Length == 2)
		{
			if (!Singleton<BattleManager>.HasInstance && BattleLocalManager.Instance != null)
			{
				BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
				BattleLocal battleLocal = BattleLocal._0024ceb((((ProjectUPlayerContext)PlayerContextBase.GetInstance()).GamePlayer as GamePlayer)._0024gfd(), mainBattle._0024mwA());
				BattleLocalManager.Instance.Save2Local(battleLocal);
			}
		}
		else if (_1.Length == 3 && _1[2] == "delete")
		{
			BattleLocalManager.Instance.DelFromLocal();
		}
	}

	private void TestSensitiveWord(string[] _1)
	{
		string text = _1[2];
		HashSet<string> hashSet = Singleton<SensitiveWordManager>.Instance._0024mdb(null, text);
		string text2 = "";
		foreach (string item in hashSet)
		{
			text2 = text2 + item + ";";
		}
		CommandLineCore.Print("Sensitive Words: " + text2);
	}

	private void UploadLog(string[] _1)
	{
		StartCoroutine(GameManager.Instance.UploadClientLogFile(UploadCB));
		CommandLineCore.Print("Uploading...");
	}

	private void Redpoint(string[] _1)
	{
		string s = _1[2];
		string s2 = _1[3];
		int num = int.Parse(s);
		int num2 = int.Parse(s2);
		Singleton<RedPointSystem>.Instance._0024npb((RedPointSystem.E_UIList)num, num2);
	}

	private void Redpoint_Full(string[] _1)
	{
		int num = int.Parse(_1[2]);
		int num2 = int.Parse(_1[_1.Length - 1]);
		string format = Singleton<RedPointSystem>.Instance._0024opb((RedPointSystem.E_UIList)num);
		List<string> list = new List<string>();
		if (_1.Length > 4)
		{
			for (int i = 3; i < _1.Length; i++)
			{
				list.Add(_1[i]);
			}
		}
		object[] args = list.ToArray();
		string text = string.Format(format, args);
		Singleton<RedPointSystem>.Instance._0024Lpb(text, num2);
	}

	private void UploadCB(bool _1)
	{
		CommandLineCore.Print("Upload: " + (_1 ? "Success" : "Fail"));
	}

	private void ChangeQualityPostEffect(string[] _1)
	{
		int num = int.Parse(_1[2]);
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

	private void EnableEHF(string[] _1)
	{
		int num = int.Parse(_1[2]);
		if (num == 0)
		{
			Singleton<QualityManager>.Instance._0024uOb(_1: false);
		}
		else
		{
			Singleton<QualityManager>.Instance._0024uOb(_1: true);
		}
		CommandLineCore.Print($"EHF:  To {num}");
	}

	private void ChangeQualityResolution(string[] _1)
	{
		int num = int.Parse(_1[2]);
		Singleton<QualityManager>.Instance._0024wOb((QualityManager.EResolution)num);
		CommandLineCore.Print($"Resolution:  To {num}");
	}

	private void EnableFSR(string[] _1)
	{
		int num = int.Parse(_1[2]);
		Singleton<QualityManager>.Instance.FSR = num == 1;
		Singleton<QualityManager>.Instance._0024wOb(Singleton<QualityManager>.Instance.CurrentResolution, _1: true);
		CommandLineCore.Print($"FSR:  To {num}");
	}

	private void ChangeFSRQuality(string[] _1)
	{
		int num = int.Parse(_1[2]);
		if (num > -2 && num < 5)
		{
			switch (num)
			{
			case 0:
				FsrRender.m_gmTestGrade = FSRGrade.None;
				CommandLineCore.Print($"FSRQaulity:  To None");
				break;
			case 1:
				FsrRender.m_gmTestGrade = FSRGrade.Ultra_Quality;
				CommandLineCore.Print($"FSRQaulity:  To Ultra_Quality");
				break;
			case 2:
				FsrRender.m_gmTestGrade = FSRGrade.Quality;
				CommandLineCore.Print($"FSRQaulity:  To Quality");
				break;
			case 3:
				FsrRender.m_gmTestGrade = FSRGrade.Balanced;
				CommandLineCore.Print($"FSRQaulity:  To Balanced");
				break;
			case 4:
				FsrRender.m_gmTestGrade = FSRGrade.Performance;
				CommandLineCore.Print($"FSRQaulity:  To Performance");
				break;
			default:
				FsrRender.m_gmTestGrade = FSRGrade.None;
				CommandLineCore.Print($"FSRQaulity:  To 客户端逻辑中设置的值");
				break;
			}
			Singleton<QualityManager>.Instance._0024wOb(Singleton<QualityManager>.Instance.CurrentResolution, _1: true);
		}
		else
		{
			CommandLineCore.Print($"命令参数不对，只能输入0，1，2，3，4。");
		}
	}

	private void ChangeAA(string[] _1)
	{
		int num = int.Parse(_1[2]);
		PostProcessLayer component = Camera.main.GetComponent<PostProcessLayer>();
		if (component != null)
		{
			if (num == 1)
			{
				component.antialiasingMode = PostProcessLayer.Antialiasing.SubpixelMorphologicalAntialiasing;
				CommandLineCore.Print($"AAType:  To SMAA");
			}
			else
			{
				component.antialiasingMode = PostProcessLayer.Antialiasing.None;
				CommandLineCore.Print($"AAType:  To None");
			}
		}
	}

	private void ChangeQualityGameObjectAndMaterial(string[] _1)
	{
		int num = int.Parse(_1[2]);
		Singleton<EventManager>.Instance._0024sNb(EventID.Quality_Change, num);
		CommandLineCore.Print($"GameObjectAndMaterial:  To {num}");
	}

	private void GetRate(string[] _1)
	{
		CommandLineCore.Print($"Android Model:  {SystemInfo.deviceModel}");
		CommandLineCore.Print($"Android GPU:  {SystemInfo.graphicsDeviceName}");
		CommandLineCore.Print($"Android CPU Count:  {SystemInfo.processorCount}");
		CommandLineCore.Print($"Android CPU Freq:  {SystemInfo.processorFrequency}");
		CommandLineCore.Print($"Android Memory:  {SystemInfo.systemMemorySize}");
		CommandLineCore.Print($"Device Rating:  {DeviceInfoRatingHelper._0024iNb()}");
	}

	private void SetSH(string[] _1)
	{
		switch (int.Parse(_1[2]))
		{
		case 1:
			Shader.EnableKeyword("_SHADERSH_ON");
			break;
		case 0:
			Shader.DisableKeyword("_SHADERSH_ON");
			break;
		}
	}

	private void OpenUI(string[] _1)
	{
		switch (int.Parse(_1[2]))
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

	private void OpenChara(string[] _1)
	{
		int num = int.Parse(_1[2]);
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

	private void SetShadowType(string[] _1)
	{
		switch (int.Parse(_1[2]))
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

	private void GetShadowMode(string[] _1)
	{
		CommandLineCore.Print("Shadow Mode: " + QualitySettings.shadowmaskMode);
	}

	private void SetRate(string[] _1)
	{
		Application.targetFrameRate = int.Parse(_1[2]);
	}

	private void SetTextureLimit(string[] _1)
	{
		QualitySettings.masterTextureLimit = int.Parse(_1[2]);
	}

	private void SetLodBias(string[] _1)
	{
		QualitySettings.lodBias = float.Parse(_1[2]);
	}

	private void ColorWeakness(string[] _1)
	{
		int num = int.Parse(_1[2]);
		LocalConfig.Instance.Data.SetColorWeakness(num == 1);
	}

	private void OpenTerrain(string[] _1)
	{
		int num = int.Parse(_1[2]);
		QualityMaterial[] array = UnityEngine.Object.FindObjectsOfType<QualityMaterial>();
		if (num == 0)
		{
			mChangeTerrainList.Clear();
			QualityMaterial[] array2 = array;
			foreach (QualityMaterial qualityMaterial in array2)
			{
				if (qualityMaterial.gameObject.name.ToLower().Contains("terrain") && qualityMaterial.gameObject.activeInHierarchy)
				{
					qualityMaterial.gameObject.SetActiveSafely(_1: false);
					mChangeTerrainList.Add(qualityMaterial);
				}
			}
			return;
		}
		foreach (QualityMaterial mChangeTerrain in mChangeTerrainList)
		{
			mChangeTerrain.gameObject.SetActiveSafely(_1: true);
		}
		mChangeTerrainList.Clear();
	}

	private void SetResolution(string[] _1)
	{
		if (_1.Length < 4)
		{
			CommandLineCore.PrintError("params error need 4 params");
			return;
		}
		string s = _1[2];
		string s2 = _1[3];
		int num = int.Parse(s);
		int num2 = int.Parse(s2);
		Screen.SetResolution(num, num2, fullscreen: true);
		MonoBehaviour.print($"resolution {num} {num2}");
	}

	private void GetResolution(string[] _1)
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
