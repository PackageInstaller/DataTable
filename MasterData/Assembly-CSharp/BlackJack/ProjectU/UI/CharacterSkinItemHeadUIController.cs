using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterSkinItemHeadUIController : UIControllerBase
{
	private ConfigDataCharacterSkinInfo m_skinConf;

	private GameObject m_signObj;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./SelectImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage1;

	[AutoBind("./CardImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_cardImage;

	[AutoBind("./SelectImage2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage2;

	[AutoBind("./NameText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroNameText;

	[AutoBind("./CardImage/BoardGroupDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_boardGroupDummy;

	[AutoBind("./CardImage/SkinMask", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_skinMask;

	public ConfigDataCharacterSkinInfo SkinConf => m_skinConf;

	public int ItemIndex { get; set; }

	public bool IsSelect { get; private set; }

	public bool IsForbidden { get; private set; }

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public void ShowItem(ConfigDataCharacterSkinInfo _1, bool _1, bool _1)
	{
		m_skinConf = _1;
		SetItemInternal(_1, _1, _1);
	}

	public void SetForbidden(bool _1)
	{
		IsForbidden = _1;
		m_skinMask.SetActiveSafely(_1);
	}

	private void SetItemInternal(ConfigDataCharacterSkinInfo _1, bool _1, bool _1)
	{
		m_skinConf = _1;
		m_nameText.text = ConfigDataUtils._0024MGb(_1.NameStrKey);
		int ownerCharId = _1.OwnCharShowInfo.OwnerCharId;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(ownerCharId);
		m_heroNameText.text = ((configDataCharacterInfo != null) ? ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey) : "");
		string text = _1.Icon;
		if (CharacterUtil.IsSkinNotHX(_1.ID) && !string.IsNullOrEmpty(_1.IconNHX))
		{
			text = _1.IconNHX;
		}
		m_cardImage.sprite = AssetUtility.GetSprite(text);
		m_skinMask.SetActiveSafely(_1: false);
		m_stateCtrl.SetToUIStateExtra(_1 ? "Darken" : "Normal");
		SetAllSelectFalse();
		SetSign(_1);
	}

	public void SetAllSelectFalse()
	{
		IsSelect = false;
		m_selectImage1.SetActiveSafely(_1: false);
		m_selectImage2.SetActiveSafely(_1: false);
	}

	public void SetSelect(bool _1)
	{
		IsSelect = _1;
		m_selectImage1.SetActiveSafely(_1);
	}

	public void SetSelect2(bool _1)
	{
		IsSelect = _1;
		m_selectImage2.SetActiveSafely(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void SetSign(bool _1)
	{
		if (m_signObj != null)
		{
			Object.Destroy(m_signObj);
		}
		if (!_1)
		{
			return;
		}
		if (string.IsNullOrEmpty(ConfigDataUtils._0024MGb(m_skinConf.HeadSignNameStrKey)))
		{
			Debug.Log("m_skinConf.HeadSignName  is null,skin Id is " + m_skinConf.ID);
			return;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(string.IsNullOrEmpty(m_skinConf.HeadSignResPath) ? ConstDefine.m_skinSignUIResPath : m_skinConf.HeadSignResPath);
		if (asset == null)
		{
			Debug.Log("m_skinConf.HeadSignResPath  is null " + m_skinConf.ID);
			return;
		}
		m_signObj = GameObjectUtility.CloneGameObject(asset, m_boardGroupDummy.transform);
		Text text = GameObjectUtility.FindChildComponent<Text>(m_signObj, "Text");
		if (text != null)
		{
			text.text = ConfigDataUtils._0024MGb(m_skinConf.HeadSignNameStrKey);
		}
		CommonUIStateController component = m_signObj.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra(m_skinConf.HeadSignState);
		}
	}
}
