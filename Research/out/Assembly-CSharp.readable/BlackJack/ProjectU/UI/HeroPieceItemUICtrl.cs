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

	public void ShowHeroPiece(int p1, int p2, bool p3)
	{
		miPieceID = p1;
		mIsLocked = p3;
		PieceCount = p2;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo != null)
		{
			m_imgPiece.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
			m_txtPieceCount.text = p2.ToString();
			SetLock(mIsLocked);
			m_goPiece.SetActiveSafely(p2: true);
			m_goElse.SetActiveSafely(p2: true);
		}
	}

	public void ShowEmpty()
	{
		miPieceID = -1;
		m_uiStateCtrl.SetToUIStateExtra("Unselect");
		m_goPiece.SetActiveSafely(p2: false);
		m_goElse.SetActiveSafely(p2: true);
	}

	public void ShowJustBk()
	{
		miPieceID = -1;
		m_uiStateCtrl.SetToUIStateExtra("Unselect");
		m_goPiece.SetActiveSafely(p2: false);
		m_goElse.SetActiveSafely(p2: false);
		m_goDot.SetActiveSafely(p2: false);
	}

	public void ShowDot(bool p1)
	{
		m_goDot.SetActiveSafely(p1);
	}

	public void SetSelect(bool p1)
	{
		IsSelected = p1;
		m_uiStateCtrl.SetToUIStateExtra(p1 ? "Select" : "Unselect");
	}

	public void SetLock(bool p1)
	{
		mIsLocked = p1;
		m_lockImg.SetActiveSafely(p1);
		SetSelect(p1: false);
	}

	public void SetGrey(bool p1)
	{
		m_greyStateCtrl.SetToUIStateExtra(p1 ? "Gray" : "Normal");
	}
}
