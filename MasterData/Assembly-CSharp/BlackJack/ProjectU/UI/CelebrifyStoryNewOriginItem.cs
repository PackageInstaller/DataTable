using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CelebrifyStoryNewOriginItem : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rarityState;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text originDecs;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateItem(int _1)
	{
		ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryOriginInfo(_1);
		m_rarityState.SetToUIStateExtra(UIUtility.GetRarityStateName(configDataCelebrifyStoryOriginInfo.Rarity));
		originDecs.SetTextSafely(string.Format(StringTableId.StringTableId_CelebrifyStoryUnLockNewOrigin.GetString(), configDataCelebrifyStoryOriginInfo.OriginName));
	}
}
