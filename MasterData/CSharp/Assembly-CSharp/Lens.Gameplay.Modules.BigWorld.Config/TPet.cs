using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TPet
{
	public int id { get; private set; }

	public LangString name { get; private set; }

	public int mountId { get; private set; }

	public int unitId { get; private set; }

	public Dictionary<int, int> fixedSkillList { get; private set; }

	public Dictionary<int, int> fPropertyskillList { get; private set; }

	public Dictionary<int, int> mountPropertyskillList { get; private set; }

	public Dictionary<int, int> breakSkillList { get; private set; }

	public List<List<string>> skillBytesPath { get; private set; }

	public int propertyId { get; private set; }

	public int collisionType { get; private set; }

	public int petStayType { get; private set; }

	public int stayTime { get; private set; }

	public int behaviorType { get; private set; }

	public List<int> puzzleType { get; private set; }

	public List<List<int>> signatureSkillList { get; private set; }

	public List<List<int>> blinkSkillList { get; private set; }

	public List<List<int>> skillList { get; private set; }

	public List<List<int>> rPropertyskillList { get; private set; }

	public bool IsCatch { get; private set; }

	public int catchHP { get; private set; }

	public int catchModulus { get; private set; }

	public int catchRadianModulus { get; private set; }

	public string petIcon { get; private set; }

	public List<int> element { get; private set; }

	public List<List<int>> kiboSkillList { get; private set; }

	public Dictionary<int, int> bPropertyskillList { get; private set; }

	public Dictionary<int, int> kiboBPropertyskillList { get; private set; }

	public int kiboSetTime { get; private set; }

	public int kiboType { get; private set; }

	public Dictionary<int, float> baseAttribute { get; private set; }

	public Dictionary<int, float> growthAttribute { get; private set; }

	public string cf { get; private set; }

	public int kiboSpeed { get; private set; }

	public int kiboEngageSpeed { get; private set; }

	public int kiboToughness { get; private set; }
}
