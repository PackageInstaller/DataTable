namespace VGame.FunctionView
{
	public static class DisplayCameraJumpRouter
	{
		public static int PendingTargetSlotIndex = -1;

		public static bool HasJumpTarget(DisplayVirtualCameraNode fromNode, int targetSlotIndex)
		{
			object obj;
			if (fromNode == null)
			{
				obj = null;
				goto IL_0184;
			}
			int num = 4;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			DisplayVirtualCameraNode displayVirtualCameraNode = default;
			List<Node> list = default;
			Graph graph = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 += 1;
					goto IL_0076;
				case 2:
					displayVirtualCameraNode = list[num2] as DisplayVirtualCameraNode;
					if (displayVirtualCameraNode != null)
					{
						num = 1;
						continue;
					}
					goto IL_0133;
				case 0:
					list = ((Graph)(graph)).allNodes;
					num2 = 0;
					goto IL_0076;
				case 10:
					num = ((num2 >= list.Count) ? 11 : 2);
					continue;
				case 6:
					if (displayVirtualCameraNode.slotIndices != null)
					{
						num = 9;
						continue;
					}
					goto IL_0133;
				case 1:
					if (displayVirtualCameraNode.allowJump)
					{
						num = 6;
						continue;
					}
					goto IL_0133;
				case 9:
					if (displayVirtualCameraNode.slotIndices.Contains(targetSlotIndex))
					{
						num = 3;
						continue;
					}
					goto IL_0133;
				case 8:
					graph = (Graph)obj2;
					num = ((graph != null) ? 0 : 7);
					continue;
				case 7:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 11:
					{
						return (byte)(0) != 0;
					}
					IL_0133:
					num = 5;
					continue;
					IL_0076:
					num = 10;
					continue;
				}
				break;
			}
			obj = ((Node)(fromNode)).graph;
			goto IL_0184;
			IL_0184:
			obj2 = obj;
			num = 8;
			goto IL_000c;
		}
	}
}
