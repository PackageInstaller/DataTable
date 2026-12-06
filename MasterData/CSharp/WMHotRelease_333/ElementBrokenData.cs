public class ElementBrokenData
{
	public int minHp;

	public int maxHp;

	public string modelPath;

	public string headPath;

	public ElementBrokenData(int minHp, int maxHp, string modelPath, string headName)
	{
		this.minHp = minHp;
		this.maxHp = maxHp;
		this.modelPath = modelPath;
		headPath = headName;
	}

	public ElementBrokenData()
	{
	}

	public bool CheckHp(int hp)
	{
		return hp <= maxHp && hp >= minHp;
	}

	public string Serialize()
	{
		return minHp + "," + maxHp + "," + modelPath + "," + headPath;
	}

	public void Deserialize(string info)
	{
		string[] array = info.Split(',');
		minHp = int.Parse(array[0]);
		maxHp = int.Parse(array[1]);
		modelPath = array[2];
		headPath = ((array.Length <= 3) ? null : array[3]);
	}
}
