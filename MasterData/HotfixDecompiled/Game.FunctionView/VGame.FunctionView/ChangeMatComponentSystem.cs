namespace VGame.FunctionView
{
	[FriendOf(typeof(ChangeMatComponent))]
	public static class ChangeMatComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_ChangeMatComponent_AwakeSystem : AwakeSystem<ChangeMatComponent>
		{
			protected override void Awake(ChangeMatComponent self)
			{
				ChangeMatComponentSystem.Awake((ChangeMatComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this ChangeMatComponent self)
		{
			((ChangeMatComponent)(self)).CharacterCountDic.Clear();
		}

		public static bool CheckChangeMat(this ChangeMatComponent self, int logicId, int configId, bool isEnemy)
		{
			int num = ((logicId == 0) ? 3 : 0);
			HashSet<int> value = default;
						goto __obf_state_96_1;
			__obf_state_96_0:
				if (!((ChangeMatComponent)(self)).CharacterCountDic.TryGetValue(configId, out value))
				{
					goto __obf_state_96_2;
				}
				goto IL_007a;
			__obf_state_96_default:
				return (byte)(0) != 0;
			__obf_state_96_2:
				value = new HashSet<int>();
				((ChangeMatComponent)(self)).CharacterCountDic[configId] = value;
				goto IL_007a;
			__obf_state_96_1:
				{
					((HashSet<int>)(value)).Add((logicId));
					return (byte)ExprUtility.And(((((HashSet<int>)(value)).Count > (1)) ? 1 : 0), (isEnemy ? 1 : 0)) != 0;
				}
			IL_007a:
				goto __obf_state_96_1;


		}
	}
}
