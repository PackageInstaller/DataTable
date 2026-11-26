namespace Lens.Gameplay.Modules.BigWorld;

public class WeaponPositionParsedData
{
	public MyDictionary<int, MyDictionary<string, int>> dic = new MyDictionary<int, MyDictionary<string, int>>();

	public MyDictionary<string, int> GetState(int id)
	{
		if (dic == null)
		{
			return null;
		}
		MyDictionary<string, int> value = null;
		dic.TryGetValue(id, ref value);
		return value;
	}
}
