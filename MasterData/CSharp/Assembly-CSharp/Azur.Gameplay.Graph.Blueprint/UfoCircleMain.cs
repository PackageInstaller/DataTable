using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

public class UfoCircleMain
{
	private class LineStatus
	{
		public bool isActive;

		public Transform lineObj;

		public int sid;

		public bool shouldActive { get; private set; }

		public void SetShouldActive(bool value)
		{
			shouldActive = value;
		}

		public LineStatus(bool shouldActive)
		{
			this.shouldActive = shouldActive;
		}

		public void CreateSelf(Transform lineObject, int _sid)
		{
			isActive = true;
			lineObj = lineObject;
			sid = _sid;
		}

		public void DestroySelf()
		{
			isActive = false;
			UnityEngine.Object.Destroy(lineObj.gameObject);
			lineObj = null;
			sid = -1;
		}
	}

	private class PointStatus
	{
		public readonly int maxConnectionCount;

		public readonly int sid;

		public readonly PlayableObject playableObject;

		public readonly LineRenderer lineRenderer;

		public int connectionCount;

		public PointStatus(int maxConnectionCount, int sid, PlayableObject playableObject, LineRenderer lineRenderer)
		{
			this.maxConnectionCount = maxConnectionCount;
			this.sid = sid;
			this.playableObject = playableObject;
			this.lineRenderer = lineRenderer;
		}
	}

	private class PullingLine
	{
		public Transform lineObj;

		public List<LineRenderer> lineRenderers = new List<LineRenderer>();
	}

	public const int POINT_INTERACT_ID = 4100;

	public const int LINE_INTERACT_ID = 4112;

	public const string POINT_INTERACT_NAME_START = "puzzle_nazaca_star";

	public const string POINT_INTERACT_NAME_END = "puzzle_nazaca_end";

	public const string POINT_INTERACT_NAME_BACK = "puzzle_nazaca_back";

	public const string LINE_PREFAB = "Effect/World/Puzzle/pre_puzzle_starline_01.prefab";

	public const string PLAY_SFX_WORLD_GPO_PUZZLE_MTGQ_CUT = "Play_SFX_World_GPO_Puzzle_MTGQ_Cut";

	public const string PLAY_SFX_WORLD_GPO_PUZZLE_MTGQ_TAKE = "Play_SFX_World_GPO_Puzzle_MTGQ_Take";

	public const string PLAY_SFX_WORLD_GPO_PUZZLE_MTGQ_PUT = "Play_SFX_World_GPO_Puzzle_MTGQ_Put";

	private PlayableUnit m_PlayableUnit;

	private PointStatus[] m_StarPoints;

	private LineStatus[,] m_StarLines;

	private PullingLine m_PlayerPullingLine;

	private bool m_IsPlayerPullingLine;

	private int m_PlayerPullingStartPoint;

	public Action successCallback;

	private List<Transform> m_TempLines;

