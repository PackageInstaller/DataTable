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

	public void UpdateItem(int _1, int _1, int _1, int _1)
	{
		ItemId = _1;
		ItemCount = _1;
		NextUnlockLevel = _1;
		bool flag = _1 > 0;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		m_image.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_stateCtrl.SetToUIStateExtra((_1 > 0) ? "Normal" : "Gray");
		if (flag)
		{
			if (_1 == -1)
			{
				m_text.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_JianghuSweepMaxEfficiencyTip);
			}
			else
			{
				m_text.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_JianghuSweepIncreaseTip), JianghuPracticeUtil.GetStoryName(_1), _1);
			}
		}
		else
		{
			m_text.text = JianghuPracticeUtil.GetSweepItemUnlockTip(_1, _1);
		}
	}
}
