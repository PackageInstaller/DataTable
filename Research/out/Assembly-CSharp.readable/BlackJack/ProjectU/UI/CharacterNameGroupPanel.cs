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

	public void ShowCharacter(StaticActor p1)
	{
		UpdateInfo(p1._0024Qmd(), p1._0024aGC(), p1._0024xgC());
	}

	public void ShowCharacter(ConfigDataCharacterInfo p1)
	{
		UpdateInfo(p1, p1.Rarity, p1.InitStar);
	}

	public void ShowCharacter(CharSimplestInfo p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
		UpdateInfo(configDataCharacterInfo, p1._0024iGb(), p1.Star);
	}

	private void UpdateInfo(ConfigDataCharacterInfo p1, Rarity p2, int p3)
	{
		m_nameText.SetTextSafely(p1.GetCharacterShowInfo().NamePingYing);
		UIUtility.SetRareImg(m_qualityIcon, p2, p1.ID);
		UIUtility.SetGameObjectChildrenActive(m_starGroup.gameObject, p3);
		if (m_nameImage != null)
		{
			if (!string.IsNullOrEmpty(p1.GetCharacterNameImgPath()))
			{
				m_nameImage.SetActiveSafely(p2: true);
				if (m_namePrefabObj != null)
				{
					Object.DestroyImmediate(m_namePrefabObj);
				}
				GameObject asset = AssetUtility.GetAsset<GameObject>(p1.GetCharacterNameImgPath());
				if ((bool)asset)
				{
					m_namePrefabObj = GameObjectInstanteUtil.Instantiate(asset);
					m_namePrefabObj.transform.SetParent(m_nameImage.transform, worldPositionStays: false);
				}
			}
			else
			{
				m_nameImage.SetActiveSafely(p2: false);
			}
		}
		if (m_propertyDummy != null)
		{
			ActorSignCareerCtrl.SetInfo(p1.ID, m_propertyDummy);
		}
	}
}
