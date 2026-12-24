namespace VGame.Battle.Function
{
	public class SwordPlayStateActionHandler : AFSMActionTaskHandler<SwordPlayStateAction>
	{
		protected override void OnExecute(SwordPlayStateAction task)
		{
			Log.Error((string)("已废弃，统一使用ParryStateAction"));
		}

		protected override void OnStop(SwordPlayStateAction task, bool interrupted)
		{
			((AFSMActionTaskHandler<SwordPlayStateAction>)(this)).OnStop((SwordPlayStateAction)(task), ((interrupted ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
