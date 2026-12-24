namespace VGame.FunctionView
{
	[FriendOf(typeof(CharacterMaterialComponent))]
	public static class CharacterMaterialComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_CharacterMaterialComponent_AwakeSystem : AwakeSystem<CharacterMaterialComponent>
		{
			protected override void Awake(CharacterMaterialComponent self)
			{
				CharacterMaterialComponentSystem.Awake((CharacterMaterialComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_CharacterMaterialComponent_DestroySystem : DestroySystem<CharacterMaterialComponent>
		{
			protected override void Destroy(CharacterMaterialComponent self)
			{
				CharacterMaterialComponentSystem.Destroy((CharacterMaterialComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this CharacterMaterialComponent self)
		{
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).GetParent<UnitView>())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_AfterGameObjectCreate>)(new Action<Evt_AfterGameObjectCreate>(self.OnAfterGameObjectCreate)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		[EntitySystem]
		private static void Destroy(this CharacterMaterialComponent self)
		{
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).GetParent<UnitView>())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_AfterGameObjectCreate>)(new Action<Evt_AfterGameObjectCreate>(self.OnAfterGameObjectCreate)));
		}

		private static void OnAfterGameObjectCreate(this CharacterMaterialComponent self, Evt_AfterGameObjectCreate evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.b2PColor)
					{
						break;
					}
					return;
				case 0:
					((CharacterMaterialComponent)(self)).ApplyCharacterColor();
					return;
				}
				num = 0;
			}
		}

		public static void SetCharMaterial(this CharacterMaterialComponent self, bool b2P)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					self.b2PColor = b2P;
					((CharacterMaterialComponent)(self)).ApplyCharacterColor();
					return;
				}
				if (self.b2PColor != b2P)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static void ApplyCharacterColor(this CharacterMaterialComponent self)
		{
			int num = 0;
			CharMateialTransfer charMateialTransfer = default;
			GameObjectComponent gameObjectComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					charMateialTransfer = CharMateialTransfer.GetMatTransferComponent((GameObject)(((GameObjectComponent)(gameObjectComponent)).GameObject));
					num = ((!(UnityEngine.Object)(charMateialTransfer) != (UnityEngine.Object)(null)) ? 1 : 4);
					continue;
				case 3:
					if (!(UnityEngine.Object)(((GameObjectComponent)(gameObjectComponent)).GameObject) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					((CharMateialTransfer)(charMateialTransfer)).ChangeCharMaterial(((self.b2PColor ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 1:
					Log.Error((string)(ZString.Format((string)("{0} matTransfer == null"), (string)(((UnityEngine.Object)(((GameObjectComponent)(gameObjectComponent)).GameObject)).name))));
					return;
				}
				gameObjectComponent = ((Entity)(((Entity)(self)).GetParent<UnitView>())).GetComponent<GameObjectComponent>();
				if (gameObjectComponent != null)
				{
					num = 3;
					continue;
				}
				return;
			}
		}
	}
}
