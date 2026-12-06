using System.Text;

public class WeaponModel
{
	public int WeaponCombo;

	public int WeaponComboMax;

	public bool canTriggerMaxHit;

	public WeaponShootWay WeaponShootWay = WeaponShootWay.Undefined;

	public static string Serialize(WeaponModel model)
	{
		if (model == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(model.WeaponCombo + ",");
		stringBuilder.Append(model.WeaponComboMax + ",");
		stringBuilder.Append(model.canTriggerMaxHit + ",");
		stringBuilder.Append((int)model.WeaponShootWay + ",");
		return stringBuilder.ToString();
	}

	public static WeaponModel Deserialize(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return null;
		}
		WeaponModel weaponModel = new WeaponModel();
		string[] array = s.Split(',');
		int num = 0;
		weaponModel.WeaponCombo = int.Parse(array[num++]);
		weaponModel.WeaponComboMax = int.Parse(array[num++]);
		weaponModel.canTriggerMaxHit = bool.Parse(array[num++]);
		weaponModel.WeaponShootWay = (WeaponShootWay)int.Parse(array[num++]);
		return weaponModel;
	}
}
