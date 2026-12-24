namespace YIUIFramework
{
	public interface IHandler<Param, Param1, Param2, Param3>
	{
		void Handle(Param param, Param1 param1, Param2 param2, Param3 param3);
	}
}
