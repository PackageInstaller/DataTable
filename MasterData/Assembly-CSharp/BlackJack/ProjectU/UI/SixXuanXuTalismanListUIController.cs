using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuTalismanListUIController : UIControllerBase
{
	private const string ItemPoolName = "item";

	private readonly List<SixXuanXuTalismanItemUIController> m_itemCtrls = new List<SixXuanXuTalismanItemUIController>();

	private IList<int> m_talismanIds;

	private readonly List<int> m_emptyTalismanIds = new List<int>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController StateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_backButton;

	[AutoBind("./Detail/Root", AutoBindAttribute.InitState.NotInit, true)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Detail/Root", AutoBindAttribute.InitState.NotInit, true)]
	public EasyObjectPool m_easyObjectPool;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitItemPool();
	}

	public override void Clear()
	{
		foreach (SixXuanXuTalismanItemUIController itemCtrl in m_itemCtrls)
		{
			if (!(itemCtrl == null))
			{
				itemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Remove(itemCtrl.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
			}
		}
		if (m_easyObjectPool != null)
		{
			m_easyObjectPool.EventOnPoolObjectCreated -= OnPoolObjectCreated;
		}
		m_itemCtrls.Clear();
		base.Clear();
	}

	public void UpdateList(IList<int> _1)
	{
		m_talismanIds = _1 ?? m_emptyTalismanIds;
		if (!(m_scrollRect == null))
		{
			m_scrollRect.totalCount = m_talismanIds.Count;
			m_scrollRect.RefillCells();
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(StateCtrl, _1 ? "Show" : "Close", false, true));
	}

	private void InitItemPool()
	{
		if (m_easyObjectPool == null)
		{
			return;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoXuanJiFuItem.prefab");
		if (asset == null)
		{
			Debug.LogWarningFormat("SixXuanXu talisman list item prefab is null, path:{0}.", "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoXuanJiFuItem.prefab");
			return;
		}
		PoolInfo poolInfoByName = m_easyObjectPool.GetPoolInfoByName("item");
		if (poolInfoByName != null)
		{
			poolInfoByName.prefab = asset;
			m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
			m_easyObjectPool.CreatePools();
		}
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!(_1 != "item") && !(_1 == null))
		{
			SixXuanXuTalismanItemUIController sixXuanXuTalismanItemUIController = _1.GetComponent<SixXuanXuTalismanItemUIController>();
			if (sixXuanXuTalismanItemUIController == null)
			{
				sixXuanXuTalismanItemUIController = GameObjectUtility.AddControllerToGameObject<SixXuanXuTalismanItemUIController>(_1);
			}
			sixXuanXuTalismanItemUIController.Init(sixXuanXuTalismanItemUIController, _1: false);
			SixXuanXuTalismanItemUIController sixXuanXuTalismanItemUIController2 = sixXuanXuTalismanItemUIController;
			sixXuanXuTalismanItemUIController2.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Remove(sixXuanXuTalismanItemUIController2.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
			SixXuanXuTalismanItemUIController sixXuanXuTalismanItemUIController3 = sixXuanXuTalismanItemUIController;
			sixXuanXuTalismanItemUIController3.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(sixXuanXuTalismanItemUIController3.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
			m_itemCtrls.Add(sixXuanXuTalismanItemUIController);
		}
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		SixXuanXuTalismanItemUIController sixXuanXuTalismanItemUIController = _1 as SixXuanXuTalismanItemUIController;
		if (!(sixXuanXuTalismanItemUIController == null))
		{
			int itemIndex = sixXuanXuTalismanItemUIController.ItemIndex;
			if (m_talismanIds == null || itemIndex < 0 || itemIndex >= m_talismanIds.Count)
			{
				sixXuanXuTalismanItemUIController.UpdateView(0);
			}
			else
			{
				sixXuanXuTalismanItemUIController.UpdateView(m_talismanIds.get_Item(itemIndex));
			}
		}
	}
}
