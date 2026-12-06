using Live2D.Cubism.Framework.Expression;
using UnityEngine;

[LEOAGHJNHIB(typeof(CubismExpressionController))]
internal sealed class MMIEIGJDJKJ : EDGEICKCMLA
{
	private CubismExpressionController GDLEOKDBOJD;

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as CubismExpressionController;
	}

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		GDLEOKDBOJD.CurrentExpressionIndex = AOAMDNMCKCN("表情", GDLEOKDBOJD.CurrentExpressionIndex, 120);
		FOBAMACEKJC("ExpressionList", GDLEOKDBOJD.ExpressionsList, 120);
	}
}
