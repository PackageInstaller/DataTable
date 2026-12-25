using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoSlotLittleUIController : FaBaoSlotBaseUIController
{
	[AutoBind("./ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageIcon;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	protected override void ShowInternal()
	{
		if (IsUnlock)
		{
			m_panelState.SetToUIStateExtra("Normal");
			m_text.text = m_slotInfo.PointLevel + "/" + m_slotConf.PointExtInfos.Count;
		}
		else
		{
			bool flag = false;
			flag = GameStaticVar.gamePlayer._0024jTD(m_faBaoActor, m_slotConf.GetPointLevelInfo(m_slotInfo.PointLevel + 1).PreCondInfoList, out var _);
			m_text.text = "0/" + m_slotConf.PointExtInfos.Count;
			m_panelState.SetToUIStateExtra(flag ? "Gray" : "Lock", p2: true);
			m_imageIcon.SetActiveSafely(p2: true);
		}
		if (!string.IsNullOrEmpty(m_slotConf.SlotIcon))
		{
			m_imageIcon.sprite = AssetUtility.GetSprite(m_slotConf.SlotIcon);
		}
		UpdateRedCmp();
	}
}
