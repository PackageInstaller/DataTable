using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuideGraphicUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./MainRoot/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./MainRoot/LeftButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_preBtn;

	[AutoBind("./MainRoot/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_nextBtn;

	[AutoBind("./MainRoot/TipsRoot", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_contentRoot;

	[AutoBind("./MainRoot/ResGmButton", AutoBindAttribute.InitState.Inactive, false)]
	private Button m_resGmBtn;

	[AutoBind("./MainRoot/ResGmText", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_resGmTextRoot;

	[AutoBind("./MainRoot/ResGmText/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_resGmText;

	public Action actionOnEnd;

	private List<GameObject> m_objList = new List<GameObject>();

	private int m_index;

	private bool m_hasShowAll;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_preBtn.onClick.AddListener(OnPreBtnClicked);
		m_nextBtn.onClick.AddListener(OnNextBtnClicked);
		this.SetActiveSafely(p2: false);
		m_resGmBtn.onClick.AddListener(OnResGmButtonClick);
	}

	public void Show(List<int> p1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < p1.Count; i++)
		{
			ConfigDataUserGuideGraphicInfo configDataUserGuideGraphicInfo = ConfigDataLoader.Instance.GetConfigDataUserGuideGraphicInfo(p1.get_Item(i));
			if (configDataUserGuideGraphicInfo != null)
			{
				GameObject asset = AssetUtility.GetAsset<GameObject>(configDataUserGuideGraphicInfo.ResPath);
				if (asset != null)
				{
					GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, m_contentRoot.transform);
					gameObject.transform.localPosition = Vector3.zero;
					gameObject.transform.localEulerAngles = Vector3.zero;
					gameObject.transform.localScale = Vector3.one;
					gameObject.SetActive(value: false);
					m_objList.Add(gameObject);
					stringBuilder.Append(p1.get_Item(i));
					stringBuilder.Append(" ");
				}
			}
		}
		Debug.Log($"GuideGraphicUIController.Show Ids:{stringBuilder.ToString()}");
		this.SetActiveSafely(p2: true);
		m_hasShowAll = false;
		SetIndex(0);
		m_mainStateCtrl.gameObject.SetActiveSafely(p2: true);
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void Hide()
	{
		ResetIndex();
		for (int i = 0; i < m_objList.Count; i++)
		{
			UnityEngine.Object.Destroy(m_objList.get_Item(i));
		}
		m_objList.Clear();
		this.SetActiveSafely(p2: false);
	}

	private void OnCloseBtnClicked()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, OnCloseAnimEnd);
	}

	private void OnPreBtnClicked()
	{
		int num = m_index - 1;
		if (num < 0)
		{
			num = 0;
		}
		SetIndex(num);
	}

	private void OnNextBtnClicked()
	{
		int num = m_index + 1;
		if (num >= m_objList.Count)
		{
			num = m_objList.Count - 1;
		}
		SetIndex(num);
	}

	private void OnCloseAnimEnd(bool p1)
	{
		Hide();
		if (actionOnEnd != null)
		{
			actionOnEnd();
		}
	}

	private void SetIndex(int p1)
	{
		m_preBtn.SetActiveSafely(p1 > 0);
		m_nextBtn.SetActiveSafely(p1 < m_objList.Count - 1);
		if (m_objList.Count == 0 || p1 == m_objList.Count - 1)
		{
			m_hasShowAll = true;
		}
		m_closeBtn.SetActiveSafely(m_hasShowAll);
		SetObjActive(m_index, p2: false);
		m_index = p1;
		SetObjActive(m_index, p2: true);
		m_resGmBtn.SetActiveSafely(GMManager.Instance.IsOpen);
		m_resGmTextRoot.SetActiveSafely(p2: false);
	}

	private void ResetIndex()
	{
		SetIndex(-1);
	}

	private void SetObjActive(int p1, bool p2)
	{
		if (p1 >= 0 && p1 < m_objList.Count)
		{
			m_objList.get_Item(p1).SetActiveSafely(p2);
		}
	}

	private void OnResGmButtonClick()
	{
		if (!GMManager.Instance.IsOpen)
		{
			m_resGmTextRoot.SetActiveSafely(p2: false);
			return;
		}
		bool flag = !m_resGmTextRoot.activeSelf;
		m_resGmTextRoot.SetActiveSafely(flag);
		if (!flag)
		{
			return;
		}
		GameObject gameObject = null;
		foreach (GameObject obj in m_objList)
		{
			if (obj.activeSelf)
			{
				gameObject = obj;
				break;
			}
		}
		if (gameObject != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ResName: ");
			stringBuilder.Append(gameObject.transform.name);
			stringBuilder.Append("\n");
			Image[] componentsInChildren = gameObject.GetComponentsInChildren<Image>();
			foreach (Image image in componentsInChildren)
			{
				stringBuilder.Append("SubImageSprite: ");
				stringBuilder.Append(image.sprite.name);
				stringBuilder.Append("\n");
			}
			m_resGmText.SetTextSafely(stringBuilder.ToString());
		}
	}
}
