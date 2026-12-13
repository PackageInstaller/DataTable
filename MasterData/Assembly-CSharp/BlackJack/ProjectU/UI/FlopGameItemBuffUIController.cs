using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameItemBuffUIController : UIControllerBase
{
	private BagItem m_item;

	public List<ConfigDataTearlessGateBufInfo> m_bufConfLst = new List<ConfigDataTearlessGateBufInfo>();

	public GameObjectPoolIns m_poolIns = new GameObjectPoolIns();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemObj;

	public ConfigDataTearlessGateItemInfo ConfGateItemInfo { get; private set; }

	public void ShowView(BagItem _1)
	{
		m_item = _1;
		ConfGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(m_item.m_itemId);
		m_panelState.SetToUIStateExtra("Show");
		FlopGameUtils.GetItemBuff(_1.m_itemId, m_bufConfLst);
		ShowInternal();
	}

	public void HideView()
	{
		gameObject.SetActiveSafely(_1: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemObj.SetActiveSafely(_1: false);
		m_poolIns.Setup(m_itemObj.gameObject, gameObject);
	}

	private void ShowInternal()
	{
		m_panelState.SetToUIStateExtra("Show");
		m_poolIns.Deactive();
		foreach (ConfigDataTearlessGateBufInfo item in m_bufConfLst)
		{
			bool  = false;
			GameObject gameObject = m_poolIns.Allocate(out );
			UpdateBufItem(gameObject, item);
		}
	}

	private void UpdateBufItem(GameObject _1, ConfigDataTearlessGateBufInfo _1)
	{
		Text text = UIUtility.FindChildComponent<Text>(_1, "Text");
		Image image = UIUtility.FindChildComponent<Image>(_1, "Buff/ImageIcon");
		Image image2 = UIUtility.FindChildComponent<Image>(_1, "Buff/ImageBG");
		if (text == null || image == null || image2 == null)
		{
			Debug.LogError("in UpdateBufItem, desText error !!!");
			return;
		}
		text.text = ConfigDataUtils._0024kGb(_1.DescStrKey);
		image.sprite = AssetUtility.GetSprite(_1.Icon);
		if (!string.IsNullOrEmpty(_1.IconBg))
		{
			image2.sprite = AssetUtility.GetSprite(_1.IconBg);
		}
	}
}
