using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ShareCardTenHeroShowItem : UIControllerBase
{
	[AutoBind("./PatternMask/CharDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroRoot;

	[AutoBind("./NameGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImg;

	[AutoBind("./NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Show(ConfigDataCharacterInfo _1)
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(_1.GetCharacterShowInfo().HeroPainting);
		if (asset != null)
		{
			GameObjectInstanteUtil.Instantiate(asset).transform.SetParent(m_heroRoot.transform, worldPositionStays: false);
		}
		m_txtName.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		UIUtility.SetRareImg(m_qualityImg, _1.Rarity, _1.ID);
	}
}
