using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoDescUIItemController : UIControllerBase
{
	public ConfigDataFaBaoCarry m_carryInfo;

	public int m_hasNum;

	public int m_totalNum;

	public bool m_isCur;

	[AutoBind("./Text2", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_numText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./First", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_first;

	[AutoBind("./First/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_firtNumText;

	[AutoBind("./First/IncreaseGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_firstIncreaseGroup;

	[AutoBind("./Second", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_second;

	[AutoBind("./Second/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_secondNumText;

	[AutoBind("./Second/IncreaseGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_secondIncreaseGroup;

	[AutoBind("./Third", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_third;

	[AutoBind("./Third/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_thirdNumText;

	[AutoBind("./Third/IncreaseGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_thirdIncreaseGroup;

	public void ShowItem(ConfigDataFaBaoCarry p1, int p2, int p3, bool p4 = false)
	{
		m_carryInfo = p1;
		m_hasNum = p2;
		m_totalNum = p3;
		m_isCur = p4;
		ShowInternal();
	}

	private void ShowInternal()
	{
		ConfigDataFaBaoCarryProcessInfo processOfCarryId = ConfigDataFaBaoCarryProcessInfo.GetProcessOfCarryId(m_carryInfo.CarryId);
		foreach (ConfigDataFaBaoCarryInfo carrySlot in m_carryInfo.CarrySlots)
		{
			string text = $"{carrySlot.SlotRatio * 100 / 10000}%";
			switch (carrySlot.SlotId)
			{
			case 1:
				m_firtNumText.text = text;
				break;
			case 2:
				m_secondNumText.text = text;
				break;
			case 3:
				m_thirdNumText.text = text;
				break;
			}
		}
		if (m_isCur)
		{
			m_text.text = ((processOfCarryId.NextProcess() == null) ? StringTableId.StringTableId_FaBaoRankTip3.GetString() : StringTableId.StringTableId_FaBaoRankTip2.GetString());
			return;
		}
		m_text.text = processOfCarryId.UnlockCondStr;
		RepeatedField<ConditionInfo> unlockConds = processOfCarryId.UnlockConds;
		string text2 = "";
		if (unlockConds.Count > 0)
		{
			int num = 0;
			foreach (IFaBaoActor item in GameStaticVar.gamePlayer._0024ytD())
			{
				if (item._0024QOC() >= unlockConds.get_Item(0).P2)
				{
					num++;
				}
			}
			text2 = num + "/" + unlockConds.get_Item(0).P1;
		}
		if (m_numText != null)
		{
			m_numText.text = string.Format(StringTableId.StringTableId_FaBaoRankTip4.GetString(), text2);
			m_numText.SetActiveSafely(!string.IsNullOrEmpty(text2));
		}
	}
}
