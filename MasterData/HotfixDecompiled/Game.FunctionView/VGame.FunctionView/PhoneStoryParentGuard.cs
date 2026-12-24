namespace VGame.FunctionView
{
	internal static class PhoneStoryParentGuard
	{
		public static bool IsParentRunning(Cutscene cutscene, out string reason)
		{
			int num = 12;
			Story story = default;
			Graph sourceGraph = default;
			CutsceneNodeBase cutsceneNodeBase = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					reason = "父剧情图已停止(等待结束上报)";
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					reason = "Cutscene 为空";
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					if (((Story)(story)).IsDisposing)
					{
						goto IL_0073;
					}
					num = 13;
					break;
				case 4:
					sourceGraph = cutscene.sourceGraph;
					if (sourceGraph == null)
					{
						obj = null;
						goto IL_01cf;
					}
					num = 11;
					break;
				case 7:
					reason = "所属节点已被跳过或已结束";
					return (byte)(0) != 0;
				case 3:
					cutsceneNodeBase = cutscene.fromNode as CutsceneNodeBase;
					if (cutsceneNodeBase != null)
					{
						num = 9;
						break;
					}
					goto IL_00bd;
				case 5:
					reason = "父剧情已销毁或正在销毁";
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null) ? 0 : 4);
					break;
				case 11:
					obj = ((Graph)(sourceGraph)).Agent<Story>();
					goto IL_01cf;
				case 8:
					story = (Story)obj2;
					if (story != null)
					{
						num = 10;
						break;
					}
					goto IL_0073;
				case 10:
					if (!((Entity)(story)).IsDisposed)
					{
						num = 1;
						break;
					}
					goto IL_0073;
				case 13:
					num = (((Graph)(sourceGraph)).isRunning ? 3 : 2);
					break;
				case 9:
					if (((CutsceneNodeBase)(cutsceneNodeBase)).callOutput)
					{
						num = 7;
						break;
					}
					goto IL_00bd;
				case 6:
					{
						reason = null;
						return (byte)(1) != 0;
					}
					IL_00bd:
					num = 6;
					break;
					IL_01cf:
					obj2 = obj;
					num = 8;
					break;
					IL_0073:
					num = 5;
					break;
				}
			}
		}
	}
}
