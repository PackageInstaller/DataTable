using System.Collections.Generic;

public class UserController : SingleTon<UserController>
{
	public int point;

	public Dictionary<uint, bool> weaponStateDict;

	public Dictionary<uint, bool> aiModuleStateDict;

	public Dictionary<int, LLNAPKCLPEE> weaponDict;

	public Dictionary<int, NAGBCHHGJNC> aiDict;

	public void ILGHAOCNFEC(int OGFICFLOGKJ, List<uint> OCLNPOJCBIG)
	{
		point = OGFICFLOGKJ;
		aiModuleStateDict = new Dictionary<uint, bool>();
		foreach (int key in aiDict.Keys)
		{
			if (OCLNPOJCBIG.Contains((uint)aiDict.get_Item(key).IHCHOJFOAAJ))
			{
				aiModuleStateDict.Add((uint)aiDict.get_Item(key).IHCHOJFOAAJ, value: true);
			}
			else
			{
				aiModuleStateDict.Add((uint)aiDict.get_Item(key).IHCHOJFOAAJ, value: false);
			}
		}
	}

	public void EGBJFJGCLAB(int OGFICFLOGKJ, List<uint> MEDKOIDPIIE)
	{
		point = OGFICFLOGKJ;
		weaponStateDict = new Dictionary<uint, bool>();
		foreach (int key in weaponDict.Keys)
		{
			if (MEDKOIDPIIE.Contains((uint)weaponDict.get_Item(key).IHCHOJFOAAJ))
			{
				weaponStateDict.Add((uint)weaponDict.get_Item(key).IHCHOJFOAAJ, value: true);
			}
			else
			{
				weaponStateDict.Add((uint)weaponDict.get_Item(key).IHCHOJFOAAJ, value: false);
			}
		}
	}

	public void ENKKLPCFGGI()
	{
		point = 100;
		weaponStateDict = new Dictionary<uint, bool>();
		aiModuleStateDict = new Dictionary<uint, bool>();
		foreach (int key in weaponDict.Keys)
		{
			weaponStateDict.Add((uint)weaponDict.get_Item(key).IHCHOJFOAAJ, value: true);
		}
		foreach (int key2 in aiDict.Keys)
		{
			aiModuleStateDict.Add((uint)aiDict.get_Item(key2).IHCHOJFOAAJ, value: true);
		}
	}

	public bool HNDIIMBJING(int PAPJDGEPNMB, int JFDBEBMJNEE)
	{
		if (PAPJDGEPNMB != 1)
		{
			_ = 2;
		}
		return false;
	}

	public void LPGHBBNLIFA()
	{
	}

	public void MPCNKJNKGOL(int OGFICFLOGKJ, List<uint> MEDKOIDPIIE, List<uint> OCLNPOJCBIG)
	{
		point = OGFICFLOGKJ;
		weaponStateDict = new Dictionary<uint, bool>();
		aiModuleStateDict = new Dictionary<uint, bool>();
		foreach (int key in weaponDict.Keys)
		{
			if (MEDKOIDPIIE.Contains((uint)weaponDict.get_Item(key).IHCHOJFOAAJ))
			{
				weaponStateDict.Add((uint)weaponDict.get_Item(key).IHCHOJFOAAJ, value: true);
			}
			else
			{
				weaponStateDict.Add((uint)weaponDict.get_Item(key).IHCHOJFOAAJ, value: false);
			}
		}
		foreach (int key2 in aiDict.Keys)
		{
			if (OCLNPOJCBIG.Contains((uint)aiDict.get_Item(key2).IHCHOJFOAAJ))
			{
				aiModuleStateDict.Add((uint)aiDict.get_Item(key2).IHCHOJFOAAJ, value: true);
			}
			else
			{
				aiModuleStateDict.Add((uint)aiDict.get_Item(key2).IHCHOJFOAAJ, value: false);
			}
		}
		_ = 0;
	}

	private void Start()
	{
		point = 0;
		weaponStateDict = new Dictionary<uint, bool>();
		aiModuleStateDict = new Dictionary<uint, bool>();
	}
}
