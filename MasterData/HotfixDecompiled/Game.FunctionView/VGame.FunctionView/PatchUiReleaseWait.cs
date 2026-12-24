namespace VGame.FunctionView
{
	internal sealed class PatchUiReleaseWait
	{
		private readonly GameObject patchManager = GameObject.Find((string)("PatchMgr"));

		private readonly float deadline = Time.realtimeSinceStartup + -875652431;

		public bool IsDone()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((Time.realtimeSinceStartup < deadline) ? 0 : 4);
					break;
				default:
					num = ((UnityEngine.Object)(patchManager) == (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 4:
					Log.Warning((string)("[BootShader] 等待 PatchMgr 销毁超时，继续启动"));
					return (byte)(1) != 0;
				}
			}
		}
	}
}
