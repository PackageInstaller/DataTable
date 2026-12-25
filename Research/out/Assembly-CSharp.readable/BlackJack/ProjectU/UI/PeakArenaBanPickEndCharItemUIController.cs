using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBanPickEndCharItemUIController : UIControllerBase
{
	public CharacterSkinItemHeadUIController m_headCtrl;

	[AutoBind("./NameImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_nameImage;

	[AutoBind("./SkinItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_skinItemDummy;

	public void UpdateView(int p1)
	{
		GameObjectUtility.DestroyChildren(m_skinItemDummy.gameObject);
		ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(p1);
		string text = configDataCharacterSkinInfo?.HeadResPath;
		GameObject gameObject = ((!string.IsNullOrEmpty(text)) ? AssetUtility.GetAsset<GameObject>(text) : null);
		if (gameObject != null)
		{
			GameObject p2 = GameObjectUtility.CloneGameObject(gameObject, m_skinItemDummy);
			m_headCtrl = GameObjectUtility.AddControllerToGameObject<CharacterSkinItemHeadUIController>(p2);
			if ((bool)m_headCtrl)
			{
				m_headCtrl.ShowItem(configDataCharacterSkinInfo, p2: true, p3: false);
			}
		}
		if (configDataCharacterSkinInfo != null && !string.IsNullOrEmpty(configDataCharacterSkinInfo.PeakLabelImage))
		{
			m_nameImage.SetActiveSafely(p2: true);
			m_nameImage.sprite = AssetUtility.GetAsset<Sprite>(configDataCharacterSkinInfo.PeakLabelImage);
		}
		else
		{
			m_nameImage.SetActiveSafely(p2: false);
		}
	}
}
