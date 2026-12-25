using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.Battle;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultRelicUICtrl : BattleResultProcessUIController
{
	private bool m_canStart;

	[AutoBind("./NewGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_newGroupRelicHurt;

	[AutoBind("./NewGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_newGroupOnceHurt;

	[AutoBind("./JILuText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_newRelicHurtTxt;

	[AutoBind("./JILuText1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_newOnceHurtTxt;

	public override bool canStart => m_canStart;

	protected override void OnStartProcess()
	{
		End();
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		m_canStart = true;
		p1.GetIntParam("relicTotalDamage", out var p2);
		p1.GetIntParam("relicMaxDamage", out var p3);
		bool p4 = p1.GetIntParam("relicTotalNew", out var p5) && p5 > 0;
		bool p6 = p1.GetIntParam("relicMaxNew", out p5) && p5 > 0;
		m_newRelicHurtTxt.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(p2));
		m_newOnceHurtTxt.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(p3));
		m_newGroupRelicHurt.SetActiveSafely(p4);
		m_newGroupOnceHurt.SetActiveSafely(p6);
	}
}
