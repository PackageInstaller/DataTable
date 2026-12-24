namespace VGame.FunctionView.NewbieGuide
{
	public class GuideDungeonCondNodeHandler : AGuideBoolCondNodeHandler<GuideDungeonCondNode>
	{
		protected override bool Evaluate(GuideDungeonCondNode node)
		{
			int num = 13;
			DungeonComponent dungeonComponent = default;
			Scene scene = default;
			int num2 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 5:
					if (((DungeonComponent)(dungeonComponent)).GetDungeonType() != node.DungeonType)
					{
						num = 11;
						continue;
					}
					goto IL_0105;
				case 7:
					obj = ((Entity)(scene)).DungeonComp();
					goto IL_01bf;
				case 2:
					if (node.DungeonIds != null)
					{
						num = 6;
						continue;
					}
					goto IL_014f;
				case 0:
					if (!node.DungeonIds.Contains(num2))
					{
						num = 1;
						continue;
					}
					goto IL_014f;
				case 1:
					return (byte)(0) != 0;
				case 6:
					if (node.DungeonIds.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					goto IL_014f;
				case 9:
					num2 = ((DungeonComponent)(dungeonComponent)).GetDungeonID();
					num = ((num2 != 0) ? 14 : 3);
					continue;
				case 14:
					if (node.DungeonType != EDungeonType.Unknown)
					{
						num = 5;
						continue;
					}
					goto IL_0105;
				case 11:
					return (byte)(0) != 0;
				case 10:
					dungeonComponent = (DungeonComponent)obj2;
					num = ((dungeonComponent == null) ? 4 : 9);
					continue;
				case 12:
					obj = null;
					goto IL_01bf;
				case 8:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0105:
					num = 2;
					continue;
					IL_014f:
					num = 8;
					continue;
					IL_01bf:
					obj2 = obj;
					num = 10;
					continue;
				}
				Scene scene2 = ((Node)(node)).ClientScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 12;
				}
				else
				{
					scene = scene2;
					num = 7;
				}
			}
		}
	}
}
