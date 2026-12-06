using Live2D.Cubism.Framework;
using UnityEngine;

[LEOAGHJNHIB(typeof(CubismEyeBlinkController))]
internal sealed class IPKNCHEEMPA : EDGEICKCMLA
{
	private CubismEyeBlinkController GDLEOKDBOJD;

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		GDLEOKDBOJD.BlendMode = (BCECNHDJHND)(object)DEMOGKPOMHH("混合模式", GDLEOKDBOJD.BlendMode);
		GDLEOKDBOJD.EyeOpening = BHOMPMLGPDC("打开幅度", GDLEOKDBOJD.EyeOpening, 120);
	}

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as CubismEyeBlinkController;
	}
}
