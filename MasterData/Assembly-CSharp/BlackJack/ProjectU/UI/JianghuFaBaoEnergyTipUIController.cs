using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuFaBaoEnergyTipUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/ScrollView/Viewport/Content/Description", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Root/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollView;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rootRect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1)
	{
		m_scrollView.verticalNormalizedPosition = 1f;
		ConfigDataFaBaoAttachEnergyInfo configDataFaBaoAttachEnergyInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoAttachEnergyInfo(_1);
		if (configDataFaBaoAttachEnergyInfo != null)
		{
			m_descText.SetTextSafely(configDataFaBaoAttachEnergyInfo.EffectDesc);
		}
	}

	public void UpdatePos(GameObject _1, int _1)
	{
		Vector2 pivot = _1 switch
		{
			0 => new Vector2(0.5f, 1.1f), 
			1 => new Vector2(0.5f, -0.1f), 
			_ => new Vector2(0.5f, 0.5f), 
		};
		m_rootRect.pivot = pivot;
		Vector3 position = _1.transform.position;
		m_rootRect.position = position;
		_ = gameObject.transform;
		LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.transform as RectTransform);
	}
}
