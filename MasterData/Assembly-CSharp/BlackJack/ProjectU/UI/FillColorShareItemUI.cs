using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FillColorShareItemUI : UIControllerBase
{
	public enum ShareState
	{
		Locked,
		NoFillColor,
		CanShare
	}

	public CommonUIStateController m_mainUIState;

	public ButtonEx m_btn;

	public FillColorBGUIController m_bguiController;

	public ShareState m_shareState;

	public int m_bigMuralId;

	public int m_bigMuralIndex;

	[AutoBind("./SharePictureDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_sharePictureDummy;

	[AutoBind("./BlackImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_btn = GetComponent<ButtonEx>();
	}

	public void RefreshUI(int _1)
	{
		m_bigMuralIndex = _1;
		List<int> muralInfoIdsByActivity = DunHuangHelper.GetMuralInfoIdsByActivity(DunHuangHelper.GetDunHuangActivityId());
		m_bigMuralId = muralInfoIdsByActivity.get_Item(_1 - 1);
		SetShareState();
		switch (m_shareState)
		{
		case ShareState.Locked:
			m_mainUIState.SetToUIStateExtra("Unknown", true);
			m_text.text = StringTableId.StringTableId_DunHuangShareStr1.GetString();
			break;
		case ShareState.NoFillColor:
			m_mainUIState.SetToUIStateExtra("Unknown", true);
			m_text.text = StringTableId.StringTableId_DunHuangShareStr2.GetString();
			break;
		case ShareState.CanShare:
			GetBGUI().ShowBigMural(m_bigMuralId, _1: true);
			m_mainUIState.SetToUIStateExtra("Normal", true);
			break;
		}
	}

	private void SetShareState()
	{
		if (!DunHuangHelper.HasBigMuralUnlocked(m_bigMuralId))
		{
			m_shareState = ShareState.Locked;
		}
		else if (!DunHuangHelper.HasBigMuralUnlockedAndFillColor(m_bigMuralId))
		{
			m_shareState = ShareState.NoFillColor;
		}
		else
		{
			m_shareState = ShareState.CanShare;
		}
	}

	private FillColorBGUIController GetBGUI()
	{
		if (m_bguiController != null)
		{
			return m_bguiController;
		}
		GameObject gameObject = Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/DunHuangPrefab_ABS/DunHuangBGUIPrefab.prefab"), m_sharePictureDummy);
		m_bguiController = GameObjectUtility.AddControllerToGameObject<FillColorBGUIController>(gameObject);
		m_bguiController.Init(FillColorWallPaintingUIController.MuralMode.Share);
		return m_bguiController;
	}
}
