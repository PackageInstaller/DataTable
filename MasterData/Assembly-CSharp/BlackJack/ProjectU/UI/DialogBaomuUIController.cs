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

	public static DialogBaomuUIController Get(Transform p1)
	{
		if (null == p1)
		{
			return null;
		}
		DialogBaomuUIController dialogBaomuUIController = null;
		if (p1.childCount > 0)
		{
			dialogBaomuUIController = p1.GetChild(0).GetComponent<DialogBaomuUIController>();
			if (null == dialogBaomuUIController)
			{
				dialogBaomuUIController = p1.GetComponentInChildren<DialogBaomuUIController>();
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
		return GameObjectUtility.AddControllerToGameObject<DialogBaomuUIController>(GameObjectUtility.CloneGameObject(asset, p1).transform.gameObject);
	}

	public void UpdateInfo(ConfigDataDialogueInfo p1)
	{
		ConfigDataDialogBaomuInfo configDataDialogBaomuInfo = ((p1 == null) ? null : ConfigDataLoader.Instance.GetConfigDataDialogBaomuInfo(p1.BaoMu));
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

	public void PlayUIEffect(bool p1, bool p2, Action p3)
	{
		m_finishCB = p3;
		if (p1)
		{
			m_mainUIState.SetToUIStateExtra("Show", p2, p3: true, OnUIStateFinish);
		}
	}

	public void Finish()
	{
		if (m_mainUIState.CheckCurrentUIStatePlaying("Show"))
		{
			m_mainUIState.StopStateChanging(p1: true);
		}
	}

	private void OnUIStateFinish(bool p1)
	{
		Action finishCB = m_finishCB;
		m_finishCB = null;
		if (finishCB != null && finishCB.Target != null)
		{
			finishCB();
		}
	}
}
