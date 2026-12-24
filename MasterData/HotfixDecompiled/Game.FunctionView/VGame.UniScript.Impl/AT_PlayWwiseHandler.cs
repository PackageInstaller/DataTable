namespace VGame.UniScript.Impl
{
	public class AT_PlayWwiseHandler : ASimpleTaskHandler<AT_PlayWwise>
	{
		protected override void OnExecute(AT_PlayWwise task)
		{
			if (task == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(((AT_PlayWwise)(task)).soundEvent))
					{
						return;
					}
					break;
				case 0:
					BattleAudioManager.Play((SoundType)(0), (string)(((AT_PlayWwise)(task)).soundEvent), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null));
					return;
				}
				num = 0;
			}
		}
	}
}