	public void InitConfig(PlayableUnit playableUnit, List<int> pointIds)
	{
		m_PlayableUnit = playableUnit;
		ClearPlayerPullingLine();
		RemoveListener();
		int num = pointIds.get_Item(0);
		for (int i = 1; i < pointIds.Count; i++)
		{
			if (pointIds.get_Item(i) > num)
			{
				num = pointIds.get_Item(i);
			}
		}
		m_StarPoints = new PointStatus[num + 1];
		foreach (int pointId in pointIds)
		{
			PlayableObject playableObject = playableUnit.FindPlayableObject(pointId);
			LineRenderer orAddComponent = playableObject.entity.transform.gameObject.GetOrAddComponent<LineRenderer>();
			if ((object)orAddComponent == null)
			{
				MJLog.LogError("星点未添加 LineRenderer 组件", ELogModule.Playable);
				continue;
			}
			WorldInteractMonoComponent component = playableObject.entity.transform.gameObject.GetComponent<WorldInteractMonoComponent>();
			if (component == null)
			{
				MJLog.LogError("星点未添加交互", ELogModule.Playable);
				continue;
			}
			int interactSidWithConfigId = component.Logic.GetInteractSidWithConfigId(4100);
			string blueprintIntParam = playableObject.GetBlueprintIntParam();
			List<KeyValuePair<string, int>> listKT = new List<KeyValuePair<string, int>>();
			blueprintIntParam.ToKeyValueList(ref listKT);
			int maxConnectionCount = 0;
			foreach (KeyValuePair<string, int> item in listKT)
			{
				if (item.Key == "Max")
				{
					maxConnectionCount = item.Value;
					break;
				}
			}
			m_StarPoints[pointId] = new PointStatus(maxConnectionCount, interactSidWithConfigId, playableObject, orAddComponent);
		}
		int num2 = num;
		m_StarLines = new LineStatus[num2 + 1, num2 + 1];
		for (int j = 0; j < m_StarLines.GetLength(0); j++)
		{
			for (int k = j; k < m_StarLines.GetLength(1); k++)
			{
				m_StarLines[j, k] = new LineStatus(shouldActive: false);
			}
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = playableUnit.node?.stringParams;
		if (readOnlyDictionary != null)
		{
			List<int> resultList = AzurCollectionPool<List<int>, int>.Get();
			foreach (KeyValuePair<string, string> item2 in readOnlyDictionary)
			{
				int id = item2.Key.ToInt();
				item2.Value.ToListIntCustom(ref resultList, ':');
				if (resultList.Count < 1)
				{
					MJLog.LogError("麦圈玩法 星点配置错误", ELogModule.Playable);
					continue;
				}
				foreach (int item3 in resultList)
				{
					var (num3, num4) = GetIndex(id, item3);
					m_StarLines[num3, num4].SetShouldActive(value: true);
				}
			}
			AzurCollectionPool<List<int>, int>.Release(resultList);
		}
		AddListener();
	}

	public void ExitGame()
	{
		RemoveListener();
		ClearStarLinesInteract();
		if (m_TempLines != null)
		{
			DestroyTempLine();
		}
	}

	public void CreateTempLine()
	{
		if (m_TempLines == null)
		{
			m_TempLines = new List<Transform>();
		}
		if (m_StarLines.Length <= 0)
		{
			MJLog.LogError("ufo 玩法还未初始化", ELogModule.Playable);
			return;
		}
		for (int i = 0; i < m_StarLines.GetLength(0); i++)
		{
			for (int j = i; j < m_StarLines.GetLength(1); j++)
			{
				if (m_StarLines[i, j].shouldActive)
				{
					Transform item = CreateNewLine($"TempLine {i} {j}", m_StarPoints[i].playableObject.Pos, m_StarPoints[j].playableObject.Pos, null);
					m_TempLines.Add(item);
				}
			}
		}
	}

	public void DestroyTempLine()
	{
		if (m_TempLines == null || m_TempLines.Count <= 0)
		{
			return;
		}
		foreach (Transform tempLine in m_TempLines)
		{
			UnityEngine.Object.Destroy(tempLine.gameObject);
		}
		m_TempLines.Clear();
	}

	private void AddListener()
	{
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnPlayableUfoCutLine, OnInteractLine);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPlayableUfoCutLine, OnInteractLine);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlChange);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlChange);
	}

	public void SetCallback(Action action)
	{
		successCallback = action;
	}

	private void RemoveListener()
	{
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnPlayableUfoCutLine, OnInteractLine);
	}

	private void CheckComplete()
	{
		bool flag = true;
		LineStatus[,] starLines = m_StarLines;
		int upperBound = starLines.GetUpperBound(0);
		int upperBound2 = starLines.GetUpperBound(1);
		for (int i = starLines.GetLowerBound(0); i <= upperBound; i++)
		{
			int num = starLines.GetLowerBound(1);
			while (num <= upperBound2)
			{
				LineStatus lineStatus = starLines[i, num];
				if (lineStatus == null || ((!lineStatus.shouldActive || lineStatus.isActive) && (lineStatus.shouldActive || !lineStatus.isActive)))
				{
					num++;
					continue;
				}
				goto IL_0063;
			}
			continue;
			IL_0063:
			flag = false;
			break;
		}
		if (flag)
		{
			OnSuccess();
			successCallback?.Invoke();
		}
	}

	public void OnSuccess()
	{
		PointStatus[] starPoints = m_StarPoints;
		foreach (PointStatus pointStatus in starPoints)
		{
			if (pointStatus != null)
			{
				AzurWorld.InteractMgr.TryRemoveWorldInteractComponent(pointStatus.playableObject.entityHandle);
			}
		}
		ClearStarLinesInteract();
	}

	private void ClearStarLinesInteract()
	{
		if (m_StarLines == null)
		{
			return;
		}
		LineStatus[,] starLines = m_StarLines;
		foreach (LineStatus lineStatus in starLines)
		{
			if (lineStatus != null)
			{
				AzurWorld.InteractMgr.RemoveWorldInteract(lineStatus.sid);
			}
		}
	}

	public void OnInteractPoint(int pointEntityId)
	{
		EntityHandle entity = EntityManager.GetEntity(pointEntityId);
		if (entity == null || entity.entity == null || !(entity.entity is AliveEntity entity2))
		{
			return;
		}
		int num = m_PlayableUnit.FindPlayableObjectByEntity(entity2);
		if (m_IsPlayerPullingLine)
		{
			ClearPlayerPullingLine();
			RefreshAllPointInteract();
			if (m_PlayerPullingStartPoint == num)
			{
				AudioManager.Play("Play_SFX_World_GPO_Puzzle_MTGQ_Put");
				return;
			}
			(int, int) index = GetIndex(m_PlayerPullingStartPoint, num);
			LineStatus lineStatus = m_StarLines[index.Item1, index.Item2];
			if (!lineStatus.isActive && m_StarPoints[num].connectionCount < m_StarPoints[num].maxConnectionCount && m_StarPoints[m_PlayerPullingStartPoint].connectionCount < m_StarPoints[m_PlayerPullingStartPoint].maxConnectionCount)
			{
				m_StarPoints[num].connectionCount++;
				m_StarPoints[m_PlayerPullingStartPoint].connectionCount++;
				Transform lineObject = CreateNewLine($"Line {m_PlayerPullingStartPoint}-{num}", m_StarPoints[m_PlayerPullingStartPoint].playableObject.Pos, m_StarPoints[num].playableObject.Pos, null);
				Vector3 worldPosition = (m_StarPoints[m_PlayerPullingStartPoint].playableObject.Pos + m_StarPoints[num].playableObject.Pos) / 2f;
				WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddVirtualPointWorldInteract(worldPosition, 4112);
				lineStatus.CreateSelf(lineObject, worldInteractObject.GetSID());
				AudioManager.Play("Play_SFX_World_GPO_Puzzle_MTGQ_Put");
				RefreshAllPointInteract();
				CheckComplete();
			}
		}
		else if (m_StarPoints[num].connectionCount < m_StarPoints[num].maxConnectionCount && EntityManager.ControllingEntity.entity is HeroEntity heroEntity)
		{
			m_IsPlayerPullingLine = true;
			m_PlayerPullingStartPoint = num;
			AudioManager.Play("Play_SFX_World_GPO_Puzzle_MTGQ_Take");
			m_PlayerPullingLine = new PullingLine();
			List<LineRenderer> list = new List<LineRenderer>();
			Transform transform = CreateNewLine("PlayerPullingLine", m_StarPoints[num].playableObject.Pos, EntityManager.ControllingEntity.entity.transform.position + new Vector3(0f, heroEntity.characterMovement.height / 2f, 0f), list);
			m_PlayerPullingLine.lineObj = transform.transform;
			m_PlayerPullingLine.lineRenderers = list;
			RefreshAllPointInteract();
		}
	}

	public void OnInteractLine(EWorldEvent id, VarList args)
	{
		int num = args.GetInt(0);
		for (int i = 0; i < m_StarLines.GetLength(0); i++)
		{
			for (int j = i; j < m_StarLines.GetLength(1); j++)
			{
				LineStatus lineStatus = m_StarLines[i, j];
				if (lineStatus.sid == num)
				{
					lineStatus.DestroySelf();
					AudioManager.Play("Play_SFX_World_GPO_Puzzle_MTGQ_Cut");
					m_StarPoints[i].connectionCount--;
					m_StarPoints[j].connectionCount--;
					AzurWorld.InteractMgr.RemoveVirtualPointWorldInteract(num);
					RefreshAllPointInteract();
					return;
				}
			}
		}
	}

	public void RefreshAllPointInteract()
	{
		if (m_IsPlayerPullingLine)
		{
			for (int i = 0; i < m_StarPoints.Length; i++)
			{
				PointStatus pointStatus = m_StarPoints[i];
				if (pointStatus == null)
				{
					continue;
				}
				WorldInteractObject worldInteract = AzurWorld.InteractMgr.GetWorldInteract(pointStatus.sid);
				if (worldInteract == null)
				{
					continue;
				}
				if (i == m_PlayerPullingStartPoint)
				{
					AzurWorld.InteractMgr.SetWorldInteractEnabled(worldInteract.GetSID(), enabled: true);
					worldInteract.GetData().SetLangString(TDWordsTable.GetData("puzzle_nazaca_back").words);
					worldInteract.RefreshInteract();
					continue;
				}
				(int, int) index = GetIndex(i, m_PlayerPullingStartPoint);
				if (m_StarLines[index.Item1, index.Item2].isActive)
				{
					AzurWorld.InteractMgr.SetWorldInteractEnabled(worldInteract.GetSID(), enabled: false);
					continue;
				}
				if (pointStatus.connectionCount >= pointStatus.maxConnectionCount)
				{
					AzurWorld.InteractMgr.SetWorldInteractEnabled(worldInteract.GetSID(), enabled: false);
					continue;
				}
				AzurWorld.InteractMgr.SetWorldInteractEnabled(worldInteract.GetSID(), enabled: true);
				worldInteract.GetData().SetLangString(TDWordsTable.GetData("puzzle_nazaca_star").words);
				worldInteract.RefreshInteract();
			}
		}
		else
		{
			if (m_StarPoints == null)
			{
				return;
			}
			PointStatus[] starPoints = m_StarPoints;
			foreach (PointStatus pointStatus2 in starPoints)
			{
				if (pointStatus2 != null)
				{
					WorldInteractObject worldInteract2 = AzurWorld.InteractMgr.GetWorldInteract(pointStatus2.sid);
					if (worldInteract2 != null)
					{
						AzurWorld.InteractMgr.SetWorldInteractEnabled(worldInteract2.GetSID(), pointStatus2.connectionCount < pointStatus2.maxConnectionCount);
						worldInteract2.GetData().SetLangString(TDWordsTable.GetData("puzzle_nazaca_end").words);
						worldInteract2.RefreshInteract();
					}
				}
			}
		}
	}

	private Transform CreateNewLine(string name, Vector3 point1, Vector3 point2, List<LineRenderer> renderers)
	{
		GameObject gameObject = PrefabManager.Instance.Instantiate("Effect/World/Puzzle/pre_puzzle_starline_01.prefab", EAssetOperationModule.World, m_PlayableUnit.node.RootTrans);
		gameObject.name = name;
		LineRenderer[] componentsInChildren = gameObject.transform.GetComponentsInChildren<LineRenderer>();
		if (componentsInChildren == null || componentsInChildren.Length == 0)
		{
			MJLog.LogError("星线 lineRenderer prefab找不到lineRenderer组件", ELogModule.Playable);
			return null;
		}
		LineRenderer[] array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetPositions(new Vector3[2] { point1, point2 });
		}
		if (renderers != null)
		{
			renderers.Clear();
			renderers.AddRange(componentsInChildren);
		}
		return gameObject.transform;
	}

	private void OnMainControlChange(EPlayerEvent id, VarList args)
	{
		HeroEntity entity = EntityManager.ControllingEntity.GetEntity<HeroEntity>();
		if (entity == null || !entity.IsValid())
		{
			ClearPlayerPullingLine();
			RefreshAllPointInteract();
		}
	}

	private void ClearPlayerPullingLine()
	{
		m_IsPlayerPullingLine = false;
		if (m_PlayerPullingLine != null && m_PlayerPullingLine.lineObj != null)
		{
			UnityEngine.Object.Destroy(m_PlayerPullingLine.lineObj.gameObject);
		}
		m_PlayerPullingLine = null;
	}

	public void Update()
	{
		if (m_PlayerPullingLine == null)
		{
			return;
		}
		foreach (LineRenderer lineRenderer in m_PlayerPullingLine.lineRenderers)
		{
			if (EntityManager.ControllingEntity.entity is HeroEntity heroEntity)
			{
				lineRenderer.SetPosition(1, EntityManager.ControllingEntity.entity.transform.position + new Vector3(0f, heroEntity.characterMovement.height / 2f, 0f));
			}
		}
	}

	private (int first, int second) GetIndex(int id1, int id2)
	{
		if (id1 >= id2)
		{
			return (first: id2, second: id1);
		}
		return (first: id1, second: id2);
	}
}
