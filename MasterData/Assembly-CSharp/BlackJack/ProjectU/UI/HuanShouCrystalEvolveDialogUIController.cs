using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalEvolveDialogUIController : UIControllerBase
{
	private List<HuanShouCrystalEvolveDialogItemUIController> m_itemCtrls = new List<HuanShouCrystalEvolveDialogItemUIController>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BlackBJ", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGBtn;

	[AutoBind("./OverallGroup/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	[AutoBind("./OverallGroup/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_okBtn;

	[AutoBind("./OverallGroup/ItemGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollView;

	[AutoBind("./OverallGroup/ItemGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scrollViewContent;

	[AutoBind("./OverallGroup/ItemGroup/ScrollView/Viewport/Content/Items", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPrefab.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(int[] _1)
	{
		int num = _1?.Length ?? 0;
		int num2 = num - m_itemCtrls.Count;
		for (int i = 0; i < num2; i++)
		{
			HuanShouCrystalEvolveDialogItemUIController item = GameObjectUtility.AddControllerToGameObject<HuanShouCrystalEvolveDialogItemUIController>(GameObjectInstanteUtil.Instantiate(m_itemPrefab, m_scrollViewContent.transform, _1: false));
			m_itemCtrls.Add(item);
		}
		for (int j = 0; j < m_itemCtrls.Count; j++)
		{
			m_itemCtrls.get_Item(j).SetActiveSafely(j < num);
			if (j < num)
			{
				m_itemCtrls.get_Item(j).Refresh(j, _1[j]);
			}
		}
		m_scrollView.verticalNormalizedPosition = 1f;
	}
}
