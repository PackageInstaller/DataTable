using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CliqueSecretUICtrl : UIControllerBase
{
	public const string s_strCliqueSecretItemName = "CliqueSecretItem";

	public EasyObjectPool m_itemPool;

	public List<CliqueSecretItemUICtrl> m_secrectItemLst = new List<CliqueSecretItemUICtrl>();

	[AutoBind("./Detail/ListScrollView/Viewport/Content/PartRoot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CliqueSecretItemObj;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CliqueSecretContent;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./Detail/BGImages/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgCliqueBk;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_itemPool == null)
		{
			m_itemPool = gameObject.GetComponent<EasyObjectPool>();
			if (m_itemPool == null)
			{
				m_itemPool = gameObject.AddComponent<EasyObjectPool>();
				m_itemPool.poolInfo = new PoolInfo[1]
				{
					new PoolInfo
					{
						fixedSize = false,
						poolSize = 20,
						poolName = "CliqueSecretItem",
						prefab = m_CliqueSecretItemObj
					}
				};
			}
		}
		if (m_itemPool != null)
		{
			m_itemPool.CreatePools();
			m_CliqueSecretItemObj.SetActiveSafely(_1: false);
			m_CliqueSecretItemObj.SetParent(m_itemPool.gameObject);
		}
	}

	public void Hide()
	{
		m_uiState.SetToUIStateExtra("Close");
	}

	public void ClearItem()
	{
		for (int i = 0; i < m_secrectItemLst.Count; i++)
		{
			m_itemPool.ReturnObjectToPool(m_secrectItemLst.get_Item(i).gameObject);
		}
		m_secrectItemLst.Clear();
	}

	public void Show(ConfigDataCliqueManual _1)
	{
		m_uiState.SetToUIStateExtra("Show");
		ClearItem();
		string text = ConfigDataUtils._0024MGb(_1.NameStrKey);
		if (string.IsNullOrEmpty(text))
		{
			text = ConfigDataUtils._0024MGb(_1.NameStrKey);
		}
		m_txtTitle.text = text;
		foreach (int secretID in _1.SecretIDs)
		{
			ConfigDataCliqueSecret configDataCliqueSecret = ConfigDataLoader.Instance.GetConfigDataCliqueSecret(secretID);
			GameObject objectFromPool = m_itemPool.GetObjectFromPool("CliqueSecretItem");
			CliqueSecretItemUICtrl cliqueSecretItemUICtrl = objectFromPool.GetComponent<CliqueSecretItemUICtrl>();
			if (cliqueSecretItemUICtrl == null)
			{
				cliqueSecretItemUICtrl = GameObjectUtility.AddControllerToGameObject<CliqueSecretItemUICtrl>(objectFromPool);
			}
			m_secrectItemLst.Add(cliqueSecretItemUICtrl);
			objectFromPool.transform.SetParent(m_CliqueSecretContent.transform);
			objectFromPool.transform.localScale = Vector3.one;
			cliqueSecretItemUICtrl.Show(configDataCliqueSecret);
		}
		m_imgCliqueBk.sprite = AssetUtility.GetAsset<Sprite>(_1.Icon);
	}
}
