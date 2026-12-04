#define LOG_PUBLISH
#define LOG_WARNING
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Gameplay;

public class DSConnectionBlackBoard
{
	public static uint GameMapId = 0u;

	public static uint ExtendModeID = 0u;

	public static int MapGroupID = 0;

	public static bool IsStandaloneFormal = false;

	public static bool IsReconnectBattle = false;

	public static bool CloseReconnectEditor = false;

	private static uint _playerId = 1u;

	public static string ServerIp = "127.0.0.1";

	public static ushort ServerPort = 60000;

	public static uint BattleId;

	public static bool IsTestAsOBPlayer;

	public static KGameEntryType CurrentGameEntryType = KGameEntryType.kMultiGame;

	public static string BuildVersion = "";

	public static bool LaunchLocalDS = false;

	public static string SpecifyEntryTypeStr = "";

	public static string SpecifyGameTypeStr = "";

	private static BattlePlayerSyncInfo mSimulatePlayerInfo;

	public static bool EditorSceneLoadMode;

	public static string EditorSceneName;

	public static uint PlayerId
	{
		get
		{
			return _playerId;
		}
		set
		{
			if (_playerId != value)
			{
				Log.Publish($"[DSConnectionBlackBoard]:PlayerId set newValue = {value},current is  {_playerId}");
				_playerId = value;
			}
			else
			{
				Log.Warning($"[DSConnectionBlackBoard]:PlayerId set newValue = {value} same as current, return");
			}
		}
	}

	public static void Reset()
	{
		Debug.Log($"DSConnectionBlackBoard Reset,before:GameMapId,{GameMapId}");
		SpecifyEntryTypeStr = "";
		SpecifyGameTypeStr = "";
		GameMapId = 0u;
		ExtendModeID = 0u;
		EditorSceneLoadMode = false;
		IsTestAsOBPlayer = false;
		EditorSceneName = "";
	}

	public static void ResetAfterGameFace()
	{
		Debug.Log("DSConnectionBlackBoard ResetAfterGameFace");
		MapGroupID = 0;
		EditorSceneLoadMode = false;
		EditorSceneName = "";
	}

	public static void SetStandaloneEditorSceneInformation(string editorSceneName = "")
	{
		if (editorSceneName == "" || string.IsNullOrEmpty(editorSceneName))
		{
			EditorSceneLoadMode = false;
			return;
		}
		EditorSceneName = editorSceneName;
		EditorSceneLoadMode = true;
	}

	public static void SetDsInformation(KGameEntryType type, string ip, ushort port = 60000, uint battleId = 1u, uint mapid = 1u, uint extendModeId = 0u, int mapGroupID = 0, bool isStandaloneFormal = false, bool isReconnectBattle = false, bool isOBPlayer = false)
	{
		GameMapId = mapid;
		ServerIp = ip;
		ServerPort = port;
		BattleId = battleId;
		ExtendModeID = extendModeId;
		MapGroupID = mapGroupID;
		CurrentGameEntryType = type;
		IsStandaloneFormal = isStandaloneFormal;
		IsTestAsOBPlayer = isOBPlayer;
		IsReconnectBattle = isReconnectBattle;
		if (string.IsNullOrEmpty(BuildVersion))
		{
			TextAsset textAsset = Resources.Load<TextAsset>("GameplayVersion");
			if (textAsset != null)
			{
				BuildVersion = textAsset.text.Replace("\n", string.Empty).Replace("\r", string.Empty).Replace(" ", string.Empty);
			}
		}
		Debug.Log($"DSConnectionBlackBoard SetDsInfomation {type},ip:{ip},port {port},battleid {battleId},mapid:{mapid},extendModeId:{extendModeId},mapGroupID:{mapGroupID},IsTestAsOBPlayer:{IsTestAsOBPlayer},isReconnectBattle:{isReconnectBattle}");
	}

	public static void SetStandaloneSimulatePlayerInfo(BattlePlayerSyncInfo _info)
	{
		mSimulatePlayerInfo = _info;
	}

	public static BattlePlayerSyncInfo GetStandaloneSimulatePlayerInfo()
	{
		return mSimulatePlayerInfo;
	}

	public static void ClearStandaloneSimulatePlayerInfo()
	{
		mSimulatePlayerInfo = null;
	}
}
