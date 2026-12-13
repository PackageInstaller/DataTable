using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.OperatorLog;

public class HeroStatusDetail
{
	public class Soul
	{
		public int? id;

		public int level;

		public Soul(int? _1, int _1)
		{
			id = _1;
			level = _1;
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
