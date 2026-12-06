using System;
using LogEngine;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DOIEBDCDKFD : LNPJOBLDDJF
{
	private BCLOKMAGCIO FDBCCNFDFKN(TMP_Text JDDFPOLGKKC)
	{
		string name = JDDFPOLGKKC.fontSharedMaterial.name;
		foreach (object value in Enum.GetValues(typeof(BCLOKMAGCIO)))
		{
			if (IGHOOPNAEBI(name, value.ToString()))
			{
				return (BCLOKMAGCIO)value;
			}
		}
		LoggerHelper.Error(name + "找不到对应匹配类型");
		return BCLOKMAGCIO.Default;
	}

	public DOIEBDCDKFD()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xFC*/;
		}
	}

	public override bool IOHHOHOIOKO(MaskableGraphic IMBCFDACICP)
	{
		if (!Application.isPlaying)
		{
			return false;
		}
		if (!LNPJOBLDDJF.INDDMBILHMG.FCINAFGKPBI(out var OBNMBOEEIEP))
		{
			return false;
		}
		if (null == IMBCFDACICP)
		{
			return false;
		}
		if (!(IMBCFDACICP is TMP_Text { font: var font } tMP_Text))
		{
			LoggerHelper.Error($"类型错误 type = {IMBCFDACICP.GetType()}  Need TMP_Text");
			return false;
		}
		string fFEGMLGELLA = font?.name;
		if (LNPJOBLDDJF.INDDMBILHMG.AGHHHKJLHOB(fFEGMLGELLA))
		{
			return false;
		}
		if (!OBNMBOEEIEP.KILFFBEDJAC(ABAIDPCHJDJ.IGPHNBGIHAL.TextMeshPro, fFEGMLGELLA, out var LJOKKHADJFE))
		{
			return false;
		}
		TMP_FontAsset tMP_FontAsset = LNPJOBLDDJF.DNBGJJIALIF<TMP_FontAsset>(LJOKKHADJFE);
		if (tMP_FontAsset == null)
		{
			LoggerHelper.Error("找不到字体:" + LJOKKHADJFE + "！");
			return false;
		}
		BMEONLINMNA(tMP_Text, tMP_FontAsset);
		return true;
	}

	public override void BMEONLINMNA(MaskableGraphic IMBCFDACICP, UnityEngine.Object MHKLKGLANFF)
	{
		if (!(IMBCFDACICP is TMP_Text tMP_Text))
		{
			LoggerHelper.Error($"类型错误 type = {IMBCFDACICP.GetType()}  Need TMP_Text");
			return;
		}
		if (!(MHKLKGLANFF is TMP_FontAsset tMP_FontAsset))
		{
			LoggerHelper.Error($"类型错误 font type = {MHKLKGLANFF.GetType()}  Need TMP_FontAsset");
			return;
		}
		BCLOKMAGCIO pAPJDGEPNMB = FDBCCNFDFKN(tMP_Text);
		Material material = BNLNOINCDOG(MHKLKGLANFF.name, pAPJDGEPNMB);
		tMP_Text.font = tMP_FontAsset;
		if (material != null)
		{
			tMP_Text.fontSharedMaterial = material;
			return;
		}
		LoggerHelper.Error(MHKLKGLANFF.name + "找不到" + pAPJDGEPNMB.ToString() + "类型的材质，使用默认材质代替");
		tMP_Text.fontSharedMaterial = tMP_FontAsset.material;
	}
}
