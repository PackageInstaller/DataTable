using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CliqueCatalogueUICtrl : UIControllerBase
{
	public ConfigDataCliqueManual m_CliqueDetailCfg;

	public List<CliqueItemUICtrl> mCliqueItems = new List<CliqueItemUICtrl>(20);

	private CliqueDetailUICtrl mDetailCtrl;

	private CampSectManualUIController mRootCtrl;

	public const string s_strCliqueCatalogueItemName = "CliqueCatItem";

	public EasyObjectPool m_itemPool;

	[AutoBind("./ListScrollViewPanel/Viewport/Content/ChapterItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CliqueItemObj;

	[AutoBind("./ListScrollViewPanel/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CliqueContent;

	[AutoBind("./ListScrollViewPanel", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_CliqueListScoll;

	[AutoBind("./ListScrollViewPanel/Viewport/Content/ItemDetailsPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CliqueDetailObj;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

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
						poolName = "CliqueCatItem",
						prefab = m_CliqueItemObj
					}
				};
			}
		}
		if (m_itemPool != null)
		{
			m_itemPool.CreatePools();
			m_CliqueItemObj.SetActiveSafely(_1: false);
			m_CliqueItemObj.SetParent(m_itemPool.gameObject);
		}
		mDetailCtrl = GameObjectUtility.AddControllerToGameObject<CliqueDetailUICtrl>(m_CliqueDetailObj);
		mDetailCtrl.SetActiveSafely(_1: false);
	}

	public void ClearItem()
	{
		if (mDetailCtrl != null)
		{
			mDetailCtrl.SetActiveSafely(_1: false);
		}
		for (int i = 0; i < mCliqueItems.Count; i++)
		{
			m_itemPool.ReturnObjectToPool(mCliqueItems.get_Item(i).gameObject);
		}
		mCliqueItems.Clear();
	}

	public void Show(int _1 = 0)
	{
		ClearItem();
		if (mDetailCtrl != null)
		{
			mDetailCtrl.SetActiveSafely(_1: false);
		}
		m_CliqueDetailCfg = null;
		foreach (KeyValuePair<int, ConfigDataCliqueManual> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueManual())
		{
			GameObject objectFromPool = m_itemPool.GetObjectFromPool("CliqueCatItem");
			CliqueItemUICtrl cliqueItemUICtrl = objectFromPool.GetComponent<CliqueItemUICtrl>();
			if (cliqueItemUICtrl == null)
			{
				cliqueItemUICtrl = GameObjectUtility.AddControllerToGameObject<CliqueItemUICtrl>(objectFromPool);
			}
			mCliqueItems.Add(cliqueItemUICtrl);
			objectFromPool.transform.SetParent(m_CliqueContent.transform);
			cliqueItemUICtrl.onSelect = OnSelectClique;
			bool flag = item.Key != _1;
			bool flag2 = PlayerContext.GamePlayer._0024jpD(item.Key);
			cliqueItemUICtrl.Show(item.Value, !flag2);
			cliqueItemUICtrl.SetCollapse(flag);
			if (!flag)
			{
				mDetailCtrl.Show(item.Value);
				mDetailCtrl.gameObject.transform.SetAsLastSibling();
				m_CliqueDetailCfg = item.Value;
			}
		}
	}

	public void OnSelectClique(ConfigDataCliqueManual _1)
	{
		if (!PlayerContext.GamePlayer._0024jpD(_1.ID))
		{
			return;
		}
		if (m_CliqueDetailCfg == _1)
		{
			m_CliqueDetailCfg = null;
		}
		else
		{
			m_CliqueDetailCfg = _1;
		}
		if (m_CliqueDetailCfg == null)
		{
			mDetailCtrl.Hide();
		}
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < mCliqueItems.Count; i++)
		{
			if (mCliqueItems.get_Item(i).m_Cfg == m_CliqueDetailCfg)
			{
				mDetailCtrl.Show(m_CliqueDetailCfg);
				mDetailCtrl.gameObject.transform.SetSiblingIndex(i + 1);
				mCliqueItems.get_Item(i).SetCollapse(_1: false);
				num = num2;
				num2 += mDetailCtrl.GetComponent<LayoutElement>().preferredWidth;
				num2 += (mCliqueItems.get_Item(i).transform as RectTransform).rect.width;
			}
			else
			{
				mCliqueItems.get_Item(i).SetCollapse(_1: true);
				num2 += (mCliqueItems.get_Item(i).transform as RectTransform).rect.width;
			}
		}
		num2 -= (m_CliqueListScoll.transform as RectTransform).rect.width;
		DOTween.To(() => m_CliqueListScoll.horizontalNormalizedPosition, (float horizontalNormalizedPosition) =>
		{
			m_CliqueListScoll.horizontalNormalizedPosition = horizontalNormalizedPosition;
		}, Mathf.Clamp01(num / num2), 0.4f).OnComplete(() =>
		{
		});
	}

	public void SetRootControl(CampSectManualUIController _1)
	{
		mRootCtrl = _1;
		mDetailCtrl.rootCtrl = mRootCtrl;
	}

	public void UpdateState()
	{
		mDetailCtrl.Show(m_CliqueDetailCfg);
	}

	public void UpdateRedPoint()
	{
		mDetailCtrl.UpdateSecretRd();
	}
}
