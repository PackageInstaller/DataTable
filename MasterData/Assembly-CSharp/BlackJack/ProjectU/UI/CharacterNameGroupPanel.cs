using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterNameGroupPanel : UIControllerBase
{
	private GameObject m_namePrefabObj;

	[AutoBind("./NameTextDummy", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_nameImage;

	[AutoBind("./NameText1", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_nameText;

	[AutoBind("./QaulityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityIcon;

	[AutoBind("./StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_propertyDummy;

	public void ShowCharacter(StaticActor _1)
	{
		UpdateInfo(_1._0024Old(), _1._0024EFC(), _1._0024BFC());
	}

	public void ShowCharacter(ConfigDataCharacterInfo _1)
	{
		UpdateInfo(_1, _1.Rarity, _1.InitStar);
	}

	public void ShowCharacter(CharSimplestInfo _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharId);
		UpdateInfo(configDataCharacterInfo, _1._0024cgb(), _1.Star);
	}

	private void UpdateInfo(ConfigDataCharacterInfo _1, Rarity _1, int _1)
	{
		m_nameText.SetTextSafely(_1.GetCharacterShowInfo().NamePingYing);
		UIUtility.SetRareImg(m_qualityIcon, _1, _1.ID);
		UIUtility.SetGameObjectChildrenActive(m_starGroup.gameObject, _1);
		if (m_nameImage != null)
		{
			if (!string.IsNullOrEmpty(_1.GetCharacterNameImgPath()))
			{
				m_nameImage.SetActiveSafely(_1: true);
				if (m_namePrefabObj != null)
				{
					Object.DestroyImmediate(m_namePrefabObj);
				}
				GameObject asset = AssetUtility.GetAsset<GameObject>(_1.GetCharacterNameImgPath());
				if ((bool)asset)
				{
					m_namePrefabObj = GameObjectInstanteUtil.Instantiate(asset);
					m_namePrefabObj.transform.SetParent(m_nameImage.transform, worldPositionStays: false);
				}
			}
			else
			{
				m_nameImage.SetActiveSafely(_1: false);
			}
		}
		if (m_propertyDummy != null)
		{
			ActorSignCareerCtrl.SetInfo(_1.ID, m_propertyDummy);
		}
	}
}
