using System;
using System.IO;
using System.Text;
using Azur;
using Framework.Tools.Samplers;
using GameStart.WithoutGameplay;
using Lens;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Tools;

public class AutoRobotEntrance : MonoBehaviour
{
	public MapConfigList MapConfigLists;

	public AutoRobotConfigList RobotConfigList;

	public int MapID;

	public int RobotID;

	public AutoSamplerBot SamplerBot;

	private GameStartWithoutGameplay withoutGameplay;

	private bool isEnterGame;

	private int state;

	public string savePath;

	public string resultFilePath;

	private string saveWriteResult;

	public void Update()
	{
		if (state == 0)
		{
			GameObject gameObject = GameObject.Find("NormalEnterButton");
			if (gameObject != null)
			{
				gameObject.GetComponent<Button>()?.onClick.Invoke();
				isEnterGame = true;
				state = 1;
			}
		}
		if (state == 1)
		{
			GameObject gameObject2 = GameObject.Find("btnRoleConfirm");
			if (gameObject2 != null)
			{
				gameObject2.GetComponent<Button>()?.onClick.Invoke();
				state = 2;
			}
		}
		if (state == 2)
		{
			GameObject gameObject3 = GameObject.Find("btnConfirm");
			if (gameObject3 != null)
			{
				gameObject3.GetComponent<Button>()?.onClick.Invoke();
				state = 3;
			}
		}
		if (state == 3)
		{
			GameObject gameObject4 = GameObject.Find("btnMiddle");
			if (gameObject4 != null)
			{
				gameObject4.GetComponent<Button>()?.onClick.Invoke();
				state = 4;
			}
		}
		if (state != 4 || !(withoutGameplay == null))
		{
			return;
		}
		GameObject gameObject5 = GameObject.Find("[GameRootWithoutGameplay]/GameStart");
		if (gameObject5 != null)
		{
			withoutGameplay = gameObject5.GetComponent<GameStartWithoutGameplay>();
		}
		if (withoutGameplay != null)
		{
			GameStartWithoutGameplay gameStartWithoutGameplay = withoutGameplay;
			gameStartWithoutGameplay.OnFlowEnd = (Action)Delegate.Combine(gameStartWithoutGameplay.OnFlowEnd, (Action)(() =>
			{
				InitConfig();
				StartTest();
			}));
		}
	}

	[ContextMenu("初始化机器人配置")]
	public void InitConfig()
	{
		Debug.LogError("初始化机器人配置");
		if (GameObject.Find("AzurShell").GetComponent<AzurShell>().config.entryType != EEntryType.GameWithoutGameplay)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			Debug.LogError("自动跑图机器人只能在幽灵模式下使用");
			return;
		}
		MapConfigData mapConfigData = MapConfigLists.configs.Find((MapConfigData x) => x.mapId == MapID);
		if (mapConfigData == null)
		{
			Debug.LogError("地图配置不存在:" + MapID);
			return;
		}
		AutoRobotConfig autoRobotConfig = RobotConfigList.configs.Find((AutoRobotConfig x) => x.ID == RobotID);
		if (autoRobotConfig == null)
		{
			Debug.LogError("机器人配置不存在:" + RobotID);
			return;
		}
		GameControlWithoutGameplay control = GameObject.Find("[GameRootWithoutGameplay]/GameStart").GetComponent<GameStartWithoutGameplay>().control;
		if (!(control == null))
		{
			control.enabled = false;
			GameObject gameObject = GameStartWithoutGameplay.mainCamera.gameObject;
			AutoRobotRuntimeConfig config = new AutoRobotRuntimeConfig(mapConfigData, autoRobotConfig);
			SamplerBot = gameObject.gameObject.AddComponent<AutoSamplerBot>();
			SamplerBot.Init(GameStartWithoutGameplay.mainCamera.gameObject, config);
			string text = savePath;
			Directory.CreateDirectory(text);
			string path = $"VertexSampling_Map_{MapID}_{mapConfigData.mapName}_{DateTime.Now:yyyy-MM-dd-HH-mm-ss}.csv";
			string filePath = Path.Combine(text, path);
			FileStream saveStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.Read);
			VertexCountSampler sampler = new VertexCountSampler(saveStream, MapConfigLists.PCLimit);
			WriteHeader(saveStream);
			SamplerBot.RegisterSampler(sampler);
			SamplerBot.OnSamplingFinished += () =>
			{
				saveStream.Close();
				Debug.Log("自动跑图机器人测试完毕，文件输出路径：" + filePath);
			};
			Debug.Log("自动跑图机器人配置完毕：" + filePath);
		}
	}

	[ContextMenu("开始测试")]
	public void StartTest()
	{
		Debug.Log("跑图机器人开始测试");
		SamplerBot.StartTest();
	}

	public void WriteHeader(FileStream saveStream)
	{
		if (saveStream == null || saveStream.Position != 0L)
		{
			return;
		}
		using StreamWriter streamWriter = new StreamWriter(saveStream, Encoding.UTF8, 8192, leaveOpen: true);
		streamWriter.WriteLine("Pos,Rot,SetPassCalls,DrawCalls,Triangles,Vertices,Exceed");
	}
}
