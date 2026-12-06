using Live2D.Cubism.Framework.MouthMovement;
using UnityEngine;

[LEOAGHJNHIB(typeof(CubismMouthController))]
internal sealed class GNBAHJPAEIM : EDGEICKCMLA
{
	private CubismMouthController GDLEOKDBOJD;

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as CubismMouthController;
	}

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		GDLEOKDBOJD.BlendMode = (BCECNHDJHND)(object)DEMOGKPOMHH("混合模式", GDLEOKDBOJD.BlendMode);
		GDLEOKDBOJD.MouthOpening = BHOMPMLGPDC("打开幅度", GDLEOKDBOJD.MouthOpening, 120);
	}
}
