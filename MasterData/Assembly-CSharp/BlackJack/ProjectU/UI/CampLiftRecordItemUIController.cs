using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CampLiftRecordItemUIController : UIControllerBase
{
	protected ProjectUPlayerContext m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_panelButton;

	[AutoBind("./Detail/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Detail/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redPointComponent;

	[AutoBind("./Detail/Share", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_share;

	public ConfigDataPictureAlbumOpenInfo PictureAlbumOpenInfo { get; private set; }

	public event Action<CampLiftRecordItemUIController> EventOnItemCb;

	public void ShowItem(ConfigDataPictureAlbumOpenInfo _1)
	{
		PictureAlbumOpenInfo = _1;
		PictureAlbumState pictureAlbumState = m_playerContext.GamePlayer._0024Gwd(_1.ID);
		bool flag = pictureAlbumState != PictureAlbumState.Lock;
		m_panelState.SetToUIStateExtra(flag ? "Normal" : "Lock");
		if (flag)
		{
			m_text.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
			m_iconImage.sprite = AssetUtility.GetSprite(_1.Image);
			string.Format(Singleton<RedPointSystem>.Instance._0024opb(RedPointSystem.E_UIList.E_MAIN_DIARY_RECORD_ID), _1.ID);
			m_redPointComponent._0024dpb(0, _1.ID.ToString());
			m_redPointComponent._0024cpb();
			m_share.SetActiveSafely(pictureAlbumState == PictureAlbumState.Share);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_panelButton.onClick.AddListener(OnItemCb);
	}

	private void OnItemCb()
	{
		if (m_playerContext.GamePlayer._0024Gwd(PictureAlbumOpenInfo.ID) == PictureAlbumState.Lock)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024kGb(PictureAlbumOpenInfo.DesStrKey));
		}
		else if (EventOnItemCb != null)
		{
			EventOnItemCb(this);
		}
	}
}
