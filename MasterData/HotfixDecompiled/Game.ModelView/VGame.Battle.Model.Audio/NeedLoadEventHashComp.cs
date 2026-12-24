namespace VGame.Battle.Model.Audio
{
	public class NeedLoadEventHashComp : IEqualityComparer<string>
	{
		public bool Equals(string x, string y)
		{
			return x.Equals(y, (StringComparison)ExprUtility.Add((2018297415), (-2018297411)));
		}

		public int GetHashCode(string obj)
		{
			return obj.GetHashCode();
		}
	}
}
