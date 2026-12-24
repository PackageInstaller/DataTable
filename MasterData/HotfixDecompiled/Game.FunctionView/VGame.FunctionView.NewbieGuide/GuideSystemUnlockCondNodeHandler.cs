namespace VGame.FunctionView.NewbieGuide
{
	public class GuideSystemUnlockCondNodeHandler : AGuideBoolCondNodeHandler<GuideSystemUnlockCondNode>
	{
		protected override bool Evaluate(GuideSystemUnlockCondNode node)
		{
			int num = 4;
			Scene scene = default;
			FunctionUnlockComponent functionUnlockComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = null;
					goto IL_0085;
				case 0:
					obj2 = ((Entity)(scene)).FunctionUnlockComp();
					goto IL_0085;
				case 1:
					return (byte)(0) != 0;
				case 3:
					functionUnlockComponent = (FunctionUnlockComponent)obj;
					num = ((functionUnlockComponent != null) ? 5 : 1);
					continue;
				case 5:
					{
						return ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)((int)node.SystemType));
					}
					IL_0085:
					obj = obj2;
					num = 3;
					continue;
				}
				Scene scene2 = ((Node)(node)).ClientScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 2;
				}
				else
				{
					scene = scene2;
					num = 0;
				}
			}
		}
	}
}
