using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterWeaponItemUIController : UIControllerBase
{
	private ConfigDataWeaponGradeInfo m_weaponConf;

	[AutoBind("./Detail/Empty", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyObj;

	[AutoBind("./Detail/Quailty", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./Detail/ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Detail/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_iconNumText;

	[AutoBind("./Detail/Mark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_maskImage;

	[AutoBind("./Detail/StarGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_itemStarGroup;

	public void ShowInfo(ConfigDataWeaponGradeInfo _1)
	{
		if (_1 == null)
		{
			Debug.LogError("in CharacterWeaponIconUIController, get window error !");
			return;
		}
		m_weaponConf = _1;
		ShowIconInternal();
	}

	public void ShowFrame(bool _1)
	{
		m_maskImage.gameObject.SetActiveSafely(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void ShowIconInternal()
	{
		m_iconNumText.gameObject.SetActiveSafely(_1: false);
		string itemFrame = UIUtility.GetItemFrame(m_weaponConf.Rarity);
		m_qualityImage.sprite = AssetUtility.GetSprite(itemFrame);
		m_iconImage.sprite = AssetUtility.GetSprite(m_weaponConf.Icon);
		m_emptyObj.SetActiveSafely(_1: false);
		ShowFrame(_1: false);
	}
}
