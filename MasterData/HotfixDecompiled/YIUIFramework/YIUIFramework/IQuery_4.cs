namespace YIUIFramework
{
	public interface IQuery<Reulst, Param, Param1, Param2>
	{
		Reulst OnQuery(Param param, Param1 param1, Param2 param2);
	}
}
