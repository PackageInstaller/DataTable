using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuanghuSweepUnlockTipUIController : UIControllerBase
{
	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	public int ItemId { get; private set; }

	public int ItemCount { get; private set; }

	public int NextUnlockLevel { get; private set; }

	public void UpdateItem(int p1, int p2, int p3, int p4)
	{
		ItemId = p2;
		ItemCount = p3;
		NextUnlockLevel = p4;
		bool flag = p3 > 0;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
		m_image.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_stateCtrl.SetToUIStateExtra((p3 > 0) ? "Normal" : "Gray");
		if (flag)
		{
			if (p4 == -1)
			{
				m_text.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_JianghuSweepMaxEfficiencyTip);
			}
			else
			{
				m_text.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_JianghuSweepIncreaseTip), JianghuPracticeUtil.GetStoryName(p1), p4);
			}
		}
		else
		{
			m_text.text = JianghuPracticeUtil.GetSweepItemUnlockTip(p1, p4);
		}
	}
}
