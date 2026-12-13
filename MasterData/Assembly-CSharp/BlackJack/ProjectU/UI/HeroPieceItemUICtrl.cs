using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HeroPieceItemUICtrl : ScrollItemBaseUIController
{
	public int miPieceID;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind("./GrayState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_greyStateCtrl;

	[AutoBind("./PieceIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goPiece;

	[AutoBind("./PieceIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgPiece;

	[AutoBind("./PieceIconImage/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPieceCount;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goElse;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goDot;

	[AutoBind("./PieceIconImage/LockImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lockImg;

	public int PieceCount { get; private set; }

	public bool mIsLocked { get; private set; }

	public bool IsSelected { get; private set; }

	public void ShowHeroPiece(int _1, int _1, bool _1)
	{
		miPieceID = _1;
		mIsLocked = _1;
		PieceCount = _1;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo != null)
		{
			m_imgPiece.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
			m_txtPieceCount.text = _1.ToString();
			SetLock(mIsLocked);
			m_goPiece.SetActiveSafely(_1: true);
			m_goElse.SetActiveSafely(_1: true);
		}
	}

	public void ShowEmpty()
	{
		miPieceID = -1;
		m_uiStateCtrl.SetToUIStateExtra("Unselect");
		m_goPiece.SetActiveSafely(_1: false);
		m_goElse.SetActiveSafely(_1: true);
	}

	public void ShowJustBk()
	{
		miPieceID = -1;
		m_uiStateCtrl.SetToUIStateExtra("Unselect");
		m_goPiece.SetActiveSafely(_1: false);
		m_goElse.SetActiveSafely(_1: false);
		m_goDot.SetActiveSafely(_1: false);
	}

	public void ShowDot(bool _1)
	{
		m_goDot.SetActiveSafely(_1);
	}

	public void SetSelect(bool _1)
	{
		IsSelected = _1;
		m_uiStateCtrl.SetToUIStateExtra(_1 ? "Select" : "Unselect");
	}

	public void SetLock(bool _1)
	{
		mIsLocked = _1;
		m_lockImg.SetActiveSafely(_1);
		SetSelect(_1: false);
	}

	public void SetGrey(bool _1)
	{
		m_greyStateCtrl.SetToUIStateExtra(_1 ? "Gray" : "Normal");
	}
}
