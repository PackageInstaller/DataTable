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

	public void UpdateView(BattleResultDataCollection _1)
	{
		m_canStart = true;
		_1.GetIntParam("relicTotalDamage", out var _2);
		_1.GetIntParam("relicMaxDamage", out var _3);
		bool flag = _1.GetIntParam("relicTotalNew", out var _4) && _4 > 0;
		bool flag2 = _1.GetIntParam("relicMaxNew", out _4) && _4 > 0;
		m_newRelicHurtTxt.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(_2));
		m_newOnceHurtTxt.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(_3));
		m_newGroupRelicHurt.SetActiveSafely(flag);
		m_newGroupOnceHurt.SetActiveSafely(flag2);
	}
}
