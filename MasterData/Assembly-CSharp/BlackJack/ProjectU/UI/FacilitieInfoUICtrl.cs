using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FacilitieInfoUICtrl : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_facilityuistate;

	[AutoBind("./Bg/FacilititeName", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_facilitiename;

	[AutoBind("./Bg/FacilititeDesc", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_facilitiedes;

	[AutoBind("./Bg/FacilititeTime", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_facilitieturns;

	public void ShowActor(BattleActorChar _1)
	{
		if (_1 == null)
		{
			m_facilityuistate.SetToUIStateExtra("Off");
			return;
		}
		m_facilityuistate.SetToUIStateExtra("On");
		m_facilitiedes.text = "";
		m_facilitiename.text = "";
		if (_1 is BattleActorFacilitie)
		{
			BattleActorFacilitie battleActorFacilitie = _1 as BattleActorFacilitie;
			if (battleActorFacilitie.Config.States.Count > 0)
			{
				ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(battleActorFacilitie.Config.States.get_Item(0));
				if (configDataFacilitieStateInfo != null)
				{
					string text = ConfigDataUtils._0024kGb(configDataFacilitieStateInfo.BuffDescStrKey);
					m_facilitiedes.text = text;
					string text2 = ConfigDataUtils._0024kGb(configDataFacilitieStateInfo.NameDescStrKey);
					m_facilitiename.text = text2;
				}
			}
			if (battleActorFacilitie.ElapseTurn >= 0)
			{
				m_facilitieturns.text = $"{battleActorFacilitie.ElapseTurn.ToString()}{ConfigDataUtils._0024KGb(StringTableId.StringTableId_TurnTip)}";
			}
			else
			{
				m_facilitieturns.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Forever);
			}
		}
		else if (_1 is BattleActorGroundBuf)
		{
			BattleActorGroundBuf battleActorGroundBuf = _1 as BattleActorGroundBuf;
			string text3 = ConfigDataUtils._0024kGb(battleActorGroundBuf.Config.BuffDescStrKey);
			if (string.IsNullOrEmpty(text3))
			{
				text3 = ConfigDataUtils._0024kGb(battleActorGroundBuf.Config.BuffDescStrKey);
			}
			m_facilitiedes.text = text3;
			string text4 = ConfigDataUtils._0024kGb(battleActorGroundBuf.Config.NameDescStrKey);
			if (string.IsNullOrEmpty(text4))
			{
				text4 = ConfigDataUtils._0024kGb(battleActorGroundBuf.Config.NameDescStrKey);
			}
			m_facilitiename.text = text4;
			if (battleActorGroundBuf.ElapseTurn >= 0)
			{
				m_facilitieturns.text = $"{battleActorGroundBuf.ElapseTurn.ToString()}{ConfigDataUtils._0024KGb(StringTableId.StringTableId_TurnTip)}";
			}
			else
			{
				m_facilitieturns.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Forever);
			}
		}
	}
}
