using UnityEngine;

[CreateAssetMenu(fileName = "DzFadeEffectConfig", menuName = "DarkZone/Tools/创建角色alpha配置")]
public class DzFadeEffectConfig : ScriptableObject
{
	[JDIMOFDFJIA]
	[Header("注意事项")]
	public string t = "策划维护";

	[Range(0f, 1f)]
	[Header("潜行模式 透明度")]
	public float StealthEffectAlphaValue = 0.6f;

	[Header("隐身模式(草丛) 透明度")]
	[Range(0f, 1f)]
	public float HideAlphaLevel;

	[Header("潜行模式 转换速度 仅进入")]
	[Range(0f, 20f)]
	public float StealthChangeSpeed = 5f;

	[Header("隐身模式(草丛) 转换速度 仅进入")]
	[Range(0f, 20f)]
	public float HideChangeSpeed = 5f;

	[Range(0f, 20f)]
	[Header("恢复实体 转换速度 仅进入")]
	public float RecoverChangeSpeed = 5f;

	private void CEBFGLNKNHB()
	{
		DMAIBPDOCDD.JABHGLLEGHF?.FCDHDBACGBD();
	}

	public BFFAANBHFPO AJGKJHGOHDH()
	{
		BFFAANBHFPO result = BFFAANBHFPO.KFEPNBEHGIC;
		result.DCNCKLOKFJM = MDIEFLOMDFB.FullTransparent;
		result.KIKANGPFNOG = HideAlphaLevel;
		result.GMLNMKJCLGK = HideChangeSpeed;
		return result;
	}

	public BFFAANBHFPO LDOGPBPHDGJ()
	{
		BFFAANBHFPO result = BFFAANBHFPO.KFEPNBEHGIC;
		result.DCNCKLOKFJM = MDIEFLOMDFB.Opaque;
		result.KIKANGPFNOG = 1f;
		result.GMLNMKJCLGK = RecoverChangeSpeed;
		return result;
	}

	public BFFAANBHFPO AJGKJHGOHDH(float NCAKKBGLALN)
	{
		BFFAANBHFPO result = BFFAANBHFPO.KFEPNBEHGIC;
		result.DCNCKLOKFJM = MDIEFLOMDFB.FullTransparent;
		result.KIKANGPFNOG = NCAKKBGLALN;
		result.GMLNMKJCLGK = HideChangeSpeed;
		return result;
	}

	public BFFAANBHFPO BOFAPEEPLHD()
	{
		BFFAANBHFPO result = BFFAANBHFPO.KFEPNBEHGIC;
		result.DCNCKLOKFJM = MDIEFLOMDFB.HalfTransparent;
		result.KIKANGPFNOG = StealthEffectAlphaValue;
		result.GMLNMKJCLGK = StealthChangeSpeed;
		return result;
	}
}
