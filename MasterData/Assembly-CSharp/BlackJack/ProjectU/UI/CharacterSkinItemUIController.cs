using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterSkinItemUIController : ScrollItemBaseUIController
{
	private CharacterSkinItemHeadUIController m_headCtrl;

	private ConfigDataCharacterSkinInfo m_skinConf;

	[AutoBind("./SkinItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skinItemDummy;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_stateBUtton;

	[AutoBind("./WatchButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_watchButton;

	[AutoBind("./GotGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gotGroup;

	[AutoBind("./NameImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_nameImage;

	public ConfigDataCharacterSkinInfo SkinConf => m_skinConf;

	public CharacterSkinUIController.CharacterSkinItemInfo SkinItemInfo { get; private set; }

	public new int ItemIndex { get; set; }

	public bool IsPutOn { get; private set; }

	public bool IsGet { get; private set; }

	public bool ShowHave { get; private set; }

	public bool IsSelect { get; private set; }

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<CharacterSkinItemUIController> EventOnItemClick;

	public event Action<CharacterSkinItemUIController> EventOnWatchClick;

	public void ShowItem(CharacterSkinUIController.CharacterSkinItemInfo _1, bool _1, bool _1, bool _1 = false, bool _1 = true, bool _1 = false, ConfigDataCharacterSkinInfo _1 = null)
	{
		SkinItemInfo = _1;
		m_skinConf = _1 ?? _1.m_skinConf;
		IsPutOn = _1;
		IsGet = _1;
		ShowHave = _1;
		SetItemInternal(m_skinConf, _1, _1, _1);
		UpdateItemState();
	}

	public void ShowGiftItem(ConfigDataCharacterSkinInfo _1, bool _1, bool _1)
	{
		m_skinConf = _1;
		IsPutOn = _1;
		IsGet = _1;
		SetItemInternal(_1, _1);
		UpdateGiftState(_1, _1);
	}

	public void SetForbidden(bool _1)
	{
		m_headCtrl.SetForbidden(_1);
	}

	public void UpdatePutOn(bool _1)
	{
		IsPutOn = _1;
		UpdateItemState();
	}

	private void SetItemInternal(ConfigDataCharacterSkinInfo _1, bool _1, bool _1 = true, bool _1 = false)
	{
		GameObjectUtility.DestroyChildren(m_skinItemDummy.gameObject);
		string headResPath = _1.HeadResPath;
		if (string.IsNullOrEmpty(headResPath))
		{
			return;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(headResPath);
		if (!(asset == null))
		{
			GameObject gameObject = GameObjectUtility.CloneGameObject(asset, m_skinItemDummy.transform);
			m_headCtrl = GameObjectUtility.AddControllerToGameObject<CharacterSkinItemHeadUIController>(gameObject);
			if ((bool)m_headCtrl)
			{
				m_headCtrl.ShowItem(_1, _1, _1 & _1);
			}
			m_watchButton.SetActiveSafely(_1: false);
			m_nameImage.SetActiveSafely(!string.IsNullOrEmpty(_1.PeakLabelImage));
			if (!string.IsNullOrEmpty(_1.PeakLabelImage))
			{
				m_nameImage.sprite = AssetUtility.GetAsset<Sprite>(_1.PeakLabelImage);
			}
		}
	}

	public void UpdateItemState()
	{
		string text = "Normal";
		if (IsPutOn)
		{
			text = "Wearing";
		}
		else if (IsGet)
		{
			text = (ShowHave ? "Got" : "Normal");
		}
		else
		{
			text = "NotHave";
		}
		m_stateCtrl.SetToUIStateExtra(text);
	}

	private void UpdateGiftState(bool _1, bool _1)
	{
		string text = "Normal";
		text = ((!(IsPutOn | _1)) ? "Normal" : "Got");
		m_stateCtrl.SetToUIStateExtra(text);
		m_watchButton.SetActiveSafely(_1: true);
	}

	public void SetAllSelectFalse()
	{
		IsSelect = false;
		if ((bool)m_headCtrl)
		{
			m_headCtrl.SetAllSelectFalse();
		}
	}

	public void SetSelect(bool _1)
	{
		IsSelect = _1;
		if ((bool)m_headCtrl)
		{
			m_headCtrl.SetSelect(_1);
		}
	}

	public void SetSelect2(bool _1)
	{
		IsSelect = _1;
		if ((bool)m_headCtrl)
		{
			m_headCtrl.SetSelect2(_1);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_stateBUtton.onClick.AddListener(OnItemClick);
		m_watchButton.onClick.AddListener(OnWatchCb);
	}

	private void OnItemClick()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}

	private void OnWatchCb()
	{
		if (EventOnWatchClick != null)
		{
			EventOnWatchClick(this);
		}
	}

	public bool IsForbidden()
	{
		return m_headCtrl.IsForbidden;
	}
}
