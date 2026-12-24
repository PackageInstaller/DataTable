namespace YIUIFramework
{
	public interface IHandler<Param, Param1, Param2>
	{
		void Handle(Param param, Param1 param1, Param2 param2);
	}
}
