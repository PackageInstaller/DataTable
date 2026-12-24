namespace VGame.FunctionView
{
	public class BattleAudioManager
	{
		public static void PlaySound(int soundId, HashSet<ulong> sndInsIds = null, ulong instanceId = 0uL, bool noCondition = false, GameObject followEntity = null)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (BattleAPI.IsInSimulate((Scene)(SceneUtil.FirstCurrentScene())))
					{
						return;
					}
					break;
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((soundId), (HashSet<ulong>)(sndInsIds), (instanceId), ((noCondition ? ((byte)1) : ((byte)0))) != 0, (GameObject)(followEntity), (-1));
					return;
				}
				num = 1;
			}
		}

		public static ulong Play(SoundType type, string eventName, ulong instanceId = 0uL, bool noCondition = false, Vector3[] posInfo = null, int fadeOutTime = -1, int fadeOutCurveId = -1, GameObject followEntity = null, string bank = null)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (ulong)ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return ((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)((int)type), (string)(eventName), (instanceId), ((noCondition ? ((byte)1) : ((byte)0))) != 0, (posInfo), (fadeOutTime), (fadeOutCurveId), (GameObject)(followEntity), (string)(bank), (((byte)(1))) != 0);
				}
				num = ((!BattleAPI.IsInSimulate((Scene)(SceneUtil.FirstCurrentScene()))) ? 0 : 1);
			}
		}

		public static void SetState(string state, string value)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (BattleAPI.IsInSimulate((Scene)(SceneUtil.FirstCurrentScene())))
					{
						return;
					}
					break;
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).SetState((string)(state), (string)(value));
					return;
				}
				num = 1;
			}
		}
	}
}
