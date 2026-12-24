namespace VGame.FunctionView
{
	[FriendOf(typeof(EffectComponent))]
	public static class EffectComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_EffectComponent_AwakeSystem : AwakeSystem<EffectComponent>
		{
			protected override void Awake(EffectComponent self)
			{
				EffectComponentSystem.Awake((EffectComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this EffectComponent self)
		{
			string text = default;
			CBaseCharacter cBaseCharacter = default;
						goto __obf_state_353_default;
			__obf_state_353_default:
				text = string.Empty;
				cBaseCharacter = ((UnitView)(((Entity)(self)).GetParent<UnitView>())).GetConfig<CBaseCharacter>();
				if (cBaseCharacter != null)
				{
					goto __obf_state_353_1;
				}
				goto IL_0022;
			__obf_state_353_1:
				text = ((CBaseCharacter)(cBaseCharacter)).Effect;
				goto IL_0022;
			__obf_state_353_4:
				{
					string text2 = PathUtil.GetEffectJSONPath((string)(text));
					TraceRt.ViewEnter((129437171));
					EffectInfo effectInfo = GameCfgDataCache.Load<EffectInfo>((string)(text2));
					TraceRt.ViewExit();
					((EffectComponent)(self)).EffectInfo = (EffectInfo)(effectInfo);
					goto IL_0032;
				}
			__obf_state_353_3:
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_353_4;
				}
				goto IL_0032;
			__obf_state_353_0:
				{
					GameObjectExt.GetOrAddComponent<CharacterEffect>((GameObject)(((GameObjectComponent)(((Entity)(((Entity)(self)).Parent)).GetComponent<GameObjectComponent>())).GameObject)).effectInfo = ((EffectComponent)(self)).EffectInfo;
					return;
				}
			IL_0022:
				goto __obf_state_353_3;
			IL_0032:
				goto __obf_state_353_0;


		}
	}
}
