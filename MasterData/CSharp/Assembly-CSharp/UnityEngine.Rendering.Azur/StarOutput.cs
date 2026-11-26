using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class StarOutput : FunctionOutput
{
	[Header("Star")]
	[ColorUsage(true, true)]
	public Color starColor;

	[Range(0f, 1f)]
	public float starDensity;

	[Range(0f, 1f)]
	public float starBlinking;

	public float starBrightness;

	public StarCalibrationData starCalibrationData;

	[Header("SecondStar")]
	[ColorUsage(true, true)]
	public Color secondStarColor;

	[Range(0f, 1f)]
	public float starIntensity;

	[Range(0f, 10f)]
	public float secondVerticalFadeValue;

	[Header("Galaxy")]
	public Galaxy_Output galaxy = new Galaxy_Output();

	private MaterialPropertyBlock props;

	private readonly int _StarColor = Shader.PropertyToID("_StarColor");

	private readonly int _StarDensity = Shader.PropertyToID("_StarDensity");

	private readonly int _StarBrightness = Shader.PropertyToID("_StarBrightness");

	private readonly int _StarBlinking = Shader.PropertyToID("_StarBlinking");

	private readonly int _SecondStarColor = Shader.PropertyToID("_SecondStarColor");

	private readonly int _StarIntensity = Shader.PropertyToID("_StarIntensity");

	private readonly int _SecondVerticalFadeValue = Shader.PropertyToID("_SecondVerticalFadeValue");

	private readonly int _GalaxyStrength = Shader.PropertyToID("_Galaxy_Strength");

	private readonly int _GalaxyStarSize = Shader.PropertyToID("_StarSize");

	private readonly int _GalaxyStarGrayScale = Shader.PropertyToID("_StarGrayScale");

	public override void Mul(float mul)
	{
		starColor *= mul;
		starDensity *= mul;
		starBrightness *= mul;
		starBlinking *= mul;
		secondStarColor *= mul;
		starIntensity *= mul;
		secondVerticalFadeValue *= mul;
		galaxy.strength *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		StarOutput starOutput = output as StarOutput;
		starColor += starOutput.starColor * weight;
		starDensity += starOutput.starDensity * weight;
		starBrightness += starOutput.starBrightness * weight;
		starBlinking += starOutput.starBlinking * weight;
		secondStarColor += starOutput.secondStarColor * weight;
		starIntensity += starOutput.starIntensity * weight;
		secondVerticalFadeValue += starOutput.secondVerticalFadeValue * weight;
		galaxy.strength += starOutput.galaxy.strength * weight;
	}

	public override void Update(GameObject obj, FunctionSetting setting, WeatherTimes time, bool isNull)
	{
		StarSetting starSetting = setting as StarSetting;
		Material skybox = RenderSettings.skybox;
		if (skybox == null)
		{
			return;
		}
		skybox.SetColor(_StarColor, starColor);
		skybox.SetFloat(_StarDensity, starDensity);
		skybox.SetFloat(_StarBrightness, starBrightness);
		skybox.SetFloat(_StarBlinking, starBlinking);
		skybox.SetColor(_SecondStarColor, secondStarColor);
		skybox.SetFloat(_StarIntensity, starIntensity);
		skybox.SetFloat(_SecondVerticalFadeValue, secondVerticalFadeValue);
		if (props == null)
		{
			props = new MaterialPropertyBlock();
		}
		props.SetFloat(_GalaxyStrength, galaxy.strength);
		props.SetColor(_StarColor, starSetting.galaxyStarColor);
		props.SetFloat(_StarDensity, starSetting.galaxyStarDensity);
		props.SetFloat(_StarBrightness, starSetting.galaxyStarBrightness);
		props.SetFloat(_StarBlinking, starSetting.galaxyStarBlinking);
		props.SetFloat(_GalaxyStarSize, starSetting.galaxyStarSize);
		props.SetFloat(_GalaxyStarGrayScale, starSetting.galaxyStarGrayScale);
		if (starSetting.galaxyData == null || starSetting.galaxyData.meshRender == null)
		{
			return;
		}
		starSetting.galaxyData.meshRender.AZSetPropertyBlock("StarOutput", props);
		bool flag = starSetting.galaxyData.additiveMeshRender != null;
		if (flag)
		{
			starSetting.galaxyData.additiveMeshRender.AZSetPropertyBlock("StarOutput", props);
		}
		Quaternion rotation = CalculateRotation(time.internalTimeOfDay, starCalibrationData.showTime, starCalibrationData.showRotation, starCalibrationData.unshowTime, starCalibrationData.unshowRotation);
		if (starCalibrationData.useFixRotation)
		{
			Vector3 eulerAngles = rotation.eulerAngles;
			starSetting.galaxyData.transform.localPosition = Vector3.up * starCalibrationData.height;
			starSetting.galaxyData.transform.localScale = Vector3.one * starCalibrationData.scale;
			starSetting.galaxyData.transform.localEulerAngles = new Vector3(eulerAngles.x, 0f, 0f);
			starSetting.galaxyData.meshRender.transform.localEulerAngles = new Vector3(0f, eulerAngles.y, eulerAngles.z);
			starSetting.galaxyData.meshRender.transform.localScale = Vector3.one;
			starSetting.galaxyData.meshRender.transform.localPosition = Vector3.zero;
			if (flag)
			{
				starSetting.galaxyData.additiveMeshRender.transform.localEulerAngles = new Vector3(0f, rotation.y, rotation.z);
				starSetting.galaxyData.additiveMeshRender.transform.localScale = Vector3.one;
				starSetting.galaxyData.additiveMeshRender.transform.localPosition = Vector3.zero;
			}
			return;
		}
		starSetting.galaxyData.transform.localPosition = Vector3.zero;
		starSetting.galaxyData.transform.localEulerAngles = Vector3.zero;
		starSetting.galaxyData.transform.localScale = Vector3.one;
		starSetting.galaxyData.meshRender.transform.localPosition = Vector3.up * starSetting.height;
		if (starSetting.useRotation)
		{
			starSetting.galaxyData.meshRender.transform.rotation = rotation;
		}
		starSetting.galaxyData.meshRender.transform.localScale = Vector3.one * starSetting.scale;
		if (flag)
		{
			starSetting.galaxyData.additiveMeshRender.transform.localPosition = Vector3.up * starSetting.height;
			starSetting.galaxyData.additiveMeshRender.transform.rotation = rotation;
			starSetting.galaxyData.additiveMeshRender.transform.localScale = Vector3.one * starSetting.scale;
		}
	}

	private float CalculateRotationX(float time, Vector4 showParam)
	{
		time = ((time >= 1200f) ? time : (time + 2400f));
		float num = ((showParam.x >= 1200f) ? showParam.x : (showParam.x + 2400f));
		float num2 = ((showParam.z >= 1200f) ? showParam.z : (showParam.z + 2400f));
		return (time - num) / (num2 - num) * (showParam.w - showParam.y) + showParam.y;
	}

	private Quaternion CalculateRotation(float time, float time1, Vector3 rot1, float time2, Vector3 rot2)
	{
		time = ((time >= 1200f) ? time : (time + 2400f));
		float num = ((time1 >= 1200f) ? time1 : (time1 + 2400f));
		float num2 = ((time2 >= 1200f) ? time2 : (time2 + 2400f));
		Quaternion a = Quaternion.Euler(rot1);
		Quaternion b = Quaternion.Euler(rot2);
		return Quaternion.Lerp(a, b, (time - num) / (num2 - num));
	}

	public void CopyFrom(StarOutput starOutput)
	{
		starColor = starOutput.starColor;
		starDensity = starOutput.starDensity;
		starBrightness = starOutput.starBrightness;
		starBlinking = starOutput.starBlinking;
		secondStarColor = starOutput.secondStarColor;
		starIntensity = starOutput.starIntensity;
		secondVerticalFadeValue = starOutput.secondVerticalFadeValue;
		galaxy.strength = starOutput.galaxy.strength;
		starCalibrationData = starOutput.starCalibrationData;
	}
}
