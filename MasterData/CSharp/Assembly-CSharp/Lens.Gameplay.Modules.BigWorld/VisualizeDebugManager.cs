using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools.VisualizeDebugTool;
using Lens.Tools.RuntimeDebug;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class VisualizeDebugManager : Singleton<VisualizeDebugManager>
{
	public struct DebugMediaRecord
	{
		public string mediaPack;

		public string effectName;

		public int skillId;

		public int skillFrame;
	}

	public const string CATEGORY_NAME = "Battle";

	private static bool isDisplayingCollision = false;

	private Dictionary<int, CollisionUtility.CollisionDebugInfo> delayedCollisions = new Dictionary<int, CollisionUtility.CollisionDebugInfo>(1);

	private List<int> deletingInfo = new List<int>(1);

	private MyFloat COLLISION_DISPLAY_TIME;

	private VisualizeDebugSystem m_debugSystem;

	private bool m_mediaPackRecordEnable;

	public static Action<Vector3, int, int> m_knockBackHandler;

	public static int baseCanvasLayer = 10000;

	public Dictionary<string, int> m_effectListCatche = new Dictionary<string, int>();

	private DebugMediaRecord m_debugMediaRecord;

	public override void Initialize(Options options = null)
	{
	}

	public override void Start()
	{
		base.Start();
		m_mediaPackRecordEnable = false;
		m_debugSystem = VisualizeDebugSystem.GetInstance();
		m_debugSystem.OnStart();
		RegisterActions();
		RuntimeDebugActionHelper.RegisterToggle("Battle", "显示快捷DEBUG面板", () => m_debugSystem.GetActionActive("BattleDebugMode"), (bool b) =>
		{
			m_debugSystem.SetActionActive("BattleDebugMode", b);
		});
		RuntimeDebugActionHelper.RegisterButton("Battle", "removeContorlEntity", () =>
		{
			foreach (KeyValuePair<int, FormationHero> formationHero in AzurWorld.playerMgr.myPlayerData.formationHeroes)
			{
				formationHero.Value.ClearHeroEntity();
			}
			if (Application.isMobilePlatform)
			{
				UIManager.Open("pageSimulatorBattle");
			}
			else
			{
				UIManager.Open("pageSimulatorBattlePC");
			}
			if (Application.isMobilePlatform)
			{
				UIManager.Close("pageSimulatorBattle");
			}
			else
			{
				UIManager.Close("pageSimulatorBattlePC");
			}
		});
		RuntimeDebugActionHelper.RegisterToggle("Battle", "显示碰撞", GetCollisionDisplayStatus, OnDisplayCollisionValueChanged);
		COLLISION_DISPLAY_TIME = 1;
		if (isDisplayingCollision)
		{
			OnDisplayCollisionValueChanged(isDisplayingCollision);
		}
	}

	public int GetMicCdPer(AliveData data)
	{
		int result = 10000;
		IReadOnlyList<int> readOnlyList = TDGameExtend.listVal(TDGameTable.GetData("SKILL_MIN_CD_PER"));
		switch (data.entityType)
		{
		case EEntityType.Hero:
			result = readOnlyList.get_Item(0);
			break;
		case EEntityType.Pet:
			result = readOnlyList.get_Item(1);
			break;
		case EEntityType.Monster:
			result = readOnlyList.get_Item(2);
			break;
		case EEntityType.KiBoMonster:
			result = readOnlyList.get_Item(2);
			break;
		case EEntityType.KiBo:
			result = readOnlyList.get_Item(2);
			break;
		}
		return result;
	}

	private void RegisterActions()
	{
		m_debugSystem.AfterRegister();
	}

	private bool GetCollisionDisplayStatus()
	{
		return isDisplayingCollision;
	}

	public static bool GetMediaPackRecordStatus()
	{
		if (Singleton<VisualizeDebugManager>.p_instance == null)
		{
			return false;
		}
		return Singleton<VisualizeDebugManager>.p_instance.m_mediaPackRecordEnable;
	}

	private void OnDisplayCollisionValueChanged(bool value)
	{
	}

	private void RenderCollisions(float deltaTime)
	{
		RenderEntitiesCollider();
		float globalTime = TimeManager.globalTime;
		foreach (KeyValuePair<int, CollisionUtility.CollisionDebugInfo> delayedCollision in delayedCollisions)
		{
			CollisionUtility.CollisionDebugInfo value = delayedCollision.Value;
			if (globalTime - value.createdTime < COLLISION_DISPLAY_TIME)
			{
				RenderCollision(value);
			}
			else
			{
				deletingInfo.Add(delayedCollision.Key);
			}
		}
		foreach (int item in deletingInfo)
		{
			delayedCollisions.Remove(item);
		}
		deletingInfo.Clear();
	}

	private void RenderCollision(CollisionUtility.CollisionDebugInfo info)
	{
		_ = Color.gray;
		if (info.collided)
		{
			_ = Color.red;
		}
		if (info.collisionType != CollisionUtility.CollisionType.Circle && info.collisionType != CollisionUtility.CollisionType.Rectangle)
		{
			_ = info.collisionType;
			_ = 2;
		}
	}

	private void RenderEntitiesCollider()
	{
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			Entity entity = allEntity.entity;
			if (!(entity is AliveEntity))
			{
				continue;
			}
			BaseData data = entity.data;
			foreach (BaseData.CollisionProperty.Collider collider in data.collisionProperty.colliders)
			{
				_ = data.transform.position + data.transform.rotation * collider.center;
				if (collider.colliderType != EColliderType.Circle)
				{
					_ = collider.colliderType;
					_ = 2;
				}
			}
		}
	}

	public static IPanelProvider GetTextProvider()
	{
		return VisualizeDebugSystem.GetTextProvider();
	}

	public static IPanelProvider DPSRecordPanel()
	{
		return VisualizeDebugSystem.DPSRecordPanel();
	}

	public static IPanelProvider MovieCapturePanel()
	{
		return VisualizeDebugSystem.MovieCapturePanel();
	}

	public static IPanelProvider AOIPanel()
	{
		return VisualizeDebugSystem.AOIPanel();
	}

	public static IPanelProvider AssetPanel()
	{
		return VisualizeDebugSystem.AssetPanel();
	}

	public static IPanelProvider InputPanel()
	{
		return VisualizeDebugSystem.InputPanel();
	}

	public static IPanelProvider AssetLoadInfoPanel()
	{
		return VisualizeDebugSystem.AssetLoadInfoPanel();
	}

	public static IPanelProvider RogueDebugPanel()
	{
		return VisualizeDebugSystem.RogueDebugPanel();
	}

	public static void InvokeOnKnockBack(Vector3 pos, int force, int resist)
	{
		m_knockBackHandler?.Invoke(pos, force, resist);
	}

	public static DebugMediaRecord GetCurrentMediaRecord()
	{
		if (Singleton<VisualizeDebugManager>.p_instance == null)
		{
			return default;
		}
		return Singleton<VisualizeDebugManager>.p_instance.m_debugMediaRecord;
	}

	public static void RecordMedia(string mediaPack, string effectName, int skillId, int skillFrame)
	{
		if (Singleton<VisualizeDebugManager>.p_instance != null)
		{
			Singleton<VisualizeDebugManager>.p_instance.m_debugMediaRecord.mediaPack = mediaPack;
			Singleton<VisualizeDebugManager>.p_instance.m_debugMediaRecord.effectName = effectName;
			Singleton<VisualizeDebugManager>.p_instance.m_debugMediaRecord.skillId = skillId;
			Singleton<VisualizeDebugManager>.p_instance.m_debugMediaRecord.skillFrame = skillFrame;
		}
	}

	public static void DrawLine(Vector3 LineStart, Vector3 LineEnd, Color Color, float LifeTime = 0f)
	{
		DrawDebugTools.DrawLine(LineStart, LineEnd, Color, LifeTime);
	}

	public static void DrawDirectionalArrow(Vector3 ArrowStart, Vector3 ArrowEnd, float ArrowSize, Color Color, float LifeTime = 0f)
	{
		DrawDebugTools.DrawDirectionalArrow(ArrowStart, ArrowEnd, ArrowSize, Color, LifeTime);
	}

	public static void DrawWireArc(Vector3 Center, Quaternion Rotation, float angle, float Radius, int Segments, Color Color, float LifeTime = 0f)
	{
		DrawDebugTools.DrawWireArc(Center, Rotation, angle, Radius, Segments, Color, LifeTime);
	}

	public static void DrawBezier(Vector3 LineStart, Vector3 ControlPoint, Vector3 LineEnd, Color color, int numberOfPoints = 20, float LifeTime = 0f)
	{
		DrawDebugTools.DrawBezier(LineStart, ControlPoint, LineEnd, color, numberOfPoints, LifeTime);
	}

	public static void DrawCircle(Vector3 Center, Quaternion Rotation, float Radius, int Segments, Color Color, float LifeTime = 0f)
	{
		DrawDebugTools.DrawCircle(Center, Rotation, Radius, Segments, Color, LifeTime);
	}

	public static void InternalDrawHalfCircle(Vector3 Base, Vector3 X, Vector3 Z, Color color, float Radius, int Segments, float LifeTime = 0f)
	{
		DrawDebugTools.InternalDrawHalfCircle(Base, X, Z, color, Radius, Segments, LifeTime);
	}

	public static void DrawPoint(Vector3 Position, float Size, Color Color, float LifeTime = 0f)
	{
		DrawDebugTools.DrawPoint(Position, Size, Color, LifeTime);
	}

	public static void DrawString3D(Vector3 Position, Quaternion Rotation, string Text, Color TextColor, float TextSize = 1f, float LifeTime = 0f)
	{
		DrawDebugTools.DrawString3D(Position, Rotation, Text, TextAnchor.MiddleCenter, TextColor, TextSize, LifeTime);
	}

	public static void DrawBox(Vector3 Center, Quaternion Rotation, Vector3 Size, Color Color, float LifeTime = 0f)
	{
		DrawDebugTools.DrawBox(Center, Rotation, Size, Color, LifeTime);
	}

	public static void DrawCapsule(Vector3 Center, float HalfHeight, float Radius, Quaternion Rotation, Color Color, float LifeTime = 0f)
	{
		DrawDebugTools.DrawCapsule(Center, HalfHeight, Radius, Rotation, Color, LifeTime);
	}

	public static void DrawSphere(Vector3 Center, float Radius, int Segments, Color Color, float LifeTime = 0f)
	{
		DrawDebugTools.DrawSphere(Center, Radius, Segments, Color, LifeTime);
	}

	public static void DrawCylinder(Vector3 Start, Vector3 End, float Radius, int Segments, Color Color, float LifeTime = 0f)
	{
		DrawDebugTools.DrawCylinder(Start, End, Radius, Segments, Color, LifeTime);
	}

	private void OnCollisionCheck(int entityID, CollisionUtility.CollisionDebugInfo info)
	{
		info.createdTime = TimeManager.globalTime.ToFloat();
		delayedCollisions.set_Item(entityID, info);
	}

	public override void Reset()
	{
		base.Reset();
		RuntimeDebugActionHelper.UnregisterByGroup("Battle");
	}

	public override void Dispose()
	{
		m_knockBackHandler = null;
		if (isDisplayingCollision)
		{
			CollisionUtility.onCollisionCheckHandler -= OnCollisionCheck;
		}
		base.Dispose();
	}
}
