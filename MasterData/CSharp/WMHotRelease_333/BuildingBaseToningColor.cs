using System.Collections;
using UnityEngine;

public class BuildingBaseToningColor : HotBehaviour
{
	public Color evening = Color.white;

	public Color morning = Color.white;

	public Color noon = Color.white;

	public Color night = Color.white;

	public float eveningScale;

	public float morningScale;

	public float noonScale;

	public float nightScale;

	private SceneTimeType _curTimeType;

	protected Color GetToningColor()
	{
		Color color;
		float p;
		switch (_curTimeType)
		{
		case SceneTimeType.evening:
			color = evening;
			p = eveningScale;
			break;
		case SceneTimeType.morning:
			color = morning;
			p = morningScale;
			break;
		case SceneTimeType.noon:
			color = noon;
			p = noonScale;
			break;
		case SceneTimeType.night:
			color = night;
			p = nightScale;
			break;
		default:
			color = morning;
			p = 0f;
			break;
		}
		Color result = color * Mathf.Pow(2f, p);
		result.a = color.a;
		return result;
	}

	public override void Update()
	{
		StartCoroutine(CheckTimeChange());
	}

	private IEnumerator CheckTimeChange()
	{
		yield return new WaitForSeconds(1f);
		SceneTimeType timeType = ConstructScenceCtrl.inst.timeType;
		if (timeType != _curTimeType)
		{
			_curTimeType = timeType;
			ChangeColor();
		}
	}

	protected virtual void ChangeColor()
	{
	}
}
