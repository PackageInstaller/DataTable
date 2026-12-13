using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomTagItemUICtrl : UIControllerBase
{
	private ConfigDataPVPLobbyRoomTagInfo m_tagConf;

	public int m_tagId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_tagImage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_descBtn;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tagNameText;

	public event Action<Transform, string> EventOnTagDecsBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_descBtn.onClick.AddListener(OnTagDescBtnClick);
	}

	public void UpdateItem(int _1)
	{
		m_tagId = _1;
		m_tagConf = ConfigDataLoader.Instance.GetConfigDataPVPLobbyRoomTagInfo(_1);
		if (m_tagConf == null)
		{
			Debug.LogError("PVPLobbyRoomTagInfo Erro Id:" + m_tagId);
			return;
		}
		m_tagNameText.SetTextSafely(m_tagConf.TagName);
		ConfigDataPVPLobbyRoomTagColorInfo configDataPVPLobbyRoomTagColorInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyRoomTagColorInfo(m_tagConf.TagColorId);
		if (configDataPVPLobbyRoomTagColorInfo != null && configDataPVPLobbyRoomTagColorInfo.ColorPath.Length > 0)
		{
			m_tagImage.sprite = AssetUtility.GetSprite(configDataPVPLobbyRoomTagColorInfo.ColorPath);
		}
	}

	public void OnTagDescBtnClick()
	{
		if (EventOnTagDecsBtnClick != null && m_tagConf != null)
		{
			EventOnTagDecsBtnClick(transform, m_tagConf.TagDesc);
		}
	}
}
