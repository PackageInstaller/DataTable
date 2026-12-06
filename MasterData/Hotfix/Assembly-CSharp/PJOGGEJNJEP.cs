using UnityEngine;

internal static class PJOGGEJNJEP
{
	public static readonly int NDJFAIHNGOH = Shader.PropertyToID("_GF_PlayerShadowIndoorParams");

	public static readonly int MJDGPIILMIG = Shader.PropertyToID("_GF_PlayerLocalBrightnessParams");

	public static readonly int BKOKNIDNBFH = Shader.PropertyToID("_GF_PlayerLocalBrightnessCenterWS");

	public static readonly int GJMDIABIGEN = Shader.PropertyToID("_GF_PlayerLocalBrightnessSphere");

	public static readonly int AMAPAKPMDLG = Shader.PropertyToID("_GF_PlayerLocalBrightnessTint");

	public static void FCIOGIHNHCC(bool DOPNDNCHIAB, float HKBKMKOIBMD, Vector3 BPEEOHDBHCJ, float KKLLNAOJDIL, float GBOADHCCDML, float APDOKGCBNGL, Color GHDKMAAOJFG, float IAILAGJONFK)
	{
		float x = (DOPNDNCHIAB ? 1f : 0f);
		float z = (DOPNDNCHIAB ? Mathf.Clamp01(HKBKMKOIBMD) : 0f);
		Shader.SetGlobalVector(MJDGPIILMIG, new Vector4(x, DOPNDNCHIAB ? Mathf.Clamp(APDOKGCBNGL, -4f, 4f) : 0f, z, DOPNDNCHIAB ? Mathf.Clamp01(IAILAGJONFK) : 0f));
		Shader.SetGlobalVector(BKOKNIDNBFH, new Vector4(BPEEOHDBHCJ.x, BPEEOHDBHCJ.y, BPEEOHDBHCJ.z, 0f));
		Shader.SetGlobalVector(GJMDIABIGEN, new Vector4(DOPNDNCHIAB ? Mathf.Max(0f, KKLLNAOJDIL) : 0f, Mathf.Max(0f, GBOADHCCDML), 0f, 0f));
		Shader.SetGlobalColor(AMAPAKPMDLG, DOPNDNCHIAB ? GHDKMAAOJFG : Color.white);
	}

	public static void EDFMDLNEBIJ()
	{
		FFEPGIOEGFJ(null);
		FCIOGIHNHCC(DOPNDNCHIAB: false, 0f, Vector3.zero, 0f, 0f, 0f, Color.white, 0f);
	}

	public static void FFEPGIOEGFJ(PlayerCharacterShadowController OINGEAGOEFI)
	{
		float x = ((OINGEAGOEFI != null) ? Mathf.Clamp01(OINGEAGOEFI.AAOKNCBCKDF) : 0f);
		float y = ((OINGEAGOEFI != null) ? (1f - OINGEAGOEFI.LGLPKNNEANO) : 1f);
		Shader.SetGlobalVector(NDJFAIHNGOH, new Vector4(x, y, 0f, 0f));
	}
}
