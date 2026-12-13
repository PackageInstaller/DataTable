using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJiItemUIController : UIControllerBase
{
	private TianDiCollectFunType m_funcType;

	[AutoBind("./BookImage4/BookImage/TagGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_newTip;

	[AutoBind("./BookImage4/BookImage/YongBinButton", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_yongBingTip;

	[AutoBind("./BarGroup/Bar/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_processText;

	[AutoBind("./BarGroup/Bar/BarImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_processImage;

	[AutoBind("./BookImage4", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	public event Action<TianDiCollectFunType> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnButtonClick);
	}

	public void UpdateItem(TianDiCollectFunType _1, bool _1, float _1, bool _1)
	{
		m_funcType = _1;
		m_newTip.SetActiveSafely(_1);
		m_processText.SetTextSafely($"{(int)(_1 * 100f)}%");
		m_processImage.fillAmount = Mathf.Clamp01(_1);
		m_yongBingTip.SetActiveSafely(_1);
	}

	private void OnButtonClick(UIControllerBase _1)
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_funcType);
		}
	}
}
