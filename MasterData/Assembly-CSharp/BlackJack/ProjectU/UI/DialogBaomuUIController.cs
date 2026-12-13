using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DialogBaomuUIController : UIControllerBase
{
	private Action m_finishCB;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./Detail/TiltleText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_titleTxt;

	[AutoBind("./Detail/Text2", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_muTxt;

	[AutoBind("./Detail/Icon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_icon;

	public static DialogBaomuUIController Get(Transform _1)
	{
		if (null == _1)
		{
			return null;
		}
		DialogBaomuUIController dialogBaomuUIController = null;
		if (_1.childCount > 0)
		{
			dialogBaomuUIController = _1.GetChild(0).GetComponent<DialogBaomuUIController>();
			if (null == dialogBaomuUIController)
			{
				dialogBaomuUIController = _1.GetComponentInChildren<DialogBaomuUIController>();
			}
		}
		if (null != dialogBaomuUIController)
		{
			return dialogBaomuUIController;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/DialogPrefab_ABS/BaomuPrefab/BaomuUIPrefab.prefab");
		if (null == asset)
		{
			return null;
		}
		return GameObjectUtility.AddControllerToGameObject<DialogBaomuUIController>(GameObjectUtility.CloneGameObject(asset, _1).transform.gameObject);
	}

	public void UpdateInfo(ConfigDataDialogueInfo _1)
	{
		ConfigDataDialogBaomuInfo configDataDialogBaomuInfo = ((_1 == null) ? null : ConfigDataLoader.Instance.GetConfigDataDialogBaomuInfo(_1.BaoMu));
		if (configDataDialogBaomuInfo != null)
		{
			m_titleTxt.text = configDataDialogBaomuInfo.Name;
			m_muTxt.text = configDataDialogBaomuInfo.PlaceName;
			if (!string.IsNullOrEmpty(configDataDialogBaomuInfo.IconPath))
			{
				m_icon.sprite = AssetUtility.GetSprite(configDataDialogBaomuInfo.IconPath);
			}
		}
	}

	public void PlayUIEffect(bool _1, bool _1, Action _1)
	{
		m_finishCB = _1;
		if (_1)
		{
			m_mainUIState.SetToUIStateExtra("Show", _1, _1: true, OnUIStateFinish);
		}
	}

	public void Finish()
	{
		if (m_mainUIState.CheckCurrentUIStatePlaying("Show"))
		{
			m_mainUIState.StopStateChanging(true, true);
		}
	}

	private void OnUIStateFinish(bool _1)
	{
		Action finishCB = m_finishCB;
		m_finishCB = null;
		if (finishCB != null && finishCB.Target != null)
		{
			finishCB();
		}
	}
}
