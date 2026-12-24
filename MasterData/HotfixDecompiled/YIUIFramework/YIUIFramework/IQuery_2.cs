namespace YIUIFramework
{
	public interface IQuery<Reulst, Param>
	{
		Reulst OnQuery(Param param);
	}
}
