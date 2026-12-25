using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuTalismanPopUpUIController : UIControllerBase
{
	private readonly GameObjectPool<SixXuanXuTalismanItemUIController> m_itemPool = new GameObjectPool<SixXuanXuTalismanItemUIController>();

	private readonly List<SixXuanXuTalismanItemUIController> m_itemCtrls = new List<SixXuanXuTalismanItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController StateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_blackBGButton;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_closeButton;

	[AutoBind("./BGImage/ItemGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_itemRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitItemPool();
	}

	public override void Clear()
	{
		m_itemCtrls.Clear();
		base.Clear();
	}

	public void UpdateList(IList<int> p1)
	{
		m_itemPool.Deactive();
		m_itemCtrls.Clear();
		int num = p1?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			SixXuanXuTalismanItemUIController sixXuanXuTalismanItemUIController = m_itemPool.Allocate(out var _);
			if (!(sixXuanXuTalismanItemUIController == null))
			{
				sixXuanXuTalismanItemUIController.UpdateView(p1.get_Item(i));
				m_itemCtrls.Add(sixXuanXuTalismanItemUIController);
			}
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(StateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	private void InitItemPool()
	{
		if (!(m_itemRoot == null))
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoXuanJiFuItem.prefab");
			if (asset == null)
			{
				Debug.LogWarningFormat("SixXuanXu talisman popup item prefab is null");
			}
			else
			{
				m_itemPool.Setup(asset, m_itemRoot);
			}
		}
	}
}
