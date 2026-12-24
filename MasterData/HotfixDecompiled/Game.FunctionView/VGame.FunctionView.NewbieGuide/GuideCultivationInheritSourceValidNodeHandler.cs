namespace VGame.FunctionView.NewbieGuide
{
	public class GuideCultivationInheritSourceValidNodeHandler : AGuideBoolCondNodeHandler<GuideCultivationInheritSourceValidNode>
	{
		protected override bool Evaluate(GuideCultivationInheritSourceValidNode node)
		{
			int num = 15;
			object obj4 = default;
			int num5 = default;
			Scene scene2 = default;
			CultivationInheritSourceData cultivationInheritSourceData = default;
			CultivationComponent cultivationComponent = default;
			object obj8 = default;
			int num8 = default;
			object obj6 = default;
			int num7 = default;
			object obj7 = default;
			bool flag = default;
			int num4 = default;
			object obj2 = default;
			object obj = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				object obj9;
				int num9;
				object obj10;
				object obj3;
				int num10;
				object obj11;
				int num11;
				int num12;
				switch (num)
				{
				case 5:
					obj9 = obj4;
					num9 = num5;
					obj10 = null;
					goto IL_01dc;
				case 14:
					obj3 = null;
					goto IL_01a4;
				default:
				{
					Scene scene = ((Node)(node)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 14;
					}
					else
					{
						scene2 = scene;
						num = 8;
					}
					break;
				}
				case 0:
					cultivationInheritSourceData = ((CultivationComponent)(cultivationComponent)).GetCultivationInheritSource();
					if (cultivationInheritSourceData != null)
					{
						num = 10;
						break;
					}
					goto IL_00ed;
				case 6:
					num10 = 0;
					goto IL_01b1;
				case 11:
					obj11 = obj8;
					num11 = num8;
					num12 = 0;
					goto IL_020b;
				case 3:
					obj9 = obj4;
					num9 = num5;
					obj10 = cultivationInheritSourceData.ChessList;
					goto IL_01dc;
				case 1:
					obj11 = obj8;
					num11 = num8;
					num12 = cultivationInheritSourceData.ChessList.Count;
					goto IL_020b;
				case 2:
					num10 = ((cultivationInheritSourceData.ChessList.Count > 0) ? 1 : 0);
					goto IL_01b1;
				case 10:
					if (cultivationInheritSourceData.ChessList != null)
					{
						num = 2;
						break;
					}
					goto IL_00ed;
				case 7:
				{
					object obj5 = obj6;
					int num6 = num7;
					if (obj7 == null)
					{
						num8 = num6;
						obj8 = obj5;
						num = 11;
					}
					else
					{
						num8 = num6;
						obj8 = obj5;
						num = 1;
					}
					break;
				}
				case 8:
					obj3 = ((Entity)(scene2)).CultivationComp();
					goto IL_01a4;
				case 12:
					Log.Error((string)("[新手引导] GuideCultivationInheritSourceValidNodeHandler: CultivationComponent 不存在"));
					return (byte)(0) != 0;
				case 9:
				{
					flag = (byte)num4 != 0;
					bool flag2 = flag;
					if (cultivationInheritSourceData == null)
					{
						num5 = (flag2 ? 1 : 0);
						obj4 = "[新手引导] 继承数据有效判断节点：isValid:{0} chessCount:{1}";
						num = 5;
					}
					else
					{
						num5 = (flag2 ? 1 : 0);
						obj4 = "[新手引导] 继承数据有效判断节点：isValid:{0} chessCount:{1}";
						num = 3;
					}
					break;
				}
				case 13:
					cultivationComponent = (CultivationComponent)obj2;
					num = ((cultivationComponent != null) ? 0 : 12);
					break;
				case 4:
					{
						Log.Info((string)(ZString.Format((string)(obj), (((byte)num2)) != 0, (num3))));
						return flag;
					}
					IL_01a4:
					obj2 = obj3;
					num = 13;
					break;
					IL_00ed:
					num = 6;
					break;
					IL_01dc:
					obj7 = obj10;
					num7 = num9;
					obj6 = obj9;
					num = 7;
					break;
					IL_020b:
					num3 = num12;
					num2 = num11;
					obj = obj11;
					num = 4;
					break;
					IL_01b1:
					num4 = num10;
					num = 9;
					break;
				}
			}
		}
	}
}
