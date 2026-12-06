using CustomLive2d;
using UnityEngine;

public sealed class IFMJIDOHILA
{
	private readonly CustomLive2dDrawableData[] EFBBDOGDMLL;

	private readonly CustomLive2dVertexPool BIDAOKJLHHC;

	private readonly int[] NHHEKOLLLIM;

	private readonly Vector2[][] HPBAPHLCLHM;

	private readonly CPIGPENGBFA LNFMOBEALGD;

	private readonly CPIGPENGBFA JBAOMBEIDNO;

	private readonly bool OFBAHFGNJOP;

	public bool EFCMENNDHPI(CustomLive2dDrawableData[] CKLDBOAJABB, CustomLive2dVertexPool JEKBCECGHJP)
	{
		if (EFBBDOGDMLL == CKLDBOAJABB)
		{
			return BIDAOKJLHHC == JEKBCECGHJP;
		}
		return false;
	}

	public IFMJIDOHILA(CustomLive2dDrawableData[] CKLDBOAJABB, CustomLive2dVertexPool JEKBCECGHJP)
	{
		EFBBDOGDMLL = CKLDBOAJABB;
		BIDAOKJLHHC = JEKBCECGHJP;
		int num = CKLDBOAJABB?.Length ?? 0;
		NHHEKOLLLIM = new int[num];
		HPBAPHLCLHM = new Vector2[num][];
		int num2 = -1;
		Vector2[] array = null;
		Vector2[] mDANKFBCFDK = null;
		bool flag = false;
		bool flag2 = true;
		bool flag3 = true;
		bool flag4 = true;
		bool flag5 = true;
		CPIGPENGBFA cPIGPENGBFA = CPIGPENGBFA.None;
		for (int i = 0; i < num; i++)
		{
			CustomLive2dDrawableData customLive2dDrawableData = CKLDBOAJABB[i];
			if (customLive2dDrawableData != null)
			{
				if (customLive2dDrawableData.IsOpacityDirty)
				{
					cPIGPENGBFA |= CPIGPENGBFA.Opacity;
				}
				if (customLive2dDrawableData.IsVisibilityDirty)
				{
					cPIGPENGBFA |= CPIGPENGBFA.Visibility;
				}
				if (customLive2dDrawableData.IsRenderOrderDirty)
				{
					cPIGPENGBFA |= CPIGPENGBFA.RenderOrder;
				}
				if (customLive2dDrawableData.AreVertexPositionsDirty)
				{
					cPIGPENGBFA |= CPIGPENGBFA.Vertices;
				}
				if (num2 >= 0)
				{
					CustomLive2dDrawableData customLive2dDrawableData2 = CKLDBOAJABB[num2];
					if (customLive2dDrawableData.Opacity != customLive2dDrawableData2.Opacity)
					{
						cPIGPENGBFA |= CPIGPENGBFA.Opacity;
						flag3 = false;
					}
					if (customLive2dDrawableData.IsVisible != customLive2dDrawableData2.IsVisible)
					{
						cPIGPENGBFA |= CPIGPENGBFA.Visibility;
						flag4 = false;
					}
					if (customLive2dDrawableData.RenderOrder != customLive2dDrawableData2.RenderOrder)
					{
						cPIGPENGBFA |= CPIGPENGBFA.RenderOrder;
						flag5 = false;
					}
				}
				Vector2[] array2 = ((JEKBCECGHJP != null) ? JEKBCECGHJP.CJOLDHAGNHI(i) : customLive2dDrawableData.VertexPositions);
				if (JEKBCECGHJP == null && array2 != null && array2.Length == 0 && !customLive2dDrawableData.AreVertexPositionsDirty)
				{
					array2 = null;
				}
				if (array2 != null)
				{
					cPIGPENGBFA |= CPIGPENGBFA.Vertices;
					if (!flag)
					{
						mDANKFBCFDK = array2;
						flag = true;
					}
					else if (flag2 && !IGPDPMJOEKC(mDANKFBCFDK, array2))
					{
						flag2 = false;
					}
					array = array2;
				}
				num2 = i;
			}
			NHHEKOLLLIM[i] = num2;
			HPBAPHLCLHM[i] = array;
		}
		LNFMOBEALGD = cPIGPENGBFA;
		OFBAHFGNJOP = flag & flag2;
		CPIGPENGBFA cPIGPENGBFA2 = CPIGPENGBFA.None;
		if (OFBAHFGNJOP)
		{
			cPIGPENGBFA2 |= CPIGPENGBFA.Vertices;
		}
		if (num2 >= 0)
		{
			if (flag3)
			{
				cPIGPENGBFA2 |= CPIGPENGBFA.Opacity;
			}
			if (flag4)
			{
				cPIGPENGBFA2 |= CPIGPENGBFA.Visibility;
			}
			if (flag5)
			{
				cPIGPENGBFA2 |= CPIGPENGBFA.RenderOrder;
			}
		}
		JBAOMBEIDNO = cPIGPENGBFA2;
	}

	public bool BAJFDJFMNKF(int PMPFKPHJBBP, out GKKGDDHLDJD DCNCKLOKFJM)
	{
		DCNCKLOKFJM = default;
		if (NHHEKOLLLIM.Length == 0)
		{
			return false;
		}
		PMPFKPHJBBP = Mathf.Clamp(PMPFKPHJBBP, 0, NHHEKOLLLIM.Length - 1);
		int num = NHHEKOLLLIM[PMPFKPHJBBP];
		if (num < 0)
		{
			return false;
		}
		CustomLive2dDrawableData customLive2dDrawableData = EFBBDOGDMLL[num];
		DCNCKLOKFJM.AFFJPPPMDLD = true;
		DCNCKLOKFJM.NILBILDENEF = HPBAPHLCLHM[PMPFKPHJBBP];
		DCNCKLOKFJM.KMMKDFGCGLI = customLive2dDrawableData.Opacity;
		DCNCKLOKFJM.NFPCBJLKFBL = customLive2dDrawableData.IsVisible;
		DCNCKLOKFJM.DGCDJNJGJAC = customLive2dDrawableData.RenderOrder;
		DCNCKLOKFJM.GLGAPBLMBGG = customLive2dDrawableData.DrawOrder;
		DCNCKLOKFJM.KHHBDHEBPDJ = LNFMOBEALGD;
		DCNCKLOKFJM.EIGMDIBNKID = JBAOMBEIDNO;
		DCNCKLOKFJM.BELJGFGIKEL = OFBAHFGNJOP;
		return true;
	}

	public static bool IGPDPMJOEKC(Vector2[] MDANKFBCFDK, Vector2[] KOKKONFAHHP)
	{
		if (MDANKFBCFDK == KOKKONFAHHP)
		{
			return true;
		}
		if (MDANKFBCFDK == null || KOKKONFAHHP == null || MDANKFBCFDK.Length != KOKKONFAHHP.Length)
		{
			return false;
		}
		for (int i = 0; i < MDANKFBCFDK.Length; i++)
		{
			if (MDANKFBCFDK[i].x != KOKKONFAHHP[i].x || MDANKFBCFDK[i].y != KOKKONFAHHP[i].y)
			{
				return false;
			}
		}
		return true;
	}
}
