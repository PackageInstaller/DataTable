using System;
using UnityEngine;

[ExecuteInEditMode]
public class DarkTarkovSpotLightTransform : MonoBehaviour
{
	public Light light;

	[Range(1f, 4f)]
	public int index = 1;

	private static readonly int[] EAKLLIICDED = new int[4]
	{
		Shader.PropertyToID("_lightPosWSAndAtteZ1"),
		Shader.PropertyToID("_lightPosWSAndAtteZ2"),
		Shader.PropertyToID("_lightPosWSAndAtteZ3"),
		Shader.PropertyToID("_lightPosWSAndAtteZ4")
	};

	private static readonly int[] LBFKPGMFBEC = new int[4]
	{
		Shader.PropertyToID("_spotDirAndAtteW1"),
		Shader.PropertyToID("_spotDirAndAtteW2"),
		Shader.PropertyToID("_spotDirAndAtteW3"),
		Shader.PropertyToID("_spotDirAndAtteW4")
	};

	private void Update()
	{
		if (!(light == null))
		{
			int num = Mathf.Clamp(index, 1, 4) - 1;
			Vector3 position = light.transform.position;
			Vector3 vector = -light.transform.forward;
			Vector4 NJJGMGNONAO = default;
			PALGHHFAHID(light.spotAngle, light.innerSpotAngle, ref NJJGMGNONAO);
			Shader.SetGlobalVector(EAKLLIICDED[num], new Vector4(position.x, position.y, position.z, NJJGMGNONAO.z));
			Shader.SetGlobalVector(LBFKPGMFBEC[num], new Vector4(vector.x, vector.y, vector.z, NJJGMGNONAO.w));
		}
	}

	private static void PALGHHFAHID(float GAHONLGHJBE, float? LHODKCGEHPL, ref Vector4 NJJGMGNONAO)
	{
		float num = Mathf.Cos((float)Math.PI / 180f * GAHONLGHJBE * 0.5f);
		float num2 = ((!LHODKCGEHPL.HasValue) ? Mathf.Cos(2f * Mathf.Atan(Mathf.Tan(GAHONLGHJBE * 0.5f * ((float)Math.PI / 180f)) * 46f / 64f) * 0.5f) : Mathf.Cos(LHODKCGEHPL.Value * ((float)Math.PI / 180f) * 0.5f));
		float num3 = Mathf.Max(0.001f, num2 - num);
		float num4 = 1f / num3;
		float w = (0f - num) * num4;
		NJJGMGNONAO.z = num4;
		NJJGMGNONAO.w = w;
	}
}
