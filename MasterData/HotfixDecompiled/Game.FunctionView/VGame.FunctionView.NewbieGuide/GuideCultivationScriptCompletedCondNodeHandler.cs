namespace VGame.FunctionView.NewbieGuide
{
	public class GuideCultivationScriptCompletedCondNodeHandler : AGuideBoolCondNodeHandler<GuideCultivationScriptCompletedCondNode>
	{
		protected override bool Evaluate(GuideCultivationScriptCompletedCondNode node)
		{
			int num = 4;
			Scene scene = default;
			CultivationComponent cultivationComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
				{
					Scene scene2 = ((Node)(node)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 1;
					}
					else
					{
						scene = scene2;
						num = 0;
					}
					break;
				}
				default:
					num = ((node.ScriptId <= ExprUtility.Multiply((-1691519837), (0))) ? 7 : 5);
					break;
				case 7:
					return (byte)(0) != 0;
				case 6:
					cultivationComponent = (CultivationComponent)obj2;
					num = ((cultivationComponent == null) ? 2 : 3);
					break;
				case 3:
					return ((CultivationComponent)(cultivationComponent)).GetCultivationScriptCompleteCount((node.ScriptId)) > 0;
				case 0:
					obj = ((Entity)(scene)).CultivationComp();
					goto IL_00ec;
				case 1:
					obj = null;
					goto IL_00ec;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_00ec:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}
	}
}
