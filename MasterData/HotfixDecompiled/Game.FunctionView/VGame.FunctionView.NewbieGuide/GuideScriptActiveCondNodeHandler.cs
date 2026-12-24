namespace VGame.FunctionView.NewbieGuide
{
	public class GuideScriptActiveCondNodeHandler : AGuideBoolCondNodeHandler<GuideScriptActiveCondNode>
	{
		protected override bool Evaluate(GuideScriptActiveCondNode node)
		{
			int num = 3;
			int num2 = default;
			CultivationComponent cultivationComponent = default;
			Scene scene = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 6:
					obj2 = null;
					goto IL_0129;
				case 7:
					if (num2 != node.TargetScriptId)
					{
						num = 2;
						continue;
					}
					goto IL_00f9;
				case 10:
					num2 = ((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)(1))) != 0);
					num = ((num2 != 0) ? 8 : 0);
					continue;
				case 5:
					obj2 = ((Entity)(scene)).CultivationComp();
					goto IL_0129;
				case 0:
					return (byte)(0) != 0;
				case 1:
					cultivationComponent = (CultivationComponent)obj;
					num = ((cultivationComponent == null) ? 9 : 10);
					continue;
				case 9:
					return (byte)(0) != 0;
				case 8:
					if (node.TargetScriptId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00f9;
				case 4:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00f9:
					num = 4;
					continue;
					IL_0129:
					obj = obj2;
					num = 1;
					continue;
				}
				Scene scene2 = ((Node)(node)).ClientScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 6;
				}
				else
				{
					scene = scene2;
					num = 5;
				}
			}
		}
	}
}
