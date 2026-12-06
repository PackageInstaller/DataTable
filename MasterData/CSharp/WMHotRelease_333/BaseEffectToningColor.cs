using UnityEngine;

public class BaseEffectToningColor : HotBehaviour
{
	public Color day = Color.white;

	public Color night = Color.white;

	public float dayScale;

	public float nightScale;

	public Color GetToningColor()
	{
		if (BattleEditScene.inst != null)
		{
			return Color.white;
		}
		MapCtrl inst = MapCtrl.inst;
		if (inst == null)
		{
			return Color.magenta;
		}
		Color color = day * Mathf.Pow(2f, dayScale);
		color.a = day.a;
		Color color2 = night * Mathf.Pow(2f, nightScale);
		color2.a = night.a;
		return (inst.mapData.battleTime != BattleTime.Daytime) ? color2 : color;
	}

	protected Color GetTestColor()
	{
		return night;
	}
}
