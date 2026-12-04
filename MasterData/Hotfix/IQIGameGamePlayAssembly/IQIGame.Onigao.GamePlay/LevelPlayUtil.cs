using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class LevelPlayUtil
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadRegionCfg_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<LevelRegionPackConfig> _003C_003Et__builder;

		public CfgRegionInstance cfgRegion;

		public ResLoader customLoader;

		private UniTask<LevelGamePlayConfig>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LevelRegionPackConfig result2;
			try
			{
				UniTask<LevelGamePlayConfig>.Awaiter awaiter;
				if (num != 0)
				{
					string sceneGameplayCfg = PathConstant.GetSceneGameplayCfg(cfgRegion.GameplayConfig);
					awaiter = Singleton<GameplayAreaModularConfigMgr>.Instance.LoadModularConfig<LevelGamePlayConfig>(sceneGameplayCfg, customLoader).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				LevelGamePlayConfig result = awaiter.GetResult();
				CfgScene cfgScene = TableCenter.scene.Get(cfgRegion.SceneId);
				result2 = new LevelRegionPackConfig
				{
					gamePlayConfig = result,
					cfgRegionInstance = cfgRegion,
					cfgScene = cfgScene
				};
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static readonly IReadOnlyList<Vector3> fourElevatorFloorDirs = new List<Vector3>
	{
		new Vector3(0f, 0f, 1f),
		new Vector3(1f, 0f, 0f),
		new Vector3(0f, 0f, -1f),
		new Vector3(-1f, 0f, 0f)
	};

	public static LevelRegionPackConfig GetRegionPackConfig()
	{
		return Singleton<LevelPlayModule>.Instance.levelPlay?.regionCtrl.cfgRegionPack;
	}

	public static LevelCharacterEntity GetMainCharacter()
	{
		return Singleton<LevelPlayModule>.Instance.levelPlay?.regionCtrl.entityCtrl.GetMainCharacter();
	}

	public static DynLevelPlayer GetDynLevelPlayer()
	{
		return Singleton<LevelPlayModule>.Instance.levelPlay?.levelPlayer;
	}

	public static Vector3 GetAdjustedPosByGround(float logicX, float logicY, float logicZ)
	{
		bool isRaycastTested;
		return GetAdjustedPosByGround(logicX, logicY, logicZ, out isRaycastTested);
	}

	public static Vector3 GetAdjustedPosByGround(float logicX, float logicY, float logicZ, out bool isRaycastTested)
	{
		float x = logicX / 100f;
		float y = logicY / 100f;
		float z = logicZ / 100f;
		if (GameScenePlayUtil.TryGroundRaycast(x, y, z, out var hitInfo))
		{
			isRaycastTested = true;
			return new Vector3(x, hitInfo.point.y, z);
		}
		isRaycastTested = false;
		return new Vector3(x, y, z);
	}

	public static Vector3 GetAdjustedPosByGround(Vector3Logic logicPos)
	{
		return GetAdjustedPosByGround(logicPos.x, logicPos.y, logicPos.z);
	}

	[AsyncStateMachine(typeof(_003CLoadRegionCfg_003Ed__7))]
	public static UniTask<LevelRegionPackConfig> LoadRegionCfg(CfgRegionInstance cfgRegion, ResLoader customLoader = null)
	{
		_003CLoadRegionCfg_003Ed__7 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<LevelRegionPackConfig>.Create();
		stateMachine.cfgRegion = cfgRegion;
		stateMachine.customLoader = customLoader;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static GameObject GenElevatorFloorGO(ElevatorFloorData floorData, Quaternion elevatorRotation, string goName)
	{
		GameObject gameObject = null;
		for (byte b = 0; b < 4; b++)
		{
			ushort fenceWidth = floorData.GetFenceWidth(b);
			if (fenceWidth > 0)
			{
				if ((object)gameObject == null)
				{
					gameObject = new GameObject(goName);
				}
				float num = (float)(int)fenceWidth / 100f;
				float num2 = (float)(int)floorData.GetFenceOffset(b) / 100f;
				Vector3 vector = fourElevatorFloorDirs.get_Item((int)b);
				BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
				Vector3 center = vector * num2;
				center.y = 0.5f;
				boxCollider.center = center;
				boxCollider.size = new Vector3((vector.x == 0f) ? num : 0.01f, 1f, (vector.z == 0f) ? num : 0.01f);
			}
		}
		if (gameObject != null)
		{
			gameObject.transform.rotation = elevatorRotation;
			gameObject.transform.position = GameMathUtil.LogicPos2UnityPos(floorData.position);
		}
		return gameObject;
	}
}
