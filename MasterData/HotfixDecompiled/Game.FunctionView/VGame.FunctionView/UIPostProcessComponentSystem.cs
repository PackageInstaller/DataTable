namespace VGame.FunctionView
{
	[FriendOf(typeof(UIPostProcessComponent))]
	public static class UIPostProcessComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_UIPostProcessComponent_AwakeSystem : AwakeSystem<UIPostProcessComponent>
		{
			protected override void Awake(UIPostProcessComponent self)
			{
				UIPostProcessComponentSystem.Awake((UIPostProcessComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_UIPostProcessComponent_DestroySystem : DestroySystem<UIPostProcessComponent>
		{
			protected override void Destroy(UIPostProcessComponent self)
			{
				UIPostProcessComponentSystem.Destroy((UIPostProcessComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this UIPostProcessComponent self)
		{
			UIPostProcessComponentSystem.SetCameraVolumeMask((CullingLayerEnum)(32));
		}

		[EntitySystem]
		private static void Destroy(this UIPostProcessComponent self)
		{
			UIPostProcessComponentSystem.SetCameraVolumeMask((CullingLayerEnum)(0));
		}

		public static UIPostProcessComponent GetOrAdd(Scene scene)
		{
			int num = 0;
			BattleViewWorldComponent battleViewWorldComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					TraceRt.ViewEnter((526154106));
					UIPostProcessComponent result2 = ((Entity)(scene)).GetOrAddComponent<UIPostProcessComponent>();
					TraceRt.ViewExit();
					return result2;
				}
				default:
					battleViewWorldComponent2 = ((Entity)(scene)).GetComponent<BattleViewWorldComponent>();
					num = ((battleViewWorldComponent2 == null) ? 2 : 1);
					break;
				case 1:
				{
					BattleViewWorldComponent battleViewWorldComponent = battleViewWorldComponent2;
					TraceRt.ViewEnter((ExprUtility.Add((1418135840), (-908759353))));
					UIPostProcessComponent result = ((Entity)(battleViewWorldComponent)).GetOrAddComponent<UIPostProcessComponent>();
					TraceRt.ViewExit();
					return result;
				}
				}
			}
		}

		public static UIPostProcessComponent Get(Scene scene)
		{
			int num = 0;
			BattleViewWorldComponent battleViewWorldComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Entity)(scene)).GetComponent<UIPostProcessComponent>();
				case 1:
					return ((Entity)(battleViewWorldComponent)).GetComponent<UIPostProcessComponent>();
				}
				battleViewWorldComponent = ((Entity)(scene)).GetComponent<BattleViewWorldComponent>();
				num = ((battleViewWorldComponent == null) ? 2 : 1);
			}
		}

		public static int AddVolume(this UIPostProcessComponent self, VolumeAssetPathType pathType, string path, FP duration, VolumeParams volumeParams = default(VolumeParams))
		{
			int num;
			if (pathType != VolumeAssetPathType.CustomPath)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0051;
			IL_0051:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!string.IsNullOrEmpty(path))
					{
						goto IL_0039;
					}
					return -1;
				case 2:
				{
					TraceRt.ViewEnter((55114978));
					UIVolumeComponent uIVolumeComponent = ((Entity)(self)).GetOrAddComponent<UIVolumeComponent>();
					TraceRt.ViewExit();
					return ((UIVolumeComponent)(uIVolumeComponent)).AddVolume((string)(path), (duration), (volumeParams));
				}
				}
				break;
				IL_0039:
				num = 2;
			}
			UIPostProcessComponent.VolumePathByType.TryGetValue(pathType, out path);
			goto IL_0051;
		}

		public static void DelVolume(this UIPostProcessComponent self, int delVolumeId)
		{
			TraceRt.ViewEnter((335256204));
			UIVolumeComponent uIVolumeComponent = ((Entity)(self)).GetOrAddComponent<UIVolumeComponent>();
			TraceRt.ViewExit();
			((UIVolumeComponent)(uIVolumeComponent)).DelVolume((delVolumeId));
		}

		public static void DelVolumeByKey(this UIPostProcessComponent self, string key)
		{
			TraceRt.ViewEnter((70185569));
			UIVolumeComponent uIVolumeComponent = ((Entity)(self)).GetOrAddComponent<UIVolumeComponent>();
			TraceRt.ViewExit();
			((UIVolumeComponent)(uIVolumeComponent)).DelVolumeByKey((string)(key));
		}

		public static int AddVolumePrefab(this UIPostProcessComponent self, VolumePrefabAssetPathType pathType, string path, FP duration, VolumeParams volumeParams = default(VolumeParams))
		{
			int num;
			if (pathType != VolumePrefabAssetPathType.CustomPath)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003b;
			IL_003b:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!string.IsNullOrEmpty(path))
					{
						goto IL_0051;
					}
					return -1;
				case 2:
				{
					TraceRt.ViewEnter((373162428));
					UIVolumeComponent uIVolumeComponent = ((Entity)(self)).GetOrAddComponent<UIVolumeComponent>();
					TraceRt.ViewExit();
					return ((UIVolumeComponent)(uIVolumeComponent)).AddVolumePrefab((string)(path), (duration), (volumeParams));
				}
				}
				break;
				IL_0051:
				num = 2;
			}
			UIPostProcessComponent.VolumePrefabPathByType.TryGetValue(pathType, out path);
			goto IL_003b;
		}

		public static GameObject GetVolumePrefab(this UIPostProcessComponent self, int delVolumeId)
		{
			TraceRt.ViewEnter((345466543));
			UIVolumeComponent uIVolumeComponent = ((Entity)(self)).GetOrAddComponent<UIVolumeComponent>();
			TraceRt.ViewExit();
			return ((UIVolumeComponent)(uIVolumeComponent)).GetVolumePrefab((delVolumeId));
		}

		public static void DelVolumePrefab(this UIPostProcessComponent self, int delVolumeId)
		{
			TraceRt.ViewEnter((37862313));
			UIVolumeComponent uIVolumeComponent = ((Entity)(self)).GetOrAddComponent<UIVolumeComponent>();
			TraceRt.ViewExit();
			((UIVolumeComponent)(uIVolumeComponent)).DelVolumePrefab((delVolumeId));
		}

		private unsafe static void SetCameraVolumeMask(CullingLayerEnum layerMask)
		{
			int num = 1;
			UniversalAdditionalCameraData universalAdditionalCameraData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UniversalAdditionalCameraData)(universalAdditionalCameraData)).volumeLayerMask = ((LayerMask)((int)layerMask));
					return;
				}
				Camera uICamera = YIUIFramework.Singleton<PanelMgr>.Inst.UICamera;
				universalAdditionalCameraData = null;
				if (((UnityEngine.Component)(uICamera)).TryGetComponent(out *(UniversalAdditionalCameraData*)((UIntPtr)(&universalAdditionalCameraData))))
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
