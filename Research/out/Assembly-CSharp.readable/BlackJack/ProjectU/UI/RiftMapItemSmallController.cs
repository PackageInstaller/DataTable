using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using ProjectU.LogicComp.DataStruct;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RiftMapItemSmallController : RiftMapItemBaseController
{
	[AutoBind("./LevelTag/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTagText;

	[AutoBind("./LvNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./LevelTitle", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./LevelTag/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_typeText;

	public override void Initialize(ConfigDataRiftSectionInfo p1, int p2, RiftSectionBehavieInfo p3 = null)
	{
		base.Initialize(p1, p2, p3);
		m_type = 0;
		UpdateInfo();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void UpdateInfo()
	{
		gameObject.SetActiveSafely(p2: true);
		m_itemUIState.SetToUIStateExtra("Normal", p2: true);
		SetSelectActive(p1: false);
		m_levelText.text = "";
		m_nameText.text = ConfigDataUtils._0024Shb(m_info.NameStrKey);
		m_nameText.gameObject.SetActive(value: true);
		if (m_sectionBehavieInfo != null)
		{
			if (m_info.RiftLevelInfo != null)
			{
				m_levelText.text = "LV." + m_info.RiftLevelInfo.DefaultNpcLevel;
			}
			if (!m_sectionBehavieInfo.m_isUnlock)
			{
				m_itemUIState.SetToUIStateExtra("LockedNormal", p2: true);
				m_nameText.gameObject.SetActiveSafely(p2: true);
			}
			else if (m_sectionBehavieInfo.m_isCompleted)
			{
				m_itemUIState.SetToUIStateExtra("DoneNormal", p2: true);
			}
			else
			{
				int firstRewardDropId = m_info.FirstRewardDropId;
				ShowDropItems(firstRewardDropId);
			}
		}
		else
		{
			m_itemUIState.SetToUIStateExtra("LockedNormal");
		}
	}
}
