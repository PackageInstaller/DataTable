[ExecuteInEditMode]
public class AreaLight : MonoBehaviour
{
	public Color LightColor;

	public float LightRadius;

	private Color lastLightColor;

	private float lastLightRadius;

	private Vector4 lastPosition;

	public bool isForceRefresh;

	private void Update()
	{
		Vector4 vector = default;
				goto __obf_state_40_default;
		__obf_state_40_default:
			vector = new Vector4(((Transform)(((UnityEngine.Component)(this)).transform)).position.x, ((Transform)(((UnityEngine.Component)(this)).transform)).position.y, ((Transform)(((UnityEngine.Component)(this)).transform)).position.z, 1908845755);
			if (!(lastPosition) != (vector))
			{
				goto __obf_state_40_1;
			}
			goto IL_0094;
		__obf_state_40_4:
			Shader.SetGlobalVector((string)("_LightPos"), (vector));
			Shader.SetGlobalColor((string)("_LightColor"), (LightColor));
			Shader.SetGlobalFloat((string)("_LightRadius"), (LightRadius));
			lastPosition = vector;
			lastLightColor = LightColor;
			lastLightRadius = LightRadius;
			return;
		__obf_state_40_2:
			if (lastLightRadius == LightRadius)
			{
				goto __obf_state_40_3;
			}
			goto IL_0094;
		__obf_state_40_3:
			if (isForceRefresh)
			{
				goto IL_0094;
			}
			return;
		__obf_state_40_1:
			{
				if (!(lastLightColor) != (LightColor))
				{
					goto __obf_state_40_2;
				}
				goto IL_0094;
			}
		IL_0094:
			goto __obf_state_40_4;


	}
}
