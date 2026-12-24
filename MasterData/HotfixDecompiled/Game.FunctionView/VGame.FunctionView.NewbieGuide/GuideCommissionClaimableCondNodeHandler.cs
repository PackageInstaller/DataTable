namespace VGame.FunctionView.NewbieGuide
{
	public class GuideCommissionClaimableCondNodeHandler : AGuideBoolCondNodeHandler<GuideCommissionClaimableCondNode>
	{
		protected override bool Evaluate(GuideCommissionClaimableCondNode node)
		{
			int num = 10;
			ScenarioComponent scenarioComponent2 = default;
			Scene scene2 = default;
			ScenarioCommissionData scenarioCommissionData = default;
			object obj2 = default;
			int num2 = default;
			while (true)
			{
				object obj;
				int num3;
				switch (num)
				{
				case 6:
					obj = scenarioComponent2.CommissionData;
					goto IL_012b;
				case 5:
				{
					ScenarioComponent scenarioComponent = ((Entity)(scene2)).ScenarioComp();
					if (scenarioComponent == null)
					{
						scenarioComponent2 = scenarioComponent;
						num = 4;
					}
					else
					{
						scenarioComponent2 = scenarioComponent;
						num = 6;
					}
					break;
				}
				case 9:
					return (byte)(0) != 0;
				case 8:
					obj = null;
					goto IL_012b;
				case 7:
					num = ((((ScenarioCommissionData)(scenarioCommissionData)).ClaimableScriptIds != null) ? 1 : 2);
					break;
				case 2:
					num3 = 0;
					goto IL_0138;
				default:
				{
					Scene scene = ((Node)(node)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 8;
					}
					else
					{
						scene2 = scene;
						num = 5;
					}
					break;
				}
				case 0:
					scenarioCommissionData = (ScenarioCommissionData)obj2;
					num = ((scenarioCommissionData == null) ? 9 : 7);
					break;
				case 4:
					obj = null;
					goto IL_012b;
				case 1:
					num3 = ((((ScenarioCommissionData)(scenarioCommissionData)).ClaimableScriptIds.Count > 0) ? 1 : 0);
					goto IL_0138;
				case 3:
					{
						return num2 == (node.RequireClaimable ? 1 : 0);
					}
					IL_012b:
					obj2 = obj;
					num = 0;
					break;
					IL_0138:
					num2 = num3;
					num = 3;
					break;
				}
			}
		}
	}
}
