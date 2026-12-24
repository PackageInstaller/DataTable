namespace VGame.FunctionView
{
	[FriendOf(typeof(AnchorLineComponent))]
	public static class AnchorLineComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_AnchorLineComponent_AwakeSystem : AwakeSystem<AnchorLineComponent>
		{
			protected override void Awake(AnchorLineComponent self)
			{
				AnchorLineComponentSystem.Awake((AnchorLineComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_AnchorLineComponent_DestroySystem : DestroySystem<AnchorLineComponent>
		{
			protected override void Destroy(AnchorLineComponent self)
			{
				AnchorLineComponentSystem.Destroy((AnchorLineComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this AnchorLineComponent self)
		{
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(self)).GetParent<UnitView>())).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_SetAnchorLineMaxDis>)(new Action<Evt_SetAnchorLineMaxDis>(self.SetAnchorLineMaxDis)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_AfterGameObjectCreate>)(new Action<Evt_AfterGameObjectCreate>(self.OnAfterGameObjectCreate)), (((byte)(0))) != 0);
		}

		[EntitySystem]
		private static void Destroy(this AnchorLineComponent self)
		{
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(self)).GetParent<UnitView>())).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_SetAnchorLineMaxDis>)(new Action<Evt_SetAnchorLineMaxDis>(self.SetAnchorLineMaxDis)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_AfterGameObjectCreate>)(new Action<Evt_AfterGameObjectCreate>(self.OnAfterGameObjectCreate)));
		}

		private static void OnAfterGameObjectCreate(this AnchorLineComponent self, Evt_AfterGameObjectCreate evt)
		{
			((AnchorLineComponent)(self)).ApplyAnchorLineMaxDis();
		}

		public unsafe static void SetAnchorLineMaxDis(this AnchorLineComponent self, Evt_SetAnchorLineMaxDis argv)
		{
			self.AnchorLineMaxDis = ((FP*)((nint)(&argv.dis)))->AsFloat();
			self.bSetAnchorLineMaxDis = (byte)(1) != 0;
			((AnchorLineComponent)(self)).ApplyAnchorLineMaxDis();
		}

		public static void ApplyAnchorLineMaxDis(this AnchorLineComponent self)
		{
			AnchorLineGenerator anchorLineGenerator = default;
			GameObjectComponent gameObjectComponent = default;
						goto __obf_state_349_default;
			__obf_state_349_2:
				self.bSetAnchorLineMaxDis = (byte)(0) != 0;
				anchorLineGenerator = ((GameObject)(((GameObjectComponent)(gameObjectComponent)).GameObject)).GetComponentInChildren<AnchorLineGenerator>((((byte)(1))) != 0);
				if ((UnityEngine.Object)(anchorLineGenerator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_349_1;
				}
				return;
			__obf_state_349_4:
				if (!(UnityEngine.Object)(((GameObjectComponent)(gameObjectComponent)).GameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_349_2;
				}
				return;
			__obf_state_349_1:
				anchorLineGenerator.maxDistance = self.AnchorLineMaxDis;
				return;
			__obf_state_349_3:
				gameObjectComponent = ((Entity)(((Entity)(self)).GetParent<UnitView>())).GetComponent<GameObjectComponent>();
				if (gameObjectComponent != null)
				{
					goto __obf_state_349_4;
				}
				return;
			__obf_state_349_default:
				if (!self.bSetAnchorLineMaxDis)
				{
					return;
				}
				goto __obf_state_349_3;


		}
	}
}
