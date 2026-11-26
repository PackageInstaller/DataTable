using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.EditorTool.StorySimulator;

public class StorySimulator : MonoBehaviour
{
	private static StorySimulator s_Instance;

	private static string s_GameObjectName = "[StorySimulator]";

	private BaseProcess m_SimulateProcess;

	private SimpleBlackBoard m_BlackBoard;

	[SerializeField]
	private int m_StoryID;

	[SerializeField]
	private int m_SceneID;

	[SerializeField]
	private Vector3 m_Pos;

	[SerializeField]
	private bool m_IsMale;

	public static StorySimulator Instance
	{
		get
		{
			if (s_Instance == null)
			{
				GameObject gameObject = GameObject.Find(s_GameObjectName);
				if (!gameObject)
				{
					gameObject = new GameObject(s_GameObjectName);
				}
				gameObject.hideFlags = HideFlags.DontSave;
				if (Application.isPlaying)
				{
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
				}
				if ((object)s_Instance == null)
				{
					s_Instance = gameObject.GetOrAddComponent<StorySimulator>();
				}
			}
			return s_Instance;
		}
	}

	public static bool HasInstance => s_Instance != null;

	public static int GetPlayerSexType()
	{
		if (!Instance.m_IsMale)
		{
			return 2;
		}
		return 1;
	}

	public static int GetMainHeroConfigID()
	{
		if (!Instance.m_IsMale)
		{
			return TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_FEMALE);
		}
		return TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_MALE);
	}

	public static Vector3 GetStoryPosition()
	{
		return Instance.m_Pos;
	}

	public void OnEnable()
	{
		if (Application.isPlaying)
		{
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
	}

	public void Update()
	{
		if (m_SimulateProcess.State == EProcessState.Running)
		{
			m_SimulateProcess.Update(Time.deltaTime);
		}
	}

	public void Init()
	{
		AzurWorld.StoryMgr?.Stop();
		int storyID = m_StoryID;
		m_BlackBoard = new SimpleBlackBoard();
		SerialProcess serialProcess = SerialProcess.GetProcess(null).InitBlackBoard(m_BlackBoard) as SerialProcess;
		serialProcess.AddProcess(LoadSceneProcess.GetProcess(m_SceneID).InitBlackBoard(m_BlackBoard));
		serialProcess.AddProcess(FuncProcess.GetProcess(() =>
		{
			RaycastHit[] array = new RaycastHit[64];
			int length = Physics.RaycastNonAlloc(new Ray(m_Pos, Vector3.up), array);
			Array.Sort(array, 0, length, Comparer<RaycastHit>.Create((RaycastHit a, RaycastHit b) => a.distance.CompareTo(b.distance)));
			if ((bool)array[0].collider)
			{
				m_Pos.y = array[0].point.y;
			}
			((AliveEntity)EntityManager.ControllingEntity.entity).SafeSetPosition(m_Pos);
			AzurWorld.StoryMgr.PlayStory(storyID);
		}));
		m_SimulateProcess = serialProcess;
		m_SimulateProcess.Start();
		ReActivate();
	}

	public void SetSimulatorInfo(int storyID, int sceneID, Vector3 pos)
	{
		m_StoryID = storyID;
		m_SceneID = sceneID;
		m_Pos = pos;
	}

	public void SetIsMale(bool isMale)
	{
		m_IsMale = isMale;
	}

	public void ReActivate()
	{
		enabled = false;
		enabled = true;
	}
}
