using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.OperatorLog;

public class HeroStatusDetail
{
	public class Soul
	{
		public int? id;

		public int level;

		public Soul(int? p1, int p2)
		{
			id = p1;
			level = p2;
		}
	}

	public class Part
	{
		public int partid;

		public int partlevel;

		public int typeid;
	}

	public int heroid;

	public int herolevel;

	public int heropower;

	public int armorlevel;

	public int achievement;

	public List<Dictionary<string, Soul>> soul;

	public List<Part> parts;
}
