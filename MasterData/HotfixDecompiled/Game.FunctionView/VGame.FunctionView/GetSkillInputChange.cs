namespace VGame.FunctionView
{
	[Invoke(0)]
	[FriendOf(typeof(InputComponent))]
	public class GetSkillInputChange : AInvokeHandler<GetSkillInputChangeArg, skillKeyInputConf>
	{
		public override skillKeyInputConf Handle(GetSkillInputChangeArg a)
		{
			int num = 4;
			Scene scene = default;
			InputComponent inputComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					return default;
				case 2:
					obj = ((Entity)(scene)).GetComponent<InputComponent>();
					goto IL_007f;
				case 0:
					inputComponent = (InputComponent)obj2;
					num = ((inputComponent == null) ? 1 : 5);
					continue;
				case 3:
					obj = null;
					goto IL_007f;
				case 5:
					{
						return inputComponent.skillInputConf.change;
					}
					IL_007f:
					obj2 = obj;
					num = 0;
					continue;
				}
				Scene clientScene = a.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 3;
				}
				else
				{
					scene = clientScene;
					num = 2;
				}
			}
		}
	}
}
