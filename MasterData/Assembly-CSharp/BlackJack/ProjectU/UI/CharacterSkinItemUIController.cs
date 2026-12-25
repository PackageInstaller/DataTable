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

	public void ShowItem(CharacterSkinUIController.CharacterSkinItemInfo p1, bool p2, bool p3, bool p4 = false, bool p5 = true, bool p6 = false, ConfigDataCharacterSkinInfo p7 = null)
	{
		SkinItemInfo = p1;
		m_skinConf = p7 ?? p1.m_skinConf;
		IsPutOn = p3;
		IsGet = p2;
		ShowHave = p4;
		SetItemInternal(m_skinConf, p2, p5, p6);
		UpdateItemState();
	}

	public void ShowGiftItem(ConfigDataCharacterSkinInfo p1, bool p2, bool p3)
	{
		m_skinConf = p1;
		IsPutOn = p3;
		IsGet = p2;
		SetItemInternal(p1, p2);
		UpdateGiftState(p2, p3);
	}

	public void SetForbidden(bool p1)
	{
		m_headCtrl.SetForbidden(p1);
	}

	public void UpdatePutOn(bool p1)
	{
		IsPutOn = p1;
		UpdateItemState();
	}

	private void SetItemInternal(ConfigDataCharacterSkinInfo p1, bool p2, bool p3 = true, bool p4 = false)
	{
		GameObjectUtility.DestroyChildren(m_skinItemDummy.gameObject);
		string headResPath = p1.HeadResPath;
		if (string.IsNullOrEmpty(headResPath))
		{
			return;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(headResPath);
		if (!(asset == null))
		{
			GameObject p5 = GameObjectUtility.CloneGameObject(asset, m_skinItemDummy.transform);
			m_headCtrl = GameObjectUtility.AddControllerToGameObject<CharacterSkinItemHeadUIController>(p5);
			if ((bool)m_headCtrl)
			{
				m_headCtrl.ShowItem(p1, p3, p2 & p4);
			}
			m_watchButton.SetActiveSafely(p2: false);
			m_nameImage.SetActiveSafely(!string.IsNullOrEmpty(p1.PeakLabelImage));
			if (!string.IsNullOrEmpty(p1.PeakLabelImage))
			{
				m_nameImage.sprite = AssetUtility.GetAsset<Sprite>(p1.PeakLabelImage);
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

	private void UpdateGiftState(bool p1, bool p2)
	{
		string text = "Normal";
		text = ((!(IsPutOn | p1)) ? "Normal" : "Got");
		m_stateCtrl.SetToUIStateExtra(text);
		m_watchButton.SetActiveSafely(p2: true);
	}

	public void SetAllSelectFalse()
	{
		IsSelect = false;
		if ((bool)m_headCtrl)
		{
			m_headCtrl.SetAllSelectFalse();
		}
	}

	public void SetSelect(bool p1)
	{
		IsSelect = p1;
		if ((bool)m_headCtrl)
		{
			m_headCtrl.SetSelect(p1);
		}
	}

	public void SetSelect2(bool p1)
	{
		IsSelect = p1;
		if ((bool)m_headCtrl)
		{
			m_headCtrl.SetSelect2(p1);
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
