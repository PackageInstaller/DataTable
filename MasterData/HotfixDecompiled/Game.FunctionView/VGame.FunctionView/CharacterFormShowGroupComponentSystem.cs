namespace VGame.FunctionView
{
	[FriendOf(typeof(CharacterFormShowGroupComponent))]
	public static class CharacterFormShowGroupComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_CharacterFormShowGroupComponent_AwakeSystem : AwakeSystem<CharacterFormShowGroupComponent>
		{
			protected override void Awake(CharacterFormShowGroupComponent self)
			{
				CharacterFormShowGroupComponentSystem.Awake((CharacterFormShowGroupComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_CharacterFormShowGroupComponent_DestroySystem : DestroySystem<CharacterFormShowGroupComponent>
		{
			protected override void Destroy(CharacterFormShowGroupComponent self)
			{
				CharacterFormShowGroupComponentSystem.Destroy((CharacterFormShowGroupComponent)(self));
			}
		}

		[EntitySystem]
		private unsafe static void Awake(this CharacterFormShowGroupComponent self)
		{
			BattleWorldSnapshot battleWorldSnapshot = default;
			UnitView unitView = default;
			int num2 = default;
						goto __obf_state_352_default;
			__obf_state_352_0:
				if (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((((UnitView)(unitView)).LogicId), out *(int*)((UIntPtr)(&num2))))
				{
					goto __obf_state_352_2;
				}
				goto IL_00c9;
			__obf_state_352_2:
				((CharacterFormShowGroupComponent)(self)).FormState = (result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2)).FormState);
				goto IL_00c9;
			__obf_state_352_default:
				unitView = ((Entity)(self)).GetParent<UnitView>();
				((CharacterFormShowGroupComponent)(self)).ShowGroup = (CharacterFormShowGroup)(((GameObject)(((GameObjectComponent)(((Entity)(unitView)).GetComponent<GameObjectComponent>())).GameObject)).GetComponent<CharacterFormShowGroup>());
				battleWorldSnapshot = BattleWorldView.Current((BattleExecutionContext)(BattleAPI.ExecutionContext((Scene)(((Entity)(unitView)).DomainScene()))));
				if (battleWorldSnapshot != null)
				{
					goto __obf_state_352_0;
				}
				goto IL_00c9;
			__obf_state_352_3:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(unitView)).GetComponent<EventDispatcherComponent>();
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_AfterGameObjectCreate>)(new Action<Evt_AfterGameObjectCreate>(self.OnAfterGameObjectCreate)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CharFormStateChange>)(new Action<Evt_CharFormStateChange>(self.OnCharFormStateChange)), (((byte)(0))) != 0);
					return;
				}
			IL_00c9:
				goto __obf_state_352_3;


		}

		[EntitySystem]
		private static void Destroy(this CharacterFormShowGroupComponent self)
		{
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(self)).GetParent<UnitView>())).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_AfterGameObjectCreate>)(new Action<Evt_AfterGameObjectCreate>(self.OnAfterGameObjectCreate)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CharFormStateChange>)(new Action<Evt_CharFormStateChange>(self.OnCharFormStateChange)));
			((CharacterFormShowGroupComponent)(self)).ShowGroup = (CharacterFormShowGroup)(null);
		}

		private static void OnAfterGameObjectCreate(this CharacterFormShowGroupComponent self, Evt_AfterGameObjectCreate evt)
		{
			((CharacterFormShowGroupComponent)(self)).Apply();
		}

		private static void OnCharFormStateChange(this CharacterFormShowGroupComponent self, Evt_CharFormStateChange evt)
		{
			((CharacterFormShowGroupComponent)(self)).FormState = (evt.FormState);
			((CharacterFormShowGroupComponent)(self)).Apply();
		}

		public static void Apply(this CharacterFormShowGroupComponent self)
		{
			int num = 0;
			CharacterFormShowGroup characterFormShowGroup = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((CharacterFormShowGroup)(characterFormShowGroup)).Apply((((CharacterFormShowGroupComponent)(self)).FormState));
					return;
				}
				CharacterFormShowGroup characterFormShowGroup2 = ((CharacterFormShowGroupComponent)(self)).ShowGroup;
				if ((object)characterFormShowGroup2 == null)
				{
					characterFormShowGroup = characterFormShowGroup2;
					num = 1;
				}
				else
				{
					characterFormShowGroup = characterFormShowGroup2;
					num = 2;
				}
			}
		}
	}
}
