using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoSlotBigUIController : FaBaoSlotBaseUIController
{
	[AutoBind("./ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageIcon;

	[AutoBind("./MagicDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_magicDummy;

	[AutoBind("./ImageBg", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_imageBg;

	protected override void ShowInternal()
	{
		if (IsUnlock)
		{
			int linbaoId = m_slotInfo.LinbaoId;
			m_panelState.SetToUIStateExtra((linbaoId != 0) ? "Normal" : "Add");
			m_imageIcon.SetActiveSafely(m_slotInfo.LinbaoId != 0);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(linbaoId);
			if (configDataItemInfo != null)
			{
				m_imageIcon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			}
		}
		else
		{
			bool flag = false;
			flag = GameStaticVar.gamePlayer._0024jTD(m_faBaoActor, m_slotConf.GetLinbaoSlotExtInfo().PreCondInfoList, out var _);
			m_panelState.SetToUIStateExtra(flag ? "Gray" : "Lock");
		}
		if (m_slotConf.GetLinbaoSlotExtInfo().LinbaoType.Count == 1)
		{
			m_imageBg.SetToUIStateExtra("BG0");
		}
		else if (m_slotConf.GetLinbaoSlotExtInfo().LinbaoType.Count == 2)
		{
			RepeatedField<FaBaoLinbaoType> linbaoType = m_slotConf.GetLinbaoSlotExtInfo().LinbaoType;
			if (linbaoType.Contains(FaBaoLinbaoType.FaBaoLinbaoType_Attack) && linbaoType.Contains(FaBaoLinbaoType.FaBaoLinbaoType_Defence))
			{
				m_imageBg.SetToUIStateExtra("BG3");
			}
			else if (linbaoType.Contains(FaBaoLinbaoType.FaBaoLinbaoType_Attack) && linbaoType.Contains(FaBaoLinbaoType.FaBaoLinbaoType_Auxiliary))
			{
				m_imageBg.SetToUIStateExtra("BG2");
			}
			else
			{
				m_imageBg.SetToUIStateExtra("BG1");
			}
		}
		UpdateRedCmp();
	}
}
